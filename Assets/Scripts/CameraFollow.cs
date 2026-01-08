using UnityEngine;

// Kamera, Player'ý takip eder (sadece X ekseninde gider)
public class CameraFollow : MonoBehaviour
{
    public Transform target;      // Takip edilecek obje (Player)
    public float smoothSpeed = 5f; // Takip yumuþaklýðý
    public Vector3 offset = new Vector3(0f, 0f, -10f); // Kamera offset'i (Z -10 olmalý)

    void LateUpdate()
    {
        if (target == null) return;

        // Kameranýn gitmesi gereken hedef pozisyon
        Vector3 desiredPosition = new Vector3(target.position.x, transform.position.y, 0f) + offset;

        // Yumuþak geçiþ
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}
