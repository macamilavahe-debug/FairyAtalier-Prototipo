using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    [Header("Configuración del Tiempo")]
    public float tiempoRestante = 180f; // 3 minutos exactos (180 segundos)
    private bool tiempoCorriendo = false;

    [Header("UI del Cronómetro")]
    public TextMeshProUGUI textoCronometro; // Arrastra aquí el Texto UI del cronómetro

    public void IniciarCronometro()
    {
        if (DatosJuego.partidaIniciada)
        {
            tiempoRestante = DatosJuego.tiempoRestanteGuardado;
        }

        tiempoCorriendo = true;
        ActualizarTextoCronometro(tiempoRestante);
    }

    public void GuardarTiempoEnDatosJuego()
    {
        DatosJuego.tiempoRestanteGuardado = tiempoRestante;
    }

    void Update()
    {
        if (tiempoCorriendo)
        {
            if (tiempoRestante > 0)
            {
                // Resta el tiempo transcurrido por segundo
                tiempoRestante -= Time.deltaTime;
                ActualizarTextoCronometro(tiempoRestante);
            }
            else
            {
                // El tiempo llegó a cero
                tiempoRestante = 0;
                tiempoCorriendo = false;
                ActualizarTextoCronometro(tiempoRestante);
                FinDelDia();
            }
        }
    }

    void ActualizarTextoCronometro(float tiempoEnSegundos)
    {
        // Evita valores negativos en la UI
        if (tiempoEnSegundos < 0) tiempoEnSegundos = 0;

        // Calcula minutos y segundos
        int minutos = Mathf.FloorToInt(tiempoEnSegundos / 60);
        int segundos = Mathf.FloorToInt(tiempoEnSegundos % 60);

        // Actualiza el texto formateado (ejemplo: 03:00, 02:59)
        if (textoCronometro != null)
        {
            textoCronometro.text = string.Format("{0:00}:{1:00}", minutos, segundos);
        }
    }

    void FinDelDia()
    {
        Debug.Log("¡Se acabó el tiempo! Fin de Nivel");
        // Aquí activaremos el panel de resumen de ganancias finales
    }
}