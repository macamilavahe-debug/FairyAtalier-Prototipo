using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class NivelObjetivosManager : MonoBehaviour
{
    [Header("Configuración de Objetivos y Ritmo")]
    public int metaMonedas = 10;
    [Range(1, 3)]
    public int estrellasMinimasParaGanar = 2;
    public int totalClientesDelDia = 5;
    [Tooltip("Segundos de margen tras cerrar la ventana de objetivos antes de iniciar el cronómetro.")]
    public float segundosPreviosCronometro = 5f;

    [Header("Ventana Emergente de Objetivos (Inicio)")]
    public GameObject panelObjetivosInicio;
    public TextMeshProUGUI textoTituloObjetivos;
    public TextMeshProUGUI textoListaObjetivos;
    public Button botonComenzarNivel;

    [Header("Ventana de Resultado (Victoria / Derrota)")]
    public GameObject panelResultadoNivel;
    public TextMeshProUGUI textoTituloResultado;
    public TextMeshProUGUI textoDetalleResultado;
    public Image[] imagenesEstrellas; // Arrastra Estrella1, Estrella2, Estrella3
    public Sprite spriteEstrellaActiva; // Estrella amarilla
    public Sprite spriteEstrellaVacia;  // Estrella gris
    public Button botonContinuarResultado;
    public Button botonReintentarResultado;

    [Header("Conexión con Reloj")]
    public GameTimer gameTimer;

    [Header("Escenas")]
    public string escenaSeleccionNiveles = "SeleccionNiveles";

    private int monedasGanadasHoy = 0;
    private int clientesPerdidosHoy = 0;
    private int clientesAtendidosHoy = 0;
    private bool nivelTerminado = false;
    private bool cronometroActivo = false;
    private Coroutine rutinaInicioCronometro;

    public bool CronometroActivo => cronometroActivo;

    void Start()
    {
        cronometroActivo = false;

        // Recupera el progreso del día si venimos de recargar escena (ej. minijuego)
        if (DatosJuego.partidaIniciada)
        {
            monedasGanadasHoy = Mathf.Max(DatosJuego.monedasObjetivoGuardadas, DatosJuego.monedasGuardadas);
            clientesAtendidosHoy = DatosJuego.clientesAtendidosGuardados;
            clientesPerdidosHoy = DatosJuego.clientesPerdidosGuardados;
        }

        if (gameTimer == null)
            gameTimer = Object.FindFirstObjectByType<GameTimer>();

        if (panelResultadoNivel != null)
            panelResultadoNivel.SetActive(false);

        if (botonComenzarNivel != null)
        {
            botonComenzarNivel.onClick.RemoveAllListeners();
            botonComenzarNivel.onClick.AddListener(CerrarVentanaObjetivosYEmpezar);
        }

        if (botonContinuarResultado != null)
        {
            botonContinuarResultado.onClick.RemoveAllListeners();
            botonContinuarResultado.onClick.AddListener(SalirASeleccionNiveles);
        }

        if (botonReintentarResultado != null)
        {
            botonReintentarResultado.onClick.RemoveAllListeners();
            botonReintentarResultado.onClick.AddListener(ReintentarNivel);
        }

        bool volviendoDeMinijuego = DatosJuego.volviendoDelMinijuego || DatosJuego.partidaIniciada;
        if (!volviendoDeMinijuego)
        {
            MostrarVentanaObjetivos();
        }
        else
        {
            if (panelObjetivosInicio != null)
                panelObjetivosInicio.SetActive(false);

            ActivarCronometroAhora();
        }
    }

    void SincronizarDatosGuardados()
    {
        DatosJuego.partidaIniciada = true;
        DatosJuego.monedasObjetivoGuardadas = monedasGanadasHoy;
        DatosJuego.clientesAtendidosGuardados = clientesAtendidosHoy;
        DatosJuego.clientesPerdidosGuardados = clientesPerdidosHoy;
    }

    public void MostrarVentanaObjetivos()
    {
        if (panelObjetivosInicio == null) return;

        cronometroActivo = false;

        if (textoTituloObjetivos != null)
            textoTituloObjetivos.text = "Objetivos";

        if (textoListaObjetivos != null)
        {
            textoListaObjetivos.text =
                $"- Gana {metaMonedas} monedas\n" +
                $"- Consigue {estrellasMinimasParaGanar} estrellas";
        }

        panelObjetivosInicio.SetActive(true);
        Time.timeScale = 0f;
    }

    public void CerrarVentanaObjetivosYEmpezar()
    {
        if (panelObjetivosInicio != null)
            panelObjetivosInicio.SetActive(false);

        Time.timeScale = 1f;
        cronometroActivo = false;

        if (rutinaInicioCronometro != null)
            StopCoroutine(rutinaInicioCronometro);

        rutinaInicioCronometro = StartCoroutine(EsperarYActivarCronometro());
    }

    IEnumerator EsperarYActivarCronometro()
    {
        yield return new WaitForSeconds(segundosPreviosCronometro);
        ActivarCronometroAhora();
    }

    void ActivarCronometroAhora()
    {
        if (nivelTerminado) return;

        cronometroActivo = true;
        if (gameTimer == null)
            gameTimer = Object.FindFirstObjectByType<GameTimer>();

        if (gameTimer != null)
            gameTimer.IniciarCronometro();
    }

    public void RegistrarMonedasGanadas(int cantidad)
    {
        if (nivelTerminado) return;
        monedasGanadasHoy += cantidad;
        SincronizarDatosGuardados();
    }

    public void RegistrarClienteAtendido()
    {
        if (nivelTerminado) return;
        clientesAtendidosHoy++;
        SincronizarDatosGuardados();

        if (clientesAtendidosHoy + clientesPerdidosHoy >= totalClientesDelDia)
        {
            EvaluarResultadosNivel("¡Atendiste a todos los clientes del día!");
        }
    }

    public void RegistrarClientePerdido()
    {
        if (nivelTerminado) return;
        clientesPerdidosHoy++;
        SincronizarDatosGuardados();

        if (clientesPerdidosHoy >= totalClientesDelDia)
        {
            FinalizarNivel(false, "¡Perdiste a todos los clientes del día!");
            return;
        }

        if (clientesAtendidosHoy + clientesPerdidosHoy >= totalClientesDelDia)
        {
            EvaluarResultadosNivel("¡Terminó el turno de clientes del día!");
        }
    }

    public void NotificarSinIngredientes()
    {
        if (nivelTerminado) return;
        FinalizarNivel(false, "¡Te quedaste sin ingredientes para preparar pociones!");
    }

    public void EvaluarFinDeTiempo()
    {
        if (nivelTerminado) return;
        EvaluarResultadosNivel("¡Se acabó el tiempo del día!");
    }

    public void EvaluarResultadosNivel(string encabezado)
    {
        if (nivelTerminado) return;

        if (DatosJuego.partidaIniciada && monedasGanadasHoy < DatosJuego.monedasGuardadas)
        {
            monedasGanadasHoy = DatosJuego.monedasGuardadas;
        }

        int estrellas = CalcularEstrellasObtenidas();
        bool cumplioMonedas = monedasGanadasHoy >= metaMonedas;
        bool cumplioEstrellas = estrellas >= estrellasMinimasParaGanar;

        if (cumplioMonedas && cumplioEstrellas)
        {
            FinalizarNivel(true, $"{encabezado} ¡Completaste las metas!");
        }
        else
        {
            string razon = $"{encabezado}\n";
            if (!cumplioMonedas)
                razon += $"- Te faltaron monedas ({monedasGanadasHoy}/{metaMonedas})\n";
            if (!cumplioEstrellas)
                razon += $"- Obtuviste {estrellas} de {estrellasMinimasParaGanar} estrellas necesarias";

            FinalizarNivel(false, razon);
        }
    }

    public int CalcularEstrellasObtenidas()
    {
        if (clientesPerdidosHoy >= totalClientesDelDia) return 0;
        if (clientesPerdidosHoy >= 3) return 1;
        if (clientesPerdidosHoy >= 1) return 2;
        return 3;
    }

    void FinalizarNivel(bool victoria, string mensajeExtra)
    {
        nivelTerminado = true;
        cronometroActivo = false;

        if (gameTimer != null)
            gameTimer.DetenerCronometro();

        Time.timeScale = 0f;

        int estrellas = CalcularEstrellasObtenidas();

        if (imagenesEstrellas != null)
        {
            for (int i = 0; i < imagenesEstrellas.Length; i++)
            {
                if (imagenesEstrellas[i] != null)
                {
                    bool ganada = i < estrellas;
                    if (ganada && spriteEstrellaActiva != null)
                        imagenesEstrellas[i].sprite = spriteEstrellaActiva;
                    else if (!ganada && spriteEstrellaVacia != null)
                        imagenesEstrellas[i].sprite = spriteEstrellaVacia;
                }
            }
        }

        if (panelResultadoNivel != null)
            panelResultadoNivel.SetActive(true);

        if (textoTituloResultado != null)
            textoTituloResultado.text = victoria ? "COMPLETADO" : "NO COMPLETADO";

        if (textoDetalleResultado != null)
        {
            textoDetalleResultado.text =
                $"{mensajeExtra}\n" +
                $"Monedas: {monedasGanadasHoy}/{metaMonedas} | Estrellas: {estrellas}/3";
        }

        if (botonContinuarResultado != null)
            botonContinuarResultado.gameObject.SetActive(victoria);

        if (botonReintentarResultado != null)
            botonReintentarResultado.gameObject.SetActive(!victoria);

        if (victoria)
        {
            MenuInicioManager.MarcarProgresoEscena(escenaSeleccionNiveles, true);
        }
    }

    public void SalirASeleccionNiveles()
    {
        Time.timeScale = 1f;
        DatosJuego.ReiniciarDatosPartida();
        MiniJuegoRatonesManager.ReiniciarEstadoEvento();
        SceneManager.LoadScene(escenaSeleccionNiveles);
    }

    public void ReintentarNivel()
    {
        Time.timeScale = 1f;
        DatosJuego.ReiniciarDatosPartida();
        MiniJuegoRatonesManager.ReiniciarEstadoEvento();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}