using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Mine minePrefab;

    [SerializeField] private bool debug;

    private void Update()
    {
        if (Mine.All.Count <= 1)
        {
            if (debug)
            {
                Spawn();
            }
        }
    }


    private void Spawn()
    {
        Vector3 spawnPos = new Vector3(Random.Range(-10,9f),Random.Range(-5f,7f),0f);

        Instantiate(minePrefab, spawnPos,Quaternion.identity);
        Debug.Log("SPAWNED");
    }


}
