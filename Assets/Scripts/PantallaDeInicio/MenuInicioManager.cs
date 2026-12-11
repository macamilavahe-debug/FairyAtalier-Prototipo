using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuInicioManager : MonoBehaviour
{
    [Header("Escenas")]
    public string escenaSeleccionNiveles = "SeleccionNiveles";
    public string escenaTutorialNivel1 = "TutorialNivel1";
    public string escenaNivel1 = "JuegoPrincipalNivel1";

    [Header("UI Opcional")]
    public GameObject panelOpciones;
    public Button botonContinuar;

    private const string ClavePartidaGuardada = "FairyAtelier_PartidaGuardada";
    private const string ClaveNivel1Completado = "FairyAtelier_Nivel1Completado";
    private const string ClaveTutorialNivel1Visto = "FairyAtelier_TutorialNivel1Visto";
    private const string ClaveUltimaEscena = "FairyAtelier_UltimaEscena";

    void Start()
    {
        if (panelOpciones != null)
            panelOpciones.SetActive(false);

        if (botonContinuar != null)
        {
            bool hayPartida = PlayerPrefs.GetInt(ClavePartidaGuardada, 0) == 1;
            botonContinuar.interactable = hayPartida;
        }
    }

    public void NuevaPartida()
    {
        TutorialManager.esperandoRetornoCaldero = false;
        DatosJuego.inventarioInicializado = false;
        DatosJuego.partidaIniciada = false;
        DatosJuego.volviendoDelMinijuego = false;
        DatosJuego.volviendoDelCalderoEnTutorial = false;
        DatosJuego.pocionTerminadaConExito = false;
        DatosJuego.escenaRetornoMinijuego = escenaTutorialNivel1;

        PlayerPrefs.SetInt(ClavePartidaGuardada, 1);
        PlayerPrefs.SetInt(ClaveNivel1Completado, 0);
        PlayerPrefs.SetInt(ClaveTutorialNivel1Visto, 0);
        PlayerPrefs.SetString(ClaveUltimaEscena, escenaSeleccionNiveles);
        PlayerPrefs.Save();

        SceneManager.LoadScene(escenaSeleccionNiveles);
    }

    public void ContinuarPartida()
    {
        string ultimaEscena = PlayerPrefs.GetString(ClaveUltimaEscena, escenaSeleccionNiveles);

        if (string.IsNullOrEmpty(ultimaEscena) || ultimaEscena == "PantallaDeInicio" || ultimaEscena == "MinijuegoCaldero")
        {
            ultimaEscena = escenaSeleccionNiveles;
        }

        DatosJuego.escenaRetornoMinijuego = ultimaEscena == escenaTutorialNivel1 ? escenaTutorialNivel1 : escenaNivel1;
        SceneManager.LoadScene(ultimaEscena);
    }

    public void AbrirOpciones()
    {
        if (panelOpciones != null)
            panelOpciones.SetActive(true);
    }

    public void CerrarOpciones()
    {
        if (panelOpciones != null)
            panelOpciones.SetActive(false);
    }

    public static void MarcarProgresoEscena(string nombreEscena, bool nivel1Completado = false)
    {
        PlayerPrefs.SetInt(ClavePartidaGuardada, 1);
        PlayerPrefs.SetString(ClaveUltimaEscena, nombreEscena);
        if (nivel1Completado)
        {
            PlayerPrefs.SetInt(ClaveNivel1Completado, 1);
        }
        PlayerPrefs.Save();
    }
}