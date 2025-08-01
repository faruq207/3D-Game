using UnityEngine;

public class Collectible : MonoBehaviour
{
    // Fungsi ini dipanggil Unity saat ada objek lain masuk ke trigger
    private void OnTriggerEnter(Collider other)
    {
        // Cek apakah yang masuk adalah si "Player"
        if (other.CompareTag("Player"))
        {
            // Jika ya, hancurkan diri sendiri (koinnya)
            Destroy(gameObject);
        }
    }
}
