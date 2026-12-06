using System;
using UnityEngine;
using UnityEngine.SceneManagement;
public class UIManager : MonoBehaviour
{

    public GameObject controlsPanel;
    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }

    public void Quit()
    {
        Application.Quit();
        Debug.Log("Application quit");
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void ClosePanel()
    {
        controlsPanel.SetActive(false);
    }
}
