using UnityEngine;
using TMPro;

public class WeaponPickup : MonoBehaviour
{
    [Header("Pickup settings")]
    public float pickupRange = 2.0f;         
    public KeyCode pickupKey = KeyCode.F;    

    [Header("References")]
    public Equipp equipp;                    
    public Transform playerCamera;            
    public TextMeshProUGUI pickupText;        
    public GameObject pauseMenu;

    public AudioSource audioSource;
    public AudioClip pickupSound;

    [Header("Weapon Settings")]
    public GameObject weaponPrefab;          
    public bool unlockWeapon2 = true;         


    
    private void Update()
    {
      
        if (pauseMenu.activeSelf)
        {
            if (pickupText != null)
                pickupText.enabled = false; 
            return; 
        }

        
        if (IsInPickupRange() && IsAimingAtWeapon())
        {
            if (pickupText != null)
                pickupText.enabled = true; 

           
            if (Input.GetKeyDown(pickupKey))
            {
                PickupWeapon();
            }
        }
        else
        {
            if (pickupText != null)
                pickupText.enabled = false; 
        }
    }

  
    private bool IsInPickupRange()
    {
        return Vector3.Distance(playerCamera.position, transform.position) <= pickupRange;
    }

   
    private bool IsAimingAtWeapon()
    {
        RaycastHit hit;
        Ray ray = new Ray(playerCamera.position, playerCamera.forward);

        if (Physics.Raycast(ray, out hit, pickupRange))
        {
            if (hit.transform == transform) 
            {
                return true;
            }
        }
        return false;
    }

 
    private void PickupWeapon()
    {
        if (equipp != null && weaponPrefab != null)
        {
           
            if (unlockWeapon2)
            {
                equipp.UnlockWeapon2(autoEquip: true);    
            }
            
           
            EquipWeapon();
        }

        if (audioSource != null && pickupSound != null)
        {
            audioSource.PlayOneShot(pickupSound);
        }

        // Znièení objektu se zpoždìním, aby zvuk stihl zaznít
        Destroy(gameObject);
    }

    private void EquipWeapon()
    {
       
        if (weaponPrefab != null)
        {
            
            equipp.UnlockWeapon2(autoEquip: true);
        }

       
        if (pickupText != null)
            pickupText.enabled = false;
    }
}
