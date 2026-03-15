using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class MainMenu : MonoBehaviour
{
    public GameObject pauseMenu;
    private bool isPaused = false;
    
    public GameObject victoryPanel;

   
    
   

    void Start()
    {
        pauseMenu.SetActive(false);
        victoryPanel.SetActive(false);
        
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }



    

    public void LoadSettingsScene()
    {
        SceneManager.LoadScene("Settings");
    }

    public void HARD()
    {
        SceneManager.LoadScene("HARD");
    }

   

    public void Mainmenu()
    {
        SceneManager.LoadScene("0");
    }

    public void Play()
    {
        SceneManager.LoadScene("1");
    }
    public void START()
    {
        SceneManager.LoadScene("START");
    }

    public void Quit()
    {
        Application.Quit();
        Debug.Log("Quit");
    }

    public void Back()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void PauseGame()
    {
        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;

       
    }

    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;

        
    }


    public void ShowVictoryPanel()
    {
        victoryPanel.SetActive(true);
        Time.timeScale = 0f;
        
    }
}