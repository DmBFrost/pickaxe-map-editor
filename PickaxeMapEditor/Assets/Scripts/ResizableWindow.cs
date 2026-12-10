using UnityEngine;
using UnityEngine.EventSystems;

public class ResizableWindow : MonoBehaviour
{
    [SerializeField] Vector2 minSize = new Vector2(200f, 150f);
    [SerializeField] Vector2 maxSize = new Vector2(1600f, 1000f);
    [SerializeField] float edgeWidth = 2f;
    RectTransform windowTransform;
    RectTransform[] handleTransforms;

    public Canvas ParentCanvas { get; private set; }

    void Awake()
    {
        windowTransform = GetComponent<RectTransform>();
        ParentCanvas = GetComponentInParent<Canvas>();
        InitSizers();
    }

    void InitSizers()
    {
        GameObject topLeftCornerHandleObj = new GameObject("TopLeftCornerSizer");
        GameObject topRightCornerHandleObj = new GameObject("TopRightCornerSizer");
        GameObject topEdgeHandleObj = new GameObject("TopSizer");
        GameObject leftEdgeHandleObj = new GameObject("LeftSizer");
        GameObject rightEdgeHandleObj = new GameObject("RightSizer");
        GameObject bottomEdgeHandleObj = new GameObject("BottomSizer");
        GameObject bottomLeftCornerHandleObj = new GameObject("BottomLeftCornerSizer");
        GameObject bottomRightCornerHandleObj = new GameObject("BottomRightCornerSizer");

        handleTransforms = new RectTransform[]
        {
            topLeftCornerHandleObj.AddComponent<RectTransform>(),
            topEdgeHandleObj.AddComponent<RectTransform>(),
            topRightCornerHandleObj.AddComponent<RectTransform>(),
            leftEdgeHandleObj.AddComponent<RectTransform>(),
            rightEdgeHandleObj.AddComponent<RectTransform>(),
            bottomLeftCornerHandleObj.AddComponent<RectTransform>(),
            bottomEdgeHandleObj.AddComponent<RectTransform>(),
            bottomRightCornerHandleObj.AddComponent<RectTransform>(),
        };
        WindowResizeHandle[] resizeHandles = {
            topLeftCornerHandleObj.AddComponent<WindowResizeHandle>(),
            topEdgeHandleObj.AddComponent<WindowResizeHandle>(),
            topRightCornerHandleObj.AddComponent<WindowResizeHandle>(),
            leftEdgeHandleObj.AddComponent<WindowResizeHandle>(),
            rightEdgeHandleObj.AddComponent<WindowResizeHandle>(),
            bottomLeftCornerHandleObj.AddComponent<WindowResizeHandle>(),
            bottomEdgeHandleObj.AddComponent<WindowResizeHandle>(),
            bottomRightCornerHandleObj.AddComponent<WindowResizeHandle>()
        };

        int i = 0;
        foreach (RectTransform handleTransform in handleTransforms)
        {
            handleTransform.SetParent(windowTransform);

            // Init based on index
            switch (i)
            {
                // Top left corner
                case 0:
                    handleTransform.anchorMin = Vector2.up;
                    handleTransform.anchorMax = Vector2.up;
                    handleTransform.sizeDelta = Vector2.one * edgeWidth;
                    handleTransform.pivot = Vector2.up;
                    resizeHandles[i].Direction = SizerDirection.Up | SizerDirection.Left;
                    break;
                // Top
                case 1:
                    handleTransform.anchorMin = Vector2.up;
                    handleTransform.anchorMax = Vector2.one;
                    handleTransform.sizeDelta = new Vector2(-edgeWidth * 2f, edgeWidth);
                    handleTransform.pivot = Vector2.right * 0.5f + Vector2.up;
                    resizeHandles[i].Direction = SizerDirection.Up;
                    break;
                // Top right corner
                case 2:
                    handleTransform.anchorMin = Vector2.one;
                    handleTransform.anchorMax = Vector2.one;
                    handleTransform.sizeDelta = Vector2.one * edgeWidth;
                    handleTransform.pivot = Vector2.one;
                    resizeHandles[i].Direction = SizerDirection.Up | SizerDirection.Right;
                    break;
                // Left
                case 3:
                    handleTransform.anchorMin = Vector2.zero;
                    handleTransform.anchorMax = Vector2.up;
                    handleTransform.sizeDelta = new Vector2(edgeWidth, -edgeWidth * 2f);
                    handleTransform.pivot = Vector2.up * 0.5f;
                    resizeHandles[i].Direction = SizerDirection.Left;
                    break;
                // Right
                case 4:
                    handleTransform.anchorMin = Vector2.right;
                    handleTransform.anchorMax = Vector2.one;
                    handleTransform.sizeDelta = new Vector2(edgeWidth, -edgeWidth * 2f);
                    handleTransform.pivot = Vector2.right + Vector2.up * 0.5f;
                    resizeHandles[i].Direction = SizerDirection.Right;
                    break;
                // Bottom left corner
                case 5:
                    handleTransform.anchorMin = Vector2.zero;
                    handleTransform.anchorMax = Vector2.zero;
                    handleTransform.sizeDelta = Vector2.one * edgeWidth;
                    handleTransform.pivot = Vector2.zero;
                    resizeHandles[i].Direction = SizerDirection.Down | SizerDirection.Left;
                    break;
                // Bottom
                case 6:
                    handleTransform.anchorMin = Vector2.zero;
                    handleTransform.anchorMax = Vector2.right;
                    handleTransform.sizeDelta = new Vector2(-edgeWidth * 2f, edgeWidth);
                    handleTransform.pivot = Vector2.right * 0.5f;
                    resizeHandles[i].Direction = SizerDirection.Down;
                    break;
                // Bottom right corner
                case 7:
                    handleTransform.anchorMin = Vector2.right;
                    handleTransform.anchorMax = Vector2.right;
                    handleTransform.sizeDelta = Vector2.one * edgeWidth;
                    handleTransform.pivot = Vector2.right;
                    resizeHandles[i].Direction = SizerDirection.Down | SizerDirection.Right;
                    break;
            }

            resizeHandles[i].Init(this);
            handleTransform.anchoredPosition = Vector2.zero;
            handleTransform.localScale = Vector3.one;

            i++;
        }
    }

    public void Resize(PointerEventData eventData, SizerDirection direction)
    {
        float scale = ParentCanvas.scaleFactor;
        Vector2 delta = eventData.delta / scale;

        Vector2 currentSize = windowTransform.rect.size;
        Vector2 pivot = windowTransform.pivot;
        Vector2 posDelta = Vector2.zero;

        // Horizontal resize
        if (direction.HasFlag(SizerDirection.Left) || direction.HasFlag(SizerDirection.Right))
        {
            int xDir = direction.HasFlag(SizerDirection.Left) ? -1 : 1;
            float rawWidth = currentSize.x + delta.x * xDir;
            float clampedWidth = Mathf.Clamp(rawWidth, minSize.x, maxSize.x);
            float actualDeltaWidth = clampedWidth - currentSize.x;

            currentSize.x = clampedWidth;
            posDelta.x = xDir > 0
                ? (1f - pivot.x) * actualDeltaWidth
                : -pivot.x * actualDeltaWidth;
        }

        // Vertical resize
        if (direction.HasFlag(SizerDirection.Down) || direction.HasFlag(SizerDirection.Up))
        {
            int yDir = direction.HasFlag(SizerDirection.Down) ? -1 : 1;
            float rawHeight = currentSize.y + delta.y * yDir;
            float clampedHeight = Mathf.Clamp(rawHeight, minSize.y, maxSize.y);
            float actualDeltaHeight = clampedHeight - currentSize.y;

            currentSize.y = clampedHeight;
            posDelta.y = yDir > 0
                ? (1f - pivot.y) * actualDeltaHeight
                : -pivot.y * actualDeltaHeight;
        }

        // Apply size and position adjustment
        // Note: If anchors are stretched, adjust sizeDelta relative to parent rect instead.
        Vector2 sizeDiff = currentSize - windowTransform.rect.size;
        windowTransform.sizeDelta += sizeDiff;
        windowTransform.anchoredPosition += posDelta;
    }
}
