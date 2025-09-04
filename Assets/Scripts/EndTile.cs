using UnityEngine;
using UnityEngine.SceneManagement;

public class EndTile : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // pastikan Player punya tag "Player"
        {
            Debug.Log("Player masuk EndTile → Pindah Scene");
            SceneManager.LoadScene("Scene2"); // ganti dengan nama scene tujuan
        }
    }
}
