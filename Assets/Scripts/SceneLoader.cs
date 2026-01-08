using UnityEngine;
using UnityEngine.SceneManagement;

// UI butonlarýndan sahne yüklemek için
public class SceneLoader : MonoBehaviour
{
    public void LoadLevel1()
    {
        SceneManager.LoadScene("Level1");
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
