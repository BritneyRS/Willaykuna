using UnityEngine;

// Este script controla el comportamiento de un enemigo tipo "Grunt".
// El enemigo detecta al jugador, cambia su orientación según su posición,
// y dispara proyectiles (balas) cuando el jugador está dentro de cierto rango.
public class GruntScript : MonoBehaviour
{
    // Referencia al jugador (asignar en el inspector)
    public GameObject player;

    // Prefab de la bala que disparará el enemigo
    public GameObject bulletPrefab;

    // Distancia máxima desde la cual el enemigo puede atacar
    public float attackRange = 1.0f;     

    // Tiempo mínimo entre disparos (controla la cadencia de fuego)
    public float fireCooldown = 0.25f;   

    // Guarda el momento del último disparo (para controlar el cooldown)
    private float lastShoot;

    // Vida del enemigo (cuántos golpes puede recibir antes de morir)
    private int Health = 3;

    // Se llama una vez por frame
    void Update()
    {
        // Si no hay jugador asignado, no hacer nada
        if (player == null) return;

        // Calcula el vector desde el enemigo hacia el jugador
        Vector3 direction = player.transform.position - transform.position;

        // Cambia la escala local del sprite para que "mire" hacia el jugador.
        // Esto invierte el sprite según la dirección del jugador.
        if (direction.x < 0.0f) {
            // Si el jugador está a la izquierda, el sprite mira a la derecha
            transform.localScale = new Vector3(0.3f, 0.3f, 1.0f);
        } else {
            // Si el jugador está a la derecha, el sprite mira a la izquierda
            transform.localScale = new Vector3(-0.3f, 0.3f, 1.0f);
        }

        // Calcula la distancia horizontal entre el enemigo y el jugador
        float distance = Mathf.Abs(player.transform.position.x - transform.position.x);

        // Si el jugador está dentro del rango de ataque y ha pasado el tiempo de enfriamiento...
        if (distance < attackRange && Time.time > lastShoot + fireCooldown)
        {
            // ... entonces dispara
            Shoot();
            // Guarda el tiempo actual para el siguiente disparo
            lastShoot = Time.time;
        }
    }

    // Método que instancia y dispara una bala hacia el jugador
    private void Shoot()
    {
        // Calcula la dirección normalizada (unitaria) hacia el jugador
        Vector2 dir = (player.transform.position - transform.position);
        dir.Normalize();

        // Crea una instancia de la bala ligeramente frente al enemigo (0.2 unidades en la dirección del disparo)
        GameObject bullet = Instantiate(
            bulletPrefab,
            (Vector2)transform.position + dir * 0.2f,
            Quaternion.identity
        );

        // Asigna la dirección a la bala (usa el script 'bulletscript' que debe controlar su movimiento)
        bullet.GetComponent<bulletscript>().SetDirection(dir);  
    }

    // Método llamado cuando el enemigo recibe daño
    public void Hit()
    {
        // Resta 1 punto de vida
        Health = Health - 1;

        // Si la vida llega a 0, destruye el objeto (enemigo muere)
        if (Health == 0)
        {
            Destroy(gameObject);
        }
    }
}
