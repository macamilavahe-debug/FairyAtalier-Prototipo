using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using TMPro;

public class PotionRecipeManager : MonoBehaviour
{
    [Header("Inventario de Ingredientes")]
    public Dictionary<string, int> inventarioIngredientes = new Dictionary<string, int>()
    {
        { "Bellotas", 10 },
        { "Polvillo", 10 },
        { "Musgo", 10 }
    };

    [Header("Referencias de Texto UI")]
    public TextMeshProUGUI textoBellotas;
    public TextMeshProUGUI textoPolvillo;
    public TextMeshProUGUI textoMusgo;

    [Header("Caldero y Recetas")]
    public List<string> ingredientesEnCaldero = new List<string>();
    private bool calderoBloqueado = false;

    void Start()
    {
        Debug.Log("Fairy Atelier: Gestor de recetas listo.");

        if (DatosJuego.inventarioInicializado)
        {
            inventarioIngredientes["Bellotas"] = DatosJuego.bellotasGuardadas;
            inventarioIngredientes["Polvillo"] = DatosJuego.polvilloGuardado;
            inventarioIngredientes["Musgo"] = DatosJuego.musgoGuardado;
        }
        else
        {
            GuardarInventarioEnDatosJuego();
            DatosJuego.inventarioInicializado = true;
        }

        ActualizarTextosUI();
    }

    public void GuardarInventarioEnDatosJuego()
    {
        DatosJuego.bellotasGuardadas = inventarioIngredientes["Bellotas"];
        DatosJuego.polvilloGuardado = inventarioIngredientes["Polvillo"];
        DatosJuego.musgoGuardado = inventarioIngredientes["Musgo"];
        DatosJuego.inventarioInicializado = true;
    }

    public void AgregarIngrediente(string nombreIngrediente)
    {
        if (calderoBloqueado)
        {
            Debug.LogWarning("¡El caldero está arruinado! Debes limpiarlo con el botón de basura antes de continuar.");
            return;
        }

        if (ingredientesEnCaldero.Count >= 3)
        {
            Debug.LogWarning("El caldero ya tiene el máximo de ingredientes (3). ¡Haz clic en él para mezclar!");
            return;
        }

        if (inventarioIngredientes.ContainsKey(nombreIngrediente) && inventarioIngredientes[nombreIngrediente] > 0)
        {
            inventarioIngredientes[nombreIngrediente]--;
            ingredientesEnCaldero.Add(nombreIngrediente);

            Debug.Log("Ingrediente en caldero: " + nombreIngrediente + " (Total en caldero: " + ingredientesEnCaldero.Count + ")");
            GuardarInventarioEnDatosJuego();
            ActualizarTextosUI();
        }
        else
        {
            Debug.LogWarning("¡No hay suficientes unidades de " + nombreIngrediente + "!");
        }
    }

    public void ConsumirIngredienteEvento(string nombreIngrediente, int cantidad)
    {
        if (cantidad <= 0 || string.IsNullOrEmpty(nombreIngrediente)) return;

        if (!inventarioIngredientes.ContainsKey(nombreIngrediente))
        {
            inventarioIngredientes[nombreIngrediente] = 0;
        }

        int actual = inventarioIngredientes[nombreIngrediente];
        int nuevoValor = Mathf.Max(0, actual - cantidad);
        int descontadoReal = actual - nuevoValor;

        inventarioIngredientes[nombreIngrediente] = nuevoValor;
        GuardarInventarioEnDatosJuego();
        ActualizarTextosUI();

        Debug.Log($"[Evento] Se perdieron {descontadoReal} de {nombreIngrediente}. Quedan: {nuevoValor}");
    }

    public void IntentarMezclarPocion()
    {
        if (calderoBloqueado)
        {
            Debug.LogWarning("No puedes mezclar un caldero arruinado. ¡Límpialo primero con la basura!");
            return;
        }

        if (ingredientesEnCaldero.Count < 2)
        {
            Debug.LogWarning("Se necesitan al menos 2 ingredientes para preparar una poción.");
            return;
        }

        string secuenciaActual = string.Join(",", ingredientesEnCaldero);

        if (ingredientesEnCaldero.Count == 2)
        {
            if (secuenciaActual == "Bellotas,Polvillo")
            {
                IniciarMinijuego("Poción Fuerza de Bellota");
                return;
            }
            else if (secuenciaActual == "Musgo,Bellotas")
            {
                IniciarMinijuego("Poción Dulces Sueños");
                return;
            }
        }
        else if (ingredientesEnCaldero.Count == 3)
        {
            if (secuenciaActual == "Musgo,Polvillo,Bellotas")
            {
                IniciarMinijuego("Poción de Jardinería");
                return;
            }
        }

        FalloDeMezcla();
    }

    void IniciarMinijuego(string nombrePocion)
    {
        Debug.Log("¡Secuencia correcta! Abriendo minijuego para: " + nombrePocion);

        GuardarInventarioEnDatosJuego();

        OrderManager orderMgr = FindFirstObjectByType<OrderManager>();
        if (orderMgr != null)
        {
            orderMgr.GuardarEstadoAntesDeMinijuego();
        }

        DatosJuego.pocionCocinando = nombrePocion;
        DatosJuego.pocionTerminadaConExito = false;
        DatosJuego.volviendoDelMinijuego = true;

        ingredientesEnCaldero.Clear();
        calderoBloqueado = false;

        SceneManager.LoadScene("MiniJuegoCaldero");
    }

    void FalloDeMezcla()
    {
        Debug.LogError("¡SECUENCIA INCORRECTA! El caldero se ha arruinado. ¡Haz clic en el botón de la basura para limpiar!");
        calderoBloqueado = true;
    }

    public void VaciarCaldero()
    {
        ingredientesEnCaldero.Clear();
        calderoBloqueado = false;
        Debug.Log("Caldero limpiado y listo para una nueva mezcla.");
    }

    public void ActualizarTextosUI()
    {
        if (textoBellotas != null) textoBellotas.text = "x" + inventarioIngredientes["Bellotas"];
        if (textoPolvillo != null) textoPolvillo.text = "x" + inventarioIngredientes["Polvillo"];
        if (textoMusgo != null) textoMusgo.text = "x" + inventarioIngredientes["Musgo"];
    }
}