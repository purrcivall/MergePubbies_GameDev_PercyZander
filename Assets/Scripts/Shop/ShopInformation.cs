using UnityEngine;
using UnityEngine.EventSystems;

//<summary> This script is used for the signs and other info in the Shop! - Zander :3 <summary>
public class ShopInformation : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler // Required for OnPointerEnter and OnPointerExit methods
{
    [SerializeField] Transform maxY;
    [SerializeField] Transform minY;
    [SerializeField] float speed;
    Rigidbody2D informationPanel;
    bool hovering;

    private void Start()
    {
        informationPanel = GetComponentInChildren<Rigidbody2D>();
    }

    private void Update()
    {
        if(hovering) informationPanel.MovePosition(Vector2.MoveTowards(informationPanel.position, minY.position, speed * Time.deltaTime));
        else informationPanel.MovePosition(Vector2.MoveTowards(informationPanel.position, maxY.position, speed * Time.deltaTime));
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovering = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovering = false;
    }
}