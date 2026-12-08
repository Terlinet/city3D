using UnityEngine;
using UnityEngine.UI;

public sealed class CityMinimap : MonoBehaviour
{
    [SerializeField] private Camera mapCamera;
    [SerializeField] private Transform player;
    [SerializeField] private Transform destination;
    [SerializeField] private VehicleController vehicle;
    [SerializeField] private RectTransform mapRect;
    [SerializeField] private RectTransform playerMarker;
    [SerializeField] private RectTransform destinationMarker;

    public bool IsConfigured =>
        mapCamera != null &&
        mapCamera.targetTexture != null &&
        player != null &&
        destination != null &&
        vehicle != null &&
        mapRect != null &&
        playerMarker != null &&
        destinationMarker != null;

    public void Initialize(
        Camera camera,
        Transform playerTransform,
        Transform destinationTransform,
        RawImage mapImage,
        RectTransform currentPlayerMarker,
        RectTransform currentDestinationMarker)
    {
        mapCamera = camera;
        player = playerTransform;
        destination = destinationTransform;
        vehicle = destinationTransform.GetComponent<VehicleController>();
        mapRect = mapImage.rectTransform;
        playerMarker = currentPlayerMarker;
        destinationMarker = currentDestinationMarker;
    }

    private void LateUpdate()
    {
        if (!IsConfigured)
            return;

        var trackedTransform = vehicle.IsOccupied ? vehicle.transform : player;
        UpdateMarker(playerMarker, trackedTransform.position);
        playerMarker.localEulerAngles =
            new Vector3(0f, 0f, -trackedTransform.eulerAngles.y);
        destinationMarker.gameObject.SetActive(!vehicle.IsOccupied);
        if (!vehicle.IsOccupied)
            UpdateMarker(destinationMarker, destination.position);
    }

    private void UpdateMarker(RectTransform marker, Vector3 worldPosition)
    {
        var halfExtent = mapCamera.orthographicSize;
        var bounds = 2f * halfExtent;
        var normalizedPosition = new Vector2(
            Mathf.Clamp01(0.5f + worldPosition.x / bounds),
            Mathf.Clamp01(0.5f + worldPosition.z / bounds));

        marker.anchorMin = normalizedPosition;
        marker.anchorMax = normalizedPosition;
        marker.anchoredPosition = Vector2.zero;
    }
}
