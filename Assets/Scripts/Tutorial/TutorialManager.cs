using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    public enum PersonajeHablante
    {
        Ben,
        Hada
    }

    public enum TipoPasoTutorial
    {
        SoloDialogo,
        EcharDosIngredientesEnCaldero,
        IrAMezclarEnCaldero,
        EntregarPocionABen,
        EspantarRatonesPrueba,
        FinalizarTutorial
    }

    [System.Serializable]
    public class PasoTutorial
    {
        public PersonajeHablante hablante;
        [TextArea(2, 4)]
        public string mensaje;
        public TipoPasoTutorial condicionAvance = TipoPasoTutorial.SoloDialogo;
    }

    [Header("UI de Diálogo")]
    public GameObject panelDialogo;
    public TextMeshProUGUI textoNombrePersonaje;
    public TextMeshProUGUI textoDialogo;
    public Button botonSiguiente;

    [Header("Retratos de Personajes")]
    public GameObject retratoBen;
    public GameObject retratoHada;
    public GameObject personajeBenEnEscena;

    [Header("Referencias de la Escena")]
    public PotionRecipeManager recipeManager;
    public MiniJuegoRatonesManager ratonesManager;
    public GameObject pocionTerminadaParaEntregar;

    [Header("Guion del Tutorial")]
    public List<PasoTutorial> pasos = new List<PasoTutorial>();

    [Header("Escena Siguiente")]
    public string escenaNivel1 = "JuegoPrincipal";

    private int indicePasoActual = 0;
    private bool esperandoAccionJugador = false;
    private bool mostrandoAvisoError = false;
    private bool ratonesYaLanzadosEnTutorial = false;

    void Start()
    {
        if (recipeManager == null)
            recipeManager = Object.FindFirstObjectByType<PotionRecipeManager>();

        if (ratonesManager == null)
            ratonesManager = Object.FindFirstObjectByType<MiniJuegoRatonesManager>();

        DatosJuego.escenaRetornoMinijuego = SceneManager.GetActiveScene().name;

        if (botonSiguiente != null)
        {
            botonSiguiente.onClick.RemoveAllListeners();
            botonSiguiente.onClick.AddListener(AlPresionarSiguiente);
        }

        if (DatosJuego.volviendoDelCalderoEnTutorial && DatosJuego.pocionTerminadaConExito)
        {
            DatosJuego.volviendoDelCalderoEnTutorial = false;
            if (pocionTerminadaParaEntregar != null)
                pocionTerminadaParaEntregar.SetActive(true);

            BuscarYMostrarPaso(TipoPasoTutorial.EntregarPocionABen);
            return;
        }

        if (pocionTerminadaParaEntregar != null)
            pocionTerminadaParaEntregar.SetActive(false);

        if (pasos.Count > 0)
        {
            MostrarPaso(0);
        }
    }

    void Update()
    {
        if (mostrandoAvisoError || !esperandoAccionJugador || indicePasoActual >= pasos.Count)
            return;

        PasoTutorial paso = pasos[indicePasoActual];

        switch (paso.condicionAvance)
        {
            case TipoPasoTutorial.EcharDosIngredientesEnCaldero:
                if (recipeManager != null && recipeManager.ingredientesEnCaldero.Count >= 2)
                {
                    esperandoAccionJugador = false;
                    AvanzarAlSiguientePaso();
                }
                break;

            case TipoPasoTutorial.EspantarRatonesPrueba:
                if (!ratonesYaLanzadosEnTutorial && ratonesManager != null)
                {
                    ratonesYaLanzadosEnTutorial = true;
                    ratonesManager.IniciarMiniJuegoRatones();
                }
                else if (ratonesYaLanzadosEnTutorial && ratonesManager != null &&
                         ratonesManager.contenedorMiniJuego != null &&
                         !ratonesManager.contenedorMiniJuego.activeSelf)
                {
                    esperandoAccionJugador = false;
                    AvanzarAlSiguientePaso();
                }
                break;
        }
    }

    public void MostrarPaso(int indice)
    {
        if (indice < 0 || indice >= pasos.Count) return;

        indicePasoActual = indice;
        mostrandoAvisoError = false;
        PasoTutorial paso = pasos[indicePasoActual];

        if (panelDialogo != null)
            panelDialogo.SetActive(true);

        ActualizarRetrato(paso.hablante);

        if (textoDialogo != null)
            textoDialogo.text = paso.mensaje;

        if (paso.hablante == PersonajeHablante.Ben && personajeBenEnEscena != null)
            personajeBenEnEscena.SetActive(true);

        if (paso.condicionAvance == TipoPasoTutorial.IrAMezclarEnCaldero)
        {
            DatosJuego.volviendoDelCalderoEnTutorial = true;
        }

        esperandoAccionJugador = paso.condicionAvance != TipoPasoTutorial.SoloDialogo &&
                                 paso.condicionAvance != TipoPasoTutorial.FinalizarTutorial;

        if (botonSiguiente != null)
        {
            botonSiguiente.gameObject.SetActive(!esperandoAccionJugador);
        }
    }

    void ActualizarRetrato(PersonajeHablante hablante)
    {
        if (retratoBen != null) retratoBen.SetActive(hablante == PersonajeHablante.Ben);
        if (retratoHada != null) retratoHada.SetActive(hablante == PersonajeHablante.Hada);

        if (textoNombrePersonaje != null)
        {
            textoNombrePersonaje.text = hablante.ToString();
        }
    }

    public void AlPresionarSiguiente()
    {
        if (mostrandoAvisoError)
        {
            MostrarPaso(indicePasoActual);
            return;
        }

        if (indicePasoActual < pasos.Count &&
            pasos[indicePasoActual].condicionAvance == TipoPasoTutorial.FinalizarTutorial)
        {
            IrAlNivel1();
            return;
        }

        AvanzarAlSiguientePaso();
    }

    public void AvanzarAlSiguientePaso()
    {
        if (indicePasoActual + 1 < pasos.Count)
        {
            MostrarPaso(indicePasoActual + 1);
        }
    }

    public void NotificarPocionEntregadaABen()
    {
        if (indicePasoActual < pasos.Count &&
            pasos[indicePasoActual].condicionAvance == TipoPasoTutorial.EntregarPocionABen)
        {
            esperandoAccionJugador = false;
            AvanzarAlSiguientePaso();
        }
    }

    public void MostrarAdvertenciaError(PersonajeHablante hablante, string mensajeError)
    {
        mostrandoAvisoError = true;
        if (panelDialogo != null) panelDialogo.SetActive(true);
        ActualizarRetrato(hablante);

        if (textoDialogo != null)
            textoDialogo.text = mensajeError;

        if (botonSiguiente != null)
            botonSiguiente.gameObject.SetActive(true);
    }

    void BuscarYMostrarPaso(TipoPasoTutorial tipoBuscado)
    {
        for (int i = 0; i < pasos.Count; i++)
        {
            if (pasos[i].condicionAvance == tipoBuscado)
            {
                MostrarPaso(i);
                return;
            }
        }
    }

    public void IrAlNivel1()
    {
        DatosJuego.escenaRetornoMinijuego = escenaNivel1;
        DatosJuego.inventarioInicializado = false;
        DatosJuego.partidaIniciada = false;
        DatosJuego.volviendoDelMinijuego = false;
        DatosJuego.volviendoDelCalderoEnTutorial = false;

        SceneManager.LoadScene(escenaNivel1);
    }
}