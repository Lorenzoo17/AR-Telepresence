# ISTRUZIONI PER TESTARE SU HOLOLENS

## CREARE BUILD (DA ESEGUIRE SUL PC IN CUI VA CONNESSO IL KINECT -> PC_KINECT)
Aprire Unity Editor poi andare su File > Build Settings > Build

## PASSAGGI PER TELEPRESENZA
1) Aprire una prima build su PC_KINECT (che fungerà da server) e premere sul bottone Host.  
2) Aprire una seconda build su PC_KINECT (che fungerà da client per trasmettere con kinect), premere su Client e cliccare direttamente su connect.  
3) Aprire Unity Editor su PC_HOLOLENS, controllare che "Holographic Remoting for play mode" sia abilitato e premere su play.  
4) Da PC_HOLOLENS premere su Client e mettere nella textbox l'ip di PC_KINECT e premere su connect.  
5) Tornare su PC_KINECT e premere "K" per iniziare a trasmettere con kinect.  
6) Da PC_Hololens, una volta scelta la posizione della scansione, è possibile fissare quest'ultima in posizione premendo "P" sulla tastiera.  

