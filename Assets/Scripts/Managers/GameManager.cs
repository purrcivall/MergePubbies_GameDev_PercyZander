using TMPro;
using UnityEngine;
using UnityEngine.UI;

//<summary> For now, this script just handles keeping track of the Score. - Zander :3 </summary>
public class GameManager : MonoBehaviour
{
    int currentScore = 0;
    public static int highScore = 0;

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

    public void ChangeBool(bool boolValue)
    {
        tutorialEnabled = boolValue;
        tutorialPubby.SetActive(tutorialEnabled);
        serviceHub.SaveManager.Save();
    }
}