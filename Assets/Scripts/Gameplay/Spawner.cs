using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

//<summary> This script is used with the Spawner! It tracks the players mouseX and spawns Pubbies. - Zander :3 <summary>
public class Spawner : MonoBehaviour
{
    float currentX;
    Vector3 mousePos;
    bool canSpawn = true;

    public float minX;
    public float maxX;
    float cooldown = .5f;
    float lastSpawnTime;

    public int currentPubby = 9;
    public int nextPubby;
    public int biggestPubby = 6;
    [SerializeField] int smallestPubby = 9;
    public (int,int) evilPubbyChance = (1, 100);
    public bool isEvilPubby = false;

    public GameObject pubbyPrefab;
    public GameObject nextPubbySpawner;
    public GameObject nextPubbyPrefab;

    AudioClip[] pubbyBarks;

    GameObject clone;

    ServiceHub serviceHub;

    private void Start()
    {
        serviceHub = ServiceHub.Instance;

        pubbyBarks = Resources.LoadAll<AudioClip>("Barks"); //Takes barks from audio folder

        currentX = 0;
        lastSpawnTime = cooldown;

        currentPubby = 9;
        nextPubby = Random.Range(biggestPubby, smallestPubby + 1);
        gameObject.GetComponent<SpriteRenderer>().sprite = serviceHub.MergeLogic.pubbySprites[currentPubby];
        gameObject.GetComponent<SpriteRenderer>().sortingOrder = currentPubby;

        if(!GameManager.isHardMode) clone = Instantiate(nextPubbyPrefab, nextPubbySpawner.transform.position, Quaternion.identity);

        StartCoroutine(CooldownTimer());
    }

    private void Update()
    {
        if (!serviceHub.UIManager.isPaused)
        {
            mousePos = Input.mousePosition;
            mousePos = Camera.main.ScreenToWorldPoint(mousePos); //Gets mouse position from screen to world coordinates
            currentX = mousePos.x;

            //Prevents spawner from going past certain point
            if (currentX < minX)
            {
                currentX = minX;
                canSpawn = false;
            }
            else if (currentX > maxX)
            {
                currentX = maxX;
                canSpawn = false;
            }
            else canSpawn = true;

            transform.position = new Vector3(currentX, transform.position.y, transform.position.z);
        }
    }

    public void SpawnObject(InputAction.CallbackContext context)
    {
        if (context.performed && lastSpawnTime >= cooldown && canSpawn && !serviceHub.UIManager.isPaused)
        {
            AudioClip randomBark = pubbyBarks[Random.Range(0, pubbyBarks.Length)];
            serviceHub.AudioManager.PlayBark(randomBark);

            Instantiate(pubbyPrefab, transform.position, Quaternion.identity);
            StartCoroutine(ChangeCurrentPubby());
            if (!GameManager.isHardMode) Destroy(clone);

            serviceHub.TutorialManager.RandomMessageChance();
        }
    }

    private IEnumerator ChangeCurrentPubby()
    {
        yield return new WaitForSeconds(.01f);
        currentPubby = nextPubby;
        nextPubby = Random.Range(biggestPubby, smallestPubby + 1);
        if (!GameManager.isHardMode) clone = Instantiate(nextPubbyPrefab, nextPubbySpawner.transform.position, Quaternion.identity);

        int evilChance = Random.Range(1, evilPubbyChance.Item2+1); //The +1 is because the Max is exlusive in Random.Range
        if (evilChance == 1)
        {
            isEvilPubby = true;
            gameObject.GetComponent<SpriteRenderer>().sprite = serviceHub.MergeLogic.EvilPubbySprites[currentPubby];
        }
        else
        {
            isEvilPubby = false;
            gameObject.GetComponent<SpriteRenderer>().sprite = serviceHub.MergeLogic.pubbySprites[currentPubby];
        }
        gameObject.GetComponent<SpriteRenderer>().sortingOrder = currentPubby;

        lastSpawnTime = 0f;
    }

    IEnumerator CooldownTimer()
    {
        while (true)
        {
            yield return new WaitForSeconds(.1f);
            lastSpawnTime += .1f;
            yield return null;
        }
    }

    public void GameOver()
    {
        canSpawn = false;
    }
}