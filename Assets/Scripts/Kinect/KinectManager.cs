using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Microsoft.Azure.Kinect.Sensor;
using System;
using System.IO;
using DepthStreamCompression;

public class KinectManager : MonoBehaviour
{
    private Device device;
    private DeviceConfiguration config;
    private Transformation transformation;
    public int depthWidth, depthHeight;

    [SerializeField] private GameObject kinectImage;

    //[SerializeField] private UnityEngine.UI.RawImage rawImage;
    //[SerializeField] private Texture2D colorTexture;

    [SerializeField] private int jpgCompressionQuality;

    [SerializeField] private ushort depthRange = 1000;

    [Header("RVL settings")]
    [SerializeField] private bool enableRvlCompression;
    private TemporalRVLEncoder trvlEncoder; //Si utilizza encode trvl come encoder rvl

    public bool KinectAvailable()
    {
        return (device != null) ? true : false;
    }
    private void Awake()
    {
        //derivedFramesCount = maxDerivedFrames;
        trvlEncoder = new TemporalRVLEncoder(depthWidth * depthHeight, 0, 0);
    }
    public GameObject GetLocalKinectImage()
    {
        return kinectImage;
    }
    private void Start()
    {

        //InitializeKinect(0);
        //
        //depthWidth = device.GetCalibration().DepthCameraCalibration.ResolutionWidth;
        //depthHeight = device.GetCalibration().DepthCameraCalibration.ResolutionHeight;

        //kinectImage.GetComponent<MeshFilter>().mesh = new Mesh();

        //SetUpKinect(); 

        //colorTexture = new Texture2D(colorWidth, colorHeight, TextureFormat.BGRA32, false);
    }

    public void SetUpKinect()
    {
        InitializeKinect(0);
        
        if(kinectImage.TryGetComponent(out KinectImage kinect_image))
        {
            kinect_image.SetTransformation(transformation, depthWidth, depthHeight);
        }
    }

    private bool test = false;

    private void Test()
    {
        using (Capture capture = device.GetCapture())
        {
            Image depthImage = capture.Depth;

            byte[] rawDepth = depthImage.Memory.ToArray();

            byte[] colorBytes = transformation.ColorImageToDepthCamera(capture).Memory.ToArray();

            colorBytes = CompressColorsByteToJPG(colorBytes); //Compressione colori in jpeg

            kinectImage.GetComponent<KinectImage>().SetMeshGivenDepthAndColorCompressed(rawDepth, colorBytes);

            //Debug.Log("Depth and color image acquired");
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.U)) test = !test;

        if (test) Test();
    }

    private void InitializeKinect(int kinectIndex = 0)
    {
        try
        {
            device = Device.Open(kinectIndex);
        }
        catch (AzureKinectOpenDeviceException e)
        {
            Debug.Log("Cannot open camera because of " + e.ToString());
        }
        try
        {
            config = new DeviceConfiguration();
            config.CameraFPS = FPS.FPS30;
            config.ColorResolution = ColorResolution.R720p;
            config.DepthMode = DepthMode.NFOV_Unbinned;
            config.ColorFormat = ImageFormat.ColorBGRA32;
            config.SynchronizedImagesOnly = true;

            device.StartCameras(config);

            transformation = device.GetCalibration().CreateTransformation();

            depthWidth = device.GetCalibration().DepthCameraCalibration.ResolutionWidth;
            depthHeight = device.GetCalibration().DepthCameraCalibration.ResolutionHeight;

            Debug.Log($"Camera {device.SerialNum} started");
        }
        catch(Exception e)
        {
            Debug.Log("Fail opening the camera");
        }
    }

    public byte[] GetRawCalibration()
    {
        return device.GetRawCalibration();
    }

    public (byte[], byte[]) GetCaptureDepthCompressed()
    {
        try
        {
            using (Capture capture = device.GetCapture())
            {
                Image depthImage = capture.Depth;

                byte[] rawDepth = depthImage.Memory.ToArray();

                short[] rawShort = new short[(int)Math.Ceiling((double)rawDepth.Length / 2)];
                Buffer.BlockCopy(rawDepth, 0, rawShort, 0, rawDepth.Length);

                for (int i = 0; i < rawShort.Length; i++)
                {
                    if (rawShort[i] > depthRange)
                    {
                        rawShort[i] = 0;
                    }
                }

                Buffer.BlockCopy(rawShort, 0, rawDepth, 0, rawShort.Length * 2);

                //----------- RVL COMPRESSION -----------
                if (enableRvlCompression)
                {
                    rawDepth = EncodeRVL(rawShort);
                }

                byte[] colorBytes = transformation.ColorImageToDepthCamera(capture).Memory.ToArray();

                colorBytes = CompressColorsByteToJPG(colorBytes); //Compressione colori in jpeg

                kinectImage.GetComponent<KinectImage>().SetMeshGivenDepthAndColorCompressed(rawDepth, colorBytes);

                return (rawDepth, colorBytes);
            }
        }
        catch (AzureKinectException e)
        {
            InfoWindow.Instance.SpawnWindow("Azure Kinect not recognized, restart the application, reconnect the device and try again", 5f);
            return (null, null);
        }
    }

    public short[] GetCaptureDepthShort()
    {
        using (Capture capture = device.GetCapture())
        {
            Image depthImage = capture.Depth;

            short[] rawDepth = depthImage.GetPixels<short>().ToArray();

            return rawDepth;
        }
    }
    private byte[] CompressColorsByteToJPG(byte[] colorByteArray)
    { //Per comprimere in JPG dai colori grezzi ottengo una texture, dalla quale poi ottengo byte in JPG

        Texture2D texture = new Texture2D(depthWidth, depthHeight, TextureFormat.RGBA32, false);
        texture.LoadRawTextureData(colorByteArray);
        texture.Apply();

        byte[] compressed = ImageConversion.EncodeToJPG(texture, jpgCompressionQuality); //Quality --> 1 (bassa) - 100 (alta) ==> 75 default ; 50 impercettibile ; 25 si nota ma buono per diminuzione dimensione

        Destroy(texture);

        return compressed;
    }

    private void OnDestroy()
    {
        if (device != null)
        {
            device.StopCameras();
            device.Dispose();
        }
    }

    //---------- RVL ENCODER -----------
    private byte[] EncodeRVL(short[] depthData)
    {
        return trvlEncoder.Encode(depthData, true); //Si utilizza trvl come rvl, quindi si pone a true
    }
}
