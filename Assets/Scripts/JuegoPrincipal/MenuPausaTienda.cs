using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPausaTiendaController : MonoBehaviour
{
    [Header("Ventana / Panel de Pausa (Emergente)")]
    public GameObject panelPausa; // Arrastra tu Panel_Pausa aquí

    [Header("Escena por Defecto al Salir")]
    public string escenaMenuPorDefecto = "SeleccionNiveles";

    void Start()
    {
        if (panelPausa != null)
        {
            panelPausa.SetActive(false);
        }
        Time.timeScale = 1f;
    }

    // Abre la ventanita de pausa y congela el juego
    public void PausarJuego()
    {
        if (panelPausa != null)
        {
            panelPausa.SetActive(true);
            Time.timeScale = 0f;
            Debug.Log("Juego pausado con ventanita emergente.");
        }
    }

    // Cierra la ventanita de pausa y reanuda el juego
    public void ReanudarJuego()
    {
        if (panelPausa != null)
        {
            panelPausa.SetActive(false);
            Time.timeScale = 1f;
            Debug.Log("Juego reanudado.");
        }
    }

    // Reinicia el nivel actual desde cero
    public void ReiniciarNivel()
    {
        Time.timeScale = 1f;
        DatosJuego.ReiniciarDatosPartida();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Sale a la escena indicada (ej. "SeleccionNiveles" o "PantallaDeInicio")
    public void IrAlMenuPrincipal(string nombreEscenaMenu)
    {
        Time.timeScale = 1f;
        TutorialManager.esperandoRetornoCaldero = false;
        DatosJuego.ReiniciarDatosPartida();

        string destino = string.IsNullOrEmpty(nombreEscenaMenu)
            ? escenaMenuPorDefecto
            : nombreEscenaMenu;

        DatosJuego.escenaRetornoMinijuego = destino;
        MenuInicioManager.MarcarProgresoEscena(destino, false);
        SceneManager.LoadScene(destino);
    }

    // Cambia de escena hacia la Tienda
    public void IrALaTienda(string nombreEscenaTienda)
    {
        Debug.Log("Viajando a la tienda del juego... Con el Furro");
        SceneManager.LoadScene(nombreEscenaTienda);
    }
}