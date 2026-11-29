using TMPro;
using UnityEngine;

//<Summary> this script is used for the Tutorial Pubby. - Zander :3 <Summary>
public class TutorialManager : MonoBehaviour
{
    [SerializeField] string[] randomMesssages;

    int randomMessageChance;
    TextMeshProUGUI tutorialText;

    private void Start()
    {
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
            randomMessageChance = 0;
        }
    }
}