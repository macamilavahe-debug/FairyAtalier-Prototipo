using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SeleccionNivelesManager : MonoBehaviour
{
    [Header("Escenas")]
    public string escenaPantallaInicio = "PantallaDeInicio";
    public string escenaTutorialNivel1 = "TutorialNivel1";
    public string escenaNivel1 = "JuegoPrincipalNivel1";

    [Header("Botones de Días / Niveles")]
    public Button botonNivel1;
    public Button[] botonesNivelesBloqueados;

    [Header("Botones y Paneles Extra (Opcional)")]
    public Button botonVolverInicio;
    public Button botonOpciones;
    public GameObject panelOpciones;

    private const string ClaveTutorialNivel1Visto = "FairyAtelier_TutorialNivel1Visto";

    void Start()
    {
        if (panelOpciones != null)
            panelOpciones.SetActive(false);

        ConfigurarBotonesNiveles();

        if (botonNivel1 != null)
        {
            botonNivel1.onClick.RemoveAllListeners();
            botonNivel1.onClick.AddListener(IniciarNivel1);
        }

        if (botonVolverInicio != null)
        {
            botonVolverInicio.onClick.RemoveAllListeners();
            botonVolverInicio.onClick.AddListener(VolverAPantallaInicio);
        }

        if (botonOpciones != null)
        {
            botonOpciones.onClick.RemoveAllListeners();
            botonOpciones.onClick.AddListener(AlternarOpciones);
        }
    }

    void ConfigurarBotonesNiveles()
    {
        if (botonNivel1 != null)
            botonNivel1.interactable = true;

        if (botonesNivelesBloqueados != null)
        {
            foreach (Button btn in botonesNivelesBloqueados)
            {
                if (btn != null)
                    btn.interactable = false;
            }
        }
    }

    public void IniciarNivel1()
    {
        TutorialManager.esperandoRetornoCaldero = false;
        DatosJuego.inventarioInicializado = false;
        DatosJuego.partidaIniciada = false;
        DatosJuego.volviendoDelMinijuego = false;
        DatosJuego.volviendoDelCalderoEnTutorial = false;
        DatosJuego.pocionTerminadaConExito = false;

        bool yaVioTutorial = PlayerPrefs.GetInt(ClaveTutorialNivel1Visto, 0) == 1;

        if (!yaVioTutorial)
        {
            DatosJuego.escenaRetornoMinijuego = escenaTutorialNivel1;
            MenuInicioManager.MarcarProgresoEscena(escenaTutorialNivel1, false);
            SceneManager.LoadScene(escenaTutorialNivel1);
        }
        else
        {
            DatosJuego.escenaRetornoMinijuego = escenaNivel1;
            MenuInicioManager.MarcarProgresoEscena(escenaNivel1, false);
            SceneManager.LoadScene(escenaNivel1);
        }
    }

    public void VolverAPantallaInicio()
    {
        MenuInicioManager.MarcarProgresoEscena(SceneManager.GetActiveScene().name, false);
        SceneManager.LoadScene(escenaPantallaInicio);
    }

    public void AlternarOpciones()
    {
        if (panelOpciones != null)
            panelOpciones.SetActive(!panelOpciones.activeSelf);
    }

    public static void MarcarTutorialNivel1Completado()
    {
        PlayerPrefs.SetInt(ClaveTutorialNivel1Visto, 1);
        PlayerPrefs.Save();
    }
}