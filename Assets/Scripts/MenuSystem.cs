using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSystem : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject panelCreditos;
    [SerializeField] private GameObject panelObjetivo;
    [SerializeField] private GameObject panelControles;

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
        Time.timeScale = 0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void ContinueGame()
    {
        panelObjetivo.SetActive(false);
        panelControles.SetActive(true);
    }

    public void RunGame()
    {
        panelControles.SetActive(false);
        Time.timeScale = 1f;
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
