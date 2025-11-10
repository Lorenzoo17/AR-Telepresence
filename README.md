# AR TELEPRESENCE

## Scopo del progetto

L’applicazione ha l’obiettivo di **acquisire una nuvola di punti 3D** tramite **Azure Kinect** e **condividerla in tempo reale** tra più utenti connessi a un server, consentendone la **visualizzazione su Microsoft Hololens 2** in un ambiente di realtà mista.

In altre parole, il sistema permette la **telepresenza 3D**: ciò che viene inquadrato dal Kinect su un PC viene ricostruito come una nuvola di punti e condiviso con altri dispositivi (come Hololens 2) che la possono osservare nello spazio reale.


## Funzionamento generale

### Architettura del sistema

Il progetto è composto da tre elementi principali:

- **PC_KINECT** → gestisce il dispositivo Azure Kinect e può fungere da **server** o **client di trasmissione**.  
- **PC_HOLOLENS** → esegue Unity in modalità *Holographic Remoting* e funge da **client di visualizzazione**.  
- **Networking** → gestito tramite la libreria **LiteNetLib**, che consente la connessione e sincronizzazione dei dati tra più utenti.

### Librerie principali utilizzate

- **MRTK 2** → per la gestione della realtà mista su Hololens 2.  
- **Microsoft.Azure.Kinect.Sensor** → per l’acquisizione di immagini Depth e Color dal dispositivo Kinect.  
- **LiteNetLib** → per la comunicazione in rete tra server e client.  
- **DepthStreamCompression (RVL)** → per la compressione delle mappe di profondità.  
- **JPEG Compression** → per la compressione delle immagini RGB.

---

## Funzionamento tecnico


### 1. Acquisizione dei dati
Il componente `KinectManager` apre e configura il dispositivo Azure Kinect.  
Ad ogni cattura, vengono acquisite due immagini:
- **Depth** (profondità)  
- **Color** (immagine RGB allineata alla profondità)

### 2. Compressione
Per ottimizzare la trasmissione:
- I dati di profondità vengono compressi tramite **RVL (Range Variable Length)**.  
- I dati di colore vengono compressi in **JPEG**.

### 3. Trasmissione
Il `ClientTest` invia i pacchetti (calibrazione, depth e color) al **server**, che li inoltra agli altri client connessi.  
La comunicazione avviene tramite **LiteNetLib**, in modalità UDP.

### 4. Ricostruzione
Il `KinectImage` riceve i dati compressi, li decomprime e:
- ricostruisce la **mappa di profondità** in coordinate 3D;
- combina i colori RGB;
- genera una **nuvola di punti** visualizzabile come mesh Unity.

### 5. Visualizzazione su Hololens
Sul **PC_HOLOLENS**, l’app viene eseguita in modalità *Holographic Remoting*.  
L’utente può:
- connettersi al server remoto;
- posizionare la nuvola di punti nello spazio reale;
- fissarla in posizione con il tasto **P**.

---

## Istruzioni d’uso

### Creazione della Build
1. Aprire il progetto in **Unity Editor**.  
2. Andare su `File > Build Settings > Build`.  
3. Eseguire la build sul **PC_KINECT** (dove è collegato il Kinect).

---

## Procedura per la Telepresenza

### 1. Avvio su PC_KINECT (Server)
- Aprire la build.  
- Premere sul bottone **Host** per avviare il server.

### 2. Avvio su PC_KINECT (Client Kinect)
- Aprire una **seconda build**.  
- Premere su **Client**, quindi su **Connect**.  
- Questo client invierà i dati acquisiti dal Kinect al server.

### 3. Avvio su PC_HOLOLENS
- Aprire **Unity Editor** sul **PC_HOLOLENS**.  
- Assicurarsi che l’opzione **Holographic Remoting for Play Mode** sia **abilitata**.  
- Premere **Play** per avviare la scena.  
- Premere su **Client**, inserire nella textbox l’**IP del PC_KINECT**, poi cliccare su **Connect**.

### 4. Avvio della trasmissione
- Tornare su **PC_KINECT (Client Kinect)**.  
- Premere **K** per iniziare la trasmissione della nuvola di punti.

### 5. Interazione da Hololens
- Una volta caricata la scansione, scegliere la posizione in cui posizionarla.  
- Premere **P** per fissare la nuvola di punti nello spazio.

---