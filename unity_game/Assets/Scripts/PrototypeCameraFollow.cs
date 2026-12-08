using UnityEngine;

public sealed class PrototypeCameraFollow : MonoBehaviour
{
    [SerializeField] private Vector3 offset = new Vector3(0f, 3.2f, -6.5f);
    [SerializeField] private float followSmoothness = 8f;
    [SerializeField] private float lookHeight = 1.2f;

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

        var desiredPosition = target.position + target.rotation * offset;
        transform.position = Vector3.Lerp(
            transform.position, desiredPosition, followSmoothness * Time.deltaTime);
        var lookTarget = target.position + Vector3.up * lookHeight;
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            Quaternion.LookRotation(lookTarget - transform.position),
            followSmoothness * Time.deltaTime);
    }
}
