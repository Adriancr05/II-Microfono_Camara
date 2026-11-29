using UnityEngine;

public class Sound : MonoBehaviour
{
    private AudioSource audioSource;
    
    public AudioClip cubeSound;
    public AudioClip knightSound;
    public AudioClip villainSound;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Cube"))
        {
            audioSource.PlayOneShot(cubeSound);
        }

        if (other.gameObject.CompareTag("Knight"))
        {
            audioSource.PlayOneShot(knightSound);
        }

        if (other.gameObject.CompareTag("Villain"))
        {
            audioSource.PlayOneShot(villainSound);
        }
    }
}
