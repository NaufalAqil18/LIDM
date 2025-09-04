using UnityEngine;

public class ClearCounter : MonoBehaviour
{
    [SerializeField] private Transform boxPrefab;
    [SerializeField] private Transform counterTopPoint;

    private int boxCount = 0;            // jumlah box yang sudah dispawn
    private float boxHeight = 1.25f;      // tinggi tiap box (sesuaikan dengan ukuran prefab)

    public void Interact()
    {
        Debug.Log("interact!");

        // hitung posisi spawn berdasarkan jumlah box
        Vector3 spawnPosition = counterTopPoint.position + Vector3.up * (boxCount * boxHeight);

        // buat box baru
        Transform boxTransform = Instantiate(boxPrefab, spawnPosition, Quaternion.identity);
        boxTransform.parent = counterTopPoint; // tetap dijadikan child supaya rapi

        // tambah hitungan box
        boxCount++;
    }
}
