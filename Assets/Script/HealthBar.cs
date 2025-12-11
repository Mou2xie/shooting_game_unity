using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image fillImage;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1f, 0f);
    [SerializeField] private Camera targetCamera;

    private Transform target;

    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
    }

    private void LateUpdate()
    {
        if (target == null || targetCamera == null) return;

        UpdatePosition();
        // keep UI facing the active camera
        transform.rotation = Quaternion.LookRotation(transform.position - targetCamera.transform.position);
    }

    public void Attach(Transform targetTransform)
    {
        target = targetTransform;
        UpdatePosition();
    }

    public void SetValue(float percent)
    {
        if (fillImage != null)
        {
            fillImage.fillAmount = Mathf.Clamp01(percent);
        }
    }

    private void UpdatePosition()
    {
        if (target == null) return;
        transform.position = target.position + offset;
    }

    public static HealthBar Create(Transform target)
    {
        // Create Root with Canvas
        GameObject root = new GameObject("HealthBar");
        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 10; // Ensure it's visible
        canvas.sortingLayerName = "UI";

        // Set size (World Space units)
        RectTransform rootRT = root.GetComponent<RectTransform>();
        rootRT.sizeDelta = new Vector2(1.5f, 0.2f); // 1.5 units wide, 0.2 units high
        rootRT.localScale = Vector3.one; // Scale 1 since sizeDelta is in world units effectively for WorldSpace (mostly)
        
        // Add Component
        HealthBar healthBar = root.AddComponent<HealthBar>();

        // Create Sprite (1x1 white)
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));

        // Create Background
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(root.transform, false);
        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.sprite = sprite;
        bgImage.color = Color.red; // Background color
        
        RectTransform bgRT = bgObj.GetComponent<RectTransform>();
        bgRT.anchorMin = Vector2.zero;
        bgRT.anchorMax = Vector2.one;
        bgRT.offsetMin = Vector2.zero;
        bgRT.offsetMax = Vector2.zero;

        // Create Fill
        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(root.transform, false);
        Image fillImage = fillObj.AddComponent<Image>();
        fillImage.sprite = sprite;
        fillImage.color = Color.green;
        fillImage.type = Image.Type.Filled;
        fillImage.fillMethod = Image.FillMethod.Horizontal;

        RectTransform fillRT = fillObj.GetComponent<RectTransform>();
        fillRT.anchorMin = Vector2.zero;
        fillRT.anchorMax = Vector2.one;
        fillRT.offsetMin = Vector2.zero;
        fillRT.offsetMax = Vector2.zero;

        // Assign references
        healthBar.fillImage = fillImage;
        
        // Attach
        healthBar.Attach(target);

        return healthBar;
    }
}
