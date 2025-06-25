// using UnityEngine;

// public class BallController : MonoBehaviour
// {
//     private Rigidbody rb;
//     private bool isFalling = false;

//     public float fallSpeed = 5f;           // tốc độ rơi
//     public float stopOffsetY = 0.25f;      // khoảng cách dừng lại trên layer

//     void Start()
//     {
//         rb = GetComponent<Rigidbody>();
//         rb.useGravity = false;
//         rb.isKinematic = true;
//     }

//     void Update()
//     {
//         // Bấm 1 lần chuột trái để rơi từng cái một
//         if (Input.GetMouseButtonDown(0) && !isFalling)
//         {
//             StartFalling();
//         }
//     }

//     void FixedUpdate()
//     {
//         // Nếu đang rơi → áp dụng lực rơi đều
//         if (isFalling)
//         {
//             rb.linearVelocity = new Vector3(0, -fallSpeed, 0);
//         }
//     }

//     void StartFalling()
//     {
//         isFalling = true;
//         rb.isKinematic = false;
//     }

//     public void StopFalling(Vector3? hitPosition = null)
//     {
//         isFalling = false;
//         rb.linearVelocity = Vector3.zero;
//         rb.isKinematic = true;

//         // Cập nhật vị trí bóng dừng ngay trên layer
//         if (hitPosition.HasValue)
//         {
//             Vector3 newPos = transform.position;
//             newPos.y = hitPosition.Value.y + stopOffsetY;
//             transform.position = newPos;
//         }
//     }

//     private void OnCollisionEnter(Collision collision)
//     {
//         if (!isFalling) return;

//         if (collision.gameObject.CompareTag("Unbreakable"))
//         {
//             StopFalling(collision.contacts[0].point);
//             return;
//         }

//         if (collision.gameObject.name.StartsWith("Segment_"))
//         {
//             Destroy(collision.transform.parent.gameObject);
//             StopFalling(collision.contacts[0].point);
//         }
//     }
// }





using UnityEngine;

public class BallController : MonoBehaviour
{
    private Rigidbody rb;
    private bool isFalling = false;

    public float fallSpeed = 5f;           // tốc độ rơi
    public float stopOffsetY = 0.25f;      // khoảng cách dừng lại trên layer

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;
    }

    void Update()
    {
        // Click chuột trái để rơi từng cái một
        if (Input.GetMouseButtonDown(0) && !isFalling)
        {
            StartFalling();
        }
    }

    void FixedUpdate()
    {
        // Nếu đang rơi → điều khiển rơi bằng velocity
        if (isFalling)
        {
            rb.linearVelocity = new Vector3(0, -fallSpeed, 0);
        }
    }

    void StartFalling()
    {
        isFalling = true;
        rb.isKinematic = false;
    }

    public void StopFalling(Vector3? hitPosition = null)
    {
        isFalling = false;
        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;

        // Nếu có vị trí va chạm thì chỉnh bóng đứng sát layer
        if (hitPosition.HasValue)
        {
            Vector3 newPos = transform.position;
            newPos.y = hitPosition.Value.y + stopOffsetY;
            transform.position = newPos;
        }
    }
}
