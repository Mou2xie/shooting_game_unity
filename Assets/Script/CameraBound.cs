using UnityEngine;

public class CameraBounds : MonoBehaviour
{
    public BoxCollider2D topBound;
    public BoxCollider2D bottomBound;
    public BoxCollider2D leftBound;
    public BoxCollider2D rightBound;

    public float thickness = 1f; // How thick walls are

    void Start()
    {
        PositionBounds();
    }

    void PositionBounds()
    {
        Camera cam = Camera.main;

        float height = cam.orthographicSize * 2f;
        float width = height * cam.aspect;

        // Top
        topBound.size = new Vector2(width, thickness);
        topBound.transform.position = new Vector3(cam.transform.position.x, cam.transform.position.y + height / 2 + thickness / 2, 0);

        // Bottom
        bottomBound.size = new Vector2(width, thickness);
        bottomBound.transform.position = new Vector3(cam.transform.position.x, cam.transform.position.y - height / 2 - thickness / 2, 0);

        // Left
        leftBound.size = new Vector2(thickness, height);
        leftBound.transform.position = new Vector3(cam.transform.position.x - width / 2 - thickness / 2, cam.transform.position.y, 0);

        // Right
        rightBound.size = new Vector2(thickness, height);
        rightBound.transform.position = new Vector3(cam.transform.position.x + width / 2 + thickness / 2, cam.transform.position.y, 0);
    }
}
