using UnityEngine;
using UnityEngine.SceneManagement;

// Levelde coin sayar, hedef dolunca bir sonraki sahneyi açar
public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    [Header("Coin Settings")]
    public int targetCoinCount = 3;     // Bu levelde gereken coin
    private int currentCoinCount = 0;   // Toplanan coin

    [Header("Next Scene")]
    public string nextSceneName = "";   // Örn: Level2, Level3, Win

    void Awake()
    {
        // Sahnedeki tek LevelManager instance
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    // Coin toplandýðýnda çaðrýlýr
    public void AddCoin()
    {
        currentCoinCount++;

        // Hedefe ulaþýldýysa sonraki sahneye geç
        if (currentCoinCount >= targetCoinCount)
        {
            LoadNextScene();
        }
    }

    void LoadNextScene()
    {
        // Eðer Inspector'da nextSceneName boþsa hata vermesin diye kontrol
        if (string.IsNullOrWhiteSpace(nextSceneName))
        {
            Debug.LogError("LevelManager: nextSceneName boþ! Inspector'dan doldurmalýsýn.");
            return;
        }

        // Sahneyi isme göre yükle
        SceneManager.LoadScene(nextSceneName);
    }
}
