using UnityEngine;

// Tüm oyunda sesleri çalmak için tek merkez
public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [Header("Sounds")]
    public AudioClip jumpSound;
    public AudioClip coinSound;
    public AudioClip deathSound;

    private AudioSource audioSource;

    void Awake()
    {
        // Tek SoundManager olsun
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Sahne deðiþince silinmesin
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // AudioSource'u al
        audioSource = GetComponent<AudioSource>();
    }

    // Zýplama sesi
    public void PlayJump()
    {
        if (jumpSound != null)
            audioSource.PlayOneShot(jumpSound);
    }

    // Coin sesi
    public void PlayCoin()
    {
        if (coinSound != null)
            audioSource.PlayOneShot(coinSound);
    }

    // Ölme sesi
    public void PlayDeath()
    {
        if (deathSound != null)
            audioSource.PlayOneShot(deathSound);
    }
}
