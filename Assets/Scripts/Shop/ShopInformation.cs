using UnityEngine;
using UnityEngine.EventSystems;

///<summary> This script is used for the signs and other info in the Shop! - Zander :3 <summary>
public class ShopInformation : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler // Required for OnPointerEnter and OnPointerExit methods
{
    [SerializeField] Rigidbody2D informationPanel;
    [SerializeField] Transform maxY;
    [SerializeField] Transform minY;
    bool hovering;

    private void Update()
    {
        if(hovering) informationPanel.MovePosition(Vector2.MoveTowards(informationPanel.position, minY.position, 5 * Time.deltaTime));
        else informationPanel.MovePosition(Vector2.MoveTowards(informationPanel.position, maxY.position, 5 * Time.deltaTime));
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