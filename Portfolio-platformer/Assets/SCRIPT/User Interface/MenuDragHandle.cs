using UnityEngine;
using UnityEngine.EventSystems;

public class MenuWindowDragHandle : MonoBehaviour, IDragHandler
{
    [SerializeField] private MenuButtonCode windowButton;

    public void OnDrag(PointerEventData eventData)
    {
        if (windowButton != null)
            windowButton.DragPanel(eventData);
    }
}
