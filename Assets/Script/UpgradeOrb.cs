using UnityEngine;

public class UpgradeOrb : MonoBehaviour
{
    public enum UpgradeType { Damage, FireRate, Speed, Health }
    public UpgradeType upgrade;

    public GameObject pickupEffect;   // ★ Add this

    void Start()
    {
        CreateLabel();

        // Increase collision size to make it easier to pickup
        CircleCollider2D circle = GetComponent<CircleCollider2D>();
        if (circle != null)
        {
            circle.radius *= 5.0f;
        }
        else
        {
            BoxCollider2D box = GetComponent<BoxCollider2D>();
            if (box != null)
            {
                box.size *= 5.0f;
            }
        }
    }

    void CreateLabel()
    {
        // Create a child object for the text
        GameObject label = new GameObject("Label");
        label.transform.SetParent(transform);
        label.transform.localPosition = new Vector3(0, 1.2f, 0); // Slightly higher

        // Add TextMesh component
        TextMesh tm = label.AddComponent<TextMesh>();
        
        // Set text based on upgrade type
        string labelText = upgrade.ToString();
        switch (upgrade)
        {
            case UpgradeType.Damage: labelText = "Damage +1"; break;
            case UpgradeType.FireRate: labelText = "Fire Rate +"; break;
            case UpgradeType.Speed: labelText = "Speed +1"; break;
            case UpgradeType.Health: labelText = "HP +1"; break;
        }
        tm.text = labelText;
        
        tm.characterSize = 0.035f; // Smaller character size
        tm.fontSize = 100;        // Larger font size for better quality
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = Color.white;

        // Load Font
        Font myFont = Resources.Load<Font>("GameFont");
        if (myFont != null)
        {
            tm.font = myFont;
            MeshRenderer mr = label.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.material = myFont.material;
                mr.sortingLayerName = "UI"; // Force to UI layer
                mr.sortingOrder = 100;      // High sorting order
            }
        }
        else
        {
            Debug.LogError("UpgradeOrb: Could not load GameFont from Resources/GameFont.ttf. Make sure the file exists and is imported.");
            // Fallback to default if possible (though often null in builds)
            tm.text = upgrade.ToString() + " (NoFont)";
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerUpgrade u = other.GetComponent<PlayerUpgrade>();

        if (u != null)
        {
            switch (upgrade)
            {
                case UpgradeType.Damage: u.UpgradeDamage(); break;
                case UpgradeType.FireRate: u.UpgradeFireRate(); break;
                case UpgradeType.Speed: u.UpgradeSpeed(); break;
                case UpgradeType.Health: u.HealPlayer(); break;
            }
        }

        // ★ Play sparkle effect
        if (pickupEffect != null)
            Instantiate(pickupEffect, transform.position, Quaternion.identity);

        Destroy(gameObject); // Remove orb
    }
}
