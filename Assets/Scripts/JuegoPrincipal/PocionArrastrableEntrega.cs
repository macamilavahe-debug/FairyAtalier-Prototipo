using UnityEngine;
using TMPro;

public class PocionArrastrableEntrega : MonoBehaviour
{
    [Header("Referencias en Escena")]
    public SpriteRenderer iconoPocion;
    public TextMeshPro etiquetaNombrePocion;
    public Transform posicionSobreCaldero;
    public Collider2D zonaEntrega;
    public OrderManager orderManager;

    [Header("Sprites opcionales por poción")]
    public Sprite spriteFuerzaBellota;
    public Sprite spriteDulcesSuenos;
    public Sprite spriteJardineria;

    [Header("Efecto Mágico de Flotación")]
    public bool flotarSobreCaldero = true;
    public float amplitudFlote = 0.01f;      // Qué tanto sube y baja en Y
    public float frecuenciaFlote = 2.5f;     // Qué tan rápido flota
    public float anguloBalanceo = 3f;        // Grados de inclinación suave
    public float pulsoEscala = 0.03f;        // Pulso sutil de escala

    private Vector3 posicionInicialMundo;
    private Vector3 escalaBase;
    private Vector3 offsetArrastre;
    private bool arrastrando = false;
    private string nombrePocionActual = "";
    private Camera camaraPrincipal;

    void Awake()
    {
        camaraPrincipal = Camera.main;
        if (iconoPocion == null)
        {
            iconoPocion = GetComponent<SpriteRenderer>();
        }

        escalaBase = transform.localScale;
        posicionInicialMundo = posicionSobreCaldero != null
            ? posicionSobreCaldero.position
            : transform.position;
    }

    void Start()
    {
        if (orderManager == null)
        {
            orderManager = Object.FindFirstObjectByType<OrderManager>();
        }

        if (DatosJuego.pocionTerminadaConExito && !string.IsNullOrEmpty(DatosJuego.pocionCocinando))
        {
            DatosJuego.hayPocionLista = true;
            DatosJuego.pocionListaParaEntregar = DatosJuego.pocionCocinando;
            DatosJuego.pocionTerminadaConExito = false;
            DatosJuego.pocionCocinando = "";
        }

        if (DatosJuego.hayPocionLista && !string.IsNullOrEmpty(DatosJuego.pocionListaParaEntregar))
        {
            MostrarPocionLista(DatosJuego.pocionListaParaEntregar);
        }
        else
        {
            OcultarPocion();
        }
    }

    void Update()
    {
        if (gameObject.activeSelf && !arrastrando)
        {
            AplicarEfectoMagicoFlotacion();
        }
    }

    private void AplicarEfectoMagicoFlotacion()
    {
        if (!flotarSobreCaldero) return;

        Vector3 basePos = posicionSobreCaldero != null ? posicionSobreCaldero.position : posicionInicialMundo;
        float onda = Mathf.Sin(Time.time * frecuenciaFlote);

        transform.position = new Vector3(
            basePos.x,
            basePos.y + (onda * amplitudFlote),
            posicionInicialMundo.z
        );

        float rotZ = Mathf.Cos(Time.time * (frecuenciaFlote * 0.8f)) * anguloBalanceo;
        transform.rotation = Quaternion.Euler(0f, 0f, rotZ);

        float factorEscala = 1f + (onda * pulsoEscala);
        transform.localScale = escalaBase * factorEscala;
    }

    private void ResetearTransformMagico()
    {
        transform.rotation = Quaternion.identity;
        transform.localScale = escalaBase;
    }

    private Camera ObtenerCamara()
    {
        if (camaraPrincipal == null)
        {
            camaraPrincipal = Camera.main;
        }
        return camaraPrincipal;
    }

    private Vector3 ObtenerPosicionRatonEnMundo(Camera cam)
    {
        Vector3 posRaton = Input.mousePosition;
        posRaton.z = Mathf.Abs(cam.transform.position.z - transform.position.z);
        return cam.ScreenToWorldPoint(posRaton);
    }

    public void MostrarPocionLista(string nombrePocion)
    {
        nombrePocionActual = nombrePocion;
        DatosJuego.hayPocionLista = true;
        DatosJuego.pocionListaParaEntregar = nombrePocion;

        gameObject.SetActive(true);
        ResetearTransformMagico();

        Vector3 origen = posicionSobreCaldero != null ? posicionSobreCaldero.position : posicionInicialMundo;
        origen.z = posicionInicialMundo.z;
        transform.position = origen;

        if (etiquetaNombrePocion != null)
        {
            etiquetaNombrePocion.text = nombrePocion;
        }

        if (iconoPocion != null)
        {
            if (nombrePocion.Contains("Bellota") && spriteFuerzaBellota != null)
                iconoPocion.sprite = spriteFuerzaBellota;
            else if (nombrePocion.Contains("Sueños") && spriteDulcesSuenos != null)
                iconoPocion.sprite = spriteDulcesSuenos;
            else if (nombrePocion.Contains("Jardinería") && spriteJardineria != null)
                iconoPocion.sprite = spriteJardineria;
        }

        Debug.Log($"[PocionArrastrable] Lista para entregar: '{nombrePocionActual}'");
    }

    public void OcultarPocion()
    {
        nombrePocionActual = "";
        arrastrando = false;
        ResetearTransformMagico();
        gameObject.SetActive(false);
    }

    void OnMouseDown()
    {
        if (string.IsNullOrEmpty(nombrePocionActual) && !string.IsNullOrEmpty(DatosJuego.pocionListaParaEntregar))
        {
            nombrePocionActual = DatosJuego.pocionListaParaEntregar;
        }

        if (string.IsNullOrEmpty(nombrePocionActual))
        {
            Debug.LogWarning("[PocionArrastrable] OnMouseDown bloqueado: nombrePocionActual está vacío.");
            return;
        }

        if (orderManager == null)
        {
            orderManager = Object.FindFirstObjectByType<OrderManager>();
        }

        Camera cam = ObtenerCamara();
        if (cam == null) return;

        arrastrando = true;
        ResetearTransformMagico();

        Vector3 puntoMundo = ObtenerPosicionRatonEnMundo(cam);
        offsetArrastre = transform.position - puntoMundo;

        if (iconoPocion != null)
        {
            Color c = iconoPocion.color;
            c.a = 0.85f;
            iconoPocion.color = c;
        }

        Debug.Log($"[PocionArrastrable] Comenzando arrastre de: '{nombrePocionActual}'");
    }

    void OnMouseDrag()
    {
        if (!arrastrando || string.IsNullOrEmpty(nombrePocionActual)) return;

        Camera cam = ObtenerCamara();
        if (cam == null) return;

        Vector3 puntoMundo = ObtenerPosicionRatonEnMundo(cam);
        Vector3 nuevaPos = puntoMundo + offsetArrastre;
        nuevaPos.z = posicionInicialMundo.z;
        transform.position = nuevaPos;
    }

    void OnMouseUp()
    {
        if (!arrastrando) return;
        arrastrando = false;

        if (iconoPocion != null)
        {
            Color c = iconoPocion.color;
            c.a = 1f;
            iconoPocion.color = c;
        }

        if (string.IsNullOrEmpty(nombrePocionActual)) return;

        bool soltadoEnEntrega = zonaEntrega != null && zonaEntrega.OverlapPoint(transform.position);

        if (soltadoEnEntrega && orderManager != null)
        {
            orderManager.EntregarPocionActual(nombrePocionActual);
            DatosJuego.hayPocionLista = false;
            DatosJuego.pocionListaParaEntregar = "";
            OcultarPocion();
        }
        else
        {
            ResetearTransformMagico();
            Vector3 origen = posicionSobreCaldero != null ? posicionSobreCaldero.position : posicionInicialMundo;
            origen.z = posicionInicialMundo.z;
            transform.position = origen;
        }
    }
}