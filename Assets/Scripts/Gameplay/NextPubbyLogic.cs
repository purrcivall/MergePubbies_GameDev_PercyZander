using UnityEngine;

//<summary> This script will spawn the next pubby on the Slope. - Zander :3 <summary>
public class NextPubbyLogic : MonoBehaviour
{
    int currentPubbyIndex;

    ServiceHub serviceHub;

    private void Start()
    {
        serviceHub = ServiceHub.Instance;

        currentPubbyIndex = serviceHub.Spawner.nextPubby;

        //Update Pubby Information
        gameObject.GetComponent<CircleCollider2D>().radius = serviceHub.MergeLogic.pubbyRadius[currentPubbyIndex];
        //Pubby on Slope will not show that it's evil
        gameObject.GetComponent<SpriteRenderer>().sprite = serviceHub.MergeLogic.pubbySprites[currentPubbyIndex]; 
    }
}