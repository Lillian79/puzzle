using UnityEngine;

// TEST ONLY: temporary player controller for testing Level 1 on PC.
// The real VR movement is made by Gwen & Ryan, so this script can be removed when merging.
[RequireComponent(typeof(CharacterController))]
public class TempPlayerMove : MonoBehaviour
{
    public float speed = 5f;
    public float jumpHeight = 2.5f;
    public float gravity = -25f;

    CharacterController cc;
    float yVelocity;
    Vector3 startPos;         // Respawn position (updated at checkpoints)
    Quaternion startRot;      // Respawn rotation (updated at checkpoints)
    Vector3 firstPos;         // Very first start position
    Quaternion firstRot;      // Very first start rotation
    bool cleared;             // True after reaching the goal
    float clearTime;          // Time it took to clear the level

    void Start()
    {
        cc = GetComponent<CharacterController>();
        startPos = firstPos = transform.position;
        startRot = firstRot = transform.rotation;
    }

    void Update()
    {
        // R: Restart from the very beginning
        if (Input.GetKeyDown(KeyCode.R)) Restart();

        // The player cannot move after clearing the level
        if (cleared) return;

        // --- Movement following Main Camera look direction (Roblox style) ---
        float moveX = Input.GetAxis("Horizontal"); // A & D / Arrow keys
        float moveZ = Input.GetAxis("Vertical");   // W & S / Arrow keys

        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight = Camera.main.transform.right;

        // Lock Y axis so the player doesn't float up/down when moving
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = (camForward * moveZ + camRight * moveX).normalized;
        Vector3 move = moveDir * speed;

        // Automatically rotate player towards movement direction
        if (moveDir != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 15f * Time.deltaTime);
        }
        // -------------------------------------------------------------

        // Jump only when standing on the ground
        if (cc.isGrounded)
        {
            yVelocity = -1f;
            if (Input.GetButtonDown("Jump"))
                yVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        yVelocity += gravity * Time.deltaTime;
        move.y = yVelocity;

        cc.Move(move * Time.deltaTime);

        // Safety net: respawn if the player falls too far
        if (transform.position.y < -15f) Respawn();
    }

    void OnTriggerEnter(Collider other)
    {
        if (cleared) return;

        if (other.CompareTag("FallZone"))
        {
            // Fell into lava or hit a hazard
            Respawn();
        }
        else if (other.CompareTag("Checkpoint"))
        {
            // Save position as the new respawn point
            startPos = transform.position;
            startRot = transform.rotation;
            Debug.Log("Checkpoint reached!");
        }
        else if (other.CompareTag("Goal"))
        {
            // Reached the goal
            cleared = true;
            clearTime = Time.timeSinceLevelLoad;
        }
    }

    // Move the player back to the last respawn point
    void Respawn()
    {
        cc.enabled = false;   // CharacterController must be disabled to teleport
        transform.position = startPos;
        transform.rotation = startRot;
        yVelocity = 0;
        cc.enabled = true;
    }

    // Reset everything and go back to the very first start position
    void Restart()
    {
        cleared = false;
        startPos = firstPos;
        startRot = firstRot;
        Respawn();
    }

    // TEST ONLY: simple clear screen (the real one is made by Gwen & Ryan)
    void OnGUI()
    {
        if (!cleared) return;

        // Dark background band
        Color old = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.75f);
        GUI.DrawTexture(new Rect(0, Screen.height / 2 - 90, Screen.width, 170), Texture2D.whiteTexture);
        GUI.color = old;

        // Title
        GUIStyle title = new GUIStyle();
        title.fontSize = 56;
        title.fontStyle = FontStyle.Bold;
        title.alignment = TextAnchor.MiddleCenter;
        DrawShadowText(new Rect(0, Screen.height / 2 - 75, Screen.width, 70),
                       "LEVEL 1 CLEAR!", title, new Color(1f, 0.85f, 0.2f));

        // Clear time
        GUIStyle sub = new GUIStyle();
        sub.fontSize = 28;
        sub.alignment = TextAnchor.MiddleCenter;
        DrawShadowText(new Rect(0, Screen.height / 2 + 15, Screen.width, 40),
                       "Time: " + FormatTime(clearTime), sub, Color.white);

        // Restart hint
        GUIStyle hint = new GUIStyle();
        hint.fontSize = 18;
        hint.alignment = TextAnchor.MiddleCenter;
        DrawShadowText(new Rect(0, Screen.height / 2 + 50, Screen.width, 30),
                       "Press R to restart", hint, new Color(0.8f, 0.8f, 0.8f));
    }

    // Draw text with a black drop shadow for readability
    void DrawShadowText(Rect rect, string text, GUIStyle style, Color color)
    {
        style.normal.textColor = Color.black;
        GUI.Label(new Rect(rect.x + 3, rect.y + 3, rect.width, rect.height), text, style);
        style.normal.textColor = color;
        GUI.Label(rect, text, style);
    }

    // Convert seconds to "minutes:seconds" format (e.g., 97 seconds -> 1:37)
    string FormatTime(float t)
    {
        int minutes = (int)(t / 60f);
        int seconds = (int)(t % 60f);
        return minutes + ":" + seconds.ToString("00");
    }
}