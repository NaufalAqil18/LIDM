using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public SwipeControls Controls;
    private Transform Player;

    private int currentLane = 1; // 0 = kiri, 1 = tengah, 2 = kanan
    private float laneOffset = 2.5f; // seberapa jauh antar lane (z-axis)
    private float moveSpeed = 10f;

    private void Start()
    {
        Player = GetComponent<Transform>();
    }

    private void Update()
    {
        // --- Input pindah lane ---
        if (Controls.swipeleft && currentLane > 0)
        {
            currentLane--;
        }
        else if (Controls.swiperight && currentLane < 2)
        {
            currentLane++;
        }

        // --- Hitung posisi target berdasarkan lane ---
        float targetZ = (currentLane - 1) * laneOffset;
        // lane 0 = -2, lane 1 = 0, lane 2 = +2

        // --- Lerp biar halus ---
        Vector3 targetPosition = new Vector3(Player.position.x, Player.position.y, targetZ);
        Player.position = Vector3.MoveTowards(Player.position, targetPosition, moveSpeed * Time.deltaTime);
    }
}
