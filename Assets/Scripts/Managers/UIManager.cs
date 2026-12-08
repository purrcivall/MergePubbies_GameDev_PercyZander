using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

//<summary> This script handles UI Buttons! - Zander :3 <summary>
public class UIManager : MonoBehaviour
{
    [SerializeField] GameObject settingsMenu;
    [SerializeField] GameObject creditsMenu;
    [SerializeField] GameObject pauseMenu;

    public bool isPaused;
    public bool isGameOver; //Will make it so you can't paused after GameOver is triggered

    ServiceHub serviceHub;

    private void Start()
    {
        isPaused = false;
        isGameOver = false;
        Time.timeScale = 1;

        serviceHub = ServiceHub.Instance;
    }

    public void ChangeSceneButton(int sceneValue)
    {
        serviceHub.SaveManager.Save(); //Save the game when changing scenes
        SceneManager.LoadScene(sceneValue); //sceneValue is handled within the Unity Editor
    }

    public void ToggleSettingsButton()
    {
        //This method can be used for both Settings button and return to Menu button
        settingsMenu.SetActive(!settingsMenu.activeSelf);
    }

    public void ToggleCreditsButton()
    {
        //This method can be used for both Credits button and return to Menu button
        creditsMenu.SetActive(!creditsMenu.activeSelf);
    }

    public void ToggleFullScreenButton()
    {
        Screen.fullScreen = !Screen.fullScreen;
    }

    //Making seperate method as to not mess with resume button on pause menu
    public void PausePlayerInput(InputAction.CallbackContext context)
    {
        if(context.started) TogglePause();
    }

    public void TogglePause()
    {
        //This method can be used for both pausing and unpausing, so not calling this method a button
        if (!isGameOver && !serviceHub.Shop.inShop)
        {
            isPaused = !isPaused; //Flips true or false
            pauseMenu.SetActive(!pauseMenu.activeSelf); //Toggles menu
            settingsMenu.SetActive(false); //Makes sure settings is always off when pausing or unpausing

            if (!isPaused)
            {
                Time.timeScale = 1; //not Paused

                int randomChance = Random.Range(0, 10);
                if (randomChance == 1) //10% chance
                {
                    serviceHub.TutorialManager.ChangeTutorialText("Please don't pause again, it hurts so much.");
                }
            }
            else Time.timeScale = 0; //Paused
        }
    }

    public void QuitGameButton()
    {
        serviceHub.SaveManager.Save();
        Application.Quit();
    }

    public void DeleteDataButton()
    {
        GameManager.highScore = 0;
        serviceHub.GameManager.UpdateScore();
        serviceHub.SaveManager.Save();
    }
}