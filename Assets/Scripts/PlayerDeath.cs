using UnityEngine;
using UnityEngine.SceneManagement;

// Player öldüðünde GameOver sahnesine gider
public class PlayerDeath : MonoBehaviour
{
    // Ölme fonksiyonu
    public void Die()
    {
        // Ölme sesi (SoundManager varsa)
        if (SoundManager.instance != null)
            SoundManager.instance.PlayDeath();

        // GameOver sahnesine git
        SceneManager.LoadScene("GameOver");
    }

    // Trigger alanýna girince çalýþýr
    void OnTriggerEnter2D(Collider2D other)
    {
        // KillZone / diken (Hazard) / Enemy temasýnda öl
        if (other.CompareTag("KillZone") || other.CompareTag("Hazard") || other.CompareTag("Enemy"))
        {
            Die();
        }
    }
}
