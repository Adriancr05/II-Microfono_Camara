using System.IO;
using UnityEngine;

public class TV : MonoBehaviour
{
    private Material tvMaterial;
    private WebCamTexture webcamTexture;
    private string savePath;

    public int cameraIndex = 0;
    int captureCounter = 1;

    void Start()
    {
        tvMaterial = GetComponent<Renderer>().material;

        savePath = Path.Combine(Application.dataPath, "..", "Screenshots") + Path.DirectorySeparatorChar;
        Directory.CreateDirectory(savePath);

        WebCamDevice[] devices = WebCamTexture.devices;
        if (devices.Length == 0)
        {
            Debug.LogError("No se ha encontrado ninguna cámara.");
            enabled = false;
            return;
        }

        for (int i = 0; i < devices.Length; i++)
        {
            Debug.Log("Cámara disponible [" + i + "]: " + devices[i].name);
        }

        cameraIndex = Mathf.Clamp(cameraIndex, 0, devices.Length - 1);
        string cameraName = devices[cameraIndex].name;

        Debug.Log("Cámara seleccionada: " + cameraName);

        webcamTexture = new WebCamTexture(cameraName);

        tvMaterial.mainTexture = webcamTexture;

        Debug.Log("Pulsa S para iniciar, Espacio para pausar, P para parar y X para capturar. " +
                  "Las capturas se guardan en: " + Path.GetFullPath(savePath));
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            tvMaterial.mainTexture = webcamTexture;
            webcamTexture.Play();
            Debug.Log("Captura de vídeo iniciada");
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            webcamTexture.Pause();
            Debug.Log("Captura de vídeo en pausa");
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            webcamTexture.Stop();
            Debug.Log("Captura de vídeo detenida");
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            TakeSnapshot();
        }
    }

    void TakeSnapshot()
    {
        if (webcamTexture.width <= 16)
        {
            Debug.LogWarning("La cámara no está emitiendo imagen. Pulsa S antes de capturar.");
            return;
        }

        Texture2D snapshot = new Texture2D(webcamTexture.width, webcamTexture.height);
        snapshot.SetPixels(webcamTexture.GetPixels());
        snapshot.Apply();

        string file = savePath + captureCounter.ToString() + ".png";
        File.WriteAllBytes(file, snapshot.EncodeToPNG());
        Debug.Log("Fotograma guardado en: " + Path.GetFullPath(file));

        Destroy(snapshot);
        captureCounter++;
    }

    void OnDestroy()
    {
        if (webcamTexture != null && webcamTexture.isPlaying)
        {
            webcamTexture.Stop();
        }
    }
}
