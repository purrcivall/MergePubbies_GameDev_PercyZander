using UnityEngine;
using UnityEngine.InputSystem;

//<summary> This script is used for the Shop! - Zander :3 <summary>
public class Shop : MonoBehaviour
{
    public bool inShop = false;
    public bool shopUnlocked = false;
    public GameObject shopPromptUI;
    public GameObject shopUI;

    ServiceHub serviceHub;

    private void Start()
    {
        serviceHub = ServiceHub.Instance;
    }

    public void OpenShop(InputAction.CallbackContext context)
    {
        if (context.started && shopUnlocked && !serviceHub.UIManager.isPaused && !serviceHub.UIManager.isGameOver)
        {
            if(!inShop)
            {
                shopUI.SetActive(true);
                inShop = true;
            }
            else
            {
                shopUI.SetActive(false);
                inShop = false;
            }
        }
    }

    public void UnlockShop()
    {
        shopUnlocked = true;
        //shopPromptUI.SetActive(true);
        serviceHub.TutorialManager.ChangeTutorialText("You unlocked the shop, I love capitalism!");
    }
}