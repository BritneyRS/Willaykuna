using UnityEngine;

public class GruntScript : MonoBehaviour
{
    public GameObject player;
    public GameObject bulletPrefab;

    public float attackRange = 1.0f;     // antes 1.0f en tu if
    public float fireCooldown = 0.25f;   // antes 0.25f en tu if
    private float lastShoot;
    private int Health = 3;

    void Update()
    {
        if (player == null) return;

        Vector3 direction = player.transform.position - transform.position;

        if (direction.x < 0.0f) {
            transform.localScale = new Vector3(0.3f, 0.3f, 1.0f);   // derecha (según tu comentario)
        } else {
            transform.localScale = new Vector3(-0.3f, 0.3f, 1.0f);  // izquierda
        }

        float distance = Mathf.Abs(player.transform.position.x - transform.position.x);

        if (distance < attackRange && Time.time > lastShoot + fireCooldown)
        {
            Shoot();
            lastShoot = Time.time;
        }
    }

    private void Shoot()
    {
        Vector2 dir = (player.transform.position - transform.position);
        dir.Normalize();

        GameObject bullet = Instantiate(
            bulletPrefab,
            (Vector2)transform.position + dir * 0.2f,
            Quaternion.identity
        );

        bullet.GetComponent<bulletscript>().SetDirection(dir);  
    }

    public void Hit()
    {
        Health = Health - 1;
        if (Health == 0)
        {
            Destroy(gameObject);
        }
    }

    

}

