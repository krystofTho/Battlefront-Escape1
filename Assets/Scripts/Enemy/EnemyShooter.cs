using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemyShooter : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource enemyAudioSource;
    public AudioClip shootSound;

    [Header("General")]
    public Transform shootPoint;
    public Transform gunPoint;

    [Header("Layers")]
    public LayerMask shootLayerMask;     
    public LayerMask visionLayerMask;

   

    [Header("Gun")]
    public Vector3 spread = new Vector3(0.05f, 0.05f, 0.05f);
    public TrailRenderer bulletTrail;
    public int ammo = 30;

    private EnemyReferences enemyReferences;
    private int currentAmmo;

    private bool canShoot = false;
    private bool isInCover = false;

    void Awake()
    {
        enemyReferences = GetComponent<EnemyReferences>();
        Reload();

       
    }

    public void StartShooting()
    {
        canShoot = true;
    }




    public void Shoot()
    {
        if (ShouldReload()) return;

        if (Time.timeScale <= 0f || enemyAudioSource == null || shootSound == null) return;
        if (enemyReferences == null || enemyReferences.player == null) return;
        if (shootPoint == null || gunPoint == null || bulletTrail == null) return;

        Transform playerTf = enemyReferences.player;

        int obstacleMask = LayerMask.GetMask("Obstacle");
        int defaultMask = LayerMask.GetMask("Default");
        int losMask = obstacleMask | defaultMask;

        Vector3 aimPoint = playerTf.position;

        CharacterController cc = playerTf.GetComponent<CharacterController>();
        if (cc != null)
        {
            Bounds b = cc.bounds;
            aimPoint = b.center + Vector3.up * (b.extents.y * 0.35f);
        }
        else
        {
            CapsuleCollider cap = playerTf.GetComponentInChildren<CapsuleCollider>();
            if (cap != null)
            {
                Bounds b = cap.bounds;
                aimPoint = b.center + Vector3.up * (b.extents.y * 0.35f);
            }
        }

        Vector3 toAim = aimPoint - shootPoint.position;
        float distToAim = toAim.magnitude;
        if (distToAim <= 0.001f) return;

        Vector3 sightDir = toAim / distToAim;

        if (Physics.Raycast(shootPoint.position, sightDir, out RaycastHit sightHit, distToAim, losMask, QueryTriggerInteraction.Ignore))
        {
           
            return;
        }

        enemyAudioSource.PlayOneShot(shootSound);

        Vector3 direction = GetDirectionToPoint(aimPoint);
        
        TrailRenderer trail = Instantiate(bulletTrail, gunPoint.position, Quaternion.identity);

        float maxDistance = 200f;

        int hitMask = shootLayerMask;
        if ((hitMask & obstacleMask) == 0) hitMask |= obstacleMask;
        if ((hitMask & defaultMask) == 0) hitMask |= defaultMask;

        if (Physics.Raycast(shootPoint.position, direction, out RaycastHit hit, maxDistance, hitMask, QueryTriggerInteraction.Ignore))
        {
            if (hit.collider.CompareTag("Player"))
            {
                PlayerHealth ph = hit.collider.GetComponent<PlayerHealth>();
                if (ph != null) ph.TakeDamage(10);
            }

            StartCoroutine(SpawnTrailToPoint(trail, hit.point));
        }

        currentAmmo -= 1;
    }

    public bool ShouldReload() { return currentAmmo <= 0; }
    public void Reload() { currentAmmo = ammo; }

    private Vector3 GetDirectionToPoint(Vector3 aimPoint)
    {
        Vector3 dir = (aimPoint - shootPoint.position).normalized;

        dir += new Vector3(
            Random.Range(-spread.x, spread.x),
            Random.Range(-spread.y, spread.y),
            Random.Range(-spread.z, spread.z)
        );

        return dir.normalized;
    }

    private IEnumerator SpawnTrailToPoint(TrailRenderer trail, Vector3 endPoint)
    {
        float time = 0f;
        Vector3 startPosition = trail.transform.position;

        while (time < 1f)
        {
            trail.transform.position = Vector3.Lerp(startPosition, endPoint, time);
            time += Time.deltaTime / trail.time;
            yield return null;
        }

        trail.transform.position = endPoint;
        Destroy(trail.gameObject, trail.time);
    }

}
