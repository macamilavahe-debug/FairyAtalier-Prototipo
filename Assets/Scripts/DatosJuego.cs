public static class DatosJuego
{
    public static string pocionCocinando = "";
    public static bool pocionTerminadaConExito = false;
    public static bool volviendoDelMinijuego = false;

    public static string escenaRetornoMinijuego = "JuegoPrincipal";
    public static bool volviendoDelCalderoEnTutorial = false;

    public static string pocionListaParaEntregar = "";
    public static bool hayPocionLista = false;

    public static bool inventarioInicializado = false;
    public static int bellotasGuardadas = 10;
    public static int polvilloGuardado = 10;
    public static int musgoGuardado = 10;

    public static bool partidaIniciada = false;
    public static int monedasGuardadas = 0;
    public static int indexSlot1Guardado = 0;
    public static int indexSlot2Guardado = 1;
    public static int siguientePedidoGuardado = 2;
    public static bool slot1ActivoGuardado = false;
    public static bool slot2ActivoGuardado = false;
    public static float pacienciaSlot1Guardada = 55f;
    public static float pacienciaSlot2Guardada = 55f;

    public static int monedasObjetivoGuardadas = 0;
    public static int clientesAtendidosGuardados = 0;
    public static int clientesPerdidosGuardados = 0;

    public static float tiempoRestanteGuardado = 180f;

    public static void ReiniciarDatosPartida()
    {
        pocionCocinando = "";
        pocionTerminadaConExito = false;
        volviendoDelMinijuego = false;
        pocionListaParaEntregar = "";
        hayPocionLista = false;

        inventarioInicializado = false;
        bellotasGuardadas = 10;
        polvilloGuardado = 10;
        musgoGuardado = 10;

        partidaIniciada = false;
        monedasGuardadas = 0;
        indexSlot1Guardado = 0;
        indexSlot2Guardado = 1;
        siguientePedidoGuardado = 2;
        slot1ActivoGuardado = false;
        slot2ActivoGuardado = false;
        pacienciaSlot1Guardada = 55f;
        pacienciaSlot2Guardada = 55f;

        monedasObjetivoGuardadas = 0;
        clientesAtendidosGuardados = 0;
        clientesPerdidosGuardados = 0;

        tiempoRestanteGuardado = 180f;
    }
}