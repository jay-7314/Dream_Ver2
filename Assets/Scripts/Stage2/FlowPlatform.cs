using UnityEngine;

public class FlowPlatform : MonoBehaviour
{
    [SerializeField] float speed = 2f;
    [SerializeField] float destroyX = -20f;

    private void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);
        if (transform.position.x < destroyX) Destroy(gameObject);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        if(collision.transform.position.y <= transform.position.y) return;

        collision.transform.Translate(Vector3.left * speed * Time.fixedDeltaTime, Space.World);
    }
}
