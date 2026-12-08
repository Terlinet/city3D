using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public sealed class VehicleController : MonoBehaviour
{
    [SerializeField] private float acceleration = 12f;
    [SerializeField] private float reverseSpeed = 7f;
    [SerializeField] private float turnSpeed = 90f;

    private Rigidbody vehicleBody;

    public bool IsOccupied { get; private set; }

    private void Awake()
    {
        vehicleBody = GetComponent<Rigidbody>();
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
