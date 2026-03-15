using UnityEngine;
using static scr_Models;

public class scr_WeaponController : MonoBehaviour
{
    private scr_CharacterController characterController;

    [Header("References")]
    public Animator weaponAnimator;

    [Header("Settings")]
    public WeaponSettingsModel settings;

    [SerializeField] private Vector3 baseLocalRotation;

    public Gun gunScript;

    private bool isInitialised;

    private Vector3 newWeaponRotation;
    private Vector3 newWeaponRotationVelocity;

    private Vector3 targetWeaponRotation;
    private Vector3 targetWeaponRotationVelocity;

    private Vector3 newWeaponMovementRotation;
    private Vector3 newWeaponMovementRotationVelocity;

    private Vector3 targetWeaponMovementRotation;
    private Vector3 targetWeaponMovementRotationVelocity;

    private bool isGroundedTrigger;
    public float fallingDelay;

    [Header("Weapon Sway")]
    public Transform weaponSwayObject;
    public float swayAmountA = 1;
    public float swayAmountB = 2;
    public float swayScale = 600;
    public float swayLerpSpeed = 14;

    private float swayTime;
    private Vector3 swayPosition;

    [Header("Sights")]
    public Transform sightTarget;
    public float sightOffset;
    public float aimingInTime;

    private Vector3 weaponSwayPosition;
    private Vector3 weaponSwayPositionVelocity;

    [HideInInspector] public bool isAimingIn;

    private void Awake()
    {
      
        if (weaponAnimator == null)
        {
            var wa = transform.Find("WeaponSway/WeaponAnimations");
            if (wa != null) weaponAnimator = wa.GetComponent<Animator>();
            if (weaponAnimator == null) weaponAnimator = GetComponentInChildren<Animator>(true);
        }

        if (gunScript == null)
            gunScript = GetComponentInChildren<Gun>(true);
    }

    private void OnEnable()
    {
        if (characterController == null)
            characterController = GetComponentInParent<scr_CharacterController>();

        if (!isInitialised && characterController != null)
            Initialise(characterController);
    }

    private void Start()
    {
        baseLocalRotation = transform.localEulerAngles;
        newWeaponRotation = Vector3.zero;
    }

    private void Update()
    {
        if (!isInitialised) return;

        CalculateWeaponRotation();
        SetWeaponAnimations();
        CalculateWeaponSway();
        CalculateAimingIn();
    }

    public void Initialise(scr_CharacterController CharacterController)
    {
        if (isInitialised) return;

        characterController = CharacterController;

        if (gunScript == null) gunScript = GetComponentInChildren<Gun>(true);
        if (weaponAnimator == null) weaponAnimator = GetComponentInChildren<Animator>(true);

        isInitialised = true;
    }

    private void CalculateAimingIn()
    {
       
        if (characterController.isSprinting || (gunScript != null && gunScript.isReloading))
        {
            isAimingIn = false;
        }

        Vector3 targetPosition = transform.position;

        if (isAimingIn)
        {
            targetPosition =
                characterController.cameraHolder.transform.position +
                (weaponSwayObject.transform.position - sightTarget.position) +
                (characterController.cameraHolder.transform.forward * sightOffset);
        }

        weaponSwayPosition = weaponSwayObject.transform.position;
        weaponSwayPosition = Vector3.SmoothDamp(
            weaponSwayPosition,
            targetPosition,
            ref weaponSwayPositionVelocity,
            aimingInTime
        );

        weaponSwayObject.transform.position = weaponSwayPosition + swayPosition;
    }


    public bool IsAimOutComplete(float posEps = 0.0025f, float velEps = 0.001f)
    {
        if (isAimingIn) return false;

        Vector3 target = transform.position;
        Vector3 currentNoSway = weaponSwayObject.position - swayPosition;

        bool posOk = (currentNoSway - target).sqrMagnitude <= posEps * posEps;
        bool velOk = weaponSwayPositionVelocity.sqrMagnitude <= velEps * velEps;

        return posOk && velOk;
    }

    public void TriggerJump()
    {
        isGroundedTrigger = false;
        weaponAnimator.SetTrigger("Jump");
    }

    private void CalculateWeaponRotation()
    {
        targetWeaponRotation.y += (isAimingIn ? settings.SwayAmount / 3 : settings.SwayAmount) *
            (settings.SwayXInverted ? -characterController.input_View.x : characterController.input_View.x) * Time.deltaTime;
        targetWeaponRotation.x += (isAimingIn ? settings.SwayAmount / 3 : settings.SwayAmount) *
            (settings.SwayYInverted ? characterController.input_View.y : -characterController.input_View.y) * Time.deltaTime;

        targetWeaponRotation.x = Mathf.Clamp(targetWeaponRotation.x, -settings.SwayClampX, settings.SwayClampX);
        targetWeaponRotation.y = Mathf.Clamp(targetWeaponRotation.y, -settings.SwayClampY, settings.SwayClampY);
        targetWeaponRotation.z = isAimingIn ? 0 : targetWeaponRotation.y;

        targetWeaponRotation = Vector3.SmoothDamp(targetWeaponRotation, Vector3.zero, ref targetWeaponRotationVelocity, settings.SwayResetSmoothing);
        newWeaponRotation = Vector3.SmoothDamp(newWeaponRotation, targetWeaponRotation, ref newWeaponRotationVelocity, settings.SwaySmoothing);

        targetWeaponMovementRotation.z = (isAimingIn ? settings.MovementSwayX / 3 : settings.MovementSwayX) *
            (settings.MovementSwayXInverted ? -characterController.input_Movement.x : characterController.input_Movement.x);
        targetWeaponMovementRotation.x = (isAimingIn ? settings.MovementSwayY / 3 : settings.MovementSwayY) *
            (settings.MovementSwayYInverted ? -characterController.input_Movement.y : characterController.input_Movement.y);

        targetWeaponMovementRotation = Vector3.SmoothDamp(
            targetWeaponMovementRotation,
            Vector3.zero,
            ref targetWeaponMovementRotationVelocity,
            settings.MovementSwaySmoothing
        );

        newWeaponMovementRotation = Vector3.SmoothDamp(
            newWeaponMovementRotation,
            targetWeaponMovementRotation,
            ref newWeaponMovementRotationVelocity,
            settings.MovementSwaySmoothing
        );

        transform.localRotation = Quaternion.Euler(baseLocalRotation + newWeaponRotation + newWeaponMovementRotation);
    }

    private void SetWeaponAnimations()
    {
        if (isGroundedTrigger) fallingDelay = 0;
        else fallingDelay += Time.deltaTime;

        if (characterController.isGrounded && !isGroundedTrigger && fallingDelay > 0.1f)
        {
            weaponAnimator.SetTrigger("Land");
            isGroundedTrigger = true;
        }
        else if (!characterController.isGrounded && isGroundedTrigger)
        {
            weaponAnimator.SetTrigger("Falling");
            isGroundedTrigger = false;
        }

        weaponAnimator.SetBool("IsSprinting", characterController.isSprinting);
        weaponAnimator.SetFloat("WeaponAnimationSpeed", characterController.weaponAnimationSpeed);
    }

    private void CalculateWeaponSway()
    {
        Vector3 targetPosition =
            LissajousCurve(swayTime, swayAmountA, swayAmountB) /
            (isAimingIn ? swayScale * 3 : swayScale);

        swayPosition = Vector3.Lerp(swayPosition, targetPosition, Time.smoothDeltaTime * swayLerpSpeed);
        swayTime += Time.deltaTime;

        if (swayTime > 6.3f) swayTime = 0;
    }

    private Vector3 LissajousCurve(float Time, float A, float B)
    {
        return new Vector3(Mathf.Sin(Time), A * Mathf.Sin(B * Time + Mathf.PI));
    }
}

