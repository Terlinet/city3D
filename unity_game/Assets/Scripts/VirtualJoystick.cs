using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 360-degree virtual analog wheel joystick inspired by TerlineT World.
/// Allows smooth movement in any direction by dragging the circular knob inside the ring.
/// </summary>
public sealed class VirtualJoystick : MonoBehaviour,
    IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform baseRect;
    [SerializeField] private RectTransform knobRect;
    [SerializeField] private Image baseImage;
    [SerializeField] private Image ringImage;
    [SerializeField] private Image knobImage;
    [SerializeField] private float maxRadius = 82f;
    [SerializeField] private float deadZone = 0.08f;

    private static readonly Color IdleBaseColor = new Color(0.015f, 0.07f, 0.13f, 0.48f);
    private static readonly Color ActiveBaseColor = new Color(0.02f, 0.12f, 0.22f, 0.65f);
    private static readonly Color IdleRingColor = new Color(0.1f, 0.85f, 1f, 0.45f);
    private static readonly Color ActiveRingColor = new Color(0.25f, 0.95f, 1f, 0.85f);
    private static readonly Color IdleKnobColor = new Color(0.92f, 0.98f, 1f, 0.84f);
    private static readonly Color ActiveKnobColor = new Color(0.25f, 0.92f, 1f, 0.98f);

    private static Sprite cachedCircleSprite;
    private static Sprite cachedRingSprite;

    private int activePointerId = int.MinValue;
    private bool isActive;

    public bool IsConfigured =>
        baseRect != null && knobRect != null && baseImage != null &&
        ringImage != null && knobImage != null;

    public void Initialize(
        RectTransform joystickBase,
        RectTransform joystickKnob,
        Image joystickBaseImage,
        Image joystickRingImage,
        Image joystickKnobImage,
        float radius)
    {
        baseRect = joystickBase;
        knobRect = joystickKnob;
        baseImage = joystickBaseImage;
        ringImage = joystickRingImage;
        knobImage = joystickKnobImage;
        maxRadius = Mathf.Max(20f, radius);
        ApplyVisualSprites();
        UpdateVisualState(false);
    }

    private void Awake()
    {
        if (baseRect == null)
            baseRect = GetComponent<RectTransform>();
        ApplyVisualSprites();
        ResetStick();
    }

    private void OnEnable()
    {
        ApplyVisualSprites();
        ResetStick();
    }

    private void OnDisable()
    {
        ResetStick();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
            ResetStick();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (isActive)
            return;

        activePointerId = eventData.pointerId;
        isActive = true;
        UpdateVisualState(true);
        UpdateKnobFromPointer(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isActive || eventData.pointerId != activePointerId)
            return;

        UpdateKnobFromPointer(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!isActive || eventData.pointerId != activePointerId)
            return;

        ResetStick();
    }

    private void UpdateKnobFromPointer(PointerEventData eventData)
    {
        if (baseRect == null || knobRect == null)
            return;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                baseRect, eventData.position, eventData.pressEventCamera, out var localPoint))
            return;

        var clamped = Vector2.ClampMagnitude(localPoint, maxRadius);
        knobRect.anchoredPosition = clamped;

        var normalized = clamped / maxRadius;
        var magnitude = normalized.magnitude;
        if (magnitude <= deadZone)
        {
            MobileControlState.ResetJoystick();
            return;
        }

        var scaledMagnitude = Mathf.Clamp01((magnitude - deadZone) / (1f - deadZone));
        var output = normalized.normalized * scaledMagnitude;
        MobileControlState.SetJoystick(output);
    }

    private void ResetStick()
    {
        activePointerId = int.MinValue;
        isActive = false;
        if (knobRect != null)
            knobRect.anchoredPosition = Vector2.zero;
        MobileControlState.ResetJoystick();
        UpdateVisualState(false);
    }

    private void UpdateVisualState(bool active)
    {
        if (baseImage != null)
            baseImage.color = active ? ActiveBaseColor : IdleBaseColor;
        if (ringImage != null)
            ringImage.color = active ? ActiveRingColor : IdleRingColor;
        if (knobImage != null)
            knobImage.color = active ? ActiveKnobColor : IdleKnobColor;
    }

    private void ApplyVisualSprites()
    {
        EnsureSprites();
        if (baseImage != null)
            baseImage.sprite = cachedCircleSprite;
        if (ringImage != null)
            ringImage.sprite = cachedRingSprite;
        if (knobImage != null)
            knobImage.sprite = cachedCircleSprite;
    }

    private static void EnsureSprites()
    {
        if (cachedCircleSprite == null)
            cachedCircleSprite = CreateCircleSprite(128);
        if (cachedRingSprite == null)
            cachedRingSprite = CreateRingSprite(128, 0.88f, 0.96f);
    }

    private static Sprite CreateCircleSprite(int size)
    {
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "VirtualJoystickCircle",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        var center = (size - 1) * 0.5f;
        var radius = size * 0.5f - 1.5f;
        var pixels = new Color32[size * size];

        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var dx = x - center;
                var dy = y - center;
                var dist = Mathf.Sqrt(dx * dx + dy * dy);
                var alpha = Mathf.Clamp01((radius - dist) * 0.85f + 0.5f);
                pixels[y * size + x] = new Color32(
                    255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        return Sprite.Create(
            texture,
            new Rect(0f, 0f, size, size),
            new Vector2(0.5f, 0.5f),
            100f);
    }

    private static Sprite CreateRingSprite(int size, float innerRatio, float outerRatio)
    {
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "VirtualJoystickRing",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        var center = (size - 1) * 0.5f;
        var halfSize = size * 0.5f;
        var innerRadius = halfSize * innerRatio;
        var outerRadius = halfSize * outerRatio;
        var midRadius = (innerRadius + outerRadius) * 0.5f;
        var halfThickness = (outerRadius - innerRadius) * 0.5f;
        var pixels = new Color32[size * size];

        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var dx = x - center;
                var dy = y - center;
                var dist = Mathf.Sqrt(dx * dx + dy * dy);
                var edgeDist = Mathf.Abs(dist - midRadius);
                var alpha = Mathf.Clamp01((halfThickness - edgeDist) * 0.85f + 0.5f);
                pixels[y * size + x] = new Color32(
                    255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        return Sprite.Create(
            texture,
            new Rect(0f, 0f, size, size),
            new Vector2(0.5f, 0.5f),
            100f);
    }
}
