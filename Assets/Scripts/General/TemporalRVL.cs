using System;

namespace DepthStreamCompression {
    struct Pixel {
        public short value;
        public short invalidCound;
    };

    public class TemporalRVLEncoder {
        Pixel[] _pixels;
        short _changeThreshold;
        int _invalidThreshold;
        byte[] _encodedFrame;

        public TemporalRVLEncoder(int frameSize, short changeThreshold, int invalidThreshold) {
            _pixels = new Pixel[frameSize];
            _changeThreshold = changeThreshold;
            _invalidThreshold = invalidThreshold;
            _encodedFrame = new byte[frameSize];
        }

        public byte[] Encode(short[] depthBuffer, bool keyFrame) {
            int frameSize = _pixels.Length;

            byte[] encodedFrame = new byte[frameSize];
            int encodedDataBytes = 0;

            if (keyFrame) {
                for (int i = 0; i < _pixels.Length; i++) {
                    _pixels[i].value = depthBuffer[i];
                    _pixels[i].invalidCound = (short)((depthBuffer[i] == 0) ? 1 : 0);
                }

                encodedDataBytes = RVL.CompressRVL(depthBuffer, encodedFrame);
                Array.Resize(ref encodedFrame, encodedDataBytes);
                return encodedFrame;
            }

            short[] pixelDiffs = new short[frameSize];
            for (int i = 0; i < pixelDiffs.Length; i++) {
                pixelDiffs[i] = _pixels[i].value;
                UpdatePixel(ref _pixels[i], depthBuffer[i], _changeThreshold, _invalidThreshold);
                pixelDiffs[i] = (short)(_pixels[i].value - pixelDiffs[i]);
            }

            encodedDataBytes = RVL.CompressRVL(pixelDiffs, encodedFrame);
            Array.Resize(ref encodedFrame, encodedDataBytes);
            return encodedFrame;
        }

        private void UpdatePixel(ref Pixel pixel, short rawValue, short changeThreshold, int invalidationThreshold) {
            if (pixel.value == 0) {
                if (rawValue > 0) {
                    pixel.value = rawValue;
                }
                return;
            }

            // Reset the pixel if the depth value indicates the input was invalid two times in a row.
            if (rawValue == 0) {
                ++pixel.invalidCound;
                if (pixel.invalidCound >= invalidationThreshold) {
                    pixel.value = 0;
                    pixel.invalidCound = 0;
                }
                return;
            }
            pixel.invalidCound = 0;

            // Update pixel value when change is detected.
            if (AbsDiff(pixel.value, rawValue) > changeThreshold) {
                pixel.value = rawValue;
            }
        }

        private short AbsDiff(short x, short y) {
            if (x > y) { return (short)(x - y); }
            else { return (short)(y - x); }
        }
    }

    public class TemporalRVLDecoder {
        short[] _previousPixelValues;
        short[] _pixelDiffs;

        public TemporalRVLDecoder(int frameSize) {
            _previousPixelValues = new short[frameSize];
            _pixelDiffs = new short[frameSize];
        }

        public short[] Decode(byte[] trvlEncodedFrame, bool keyFrame) {
            int frameSize = _previousPixelValues.Length;
            if (keyFrame) {
                RVL.DecompressRVL(trvlEncodedFrame, _previousPixelValues);
                return _previousPixelValues;
            }

            RVL.DecompressRVL(trvlEncodedFrame, _pixelDiffs);
            for (int i = 0; i < frameSize; i++) {
                _previousPixelValues[i] += _pixelDiffs[i];
            }

            return _previousPixelValues;
        }
    }
}