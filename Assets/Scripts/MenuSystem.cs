using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSystem : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject panelCreditos;

    public void OpenCredits()
    {
        panelCreditos.SetActive(true);
    }

    public void CloseCredits()
    {
        panelCreditos.SetActive(false);
    }

    public void StartGame()
    {
        Debug.Log("Starting game");
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void ExitGame()
    {
        Debug.Log("Exiting");

        #if UNITY_EDITOR
            // Si estamos ejecutando el juego dentro del Editor de Unity
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            // Si estamos ejecutando el juego ya compilado (.exe, Mac, Android, etc.)
            Application.Quit();
        #endif
    }

    public void RetryLevel()
    {
        Debug.Log("Re-Starting game");
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
