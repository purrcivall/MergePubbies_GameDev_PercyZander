using TMPro;
using UnityEngine;

//<Summary> this script is used for the Tutorial Pubby. - Zander :3 <Summary>
public class TutorialManager : MonoBehaviour
{
    [SerializeField] string[] randomMessages;
    [SerializeField] AudioClip[] randomSounds;
    //This is for sounds that are not random, but are still used in the tutorial manager. For example, the 500 points sound.
    public AudioClip[] miscellaneousSounds; 

    int messageCooldown;
    bool playPeanutButterSound = true;
    TextMeshProUGUI tutorialText;
    ServiceHub serviceHub;

    private void Start()
    {
        serviceHub = ServiceHub.Instance;
        tutorialText = GetComponentInChildren<TextMeshProUGUI>();
        messageCooldown = 0;
    }

    public void ChangeTutorialText(string newText)
    {
        if (GameManager.tutorialEnabled) tutorialText.text = newText;
    }

    public void RandomMessageChance()
    {
        if (!GameManager.tutorialEnabled) return;
        messageCooldown++;
        int cooldown = 9;
        
        if(cooldown < messageCooldown)
        {
            int randomIndex = Random.Range(0, randomMessages.Length);

            if(randomMessages[randomIndex] == "Ough, I love peanut butter, but I can't eat it cause I'll get fat." && playPeanutButterSound)
            {
                tutorialText.text = randomMessages[randomIndex];
                serviceHub.AudioManager.sfxAudioSource.Stop();
                serviceHub.AudioManager.sfxAudioSource.PlayOneShot(randomSounds[randomIndex]);
                messageCooldown = 0;
                playPeanutButterSound = false;
            }
            else if(randomMessages[randomIndex] == "Ough, I love peanut butter, but I can't eat it cause I'll get fat." && !playPeanutButterSound)
            {
                //Nothing happens
            }
            else
            {
                tutorialText.text = randomMessages[randomIndex];
                serviceHub.AudioManager.sfxAudioSource.Stop();
                serviceHub.AudioManager.sfxAudioSource.PlayOneShot(randomSounds[randomIndex]);
                messageCooldown = 0;
            }
        }
    }

    public void JohnGotTouched()
    {
        if (GameManager.tutorialEnabled)
        {
            tutorialText.text = "Dont touch me, don't ever touch me";
            serviceHub.AudioManager.sfxAudioSource.Stop();
            serviceHub.AudioManager.sfxAudioSource.PlayOneShot(miscellaneousSounds[Random.Range(16, 18)]);
        }
    }
}