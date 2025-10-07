using UnityEngine;

public class bulletscript : MonoBehaviour
{
    public float speed;

    private Rigidbody2D Rigidbody2D;
    private Vector2 Direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
        
    }

    private void FixedUpdate()
    {
        Rigidbody2D.linearVelocity = Direction * speed;
        
    }

    public void SetDirection(Vector2 direction)
    {
        Direction = direction;
    }

    public void DestroyBullet()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        playermovement player = collision.GetComponent<playermovement>();
        GruntScript grunt = collision.GetComponent<GruntScript>();

        if (player != null)
        {
            player.Hit();
        }
        if (grunt != null)
        {
            grunt.Hit();
        }
        DestroyBullet();
    }

    
}
