using UnityEngine;
using UnityEngine.UI;

public class GrimorioController : MonoBehaviour
{
    [Header("Panel del Libro (Ventana Grande)")]
    public GameObject panelGrimorio;

    [Header("Páginas del Libro (Arrastra tus 4 páginas en orden)")]
    public GameObject[] paginas; // Configuracion de paginas y su numero
    private int indiceParActual = 0; // Controla qué par de páginas se muestra

    void Start()
    {
        if (panelGrimorio != null)
        {
            panelGrimorio.SetActive(false);
        }
    }

    public void AbrirGrimorio()
    {
        if (panelGrimorio != null && !panelGrimorio.activeSelf)
        {
            panelGrimorio.SetActive(true);
            indiceParActual = 0; // Inicia en el primer par (Página 1 y 2)
            ActualizarPaginasDoble();
        }
    }

    public void CerrarGrimorio()
    {
        if (panelGrimorio != null && panelGrimorio.activeSelf)
        {
            panelGrimorio.SetActive(false);
        }
    }

    public void PaginaSiguiente()
    {
        // Si hay más pares de páginas hacia adelante
        if (indiceParActual < (paginas.Length / 2) - 1)
        {
            indiceParActual++;
            ActualizarPaginasDoble();
            Debug.Log("➡️ Pasando a la siguiente hoja doble...");
        }
    }

    public void PaginaAnterior()
    {
        if (indiceParActual > 0)
        {
            indiceParActual--;
            ActualizarPaginasDoble();
            Debug.Log("⬅️ Regresando a la hoja anterior...");
        }
    }

    void ActualizarPaginasDoble()
    {
        int izquierdaIndex = indiceParActual * 2;
        int derechaIndex = indiceParActual * 2 + 1;

        for (int i = 0; i < paginas.Length; i++)
        {
            if (paginas[i] != null)
            {
                // Activa únicamente las dos páginas correspondientes al par actual, oculta el resto
                bool mostrar = (i == izquierdaIndex || i == derechaIndex);
                paginas[i].SetActive(mostrar);
            }
        }
    }
}