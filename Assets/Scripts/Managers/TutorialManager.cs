using TMPro;
using UnityEngine;

//<Summary> this script is used for the Tutorial Pubby. - Zander :3 <Summary>
public class TutorialManager : MonoBehaviour
{
    [SerializeField] string[] randomMesssages;
    [SerializeField] AudioClip[] randomSounds;
    public AudioClip[] miscellaneousSounds; //This is for sounds that are not random, but are still used in the tutorial manager. For example, the 500 points sound.

    int randomMessageChance;
    TextMeshProUGUI tutorialText;
    ServiceHub serviceHub;

    private void Start()
    {
        serviceHub = ServiceHub.Instance;
        tutorialText = GetComponentInChildren<TextMeshProUGUI>();
        randomMessageChance = 0;
    }

    public void ChangeTutorialText(string newText)
    {
        tutorialText.text = newText;
    }

    public void RandomMessageChance()
    {
        randomMessageChance++;
        int randomChance = Random.Range(0, 10);
        
        if(randomChance < randomMessageChance)
        {
            int randomIndex = Random.Range(0, randomMesssages.Length);
            tutorialText.text = randomMesssages[randomIndex];
            serviceHub.AudioManager.sfxAudioSource.PlayOneShot(randomSounds[randomIndex]);
            randomMessageChance = 0;
        }
    }
}