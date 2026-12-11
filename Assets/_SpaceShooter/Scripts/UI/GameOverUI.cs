using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Input Actions")]
    [SerializeField] private InputActionReference restartAction;
    [SerializeField] private InputActionReference quitAction;

    private void OnEnable()
    {
        if(restartAction != null)
        {
            restartAction.action.Enable();
            restartAction.action.performed += OnRestartPerformed;
        }

        if (quitAction != null)
        {
            quitAction.action.Enable();
            quitAction.action.performed += OnQuitPerformed;
        }
    }

    private void Start()
    {
        gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        if (restartAction != null)
        {
            restartAction.action.performed -= OnRestartPerformed;
            restartAction.action.Disable();
        }

        if (quitAction != null)
        {
            quitAction.action.performed -= OnQuitPerformed;
            quitAction.action.Disable();
        }
    }

    private void OnRestartPerformed(InputAction.CallbackContext context)
    {
        RestartLevel();
    }

    private void OnQuitPerformed(InputAction.CallbackContext context)
    {
        ReturntoMainMenu();
    }

    public void RestartLevel()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturntoMainMenu()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
