using UnityEngine; // Importa el espacio de nombres de Unity, necesario para trabajar con GameObjects, Transform, etc.

public class CameraScript : MonoBehaviour
{
    public GameObject player; // Referencia al jugador, que será asignada desde el Inspector en Unity

    // Update se llama una vez por frame
    void Update()
    {
        // Creamos una variable para almacenar la posición actual de la cámara
        Vector3 position = transform.position;

        // Actualizamos solo la posición en X de la cámara para que siga al jugador
        position.x = player.transform.position.x;

        // Aplicamos la nueva posición a la cámara
        transform.position = position;
    }
}
