using UnityEngine;

public class animstarter : MonoBehaviour
{
    public Animator ani;
    private bool isPlayerInside = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Enemy"))
        {
            isPlayerInside = true;
            ani.SetTrigger("OpenDoor"); 
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Enemy"))
        {
            isPlayerInside = false;
            Invoke("CloseDoor", 1.5f); 
        }
    }

    void CloseDoor()
    {
        if (!isPlayerInside)
        {
            ani.SetTrigger("CloseDoor"); 
        }
    }
}
