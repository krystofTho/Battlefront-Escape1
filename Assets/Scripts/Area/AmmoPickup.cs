using UnityEngine;
using static Gun;

public class AmmoPickup : MonoBehaviour
{
    public int ammoAmount = 10;
    public AmmoType ammoType;
    public AudioClip pickupSound;  
   


   public AudioSource Source; 

    void Start()
    {
        if (Source == null)  
        {
            Source = GetComponent<AudioSource>();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer != LayerMask.NameToLayer("Player"))
            return;

        bool added = false;

        Equipp eq = other.GetComponentInParent<Equipp>();
        if (eq != null)
        {
            if (eq.Slot1 != null)
            {
                Gun g1 = eq.Slot1.GetComponentInChildren<Gun>(true);
                if (g1 != null && g1.ammoType == ammoType)
                {
                    g1.AddAmmo(ammoAmount);
                    added = true;
                }
            }

            if (eq.Slot2 != null)
            {
                Gun g2 = eq.Slot2.GetComponentInChildren<Gun>(true);
                if (g2 != null && g2.ammoType == ammoType)
                {
                    g2.AddAmmo(ammoAmount);
                    added = true;
                }
            }
        }
        else
        {
            Gun[] guns = other.GetComponentsInChildren<Gun>(true);
            for (int i = 0; i < guns.Length; i++)
            {
                if (guns[i] != null && guns[i].ammoType == ammoType)
                {
                    guns[i].AddAmmo(ammoAmount);
                    added = true;
                }
            }
        }

        if (added)
        {
            Debug.Log("Picking up ammo, playing sound.");
            if (Source != null && pickupSound != null)
            {
               Source.PlayOneShot(pickupSound);  // Pøehrání zvuku
            }
            Destroy(gameObject, 0.5f);
        }
    }
}
