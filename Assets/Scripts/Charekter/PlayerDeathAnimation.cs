using UnityEngine;
using System.Collections;

public class PlayerDeathAnimation : MonoBehaviour
{
    public Transform playerCamera; // Odkaz na kameru hráèe
    public float fallDuration = 1f; // Doba pádu
    public float rotationAngle = 90f; // Úhel, o který se kamera nakloní

    private bool isDead = false;

    public void PlayDeathAnimation()
    {
        if (!isDead)
        {
            isDead = true;
            StartCoroutine(DeathFall());
        }
    }

    private IEnumerator DeathFall()
    {
        Quaternion startRotation = playerCamera.rotation;
        Quaternion targetRotation = Quaternion.Euler(playerCamera.eulerAngles.x + rotationAngle, playerCamera.eulerAngles.y, playerCamera.eulerAngles.z);

        float elapsed = 0f;

        while (elapsed < fallDuration)
        {
            playerCamera.rotation = Quaternion.Lerp(startRotation, targetRotation, elapsed / fallDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        playerCamera.rotation = targetRotation;
        Debug.Log("Death animation complete");
    }
}

