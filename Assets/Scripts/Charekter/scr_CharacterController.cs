using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using static scr_Models;

public class scr_CharacterController : MonoBehaviour
{
    private CharacterController characterController;
    private DefaultInput defaultInput;
 


    [HideInInspector]
    public Vector2 input_Movement;
    [HideInInspector]
    public Vector2 input_View;

    private Vector3 newCameraRotation;
    private Vector3 newCharacterRotation;

   

    [Header("Audio")]
    public AudioSource footstepAudioSource;
    public AudioClip walkSound;
    public float walkFootstepInterval = 0.5f;
    public float runFootstepInterval = 0.3f;
    public float footstepInterval = 0.5f;
    private float nextFootstepTime = 0f;


    [Header("References")]
    public Transform cameraHolder;
    public Transform feetTransform;

    [Header("Settings")]
    public PlayerSetingsModel playerSettings;
    public float viewClampYMin = -70;
    public float viewClampYMax = 80;
    public LayerMask playerMask;
    public LayerMask groundMask;

    [Header("Gravity")]
    public float gravityAmount;
    public float gravityMin;
    private float playerGravity;

    public Vector3 jumpingForce;
    private Vector3 jumpingForceVelocity;

    [Header("Stance")]
    public PlayerStance playerStance;
    public float playerStanceSmoothing;
    public CharacterStance playerStandStance;
    public CharacterStance playerCrouchStance;
    public CharacterStance playerProneStance;
    private float stanceCheckErrorMargin = 0.05f;
    private float cameraHeight;
    private float cameraHeightVelocity;

    private Vector3 stanceCapsuleCenterVelocity;
    private float stanceCapsuleHeightVelocity;
    [HideInInspector]
    public bool isSprinting;
    private Vector3 newMovementSpeed;
    private Vector3 newMovementSpeedVelocity;

    [Header("Stamina")]
    public float maxStamina = 100f;
    private float currentStamina;
    public float staminaDrainRate = 10f;
    public float staminaRegenRate = 5f;
    private bool canSprint = true; 

    [Header("Stamina UI")]
    public StaminaBar staminaBar;
    
    [Header("Leaning")]
    public Transform leanPivot;
    private float currentLean;
    private float targetLean;
    public float leanAngle;
    public float leanSmoothing;
    private float leanVelocity;

    private bool isLeaningLeft;
    private bool isLeaningRight;

    [Header("Weapon")]
    public scr_WeaponController currentWeapon;
    public float weaponAnimationSpeed;
    [HideInInspector]
    public bool isGrounded;
    [HideInInspector]
    public bool isFalling;

    [Header("Aiming In")]
    public bool isAimingIn;
    private bool suppressAim;
    private bool aimHeld;


    #region - Awake -

    private void Awake()
    {
        defaultInput = new DefaultInput();

        defaultInput.Character.Movement.performed += e => input_Movement = e.ReadValue<Vector2>();
        defaultInput.Character.View.performed += e => input_View = e.ReadValue<Vector2>();
        defaultInput.Character.Jump.performed += e => Jump();
        defaultInput.Character.Crouch.performed += e => Crouch();
        defaultInput.Character.Prone.performed += e => Prone();
        defaultInput.Character.Sprint.performed += e => ToggleSprint();
        defaultInput.Character.SprintReleased.performed += e => StopSprint();

        defaultInput.Weapn.Fire2Pressed.performed += e => AimingInPressed();
        defaultInput.Weapn.Fire2Released.performed += e => AimingInReleased();

        defaultInput.Weapn.Reload.performed += e => StartReload();

        defaultInput.Character.LeanLeftPressed.performed += e => isLeaningLeft = true;
        defaultInput.Character.LeanLeftReleased.performed += e => isLeaningLeft = false;

        defaultInput.Character.LeanRightPressed.performed += e => isLeaningRight = true;
        defaultInput.Character.LeanRightReleased.performed += e => isLeaningRight = false;

        defaultInput.Enable();

        newCameraRotation = cameraHolder.localRotation.eulerAngles;
        newCharacterRotation = transform.localRotation.eulerAngles;

        characterController = GetComponent<CharacterController>();

        cameraHeight = cameraHolder.localPosition.y;

        currentStamina = maxStamina;
        canSprint = true;

        if (staminaBar != null)
        {
            staminaBar.SetSliderMax(maxStamina);
            staminaBar.SetSlider(currentStamina);
        }

        if (currentWeapon)
        {
            currentWeapon.Initialise(this);
        }
    }

    #endregion

    #region - Start -

    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    #endregion

    #region - Update -

    private void Update()
    {
        SetIsGrounded();
        SetIsFalling();
        CalculateView();
        CalculateMovement();
        
        CalculateJump();
        CalculateStance();
        RegenerateStamina();
        CalculateAimingIn();
        CalculateLeaning();
    }

    #endregion

    #region - Aiming In -

    public void AimingInPressed()
    {
        aimHeld = true;
        UpdateAimState();
    }

    public void AimingInReleased()
    {
        aimHeld = false;
        UpdateAimState();
    }

    private void UpdateAimState()
    {
        isAimingIn = aimHeld && !suppressAim;
    }

    private void CalculateAimingIn()
    {
        if (!currentWeapon) return;

        UpdateAimState();
        currentWeapon.isAimingIn = isAimingIn;
    }

    public void SetSuppressAim(bool value)
    {
        suppressAim = value;
        UpdateAimState();

        // ihned promítni do zbraně (nečekej na Update)
        if (currentWeapon != null)
            currentWeapon.isAimingIn = isAimingIn;
    }

    public bool IsAimHeld() => aimHeld;

    private void StartReload()
    {
        if (currentWeapon != null && currentWeapon.gunScript != null)
        {
            // Reload kdykoliv – Gun.Reload sám odmítne, pokud je full zásobník
            StartCoroutine(currentWeapon.gunScript.Reload());
        }
    }

    public IEnumerator AimOutAndWait(float maxWait = 0.35f)
    {
        SetSuppressAim(true); // klíčové: vypne aim i když RMB držíš

        if (currentWeapon == null) yield break;

        float t = 0f;
        while (t < maxWait && !currentWeapon.IsAimOutComplete())
        {
            t += Time.deltaTime;
            yield return null;
        }
    }

    #endregion






    #region - isFalling / isGrounded -

    private void SetIsGrounded()
    {
        bool sphereGrounded = Physics.CheckSphere(feetTransform.position, playerSettings.isGroundedRadius, groundMask);
        bool ccGrounded = characterController != null && characterController.isGrounded;

       
        isGrounded = sphereGrounded || ccGrounded;

        if (isGrounded && playerGravity < -2f)
        {
            playerGravity = -2f;  
        }
    }

    private void SetIsFalling()
    {
        if (characterController == null)
        {
            isFalling = false;
            return;
        }

        isFalling = !isGrounded && characterController.velocity.y < -0.1f;
    }

    #endregion

    #region - Dash -

   

    #endregion

    #region - View / Movement -
    private void CalculateView()
    {
        newCharacterRotation.y += (isAimingIn ? playerSettings.ViewXSensivity * playerSettings.AimingSensivityEffector
            : playerSettings.ViewXSensivity) * (playerSettings.ViewXInverted ? -input_View.x : input_View.x) * Time.deltaTime;
        transform.localRotation = Quaternion.Euler(newCharacterRotation);

        newCameraRotation.x += (isAimingIn ? playerSettings.ViewYSensivity * playerSettings.AimingSensivityEffector
            : playerSettings.ViewYSensivity) * (playerSettings.ViewYInverted ? input_View.y : -input_View.y) * Time.deltaTime;
        newCameraRotation.x = Mathf.Clamp(newCameraRotation.x, viewClampYMin, viewClampYMax);

        cameraHolder.localRotation = Quaternion.Euler(newCameraRotation);
    }
    private void CalculateMovement()
    {
        if (input_Movement.y <= 0.2f)
        {
            isSprinting = false;
        }

        if (isSprinting && currentStamina > 0f && canSprint)
        {
            float old = currentStamina;

            currentStamina -= staminaDrainRate * Time.deltaTime;
            if (currentStamina <= 0f)
            {
                currentStamina = 0f;
                canSprint = false;
                isSprinting = false;
            }

            if (!Mathf.Approximately(old, currentStamina))
                UpdateStaminaUI();
        }
        else if (currentStamina <= 0f)
        {
            isSprinting = false;
        }

        var verticalSpeed = playerSettings.WalkingForwardSpeed;
        var horizontalSpeed = playerSettings.WalkingStrafeSpeed;

        if (isSprinting)
        {
            verticalSpeed = playerSettings.RunningForwardSpeed;
            horizontalSpeed = playerSettings.RunningStrafeSpeed;
        }

        if (!isGrounded)
        {
            playerSettings.SpeedEffector = playerSettings.FallingSpeedEffector;
            isAimingIn = false;
        }
        else if (playerStance == PlayerStance.Crouch)
        {
            playerSettings.SpeedEffector = playerSettings.CrouchSpeedEffector;
        }
        else if (playerStance == PlayerStance.Prone)
        {
            playerSettings.SpeedEffector = playerSettings.ProneSpeedEffector;
        }
        else if (isAimingIn && !isSprinting)
        {
            playerSettings.SpeedEffector = playerSettings.AimingSpeedEffector;
        }
        else
        {
            playerSettings.SpeedEffector = 1f;
        }

        Vector3 vel = characterController.velocity;
        vel.y = 0f;
        float planarSpeed = vel.magnitude;

        float denom = playerSettings.WalkingForwardSpeed * Mathf.Max(0.01f, playerSettings.SpeedEffector);
        weaponAnimationSpeed = planarSpeed / denom;
        if (weaponAnimationSpeed > 1f) weaponAnimationSpeed = 1f;
        if (weaponAnimationSpeed < 0f) weaponAnimationSpeed = 0f;

        verticalSpeed *= playerSettings.SpeedEffector;
        horizontalSpeed *= playerSettings.SpeedEffector;

        newMovementSpeed = Vector3.SmoothDamp(
            newMovementSpeed,
            new Vector3(horizontalSpeed * input_Movement.x * Time.deltaTime, 0f, verticalSpeed * input_Movement.y * Time.deltaTime),
            ref newMovementSpeedVelocity,
            isGrounded ? playerSettings.MovementSmoothing : playerSettings.FallingSmoothing
        );

        Vector3 movementSpeed = transform.TransformDirection(newMovementSpeed);

        if (playerGravity > gravityMin)
        {
            playerGravity -= gravityAmount * Time.deltaTime;
        }

        if (isGrounded && playerGravity < -2f)
        {
            playerGravity = -2f;
        }

        if (playerGravity < -0.1f && isGrounded)
        {
            playerGravity = -0.1f;
        }

        movementSpeed.y += playerGravity;
        movementSpeed += jumpingForce * Time.deltaTime;

        characterController.Move(movementSpeed);

        float currentFootstepInterval = isSprinting ? runFootstepInterval : walkFootstepInterval;

        if (isGrounded && planarSpeed > 0.1f && Time.time >= nextFootstepTime)
        {
            nextFootstepTime = Time.time + currentFootstepInterval;
            if (footstepAudioSource != null && walkSound != null)
            {
                footstepAudioSource.PlayOneShot(walkSound);
            }
        }
    }



    #endregion

    #region - Jumping -
    private void CalculateJump()
    {
        jumpingForce = Vector3.SmoothDamp(jumpingForce, Vector3.zero, ref jumpingForceVelocity, playerSettings.JumpingFalloff);
    }

    private void Jump()
    {
        if (!isGrounded || playerStance == PlayerStance.Prone)
        {
            return;
        }

        isAimingIn = false;

        if (playerStance == PlayerStance.Crouch)
        {
            if (StanceCheck(playerStandStance.StanceCollider.height))
            {
                return;
            }

            playerStance = PlayerStance.Stand;
            return;
        }

        jumpingForce = Vector3.up * playerSettings.JumpingHeight;
        playerGravity = 0;
        currentWeapon.TriggerJump();
    }


    #endregion

    #region - Leaning -

    private void CalculateLeaning()
    {
        if (isLeaningLeft)
        {
            targetLean = leanAngle;
        }
        else if (isLeaningRight)
        {
            targetLean = -leanAngle;
        }
        else
        {
            targetLean = 0;
        }


        currentLean = Mathf.SmoothDamp(currentLean, targetLean, ref leanVelocity, leanSmoothing);
        leanPivot.localRotation = Quaternion.Euler(new Vector3(0, 0, currentLean));
    }

    #endregion

    #region - Stance -

    private void CalculateStance()
    {
        var currentStance = playerStandStance;

        if (playerStance == PlayerStance.Crouch)
        {
            currentStance = playerCrouchStance;
        }
        else if (playerStance == PlayerStance.Prone)
        {
            currentStance = playerProneStance;
        }

        cameraHeight = Mathf.SmoothDamp(cameraHolder.localPosition.y,
            currentStance.CameraHeight, ref cameraHeightVelocity, playerStanceSmoothing);
        cameraHolder.localPosition = new Vector3(cameraHolder.localPosition.x, cameraHeight, cameraHolder.localPosition.z);

        characterController.height = Mathf.SmoothDamp(characterController.height,
            currentStance.StanceCollider.height, ref stanceCapsuleHeightVelocity, playerStanceSmoothing);
        characterController.center = Vector3.SmoothDamp(characterController.center,
            currentStance.StanceCollider.center, ref stanceCapsuleCenterVelocity, playerStanceSmoothing);
    }

    private void Crouch()
    {
        if (playerStance == PlayerStance.Crouch)
        {
            if (StanceCheck(playerStandStance.StanceCollider.height))
            {
                return;
            }

            playerStance = PlayerStance.Stand;
            return;
        }

        if (StanceCheck(playerCrouchStance.StanceCollider.height))
        {
            return;
        }

        playerStance = PlayerStance.Crouch;
    }

    private void Prone()
    {
        

        playerStance = PlayerStance.Prone;
    }

    private bool StanceCheck(float stanceCheckheight)
    {
        var start = new Vector3(feetTransform.position.x, feetTransform.position.y
            + characterController.radius + stanceCheckErrorMargin, feetTransform.position.z);
        var end = new Vector3(feetTransform.position.x, feetTransform.position.y
            - characterController.radius - stanceCheckErrorMargin + stanceCheckheight, feetTransform.position.z);

        return Physics.CheckCapsule(start, end, characterController.radius, playerMask);
    }

    public PlayerStance GetPlayerStance()
    {
        return playerStance;
    }



    #endregion

    #region - Sprinting -

    private void ToggleSprint()
    {
        if (input_Movement.y <= 0.2f || currentStamina <= 0.1f || playerStance == PlayerStance.Crouch || playerStance == PlayerStance.Prone)
        {
            isSprinting = false;
            return;
        }

        isSprinting = !isSprinting;

        if (isSprinting)
            isAimingIn = false;
    }

    private void StopSprint()
    {
        if (playerSettings.SprintingHold)
        {
            isSprinting = false;
        }
    }
    private void RegenerateStamina()
    {
        if (!isSprinting && currentStamina < maxStamina)
        {
            float old = currentStamina;

            currentStamina += staminaRegenRate * Time.deltaTime;
            currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);

            if (currentStamina > 0.1f)
                canSprint = true;

            if (!Mathf.Approximately(old, currentStamina))
                UpdateStaminaUI();
        }
    }

    private void UpdateStaminaUI()
    {
        if (staminaBar != null)
            staminaBar.SetSlider(currentStamina);
    }
    #endregion

    #region - Gizmos -

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(feetTransform.position, playerSettings.isGroundedRadius);
    }

    #endregion
}
