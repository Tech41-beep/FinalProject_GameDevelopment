using UnityEngine;

// Keeps the camera behind the player while they run.
// The offset is taken from where the camera and player start in the scene,
// so the framing you set up in the editor is kept.
public class CameraFollow : MonoBehaviour
{
    public Transform target;

    [Tooltip("How much the camera follows lane changes (0 = stays centred, 1 = fully follows).")]
    [Range(0f, 1f)] public float followSideways = 0.5f;

    [Tooltip("Higher = camera catches up faster.")]
    public float smoothSpeed = 8f;

    private Vector3 offset;
    private float startX;
    private float targetStartX;
    private bool ready;

    private void Start()
    {
        if (target == null)
        {
            var pc = FindFirstObjectByType<PlayerController>();
            if (pc != null) target = pc.transform;
        }

        if (target == null)
        {
            Debug.LogWarning("CameraFollow: No player found to follow.", this);
            enabled = false;
            return;
        }

        offset = transform.position - target.position;
        startX = transform.position.x;
        targetStartX = target.position.x;
        ready = true;
    }

    private void LateUpdate()
    {
        if (!ready || target == null) return;

        Vector3 desired = target.position + offset;

        // Only follow part of the sideways movement so the road stays in view.
        desired.x = startX + (target.position.x - targetStartX) * followSideways;

        transform.position = Vector3.Lerp(
            transform.position,
            desired,
            1f - Mathf.Exp(-smoothSpeed * Time.deltaTime));
    }
}
