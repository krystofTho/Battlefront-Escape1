using UnityEngine;

public class Equipp : MonoBehaviour
{
    public GameObject Slot1;
    public GameObject Slot2;

    [Header("Assign Player (scr_CharacterController) here")]
    public scr_CharacterController player;

    private GameObject[] slots;
    private Animator[] anims;

    private int currentIndex = -1; 

    public scr_WeaponController CurrentWeaponController { get; private set; }

    [Header("Unlocks")]
    [SerializeField] private bool weapon2Unlocked = false;

    private void Awake()
    {
        slots = new[] { Slot1, Slot2 };

        anims = new Animator[2];
        anims[0] = Slot1.GetComponentInChildren<Animator>(true);
        anims[1] = Slot2.GetComponentInChildren<Animator>(true);
    }

    private void Start()
    {
        weapon2Unlocked = false;
        Slot2.SetActive(false);

        Equip(0); 
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) Equip(0);
        if (weapon2Unlocked && Input.GetKeyDown(KeyCode.Alpha2)) Equip(1);
    }

    public void UnlockWeapon2(bool autoEquip = true)
    {
        weapon2Unlocked = true;
        if (autoEquip) Equip(1);

       
        if (CurrentWeaponController != null)
        {
            CurrentWeaponController.enabled = true; 
        }
    }


    void Equip(int index)
    {
        if (index < 0 || index > 1) return;
        if (index == 1 && !weapon2Unlocked) return;

    

      
        int stateHash = 0;
        float t = 0f;
        bool hasOld = (currentIndex != -1);

        bool isSprinting = false;
        float weaponSpeed = 0f;

        if (hasOld)
        {
            var oldAnim = anims[currentIndex];
            var state = oldAnim.GetCurrentAnimatorStateInfo(0);
            stateHash = state.fullPathHash;
            t = state.normalizedTime % 1f;

            isSprinting = oldAnim.GetBool("IsSprinting");
            weaponSpeed = oldAnim.GetFloat("WeaponAnimationSpeed");

            slots[currentIndex].SetActive(false);
        }

        currentIndex = index;
        slots[currentIndex].SetActive(true);

      
        var newAnim = anims[currentIndex];
        if (hasOld)
        {
            newAnim.SetBool("IsSprinting", isSprinting);
            newAnim.SetFloat("WeaponAnimationSpeed", weaponSpeed);
            newAnim.Play(stateHash, 0, t);
            newAnim.Update(0f);
        }

      
        CurrentWeaponController = slots[currentIndex].GetComponent<scr_WeaponController>();

        if (player != null && CurrentWeaponController != null)
        {
            player.currentWeapon = CurrentWeaponController;
            CurrentWeaponController.Initialise(player);

            CurrentWeaponController.isAimingIn = player.isAimingIn;
        }
    }
}
