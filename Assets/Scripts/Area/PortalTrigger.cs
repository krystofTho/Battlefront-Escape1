using UnityEngine;

public class PortalTrigger : MonoBehaviour
{
    public MainMenu mainMenuScript; 

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            mainMenuScript.ShowVictoryPanel(); 
        }
    }
}
