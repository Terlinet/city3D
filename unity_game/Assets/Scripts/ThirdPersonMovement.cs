using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public sealed class ThirdPersonMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float runSpeed = 7.5f;
    [SerializeField] private float turnSpeed = 12f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float jumpHeight = 1.5f;

    private CharacterController characterController;
    private PrototypeCameraFollow cameraFollow;
    private VehicleController nearbyVehicle;
    private float verticalSpeed;
    private bool driving;
    private Renderer[] playerRenderers;
    private Animator characterAnimator;
    private Transform visualRoot;
    private List<GameObject> characterModels = new List<GameObject>();
    private int currentCharacterIndex = 0;

    public void Initialize(PrototypeCameraFollow followCamera)
    {
        cameraFollow = followCamera;
        characterController = GetComponent<CharacterController>();
        RefreshCharacterReferences();
    }

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        RefreshCharacterReferences();
        var mainCamera = Camera.main;
        cameraFollow = mainCamera != null
            ? mainCamera.GetComponent<PrototypeCameraFollow>()
            : null;
        if (cameraFollow == null)
            Debug.LogError("Player movement could not find the prototype follow camera.", this);
    }

    private void RefreshCharacterReferences()
    {
        visualRoot = transform.Find("Character Visual");
        characterModels.Clear();

        if (visualRoot != null)
        {
            for (var i = 0; i < visualRoot.childCount; i++)
            {
                var child = visualRoot.GetChild(i).gameObject;
                characterModels.Add(child);
                if (child.activeSelf)
                    currentCharacterIndex = i;
            }
        }

        playerRenderers = GetComponentsInChildren<Renderer>(true);
        characterAnimator = GetComponentInChildren<Animator>(false);
        if (characterAnimator == null)
            characterAnimator = GetComponentInChildren<Animator>(true);
    }

    public void CycleCharacter()
    {
        if (characterModels.Count <= 1)
            return;

        if (currentCharacterIndex >= 0 && currentCharacterIndex < characterModels.Count)
            characterModels[currentCharacterIndex].SetActive(false);

        currentCharacterIndex = (currentCharacterIndex + 1) % characterModels.Count;
        var newModel = characterModels[currentCharacterIndex];
        newModel.SetActive(true);

        playerRenderers = GetComponentsInChildren<Renderer>(true);
        characterAnimator = newModel.GetComponentInChildren<Animator>(true);

        Debug.Log($"Switched player character to: {newModel.name} ({currentCharacterIndex + 1}/{characterModels.Count})");
    }

    private void Update()
    {
        var mobileInteract = MobileControlState.ConsumeInteract();
        var interact = Input.GetKeyDown(KeyCode.E) || mobileInteract;
        var mobileJump = MobileControlState.ConsumeJump();
        var jumpPressed = Input.GetKeyDown(KeyCode.Space) || mobileJump;
        var mobileSwap = MobileControlState.ConsumeSwapCharacter();
        var swapPressed = Input.GetKeyDown(KeyCode.C) || mobileSwap;

        if (swapPressed && !driving)
            CycleCharacter();

        if (interact)
            HandleVehicleInteraction();

        if (driving)
            return;

        var horizontal = Mathf.Clamp(
            Input.GetAxisRaw("Horizontal") + MobileControlState.Horizontal, -1f, 1f);
        var vertical = Mathf.Clamp(
            Input.GetAxisRaw("Vertical") + MobileControlState.Vertical, -1f, 1f);

        var direction = new Vector3(horizontal, 0f, vertical);
        if (direction.sqrMagnitude > 1f)
            direction.Normalize();

        if (cameraFollow != null)
        {
            var cameraForward = cameraFollow.transform.forward;
            cameraForward.y = 0f;
            cameraForward.Normalize();
            var cameraRight = cameraFollow.transform.right;
            cameraRight.y = 0f;
            cameraRight.Normalize();
            direction = cameraForward * direction.z + cameraRight * direction.x;
        }

        if (direction.sqrMagnitude > 0.001f)
        {
            var targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }

        var isRunning = direction.sqrMagnitude > 0.001f &&
                        (Input.GetKey(KeyCode.LeftShift) ||
                         Input.GetKey(KeyCode.RightShift) ||
                         MobileControlState.IsHeld(MobileControlAction.Sprint));
        if (characterAnimator != null && characterAnimator.isActiveAndEnabled)
        {
            var animSpeed = direction.sqrMagnitude > 0.001f
                ? Mathf.Max(0.15f, direction.magnitude) * (isRunning ? 2f : 1f)
                : 0f;
            characterAnimator.SetFloat("MoveSpeed", animSpeed);
            characterAnimator.SetBool("IsRunning", isRunning);
            characterAnimator.SetBool("IsGrounded", characterController.isGrounded);
        }

        var isGrounded = characterController.isGrounded;
        if (isGrounded && verticalSpeed < 0f)
            verticalSpeed = -2f;
        if (isGrounded && jumpPressed)
        {
            verticalSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);
            if (characterAnimator != null && characterAnimator.isActiveAndEnabled)
                characterAnimator.SetTrigger("Jump");
        }
        verticalSpeed += gravity * Time.deltaTime;

        var motion = direction * (isRunning ? runSpeed : moveSpeed);
        motion.y = verticalSpeed;
        characterController.Move(motion * Time.deltaTime);
    }

    private void HandleVehicleInteraction()
    {
        if (driving && nearbyVehicle != null)
        {
            var exitPosition = nearbyVehicle.transform.position +
                               nearbyVehicle.transform.right * 2f;
            nearbyVehicle.SetOccupied(false);
            transform.position = exitPosition;
            characterController.enabled = true;
            SetPlayerVisible(true);
            driving = false;
            if (cameraFollow != null)
                cameraFollow.SetTarget(transform);
            return;
        }

        var vehicle = FindObjectOfType<VehicleController>();
        if (vehicle == null ||
            Vector3.Distance(transform.position, vehicle.transform.position) > 4f)
            return;

        nearbyVehicle = vehicle;
        driving = true;
        characterController.enabled = false;
        SetPlayerVisible(false);
        vehicle.SetOccupied(true);
        if (cameraFollow != null)
            cameraFollow.SetTarget(vehicle.transform);
    }

    private void SetPlayerVisible(bool visible)
    {
        foreach (var playerRenderer in playerRenderers)
        {
            if (playerRenderer != null && playerRenderer.gameObject.activeInHierarchy)
                playerRenderer.enabled = visible;
        }
    }
}
