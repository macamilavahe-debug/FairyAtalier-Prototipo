using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPausaTiendaController : MonoBehaviour
{
    [Header("Ventana / Panel de Pausa (Emergente)")]
    public GameObject panelPausa; // Arrastra tu Panel_Pausa aquí

    void Start()
    {
        // Aseguramos que la pausa inicie oculta y el tiempo corra con normalidad
        if (panelPausa != null)
        {
            panelPausa.SetActive(false);
        }
        Time.timeScale = 1f;
    }

    //  Abre la ventanita de pausa y congela el juego
    public void PausarJuego()
    {
        if (panelPausa != null)
        {
            panelPausa.SetActive(true);
            Time.timeScale = 0f; // Pausa cronómetros, paciencia y físicas
            Debug.Log("Juego pausado con ventanita emergente.");
        }
    }

    //Cierra la ventanita de pausa y reanuda el juego
    public void ReanudarJuego()
    {
        if (panelPausa != null)
        {
            panelPausa.SetActive(false);
            Time.timeScale = 1f; // Restaura el tiempo normal
            Debug.Log("Juego reanudado.");
        }
    }

    // Reinicia el nivel actual
    public void ReiniciarNivel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Sale al menú principal
    public void IrAlMenuPrincipal(string nombreEscenaMenu)
    {
        Time.timeScale = 1f; // Por si la pausa dejó el tiempo en 0
        DatosJuego.ReiniciarDatosPartida();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Cambia de escena hacia la Tienda (el tiempo sigue corriendo antes de cambiar)
    public void IrALaTienda(string nombreEscenaTienda)
    {
        Debug.Log("Viajando a la tienda del juego...COn el Furro");
        SceneManager.LoadScene(nombreEscenaTienda);
    }
}