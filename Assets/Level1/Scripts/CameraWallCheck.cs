using UnityEngine;

// IMPROVED: Third-person camera with free mouse rotation (Roblox-style) & wall collision check.
// Attach to the Main Camera.
public class RobloxWallCamera : MonoBehaviour
{
    public Transform player;                   // Assign the Player object here in the Inspector
    public Vector3 offset = new Vector3(0f, 2f, -4f); // Initial camera offset from the player
    public float mouseSensitivity = 3f;        // Mouse rotation speed
    public float smoothTime = 0.12f;           // Camera movement smoothness
    public float pitchLimitsMin = -20f;        // Lower look-down limit
    public float pitchLimitsMax = 60f;         // Upper look-up limit

    private float yaw = 0f;    // Horizontal rotation angle (left-right)
    private float pitch = 15f;   // Vertical rotation angle (up-down)
    private Vector3 velocity;

    void Start()
    {
        if (player == null && transform.parent != null)
        {
            player = transform.parent; // Automatically assign parent if player is unassigned
        }

        // Unparent so the camera can move freely outside the player hierarchy
        if (transform.parent != null)
        {
            transform.SetParent(null);
        }

        // Lock cursor to the center of the screen
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (player == null) return;

        // 1. Get mouse input for free rotation (Roblox-style)
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, pitchLimitsMin, pitchLimitsMax);

        // Calculate rotation based on mouse input
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);

        // Define pivot point slightly above the player's position
        Vector3 pivot = player.position + Vector3.up * 1.5f;

        // Calculate ideal camera position behind the player
        Vector3 desired = pivot + rotation * offset;
        Vector3 dir = desired - pivot;
        float dist = dir.magnitude;

        // 2. Wall collision check to prevent clipping through walls
        float nearest = dist;
        RaycastHit[] hits = Physics.RaycastAll(pivot, dir / dist, dist, ~0, QueryTriggerInteraction.Ignore);
        foreach (RaycastHit h in hits)
        {
            // Ignore player or triggers, check for obstructing walls
            if (!h.collider.transform.IsChildOf(player) && h.distance < nearest)
            {
                nearest = h.distance;
            }
        }

        // Adjust camera position forward if an obstacle is detected between camera and player
        Vector3 target = desired;
        if (nearest < dist)
        {
            target = pivot + dir / dist * (nearest - 0.2f);
        }

        // 3. Smoothly move camera to the target position
        transform.position = Vector3.SmoothDamp(transform.position, target, ref velocity, smoothTime);

        // 4. Always make the camera look at the player's pivot point
        transform.LookAt(pivot);
    }
}