using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class RatonCorredor : MonoBehaviour
{
    [Header("Visual")]
    public SpriteRenderer spriteRenderer;
    [Tooltip("Marca si el sprite original mira hacia la derecha; si mira a la izquierda, déjalo desmarcado.")]
    public bool spriteMiraDerecha = false;

    private Vector3 puntoInicio;
    private Vector3 puntoFin;
    private float velocidad;
    private float progreso = 0f;
    private bool activoCorriendo = false;
    private bool atrapado = false;
    private MiniJuegoRatonesManager gestor;

    void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    public void IniciarCarrera(MiniJuegoRatonesManager manager, Vector3 inicio, Vector3 fin, float velocidadCarrera)
    {
        gestor = manager;
        puntoInicio = inicio;
        puntoFin = fin;
        velocidad = Mathf.Max(0.5f, velocidadCarrera);
        progreso = 0f;
        atrapado = false;
        activoCorriendo = true;

        transform.position = puntoInicio;
        ActualizarOrientacion();
        gameObject.SetActive(true);
    }

    void ActualizarOrientacion()
    {
        if (spriteRenderer == null) return;

        bool vaDerecha = (puntoFin.x - puntoInicio.x) >= 0f;
        // Ajusta flipX según hacia dónde corra y cómo esté dibujado el sprite
        spriteRenderer.flipX = spriteMiraDerecha ? !vaDerecha : vaDerecha;
    }

    void Update()
    {
        if (!activoCorriendo || atrapado) return;

        float distanciaTotal = Mathf.Max(0.01f, Vector3.Distance(puntoInicio, puntoFin));
        progreso += (velocidad * Time.deltaTime) / distanciaTotal;

        transform.position = Vector3.Lerp(puntoInicio, puntoFin, Mathf.Clamp01(progreso));

        if (progreso >= 1f)
        {
            activoCorriendo = false;
            gameObject.SetActive(false);
            if (gestor != null)
            {
                gestor.RegistrarRatonEscapo(this);
            }
        }
    }

    void OnMouseDown()
    {
        if (!activoCorriendo || atrapado) return;

        atrapado = true;
        activoCorriendo = false;
        gameObject.SetActive(false);

        if (gestor != null)
        {
            gestor.RegistrarRatonAtrapado(this);
        }
    }

    public void OcultarInmediato()
    {
        activoCorriendo = false;
        gameObject.SetActive(false);
    }
}