using UnityEngine;

//erializeField là attribute của Unity.
//Nó cho phép biến private (hoặc protected) được hiển thị trong Inspector và được lưu vào file scene/prefab.

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 15f;
    // LayerMask là kiểu dữ liệu dạng bitmask (int 32-bit).
    // Dùng để chọn 1 hoặc nhiều Layer trong Unity.
    // Ở đây groundLayer dùng để chỉ định các Layer nào được xem là "mặt đất"
    // => giúp raycast/physics chỉ va chạm với Ground, tránh kiểm tra thừa.
    [SerializeField] private LayerMask groundLayer;
    // Transform là component mặc định của mọi GameObject.
    // Quản lý vị trí (position), góc xoay (rotation), và tỉ lệ (scale) trong không gian.
    // Ở đây target dùng để lưu tham chiếu tới đối tượng mà player sẽ di chuyển theo.
    [SerializeField] private Transform groundCheck;
    private bool isGrounded;

    private Rigidbody2D rb;

    // Lấy Rigidbody2D gắn trên player để điều khiển bằng code
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        HandleMovement();
        HandleJump();
    }

    private void HandleMovement()
    {
        // Lấy giá trị đầu vào từ bàn phím (A/D hoặc ←/→)
        float moveInput = Input.GetAxis("Horizontal");

        // Gán vận tốc ngang cho player (giữ nguyên vận tốc dọc)
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        // Lật hướng nhân vật (scale X = 1 nếu sang phải, = -1 nếu sang trái)
        if (moveInput > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0) transform.localScale = new Vector3(-1, 1, 1);
    }

    private void HandleJump()
    {
        // Nếu nhấn phím nhảy và player đang đứng trên đất
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            // Gán vận tốc dọc = lực nhảy (giữ nguyên vận tốc ngang)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
        //Tạo một vòng tròn bán kính 0.2 tại vị trí groundCheck, kiểm tra xem có Collider nào thuộc layer groundLayer nằm trong đó không.
        //Nếu có thì isGrounded = true, ngược lại = false.
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);

    }
}
