using System.Collections;
using TMPro;
using UnityEngine;

//<Summary> This script is used for the fake loading screen before the actual gameplay - Zander :3 <Summary>
public class LoadingScreen : MonoBehaviour
{
    ServiceHub serviceHub;

    float randomLoadTime;

    [SerializeField] GameObject readyScreen;
    [SerializeField] GameObject goScreen;

    [SerializeField] GameObject gamePlay;
    [SerializeField] GameObject loadingScreen;

    [SerializeField] TextMeshProUGUI tipDisplay;
    [SerializeField] string[] tips;

    private void Start()
    {
        serviceHub = ServiceHub.Instance;

        if (GameManager.isHardMode)
        {
            randomLoadTime = Random.Range(6, 10);
            tipDisplay.text = "";
        }
        else
        {
            randomLoadTime = Random.Range(3, 5);
            tipDisplay.text = $"Tip: {tips[Random.Range(0, tips.Length)]}";
        }

        StartCoroutine(StartLoading());
    }

    IEnumerator StartLoading()
    {
        yield return new WaitForSeconds(randomLoadTime);
        readyScreen.SetActive(true);
        serviceHub.AudioManager.PlayIntrolude();
        yield return new WaitForSeconds(1.6f);
        goScreen.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        serviceHub.AudioManager.PlayGameplay();
        gamePlay.SetActive(true);
        loadingScreen.SetActive(false);
        serviceHub.AudioManager.sfxAudioSource.Stop();
        if (GameManager.tutorialEnabled) serviceHub.AudioManager.sfxAudioSource.PlayOneShot(serviceHub.TutorialManager.miscellaneousSounds[Random.Range(13, 16)]);

        serviceHub.GameManager.SetUpDifficulty();
    }
}