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
        Vector3 spawnPos = new Vector3(Random.Range(0,15f),Random.Range(0f,15f),0f);

        Instantiate(minePrefab, spawnPos,Quaternion.identity);
        Debug.Log("SPAWNED");
    }


}
