using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MinijuegoCaldero : MonoBehaviour
{
    [Header("Sprites de la Barra en Escena (ElementosJuego)")]
    public Transform rellenoBarra;    // Referencia de la barra
    public Transform zonaSegura;      // Objeto ZonaSegura
    public Transform flechita;        // Objeto Flechita

    [Header("Detección con Collider (Recomendado)")]
    public BoxCollider2D colliderZonaSegura; // BoxCollider2D (Is Trigger) en ZonaSegura
    public BoxCollider2D colliderFlechita;   // Opcional: BoxCollider2D (Is Trigger) pequeño en Flechita

    [Header("Límites Exactos en Y (Usa tus cuadritos blancos)")]
    public bool usarLimitesDirectosY = true;
    public float limiteInferiorY = -2.09f; // Cuadrito blanco de abajo
    public float limiteSuperiorY = 4.44f;  // Cuadrito blanco de arriba

    [Header("Tamaños y Margen en Unidades de Mundo (Positivos)")]
    public float alturaZonaSegura = 0.8f;
    public float alturaFlechita = 0.3f;
    public float margenTolerancia = 0.15f;

    [Header("Feedback Visual Opcional")]
    public TextMeshProUGUI textoProgreso;

    [Header("Configuración del Minijuego")]
    public float velocidadMovimiento = 3f;
    public float incrementoVelocidadPorAcierto = 0.8f;
    public int aciertosNecesarios = 3;
    public string nombreEscenaPrincipal = "JuegoPrincipal";

    private int aciertosActuales = 0;
    private int direccion = 1; // 1 = arriba, -1 = abajo
    private float minFlechitaY;
    private float maxFlechitaY;
    private float minZonaY;
    private float maxZonaY;
    private bool minijuegoActivo = true;

    void Start()
    {
        CalcularLimites();
        ActualizarTexto();
    }

    void CalcularLimites()
    {
        float alturaZ = Mathf.Abs(alturaZonaSegura);
        float alturaF = Mathf.Abs(alturaFlechita);

        if (usarLimitesDirectosY)
        {
            float inferior = Mathf.Min(limiteInferiorY, limiteSuperiorY);
            float superior = Mathf.Max(limiteInferiorY, limiteSuperiorY);

            minFlechitaY = inferior + (alturaF / 2f);
            maxFlechitaY = superior - (alturaF / 2f);

            minZonaY = inferior + (alturaZ / 2f);
            maxZonaY = superior - (alturaZ / 2f);
        }
        else
        {
            float alturaBarra = 4f;
            if (rellenoBarra != null)
            {
                SpriteRenderer sr = rellenoBarra.GetComponent<SpriteRenderer>();
                if (sr != null) alturaBarra = sr.bounds.size.y;
            }

            float mitad = alturaBarra / 2f;
            minFlechitaY = -mitad + (alturaF / 2f);
            maxFlechitaY = mitad - (alturaF / 2f);

            minZonaY = -mitad + (alturaZ / 2f);
            maxZonaY = mitad - (alturaZ / 2f);
        }

        if (maxFlechitaY < minFlechitaY)
        {
            float medio = (minFlechitaY + maxFlechitaY) / 2f;
            minFlechitaY = medio;
            maxFlechitaY = medio;
        }

        if (maxZonaY < minZonaY)
        {
            float medio = (minZonaY + maxZonaY) / 2f;
            minZonaY = medio;
            maxZonaY = medio;
        }
    }

    void Update()
    {
        if (!minijuegoActivo) return;

        if (flechita != null)
        {
            Vector3 posLocal = flechita.localPosition;
            posLocal.y += direccion * velocidadMovimiento * Time.deltaTime;

            if (posLocal.y >= maxFlechitaY)
            {
                posLocal.y = maxFlechitaY;
                direccion = -1;
            }
            else if (posLocal.y <= minFlechitaY)
            {
                posLocal.y = minFlechitaY;
                direccion = 1;
            }

            flechita.localPosition = posLocal;
        }

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            VerificarPresion();
        }
    }

    public void VerificarPresion()
    {
        if (!minijuegoActivo || zonaSegura == null || flechita == null) return;

        bool acerto = false;

        if (colliderZonaSegura != null && colliderFlechita != null)
        {
            acerto = colliderZonaSegura.bounds.Intersects(colliderFlechita.bounds);
        }
        else if (colliderZonaSegura != null)
        {
            Vector3 puntoDeteccion = colliderFlechita != null
                ? colliderFlechita.bounds.center
                : flechita.position;

            acerto = colliderZonaSegura.OverlapPoint(puntoDeteccion);
        }

        // Respaldo por posición si aún no asignas el collider o por si quieres margen extra
        if (!acerto && colliderZonaSegura == null)
        {
            float alturaZ = Mathf.Abs(alturaZonaSegura);
            float alturaF = Mathf.Abs(alturaFlechita);
            float centroZonaY = zonaSegura.localPosition.y;
            float posFlechitaY = flechita.localPosition.y;
            float mitadRangoEfectivo = (alturaZ * 0.5f) + (alturaF * 0.25f) + Mathf.Max(0f, margenTolerancia);

            acerto = posFlechitaY >= (centroZonaY - mitadRangoEfectivo) &&
                     posFlechitaY <= (centroZonaY + mitadRangoEfectivo);
        }

        if (acerto)
        {
            aciertosActuales++;
            velocidadMovimiento += incrementoVelocidadPorAcierto;
            Debug.Log("¡Buen toque! Aciertos: " + aciertosActuales);

            MoverZonaSeguraAleatoria();

            if (aciertosActuales >= aciertosNecesarios)
            {
                CompletarPocion();
            }
        }
        else
        {
            Debug.Log("¡Fallaste el tiempo! Sigue intentando.");
        }

        ActualizarTexto();
    }

    void MoverZonaSeguraAleatoria()
    {
        if (zonaSegura == null) return;

        float nuevaY = Random.Range(minZonaY, maxZonaY);
        Vector3 posLocal = zonaSegura.localPosition;
        posLocal.y = nuevaY;
        zonaSegura.localPosition = posLocal;
    }

    void CompletarPocion()
    {
        minijuegoActivo = false;
        DatosJuego.pocionTerminadaConExito = true;
        DatosJuego.volviendoDelMinijuego = true;
        Debug.Log("¡Poción completada con éxito! Regresando al taller...");

        Invoke(nameof(RegresarAlTaller), 1f);
    }

    void RegresarAlTaller()
    {
        string escenaDestino = string.IsNullOrEmpty(DatosJuego.escenaRetornoMinijuego)
            ? nombreEscenaPrincipal
            : DatosJuego.escenaRetornoMinijuego;

        SceneManager.LoadScene(escenaDestino);
    }

    void OnDestroy()
    {
        CancelInvoke(nameof(RegresarAlTaller));
    }

    void ActualizarTexto()
    {
        if (textoProgreso != null)
        {
            textoProgreso.text = "Mezcla: " + aciertosActuales + " / " + aciertosNecesarios;
        }
    }
}