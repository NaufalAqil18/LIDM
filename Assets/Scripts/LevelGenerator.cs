using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelGenerator : MonoBehaviour
{
    public GameObject Tile1;
    public GameObject Tile2;
    public GameObject Tile3;
    public GameObject StartTile;
    public GameObject EndTile; // Tile terakhir khusus

    private float Index = 0;
    private int spawnCount = 0;
    private int maxSpawn = 14;

    private float moveSpeed = 4f;
    private float speedIncrease = 0.4f;

    private bool endTileSpawned = false;

    private void Start()
    {
        GameObject StartPlane1 = Instantiate(StartTile, transform);
        StartPlane1.transform.position = new Vector3(8, 0, 0);
        GameObject StartPlane2 = Instantiate(StartTile, transform);
        StartPlane2.transform.position = new Vector3(-7, 0, 0);
    }

    private void Update()
    {
        // Gerakkan level ke kanan dengan kecepatan yang dinamis
        gameObject.transform.position += new Vector3(moveSpeed * Time.deltaTime, 0, 0);

        // Jika masih boleh spawn tile biasa
        if (transform.position.x >= Index && spawnCount < maxSpawn)
        {
            Debug.Log($"Spawn ke-{spawnCount}, Speed: {moveSpeed}");

            int RandomInt1 = Random.Range(0, 2);
            GameObject TempTile1 = Instantiate(RandomInt1 == 1 ? Tile1 : Tile2, transform);
            TempTile1.transform.position = new Vector3(-22, 0, 0);

            int RandomInt2 = Random.Range(0, 2);
            GameObject TempTile2 = Instantiate(RandomInt2 == 1 ? Tile1 : Tile3, transform);
            TempTile2.transform.position = new Vector3(-37, 0, 0);

            Index += 30.15f;
            spawnCount++;
            moveSpeed += speedIncrease;
        }

        // Jika semua tile biasa sudah habis, spawn EndTile sekali
        if (spawnCount >= maxSpawn && !endTileSpawned)
        {
            GameObject End = Instantiate(EndTile, transform);
            End.transform.position = new Vector3(-52, 0, 0);
            endTileSpawned = true;
        }
    }
}
