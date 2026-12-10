using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class WindowResizeHandle : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    ResizableWindow parentWindow;

    bool dragging = false;
    
    public SizerDirection Direction { get; set; }
    
    Image image;
    
    public void Init(ResizableWindow parentWindow)
    {
        this.parentWindow = parentWindow;
    }

    void Awake()
    {
        image = GetComponent<Image>();
        image.color = Color.clear;
    }


    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!dragging)
            image.color = Color.blue;
    }
    

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!dragging)
            image.color = Color.clear;
    }

    public void OnDrag(PointerEventData eventData)
    {
        parentWindow.Resize(eventData, Direction);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        dragging = true;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        dragging = false;
    }
}

[System.Flags]
public enum SizerDirection : byte
{
    None = 0,
    Up = 1<<0,
    Down = 1<<1,
    Left = 1<<2,
    Right = 1<<3,
}
