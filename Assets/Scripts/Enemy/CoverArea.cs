using UnityEngine;
using System.Collections.Generic;

public class CoverArea : MonoBehaviour
{
    public float coverRange = 10f; // Maximální vzdálenost, v jaké se hledají kryty

    private List<Cover> covers = new List<Cover>();

    private void Awake()
    {
        covers.AddRange(GetComponentsInChildren<Cover>());
    }

    public Cover GetRandomCover(Vector3 agentLocation)
    {
        // Najdi kryty v dosahu
        List<Cover> availableCovers = covers.FindAll(c => Vector3.Distance(c.transform.position, agentLocation) <= coverRange);

        if (availableCovers.Count == 0)
        {
            Debug.LogWarning($"Žádné kryty v dosahu {coverRange}m pro {agentLocation}!");
            return null;
        }

        // Vyber náhodný kryt z tìch, co jsou dostupné
        return availableCovers[Random.Range(0, availableCovers.Count)];
    }
}
