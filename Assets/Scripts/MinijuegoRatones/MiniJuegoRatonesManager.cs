using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniJuegoRatonesManager : MonoBehaviour
{
    public static bool eventoRatonesYaDisparadoEnPartida = false;

    [Header("Ventana / Contenedor del Minijuego")]
    [Tooltip("Arrastra aquí el GameObject padre MiniJuegoRatones")]
    public GameObject contenedorMiniJuego;

    [Header("Referencias del Juego")]
    public GameTimer gameTimer;
    public PotionRecipeManager recipeManager;

    [Header("Orillas / Recorrido en X")]
    public Transform orillaIzquierda;
    public Transform orillaDerecha;
    [Tooltip("Si no asignas orillas, usa estos valores en X de respaldo.")]
    public float xIzquierdaRespaldo = -4.5f;
    public float xDerechaRespaldo = 4.5f;

    [Header("Ratoncitos")]
    public List<RatonCorredor> ratonesDisponibles = new List<RatonCorredor>();
    [Range(5f, 7f)]
    public float duracionEventoSegundos = 6f;
    public float intervaloAparicion = 1.1f;
    public float velocidadRaton = 4.2f;

    [Header("Tiempo de Activación (1:30 = 90s restantes)")]
    public float segundosRestantesParaActivar = 90f;

    [Header("Penalización")]
    public string ingredienteAPenalizar = "Bellotas";
    public int cantidadAPerder = 2;

    private bool eventoActivo = false;
    private bool huboEscapeSinAtrapar = false;
    private int ratonesEnPantalla = 0;
    private RatonCorredor ultimoRatonLanzado;
    private Coroutine rutinaEventoActual;

    void Start()
    {
        if (gameTimer == null)
        {
            gameTimer = Object.FindFirstObjectByType<GameTimer>();
        }

        if (recipeManager == null)
        {
            recipeManager = Object.FindFirstObjectByType<PotionRecipeManager>();
        }

        OcultarTodo();
    }

    void Update()
    {
        if (eventoRatonesYaDisparadoEnPartida || eventoActivo || gameTimer == null) return;

        // En GameTimer el tiempo baja desde 180s hacia 0s; 01:30 equivale a 90 segundos restantes
        if (gameTimer.tiempoRestante <= segundosRestantesParaActivar && gameTimer.tiempoRestante > 0f)
        {
            eventoRatonesYaDisparadoEnPartida = true;
            IniciarMiniJuegoRatones();
        }
    }

    public void IniciarMiniJuegoRatones()
    {
        if (eventoActivo) return;

        eventoRatonesYaDisparadoEnPartida = true;
        eventoActivo = true;
        huboEscapeSinAtrapar = false;
        ratonesEnPantalla = 0;
        ultimoRatonLanzado = null;

        if (contenedorMiniJuego != null)
        {
            contenedorMiniJuego.SetActive(true);
        }

        Debug.Log("[MiniJuegoRatones] ¡Comienza el evento de ratones! Atrápalos antes de que escapen.");

        if (rutinaEventoActual != null)
        {
            StopCoroutine(rutinaEventoActual);
        }

        rutinaEventoActual = StartCoroutine(RutinaEventoRatones());
    }

    private IEnumerator RutinaEventoRatones()
    {
        float tiempoTranscurrido = 0f;
        float tiempoParaSiguienteRaton = 0f;

        while (tiempoTranscurrido < duracionEventoSegundos)
        {
            tiempoTranscurrido += Time.deltaTime;
            tiempoParaSiguienteRaton -= Time.deltaTime;

            if (tiempoParaSiguienteRaton <= 0f)
            {
                LanzarRatonAleatorio();
                tiempoParaSiguienteRaton = intervaloAparicion;
            }

            yield return null;
        }

        float margenEspera = 1.2f;
        while (margenEspera > 0f && ratonesEnPantalla > 0)
        {
            margenEspera -= Time.deltaTime;
            yield return null;
        }

        FinalizarMiniJuegoRatones();
    }

    private void LanzarRatonAleatorio()
    {
        RatonCorredor ratonLibre = ObtenerRatonInactivo();
        if (ratonLibre == null) return;

        float xIzq = orillaIzquierda != null ? orillaIzquierda.position.x : xIzquierdaRespaldo;
        float xDer = orillaDerecha != null ? orillaDerecha.position.x : xDerechaRespaldo;

        bool saleDeIzquierda = Random.value > 0.5f;
        float yBase = ratonLibre.transform.position.y;
        float zBase = ratonLibre.transform.position.z;

        Vector3 inicio = new Vector3(saleDeIzquierda ? xIzq : xDer, yBase, zBase);
        Vector3 fin = new Vector3(saleDeIzquierda ? xDer : xIzq, yBase, zBase);

        ratonesEnPantalla++;
        ratonLibre.IniciarCarrera(this, inicio, fin, velocidadRaton);
    }

    private RatonCorredor ObtenerRatonInactivo()
    {
        List<RatonCorredor> libres = new List<RatonCorredor>();

        foreach (RatonCorredor r in ratonesDisponibles)
        {
            if (r != null && !r.gameObject.activeSelf)
            {
                libres.Add(r);
            }
        }

        if (libres.Count == 0) return null;

        if (libres.Count > 1 && ultimoRatonLanzado != null)
        {
            libres.Remove(ultimoRatonLanzado);
        }

        RatonCorredor elegido = libres[Random.Range(0, libres.Count)];
        ultimoRatonLanzado = elegido;
        return elegido;
    }

    public void RegistrarRatonAtrapado(RatonCorredor raton)
    {
        ratonesEnPantalla = Mathf.Max(0, ratonesEnPantalla - 1);
        Debug.Log("[MiniJuegoRatones] ¡Atrapaste un ratón!");
    }

    public void RegistrarRatonEscapo(RatonCorredor raton)
    {
        ratonesEnPantalla = Mathf.Max(0, ratonesEnPantalla - 1);
        huboEscapeSinAtrapar = true;
        Debug.Log("[MiniJuegoRatones] ¡Un ratón se escapó!");
    }

    private void FinalizarMiniJuegoRatones()
    {
        eventoActivo = false;
        rutinaEventoActual = null;

        if (ratonesEnPantalla > 0)
        {
            huboEscapeSinAtrapar = true;
        }

        if (huboEscapeSinAtrapar && recipeManager != null)
        {
            recipeManager.ConsumirIngredienteEvento(ingredienteAPenalizar, cantidadAPerder);
        }
        else
        {
            Debug.Log("[MiniJuegoRatones] ¡Todos los ratones atrapados! Bellotas a salvo.");
        }

        OcultarTodo();
    }

    private void OcultarTodo()
    {
        foreach (RatonCorredor r in ratonesDisponibles)
        {
            if (r != null)
            {
                r.OcultarInmediato();
            }
        }

        if (contenedorMiniJuego != null)
        {
            contenedorMiniJuego.SetActive(false);
        }
    }

    public static void ReiniciarEstadoEvento()
    {
        eventoRatonesYaDisparadoEnPartida = false;
    }
}