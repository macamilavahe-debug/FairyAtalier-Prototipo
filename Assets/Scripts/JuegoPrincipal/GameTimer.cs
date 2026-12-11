using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    [Header("Configuración del Tiempo")]
    public float tiempoRestante = 180f; // 3 minutos exactos (180 segundos)
    private bool tiempoCorriendo = false;
    private bool cronometroIniciadoAlMenosUnaVez = false;

    [Header("UI del Cronómetro")]
    public TextMeshProUGUI textoCronometro; // Arrastra aquí el Texto UI del cronómetro

    [Header("Conexión con Objetivos del Nivel")]
    public NivelObjetivosManager objetivosManager;

    void Start()
    {
        if (objetivosManager == null)
            objetivosManager = Object.FindFirstObjectByType<NivelObjetivosManager>();

        if (DatosJuego.partidaIniciada && DatosJuego.tiempoRestanteGuardado > 0f)
        {
            tiempoRestante = DatosJuego.tiempoRestanteGuardado;
        }

        tiempoCorriendo = false;
        ActualizarTextoCronometro(tiempoRestante);
    }

    public void IniciarCronometro()
    {
        if (!cronometroIniciadoAlMenosUnaVez)
        {
            if (DatosJuego.partidaIniciada && DatosJuego.tiempoRestanteGuardado > 0f)
            {
                tiempoRestante = DatosJuego.tiempoRestanteGuardado;
            }
            cronometroIniciadoAlMenosUnaVez = true;
        }

        tiempoCorriendo = true;
        ActualizarTextoCronometro(tiempoRestante);
    }

    public void DetenerCronometro()
    {
        tiempoCorriendo = false;
    }

    public void GuardarTiempoEnDatosJuego()
    {
        DatosJuego.tiempoRestanteGuardado = tiempoRestante;
    }

    void Update()
    {
        if (!tiempoCorriendo)
        {
            if (objetivosManager != null && objetivosManager.CronometroActivo)
            {
                IniciarCronometro();
            }
            return;
        }

        if (tiempoRestante > 0f)
        {
            tiempoRestante -= Time.deltaTime;
            ActualizarTextoCronometro(tiempoRestante);
        }
        else
        {
            tiempoRestante = 0f;
            tiempoCorriendo = false;
            ActualizarTextoCronometro(tiempoRestante);
            FinDelDia();
        }
    }

    void ActualizarTextoCronometro(float tiempoEnSegundos)
    {
        if (tiempoEnSegundos < 0f) tiempoEnSegundos = 0f;

        int minutos = Mathf.FloorToInt(tiempoEnSegundos / 60f);
        int segundos = Mathf.FloorToInt(tiempoEnSegundos % 60f);

        if (textoCronometro != null)
        {
            textoCronometro.text = string.Format("{0:00}:{1:00}", minutos, segundos);
        }
    }

    void FinDelDia()
    {
        Debug.Log("¡Se acabó el tiempo! Fin de Nivel");
        GuardarTiempoEnDatosJuego();

        if (objetivosManager == null)
            objetivosManager = Object.FindFirstObjectByType<NivelObjetivosManager>();

        if (objetivosManager != null)
        {
            objetivosManager.EvaluarFinDeTiempo();
        }
    }
}