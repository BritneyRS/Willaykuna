using UnityEngine; // Importa el espacio de nombres de Unity, necesario para trabajar con GameObjects, Componentes, etc.
using System.Collections; // Importa el espacio de nombres para colecciones básicas, útil para corutinas (aunque aquí no se usa directamente).
using System.Collections.Generic; // Importa el espacio de nombres para listas y diccionarios genéricos (aquí tampoco se usa directamente).
using UnityEngine.SceneManagement; // Importa el espacio de nombres necesario para manejar escenas, cargar y cambiar entre ellas.

public class Menu : MonoBehaviour
{
    // Función que se llama cuando el usuario quiere empezar el juego
    public void Jugar()
    {
        // Carga la siguiente escena en el Build Settings
        // SceneManager.GetActiveScene().buildIndex obtiene el índice de la escena actual
        // +1 significa que se cargará la siguiente escena en la lista
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    // Función que se llama cuando el usuario quiere salir del juego
    public void Salir()
    {
        // Cierra la aplicación. Esto funciona al ejecutar el juego compilado,
        // en el editor de Unity no detendrá el juego
        Application.Quit();
    }
}
