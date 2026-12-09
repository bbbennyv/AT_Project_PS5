using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Mine minePrefab;
    [SerializeField] private MineDeector mineDetector;
    [SerializeField] GameObject playerspawner;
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

    private void OnEnable()
    {
        mineDetector.OnMineTriggered += RespawnPlayer;
    }

    private void OnDisable()
    {
        mineDetector.OnMineTriggered -= RespawnPlayer;

    }


    private void RespawnPlayer(GameObject player)
    {
        StartCoroutine(DelayRespawnPlayer(player));
    }

    private void Spawn()
    {
        Vector3 spawnPos = new Vector3(Random.Range(-10,9f),Random.Range(-5f,7f),0f);

        Instantiate(minePrefab, spawnPos,Quaternion.identity);
        Debug.Log("SPAWNED");
    }

    private IEnumerator DelayRespawnPlayer(GameObject player)
    {
        yield return new WaitForSeconds(2);
        player.transform.position = playerspawner.transform.position;
        player.GetComponent<TouchPad>().canMove = true;


    }
}
