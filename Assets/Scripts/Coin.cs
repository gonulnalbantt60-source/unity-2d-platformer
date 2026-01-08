using UnityEngine;

// Player coin'e dokununca coin sayýlýr ve yok olur
public class Coin : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        // Dokunan obje Player ise
        if (other.CompareTag("Player"))
        {
            // Coin alma sesi (SoundManager varsa)
            if (SoundManager.instance != null)
                SoundManager.instance.PlayCoin();

            // LevelManager varsa coin say
            if (LevelManager.instance != null)
                LevelManager.instance.AddCoin();

            // Coin'i sil
            Destroy(gameObject);
        }
    }
}
