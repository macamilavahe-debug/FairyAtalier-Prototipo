using UnityEngine;

public class CalderoEscenaClick : MonoBehaviour
{
    public PotionRecipeManager recipeManager;

    void Awake()
    {
        if (recipeManager == null)
        {
            recipeManager = FindFirstObjectByType<PotionRecipeManager>();
        }
    }

    void OnMouseDown()
    {
        if (DatosJuego.hayPocionLista || !string.IsNullOrEmpty(DatosJuego.pocionListaParaEntregar))
        {
            return;
        }

        Debug.Log("Clic detectado en Caldero_Escena");

        if (recipeManager != null)
        {
            recipeManager.IntentarMezclarPocion();
        }
    }
}