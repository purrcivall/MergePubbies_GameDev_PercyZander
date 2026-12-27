using System.Collections;
using UnityEngine;
using UnityEngine.UI;

//<summary> This script is used for the Game Over Trigger! - Zander :3 <summary>
public class GameOverTrigger : MonoBehaviour
{
    SpriteRenderer sr;
    bool isTriggerStay;

    [SerializeField] int currentCountDown = 0;
    [SerializeField] int maxCountDown = 5;
    [SerializeField] float fadeOutTime;
    [SerializeField] GameObject floor;
    [SerializeField] GameObject frontFloorSprite;
    [SerializeField] GameObject scoreSign;
    [SerializeField] GameObject gameOverUI;
    [SerializeField] Image gameOverScreen;

    ServiceHub serviceHub;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.enabled = false;
        isTriggerStay = false;
        serviceHub = ServiceHub.Instance;

        StartCoroutine(CheckTrigger());
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        isTriggerStay = true;
        sr.enabled = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        isTriggerStay = false;
        sr.enabled = false;

        StartCoroutine(QuickCheckTrigger());
    }

    IEnumerator CheckTrigger()
    {
        while (true)
        {
            if (!isTriggerStay)
            {
                currentCountDown = 0;
                yield return null;
                continue;
            }

            yield return new WaitForSeconds(1f);

            if (isTriggerStay) currentCountDown++;
            if (currentCountDown == 3 && GameManager.tutorialEnabled)
            {
                serviceHub.TutorialManager.ChangeTutorialText("Get your Pubbies out of that red line! \nHuss Huss Huss!");
                serviceHub.AudioManager.sfxAudioSource.Stop();
                serviceHub.AudioManager.sfxAudioSource.PlayOneShot(serviceHub.TutorialManager.miscellaneousSounds[Random.Range(0,2)]);
            }

            if (currentCountDown >= maxCountDown)
            {
                serviceHub.Shop.shopUnlocked = false;
                serviceHub.AudioManager.musicAudioSource.Stop();
                StartCoroutine(FadeImage());
                floor.SetActive(false);
                Camera.main.GetComponent<Animator>().enabled = true;
                serviceHub.Spawner.GameOver();
                serviceHub.UIManager.isGameOver = true;
                yield break;
            }
        }
    }

    //Used to reset counter when collider leaves
    IEnumerator QuickCheckTrigger() 
    {
        yield return new WaitForSeconds(.1f);

        if(!isTriggerStay) currentCountDown = 0;
    }

    IEnumerator FadeImage()
    {
        float alpha = 1f;

        while(alpha > 0f)
        {
            yield return new WaitForSeconds(fadeOutTime);

            alpha -= .1f;

            frontFloorSprite.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, alpha);
        }
        frontFloorSprite.SetActive(false);
        scoreSign.SetActive(false);

        alpha = 0f;

        while(alpha < 1f)
        {
            yield return new WaitForSeconds(fadeOutTime);

            alpha += .1f;

            gameOverScreen.color = new Color(1, 1, 1, alpha);
        }
        gameOverUI.SetActive(true);
        serviceHub.AudioManager.PlayGameOver();
    }
}