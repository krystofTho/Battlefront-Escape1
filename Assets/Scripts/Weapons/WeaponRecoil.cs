using UnityEngine;

public class WeaponRecoil : MonoBehaviour
{
    [Header("References")]
    public Transform weaponTransform;      // objekt zbranì (napø. WeaponSway nebo WeaponAnimations)
    public Transform cameraTransform;      // cameraHolder

    [Header("Weapon Kick (position)")]
    public Vector3 weaponKickBack = new Vector3(0f, 0f, -0.06f);
    public float weaponKickReturnSpeed = 18f;
    public float weaponKickSnappiness = 28f;


    [Header("ADS Multiplier")]
    [Range(0.1f, 1f)]
    public float adsMultiplier = 0.55f;

    private Vector3 weaponPosCurrent, weaponPosTarget;


    private Vector2 camRotCurrent;

    private Vector3 weaponPosInitial;
    private Quaternion weaponRotInitial;

    void Awake()
    {
        if (weaponTransform == null) weaponTransform = transform;
        weaponPosInitial = weaponTransform.localPosition;
        weaponRotInitial = weaponTransform.localRotation;
    }

    void LateUpdate()
    {
        // Weapon position
        weaponPosTarget = Vector3.Lerp(weaponPosTarget, Vector3.zero, Time.deltaTime * weaponKickReturnSpeed);
        weaponPosCurrent = Vector3.Lerp(weaponPosCurrent, weaponPosTarget, Time.deltaTime * weaponKickSnappiness);

        weaponTransform.localPosition = weaponPosInitial + weaponPosCurrent;

       

        if (cameraTransform != null)
        {
            cameraTransform.localRotation *= Quaternion.Euler(-camRotCurrent.x, camRotCurrent.y, 0f);
        }
    }

    public void FireRecoil(bool isAiming)
    {
        float m = isAiming ? adsMultiplier : 1f;

        // Weapon kick
        weaponPosTarget += weaponKickBack * m;

        
    }
}
