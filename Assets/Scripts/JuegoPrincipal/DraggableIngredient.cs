using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DraggableIngredient : MonoBehaviour
{
    [Header("Identificación")]
    public string nombreIngrediente = "Bellotas";

    [Header("Detección en Escena")]
    [Tooltip("Solo se usa si Caldero_Escena no tiene Collider2D asignado.")]
    public float radioRespaldoSinCollider = 1.0f;

    private Vector3 posicionInicialMundo;
    private Vector3 offsetArrastre;
    private bool arrastrando = false;
    private PotionRecipeManager recipeManager;
    private Camera camaraPrincipal;

    void Awake()
    {
        posicionInicialMundo = transform.position;
        camaraPrincipal = Camera.main;
    }

    void Start()
    {
        recipeManager = Object.FindFirstObjectByType<PotionRecipeManager>();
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

    void OnMouseDown()
    {
        if (recipeManager == null)
        {
            recipeManager = Object.FindFirstObjectByType<PotionRecipeManager>();
        }

        Camera cam = ObtenerCamara();
        if (cam == null) return;

        arrastrando = true;
        Vector3 puntoMundo = ObtenerPosicionRatonEnMundo(cam);
        offsetArrastre = transform.position - puntoMundo;
    }

    void OnMouseDrag()
    {
        if (!arrastrando) return;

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

        bool colocadoEnCaldero = false;
        GameObject calderoEscena = GameObject.Find("Caldero_Escena");

        if (calderoEscena != null)
        {
            Collider2D colCaldero = calderoEscena.GetComponent<Collider2D>();

            if (colCaldero != null)
            {
                // Revisa si el punto donde soltaste está dentro del Collider2D del caldero
                colocadoEnCaldero = colCaldero.OverlapPoint(transform.position);
            }
            else
            {
                // Respaldo únicamente si Caldero_Escena no tuviera Collider2D
                float distanciaMundo = Vector2.Distance(transform.position, calderoEscena.transform.position);
                colocadoEnCaldero = distanciaMundo <= radioRespaldoSinCollider;
            }

            if (colocadoEnCaldero && recipeManager != null)
            {
                recipeManager.AgregarIngrediente(nombreIngrediente);
            }
        }

        if (!colocadoEnCaldero)
        {
            Debug.Log("¡Ingrediente desperdiciado por soltarlo fuera del caldero!");
        }

        // Regresar siempre el ingrediente a su posición original
        transform.position = posicionInicialMundo;
    }
}