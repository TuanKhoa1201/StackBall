using UnityEngine;

public class BallCollision : MonoBehaviour
{
    public float bounceForce = 10f;
    private Rigidbody rb;
    private BallController ballController;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        ballController = GetComponent<BallController>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Unbreakable"))
        {
            rb.isKinematic = false;
            rb.linearVelocity = Vector3.up * bounceForce;

            // Dừng bóng sau một khoảng delay để cho bóng kịp nảy
            Invoke(nameof(StopAfterBounce), 0.2f); // Delay 0.2 giây (có thể chỉnh)
            return;
        }

        if (collision.gameObject.name.StartsWith("Segment_"))
        {
            Destroy(collision.transform.parent.gameObject);
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;

            Vector3 hitPoint = collision.contacts[0].point;
            ballController.StopFalling(hitPoint);
        }
    }

    private void StopAfterBounce()
    {
        ballController.StopFalling();
    }
}
