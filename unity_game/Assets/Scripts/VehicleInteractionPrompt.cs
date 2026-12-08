using UnityEngine;
using UnityEngine.UI;

public sealed class VehicleInteractionPrompt : MonoBehaviour
{
    [SerializeField] private VehicleController vehicle;
    [SerializeField] private Transform player;
    [SerializeField] private Canvas promptCanvas;

    public bool IsConfigured =>
        vehicle != null && player != null && promptCanvas != null;

    public void Initialize(VehicleController controlledVehicle, Transform playerTransform,
        Canvas canvas)
    {
        vehicle = controlledVehicle;
        player = playerTransform;
        promptCanvas = canvas;
    }

    private void LateUpdate()
    {
        if (!IsConfigured)
        {
            Debug.LogError("The vehicle interaction prompt is missing its references.", this);
            enabled = false;
            return;
        }

        var offset = player.position - transform.position;
        offset.y = 0f;
        promptCanvas.enabled = !vehicle.IsOccupied && offset.sqrMagnitude <= 16f;

        if (!promptCanvas.enabled)
            return;

        var camera = Camera.main;
        if (camera == null)
        {
            Debug.LogError("The vehicle interaction prompt could not find the main camera.", this);
            promptCanvas.enabled = false;
            return;
        }

        var awayFromCamera = promptCanvas.transform.position - camera.transform.position;
        promptCanvas.transform.rotation = Quaternion.LookRotation(awayFromCamera, Vector3.up);
    }
}
