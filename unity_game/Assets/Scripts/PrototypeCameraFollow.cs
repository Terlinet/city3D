using UnityEngine;

public sealed class PrototypeCameraFollow : MonoBehaviour
{
    [SerializeField] private Vector3 offset = new Vector3(0f, 3.2f, -6.5f);
    [SerializeField] private float followSmoothness = 8f;
    [SerializeField] private float lookHeight = 1.2f;
    [SerializeField] private float collisionRadius = 0.3f;
    [SerializeField] private float minDistance = 1.0f;
    [SerializeField] private LayerMask collisionMask = ~((1 << 8) | (1 << 5)); // Exclude Player (layer 8) and UI (layer 5)

    private Transform target;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    private void Awake()
    {
        var player = GameObject.Find("Player");
        if (player == null)
        {
            Debug.LogError("Prototype camera could not find the Player object.", this);
            return;
        }

        target = player.transform;
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        var lookTarget = target.position + Vector3.up * lookHeight;
        var desiredPosition = target.position + target.rotation * offset;

        var direction = desiredPosition - lookTarget;
        var maxDistance = direction.magnitude;
        direction.Normalize();

        float targetDistance = maxDistance;

        // SphereCast to prevent camera from passing through walls, buildings, or getting blocked behind objects
        if (Physics.SphereCast(lookTarget, collisionRadius, direction, out RaycastHit hit, maxDistance, collisionMask, QueryTriggerInteraction.Ignore))
        {
            float hitDistance = hit.distance - collisionRadius;
            targetDistance = Mathf.Clamp(hitDistance, minDistance, maxDistance);
        }

        var finalPosition = lookTarget + direction * targetDistance;

        transform.position = Vector3.Lerp(
            transform.position, finalPosition, followSmoothness * Time.deltaTime);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            Quaternion.LookRotation(lookTarget - transform.position),
            followSmoothness * Time.deltaTime);
    }
}
