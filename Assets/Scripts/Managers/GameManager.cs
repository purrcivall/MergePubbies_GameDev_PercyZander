using TMPro;
using UnityEngine;
using UnityEngine.UI;

//<summary> For now, this script just handles keeping track of the Score. - Zander :3 <summary>
public class GameManager : MonoBehaviour
{
    int currentScore = 0;
    public static int highScore = 0;

    public static bool isHardMode = false;
    [SerializeField] Toggle hardModeToggle;
    [SerializeField] GameObject gameOverTriggerObject; //While a little confusing, I want to have everything neat in one place

    public static bool tutorialEnabled = true;
    [SerializeField] GameObject tutorialPubby;
    [SerializeField] Toggle tutorialToggle;

    [SerializeField] TextMeshProUGUI currentScoreDisplay; //Calling these "Displays" instead of text so its not currentScoreText.text
    [SerializeField] TextMeshProUGUI highScoreDisplay;
    [SerializeField] TextMeshProUGUI gameOverScoreDisplay;

    ServiceHub serviceHub;

    public void Start()
    {
        serviceHub = ServiceHub.Instance;
        highScoreDisplay.text = $"Best: {highScore}";
        tutorialPubby.SetActive(tutorialEnabled);
        tutorialToggle.isOn = tutorialEnabled;
        if(hardModeToggle != null) hardModeToggle.isOn = isHardMode;
    }

    public void AddScore(int scoreToAdd)
    {
        currentScore += scoreToAdd;
        if (currentScore > highScore) highScore = currentScore;

        UpdateScore();

        if (currentScore == 500)
        {
            serviceHub.TutorialManager.ChangeTutorialText("You got to 500 points! I'm gonna lick you!");
            serviceHub.AudioManager.sfxAudioSource.PlayOneShot(serviceHub.TutorialManager.miscellaneousSounds[Random.Range(11, 13)]);
        }

        if (currentScore >= 600 && !serviceHub.Shop.shopUnlocked) serviceHub.Shop.UnlockShop();
    }

    public void UpdateScore()
    {
        currentScoreDisplay.text = $"Score: {currentScore}";
        highScoreDisplay.text = $"Best: {highScore}";
        gameOverScoreDisplay.text = $"Score: {currentScore}";
    }

    public void ToggleTutorial(bool boolValue)
    {
        tutorialEnabled = boolValue;
        tutorialPubby.SetActive(tutorialEnabled);
        serviceHub.SaveManager.Save();
    }

    public void ToggleHardMode(bool boolValue)
    {
        isHardMode = boolValue;
        serviceHub.SaveManager.Save();
    }

    public void SetUpDifficulty()
    {
        if (isHardMode)
        {
            gameOverTriggerObject.transform.localScale = new Vector2(9.421308f, 0.721035f); //OG Hitbox size
            serviceHub.Spawner.evilPubbyChance.Item2 = 50; //Doubles the chance of spawning an Evil Pubby
            serviceHub.Spawner.biggestPubby = 7; //Removes the Shiba from the pool of Pubbies that can spawn
        }
    }
}