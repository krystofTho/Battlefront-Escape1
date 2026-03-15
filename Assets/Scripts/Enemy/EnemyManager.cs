using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    private List<Target> enemies = new List<Target>();
    public GameObject portal; 

    void Start()
    {
       
        foreach (GameObject enemyObject in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            Target enemy = enemyObject.GetComponent<Target>();
            if (enemy != null)
            {
                enemies.Add(enemy);
                enemy.OnDeath += HandleEnemyDeath; 
            }
        }

        
        if (portal != null)
        {
            portal.SetActive(false);
        }
    }

    private void HandleEnemyDeath(Target enemy)
    {
        enemies.Remove(enemy);
        enemy.OnDeath -= HandleEnemyDeath; 

        if (enemies.Count == 0)
        {
            ActivatePortal();
        }
    }

    private void ActivatePortal()
    {
        if (portal != null)
        {
            portal.SetActive(true);
        }
    }
}
