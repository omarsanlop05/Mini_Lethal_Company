using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class MenuSystem : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject panelMain;
    [SerializeField] private GameObject panelCreditos;
    [SerializeField] private GameObject panelObjetivo;
    [SerializeField] private GameObject panelControles;

    [Header("Player reference")]
    [SerializeField] private PlayerMovement playerMovement;

    public void Start()
    {
        Time.timeScale = 0f;
    }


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
        if (playerMovement != null)
        {
            playerMovement.DisableControl();
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        panelMain.SetActive(false);
        panelObjetivo.SetActive(true);
    }

    public void ContinueGame()
    {
        panelObjetivo.SetActive(false);
        panelControles.SetActive(true);
    }

    public void RunGame()
    {
        if (panelControles != null)
        {
            panelControles.SetActive(false);
        }

        // Al presionar START, ocultar cursor y activar movimiento
        if (playerMovement != null)
        {
            playerMovement.EnableControl();
        }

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
