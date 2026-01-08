using UnityEngine;

// Enemy'nin iki SABÝT nokta arasýnda gidip gelmesini saðlar
public class EnemyPatrol : MonoBehaviour
{
    public Transform pointLeft;     // Sol nokta (Scene'de bir yerde durmalý)
    public Transform pointRight;    // Sað nokta

    public float speed = 2f;        // Hýz

    private Rigidbody2D rb;

    // Noktalarýn oyunun baþýndaki SABÝT dünya pozisyonlarý
    private Vector2 leftPos;
    private Vector2 rightPos;

    // Þu an hedeflediðimiz nokta
    private Vector2 targetPos;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        // Baþlangýçta noktalarýn dünya pozisyonunu kaydet (sonra deðiþmez)
        leftPos = pointLeft.position;
        rightPos = pointRight.position;

        // Ýlk hedef sað taraf
        targetPos = rightPos;
    }

    void FixedUpdate()
    {
        // Hedefe doðru ilerle
        Vector2 current = rb.position;
        Vector2 next = Vector2.MoveTowards(current, targetPos, speed * Time.fixedDeltaTime);
        rb.MovePosition(next);

        // Hedefe ulaþtýysa diðer hedefe dön
        if (Vector2.Distance(current, targetPos) < 0.05f)
        {
            targetPos = (targetPos == rightPos) ? leftPos : rightPos;
        }

        // Görseli saða/sola çevir (isteðe baðlý)
        if (targetPos.x > current.x) transform.localScale = new Vector3(1f, 1f, 1f);
        else transform.localScale = new Vector3(-1f, 1f, 1f);
    }
}
