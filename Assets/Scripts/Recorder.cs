using UnityEngine;

public class Recorder : MonoBehaviour
{
    public int microphoneIndex = 0;
    public int recordSeconds = 10;
    public int frequency = 44100;

    public bool liveMode = false;

    private AudioSource audioSource;
    private string microphone;

    private bool waitingToPlay = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        string[] devices = Microphone.devices;
        if (devices.Length == 0)
        {
            Debug.LogError("No se ha encontrado ningún micrófono.");
            enabled = false;
            return;
        }

        for (int i = 0; i < devices.Length; i++)
        {
            Debug.Log("Micrófono disponible [" + i + "]: " + devices[i]);
        }

        microphoneIndex = Mathf.Clamp(microphoneIndex, 0, devices.Length - 1);
        microphone = devices[microphoneIndex];
        Debug.Log("Micrófono seleccionado: " + microphone);

        Microphone.GetDeviceCaps(microphone, out int minFreq, out int maxFreq);
        if (maxFreq > 0)
        {
            frequency = Mathf.Clamp(frequency, minFreq, maxFreq);
        }

        if (liveMode)
        {
            audioSource.loop = true;
            StartMicrophone(true);
            Debug.Log("Modo directo: pulsa R para escuchar el micrófono y E para pararlo.");
        }
        else
        {
            audioSource.loop = false;
            Debug.Log("Mantén pulsada R para grabar; al soltarla se reproduce por los altavoces. E para parar.");
        }
    }

    void Update()
    {
        if (liveMode)
        {
            UpdateLive();
        }
        else
        {
            UpdateRecordAndPlay();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            StopMicrophone();
        }
    }

    void UpdateRecordAndPlay()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            audioSource.Stop();
            StartMicrophone(false);
            Debug.Log("Grabando... suelta R para reproducir");
        }

        if (Input.GetKeyUp(KeyCode.R) && Microphone.IsRecording(microphone))
        {
            int samples = Microphone.GetPosition(microphone);
            AudioClip recording = audioSource.clip;
            Microphone.End(microphone);

            if (samples <= 0)
            {
                Debug.LogWarning("No se ha grabado audio.");
                return;
            }

            float[] data = new float[samples * recording.channels];
            recording.GetData(data, 0);
            AudioClip trimmed = AudioClip.Create("Grabacion", samples, recording.channels, recording.frequency, false);
            trimmed.SetData(data, 0);

            audioSource.clip = trimmed;
            audioSource.Play();
            Debug.Log("Reproduciendo grabación (" + (samples / (float)recording.frequency).ToString("F1") + " s)");
        }
    }

    void UpdateLive()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (!Microphone.IsRecording(microphone))
            {
                StartMicrophone(true);
            }

            if (!audioSource.isPlaying)
            {
                waitingToPlay = true;
            }
        }

        if (waitingToPlay && Microphone.GetPosition(microphone) > 0)
        {
            waitingToPlay = false;
            audioSource.Play();
            Debug.Log("Reproduciendo el micrófono por los altavoces");
        }
    }

    void StartMicrophone(bool loop)
    {
        audioSource.clip = Microphone.Start(microphone, loop, recordSeconds, frequency);
        Debug.Log("Micrófono iniciado (" + frequency + " Hz)");
    }

    void StopMicrophone()
    {
        waitingToPlay = false;
        audioSource.Stop();
        if (Microphone.IsRecording(microphone))
        {
            Microphone.End(microphone);
            Debug.Log("Micrófono detenido");
        }
    }

    void OnDestroy()
    {
        if (microphone != null && Microphone.IsRecording(microphone))
        {
            Microphone.End(microphone);
        }
    }
}
