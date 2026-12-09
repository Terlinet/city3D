using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public sealed class VehicleController : MonoBehaviour
{
    [SerializeField] private float acceleration = 12f;
    [SerializeField] private float reverseSpeed = 7f;
    [SerializeField] private float turnSpeed = 90f;

    private Rigidbody vehicleBody;
    private BoxCollider boxCollider;

    public bool IsOccupied { get; private set; }

    private void Awake()
    {
        vehicleBody = GetComponent<Rigidbody>();
        boxCollider = GetComponent<BoxCollider>();
    }

    public void SetOccupied(bool occupied)
    {
        IsOccupied = occupied;
    }

    private void FixedUpdate()
    {
        if (!IsOccupied)
            return;

        var throttle = Mathf.Clamp(
            Input.GetAxisRaw("Vertical") + MobileControlState.Vertical, -1f, 1f);
        var steering = Mathf.Clamp(
            Input.GetAxisRaw("Horizontal") + MobileControlState.Horizontal, -1f, 1f);
        var speed = throttle >= 0f ? acceleration : reverseSpeed;
        var travel = transform.forward * (throttle * speed * Time.fixedDeltaTime);

        float distance = travel.magnitude;
        if (distance > 0.001f)
        {
            Vector3 dir = travel / distance;
            Vector3 center = boxCollider != null ? transform.TransformPoint(boxCollider.center) : transform.position;
            Vector3 extents = boxCollider != null ? boxCollider.size * 0.5f : new Vector3(1f, 1f, 2f);

            // Exclude Player (layer 8) and UI (layer 5)
            int layerMask = ~((1 << 8) | (1 << 5));

            if (Physics.BoxCast(center, extents * 0.85f, dir, out RaycastHit hit, transform.rotation, distance, layerMask, QueryTriggerInteraction.Ignore))
            {
                distance = Mathf.Max(0f, hit.distance - 0.1f);
                travel = dir * distance;
            }
        }

        vehicleBody.MovePosition(vehicleBody.position + travel);

        if (Mathf.Abs(throttle) > 0.05f)
        {
            var direction = Mathf.Sign(throttle);
            var rotation = Quaternion.Euler(
                0f, steering * turnSpeed * direction * Time.fixedDeltaTime, 0f);
            vehicleBody.MoveRotation(vehicleBody.rotation * rotation);
        }
    }
}
