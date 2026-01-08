using UnityEngine;

// Bu script player'ýn saða-sola hareketini ve zýplamasýný kontrol eder
public class PlayerMovement : MonoBehaviour
{
    // Hareket hýzý
    public float moveSpeed = 6f;

    // Zýplama kuvveti
    public float jumpForce = 12f;

    // Player'ýn altýnda yere temas eden nokta
    public Transform groundCheck;

    // GroundCheck'in etrafýnda kontrol edilecek yarýçap
    public float groundCheckRadius = 0.15f;

    // Hangi layer'larýn zemin sayýlacaðýný belirtir
    public LayerMask groundLayer;

    // Rigidbody (fizik bileþeni)
    private Rigidbody2D rb;

    // Saða-sola input deðeri (-1, 0, 1)
    private float moveInput;

    // Player yerde mi?
    private bool isGrounded;

    void Awake()
    {
        // Rigidbody2D component'ini al
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // A ve D tuþlarýndan gelen sað-sol hareket
        moveInput = Input.GetAxisRaw("Horizontal");

        // Player yerde mi kontrolü
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,   // Kontrol noktasý
            groundCheckRadius,       // Yarýçap
            groundLayer              // Zemin layer'ý
        );

        // W tuþuna basýldýysa VE yerdeyse zýpla
        if (Input.GetKeyDown(KeyCode.W) && isGrounded)
        {
            // Önce yukarý-aþaðý hýzý sýfýrla (daha temiz zýplama)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

            // Yukarý doðru zýplama kuvveti uygula
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

            // Zýplama sesi (SoundManager varsa)
            if (SoundManager.instance != null)
                SoundManager.instance.PlayJump();
        }
    }

    void FixedUpdate()
    {
        // Fizik update'te saða-sola hareket
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    // Scene ekranýnda groundCheck alanýný görmek için
    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        // Yerde temas kontrol alanýný çizer
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
