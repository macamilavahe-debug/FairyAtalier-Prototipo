using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    public static bool esperandoRetornoCaldero = false;

    public enum PersonajeHablante
    {
        Ben,
        Petunia
    }

    public enum TipoPasoTutorial
    {
        SoloDialogo,
        AbrirGrimonio,
        RevisarPedidoCliente,
        EcharIngredientesEnCaldero,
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
    public GameObject retratoPetunia;
    public GameObject personajeBenEnEscena;

    [Header("Pedido de Ben y Tarjeta Grande")]
    [Tooltip("Slot o nota del pedido que aparecerá cuando Ben pida revisarlo (ej. Slot_Pedido1).")]
    public GameObject pedidoBenEnEscena;
    [Tooltip("Panel o tarjeta grande que se abre al picar el pedido (ej. Panel_Pedidos).")]
    public GameObject tarjetaPedidoGrande;
    [Tooltip("Texto opcional dentro de la tarjeta grande para mostrar el pedido de Ben.")]
    public TextMeshProUGUI textoPedidoGrande;
    public string nombrePocionPedida = "Poción de Fuerza de Bellota";

    [Header("Referencias de la Escena")]
    public PotionRecipeManager recipeManager;
    public MiniJuegoRatonesManager ratonesManager;
    public GameObject panelGrimonio;
    public GameObject pocionTerminadaParaEntregar;
    [Tooltip("Objeto de la zona de entrega en la escena (para detectar entrega directa en tutorial).")]
    public Transform zonaEntregaPedidos;
    [Tooltip("Sprite de respaldo por si al volver del caldero Pocion_Arrastrable aparece sin sprite.")]
    public Sprite spritePocionTutorial;

    [Header("Configuración de Prueba")]
    [Tooltip("Cantidad mínima de ingredientes a echar en el caldero para avanzar en el tutorial.")]
    public int ingredientesMinimosPrueba = 2;
    [Tooltip("Distancia máxima a la zona de entrega para dar por entregada la poción al soltar el clic.")]
    public float distanciaEntregaTutorial = 1.8f;
    [Tooltip("Segundos de espera al entrar al paso de ratones para leer el mensaje antes de iniciar.")]
    public float segundosEsperaRatones = 2.5f;

    [Header("Guion del Tutorial")]
    public List<PasoTutorial> pasos = new List<PasoTutorial>();

    [Header("Escena Siguiente")]
    public string escenaNivel1 = "JuegoPrincipalNivel1";

    private int indicePasoActual = 0;
    private bool esperandoAccionJugador = false;
    private bool mostrandoAvisoError = false;
    private bool ratonesYaLanzadosEnTutorial = false;
    private bool grimonioAbiertoEnTutorial = false;
    private bool pedidoRevisadoEnTutorial = false;
    private bool pocionListaParaEntregarEnTutorial = false;
    private float temporizadorRatones = 0f;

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

        if (pedidoBenEnEscena != null)
            pedidoBenEnEscena.SetActive(false);

        if (tarjetaPedidoGrande != null)
            tarjetaPedidoGrande.SetActive(false);

        bool regresoDelCaldero = esperandoRetornoCaldero ||
                                 DatosJuego.volviendoDelCalderoEnTutorial ||
                                 (DatosJuego.volviendoDelMinijuego && DatosJuego.pocionTerminadaConExito);

        if (regresoDelCaldero)
        {
            esperandoRetornoCaldero = false;
            DatosJuego.volviendoDelCalderoEnTutorial = false;
            DatosJuego.volviendoDelMinijuego = false;
            DatosJuego.pocionTerminadaConExito = false;

            if (pedidoBenEnEscena != null)
                pedidoBenEnEscena.SetActive(true);

            pocionListaParaEntregarEnTutorial = false;
            BuscarYMostrarPaso(TipoPasoTutorial.EntregarPocionABen);
            Invoke(nameof(ActivarPocionTutorial), 0.1f);
            return;
        }

        if (pocionTerminadaParaEntregar != null)
            pocionTerminadaParaEntregar.SetActive(false);

        if (pasos.Count > 0)
        {
            MostrarPaso(0);
        }
    }

    void ActivarPocionTutorial()
    {
        if (pocionTerminadaParaEntregar == null) return;

        pocionTerminadaParaEntregar.SetActive(true);
        pocionListaParaEntregarEnTutorial = true;

        SpriteRenderer sr = pocionTerminadaParaEntregar.GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite == null && spritePocionTutorial != null)
        {
            sr.sprite = spritePocionTutorial;
        }

        Image img = pocionTerminadaParaEntregar.GetComponent<Image>();
        if (img != null && img.sprite == null && spritePocionTutorial != null)
        {
            img.sprite = spritePocionTutorial;
        }

        MonoBehaviour[] componentes = pocionTerminadaParaEntregar.GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour comp in componentes)
        {
            if (comp == null) continue;
            var tipo = comp.GetType();
            if (tipo.Name.Contains("Pocion") || tipo.Name.Contains("Arrastrable"))
            {
                FieldInfo campoNombre = tipo.GetField("nombrePocionActual",
                    BindingFlags.Instance |
                    BindingFlags.Public |
                    BindingFlags.NonPublic);

                if (campoNombre != null)
                {
                    string valorActual = campoNombre.GetValue(comp) as string;
                    if (string.IsNullOrEmpty(valorActual))
                    {
                        campoNombre.SetValue(comp, nombrePocionPedida);
                    }
                }
            }
        }
    }

    void Update()
    {
        if (mostrandoAvisoError || !esperandoAccionJugador || indicePasoActual >= pasos.Count)
            return;

        PasoTutorial paso = pasos[indicePasoActual];

        switch (paso.condicionAvance)
        {
            case TipoPasoTutorial.AbrirGrimonio:
                if ((panelGrimonio != null && panelGrimonio.activeInHierarchy) || grimonioAbiertoEnTutorial)
                {
                    esperandoAccionJugador = false;
                    AvanzarAlSiguientePaso();
                }
                break;

            case TipoPasoTutorial.RevisarPedidoCliente:
                if (pedidoRevisadoEnTutorial)
                {
                    esperandoAccionJugador = false;
                    AvanzarAlSiguientePaso();
                }
                break;

            case TipoPasoTutorial.EcharIngredientesEnCaldero:
                if (recipeManager != null && recipeManager.ingredientesEnCaldero.Count >= ingredientesMinimosPrueba)
                {
                    esperandoAccionJugador = false;
                    AvanzarAlSiguientePaso();
                }
                break;

            case TipoPasoTutorial.EntregarPocionABen:
                if (pocionListaParaEntregarEnTutorial && pocionTerminadaParaEntregar != null)
                {
                    if (!pocionTerminadaParaEntregar.activeInHierarchy)
                    {
                        pocionListaParaEntregarEnTutorial = false;
                        esperandoAccionJugador = false;
                        AvanzarAlSiguientePaso();
                    }
                    else if (Input.GetMouseButtonUp(0) && zonaEntregaPedidos != null)
                    {
                        float dist = Vector2.Distance(pocionTerminadaParaEntregar.transform.position, zonaEntregaPedidos.position);
                        if (dist <= distanciaEntregaTutorial)
                        {
                            pocionListaParaEntregarEnTutorial = false;
                            pocionTerminadaParaEntregar.SetActive(false);
                            esperandoAccionJugador = false;
                            AvanzarAlSiguientePaso();
                        }
                    }
                }
                break;

            case TipoPasoTutorial.EspantarRatonesPrueba:
                if (!ratonesYaLanzadosEnTutorial && ratonesManager != null)
                {
                    temporizadorRatones += Time.deltaTime;
                    if (temporizadorRatones >= segundosEsperaRatones)
                    {
                        ratonesYaLanzadosEnTutorial = true;
                        ratonesManager.IniciarMiniJuegoRatones();
                    }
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

        if (paso.condicionAvance == TipoPasoTutorial.RevisarPedidoCliente && pedidoBenEnEscena != null)
        {
            pedidoBenEnEscena.SetActive(true);
        }

        if (paso.condicionAvance == TipoPasoTutorial.IrAMezclarEnCaldero)
        {
            esperandoRetornoCaldero = true;
            DatosJuego.volviendoDelCalderoEnTutorial = true;
        }

        if (paso.condicionAvance == TipoPasoTutorial.EspantarRatonesPrueba)
        {
            ratonesYaLanzadosEnTutorial = false;
            temporizadorRatones = 0f;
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
        if (retratoPetunia != null) retratoPetunia.SetActive(hablante == PersonajeHablante.Petunia);

        if (textoNombrePersonaje != null)
        {
            textoNombrePersonaje.text = hablante == PersonajeHablante.Petunia ? "Petunia" : "Ben";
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

    public void MarcarGrimonioAbierto()
    {
        grimonioAbiertoEnTutorial = true;
    }

    public void AbrirYRevisarPedidoBen()
    {
        if (tarjetaPedidoGrande != null)
            tarjetaPedidoGrande.SetActive(true);

        if (textoPedidoGrande != null)
            textoPedidoGrande.text = "Pedido de Ben:\n" + nombrePocionPedida;

        pedidoRevisadoEnTutorial = true;
    }

    public void MarcarPedidoRevisado()
    {
        pedidoRevisadoEnTutorial = true;
    }

    public void NotificarPocionEntregadaABen(string nombrePocionEntregada = "")
    {
        if (indicePasoActual < pasos.Count &&
            pasos[indicePasoActual].condicionAvance == TipoPasoTutorial.EntregarPocionABen)
        {
            if (!string.IsNullOrEmpty(nombrePocionEntregada) &&
                !string.IsNullOrEmpty(nombrePocionPedida) &&
                nombrePocionEntregada.Trim().ToLower() != nombrePocionPedida.Trim().ToLower())
            {
                MostrarAdvertenciaError(PersonajeHablante.Ben,
                    "¡Esa no es la " + nombrePocionPedida + " que te pedí! Revisa tu pedido y prepárala bien.");
                return;
            }

            pocionListaParaEntregarEnTutorial = false;

            if (pocionTerminadaParaEntregar != null)
                pocionTerminadaParaEntregar.SetActive(false);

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
        SeleccionNivelesManager.MarcarTutorialNivel1Completado();
        MenuInicioManager.MarcarProgresoEscena(escenaNivel1, false);

        esperandoRetornoCaldero = false;
        DatosJuego.escenaRetornoMinijuego = escenaNivel1;
        DatosJuego.inventarioInicializado = false;
        DatosJuego.partidaIniciada = false;
        DatosJuego.volviendoDelMinijuego = false;
        DatosJuego.volviendoDelCalderoEnTutorial = false;

        SceneManager.LoadScene(escenaNivel1);
    }
}