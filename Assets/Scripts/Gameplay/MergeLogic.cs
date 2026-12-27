using System.Collections;
using UnityEngine;

//<summary> This script is used for the merging of Pubbies! - Zander :3 <summary>
public class MergeLogic : MonoBehaviour
{
    //Big to Small Pubby (0 = Biggest, 9 = Smallest)
    string[] pubbyTags = { "Wolf", "Samo", "Rott", "Husky", "Golden", "Beagle", "Shiba", "Dasch", "Pom", "Malt" };
    public float[] pubbyRadius = { 2.5f, 2.2f, 1.85f, 1.55f, 1.25f, 1.1f, .82f, .65f, .48f, .32f };
    int[] pubbyScore = { 10, 9, 8, 7, 6, 5, 4, 3, 2, 1 };
    public Sprite[] pubbySprites;
    public Sprite[] EvilPubbySprites;
    int currentPubbyIndex;

    [SerializeField] float expandSpeed;
    bool isEvilPubby = false;

    ServiceHub serviceHub;
    ParticleSystem greenAura;
    
    private void Start()
    {
        serviceHub = ServiceHub.Instance;

        greenAura = gameObject.GetComponentInChildren<ParticleSystem>();
        greenAura.Stop();

        if (serviceHub.Spawner.isEvilPubby)
        {
            isEvilPubby = true;
            greenAura.Play();
            if (GameManager.tutorialEnabled)
            {
                serviceHub.TutorialManager.ChangeTutorialText("Evil Pubby Alert! Merge it with its good counterpart!");
                serviceHub.AudioManager.sfxAudioSource.Stop();
                serviceHub.AudioManager.sfxAudioSource.PlayOneShot(serviceHub.TutorialManager.miscellaneousSounds[Random.Range(2, 7)]);
            }
        }

        currentPubbyIndex = serviceHub.Spawner.currentPubby;
        UpdatePubbyInformation();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //Makes sure the Pubby doesn't just roll all the time
        if (!collision.gameObject.CompareTag("Floor")) 
        {
            float direction = Random.Range(-1f, 1f);
            GetComponent<Rigidbody2D>().AddForce(0.5f * direction * Vector2.right, ForceMode2D.Impulse);
        }
    }

    //For Collision between Pubbies
    private void OnCollisionStay2D(Collision2D collision) 
    {
        //Makes sure tags match
        if (collision.gameObject.CompareTag(gameObject.tag)) 
        {
            //This makes sure the method is only called once for each collision
            if (gameObject.GetInstanceID() > collision.gameObject.GetInstanceID()) 
            {
                //Destroys the other Pubby
                Destroy(collision.gameObject); 
                serviceHub.GameManager.AddScore(pubbyScore[currentPubbyIndex]);
                UpgradePubby();
            }
        }

        if (GameManager.isHardMode)
        {
            float direction = Random.Range(-1f, 1f);
            GetComponent<Rigidbody2D>().AddForce(0.5f * direction * Vector2.right, ForceMode2D.Impulse);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Lava")) Destroy(gameObject);
    }

    private void UpgradePubby()
    {
        isEvilPubby = false;
        greenAura.Stop();
        currentPubbyIndex--;
        if(currentPubbyIndex < 0)
        {
            serviceHub.AudioManager.PlaySuccess();
            Destroy(gameObject);
            if (GameManager.tutorialEnabled)
            {
                serviceHub.TutorialManager.ChangeTutorialText("OMG! You merged your first big pubbies! \nand it disintegrated!");
                serviceHub.AudioManager.sfxAudioSource.Stop();
                serviceHub.AudioManager.sfxAudioSource.PlayOneShot(serviceHub.TutorialManager.miscellaneousSounds[Random.Range(7, 11)]);
            }
        }
        else UpdatePubbyInformation();
    }

    private void UpdatePubbyInformation()
    {
        tag = pubbyTags[currentPubbyIndex];
        gameObject.GetComponent<CircleCollider2D>().radius = pubbyRadius[currentPubbyIndex];
        if (isEvilPubby)
        {
            gameObject.GetComponent<SpriteRenderer>().sprite = EvilPubbySprites[currentPubbyIndex];
            StartCoroutine(ExpandRadius());
        }
        else gameObject.GetComponent<SpriteRenderer>().sprite = pubbySprites[currentPubbyIndex];
        
        gameObject.GetComponent<SpriteRenderer>().sortingOrder = currentPubbyIndex;
    }

    IEnumerator ExpandRadius()
    {
        ParticleSystem.ShapeModule shape = greenAura.shape;
        while (isEvilPubby)
        {
            yield return new WaitForSeconds(expandSpeed);
            gameObject.GetComponent<CircleCollider2D>().radius += .01f;
            shape.radius += .01f;
        }
    }
}