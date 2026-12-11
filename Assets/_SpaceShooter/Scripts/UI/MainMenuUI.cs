using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string gameSceneName = "Game";

    [Header("UI Panels")]
    [SerializeField] private GameObject mainButtonsPanel;
    [SerializeField] private GameObject controlsPanel;

    [Header("Controller First Selected Buttons")]
    [SerializeField] private GameObject playButton;
    [SerializeField] private GameObject backButton;

    private void Start()
    {
        CloseControls();
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenControls()
    {
        if (mainButtonsPanel != null) mainButtonsPanel.SetActive(false);
        if (controlsPanel != null) controlsPanel.SetActive(true);
        if (EventSystem.current != null && backButton != null)
        {
            EventSystem.current.SetSelectedGameObject(backButton);
        }
    }

    public void CloseControls()
    {
        if (controlsPanel != null) controlsPanel.SetActive(false);
        if (mainButtonsPanel != null) mainButtonsPanel.SetActive(true);
        if (EventSystem.current != null && playButton != null)
        {
            EventSystem.current.SetSelectedGameObject(playButton);
        }
    }

    public void QuitGame()
    {
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
