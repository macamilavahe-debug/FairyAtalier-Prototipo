using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

[System.Serializable]
public class DatosCliente
{
    public string nombreCliente;
    public string pocionRequerida;
    public Sprite ilustracionTarjetaGrande;
    public float tiempoPaciencia;

    [Header("Expresiones para el Medidor de Paciencia")]
    public Sprite spriteFeliz;   // Verde (55s - 25s)
    public Sprite spriteSerio;   // Amarillo (24s - 10s)
    public Sprite spriteEnojado; // Rojo (9s - 1s)

    [HideInInspector] public float tiempoRestantePaciencia;
    [HideInInspector] public bool clienteActivo;
}

public class OrderManager : MonoBehaviour
{
    [Header("Slots en la Barra de Pedidos")]
    public GameObject slotPedido1;
    public GameObject slotPedido2;

    [Header("Referencias UI Slot 1")]
    public Image imagenRostroSlot1;
    public Image barraPacienciaSlot1;
    public TextMeshProUGUI textoNombreSlot1;

    [Header("Referencias UI Slot 2")]
    public Image imagenRostroSlot2;
    public Image barraPacienciaSlot2;
    public TextMeshProUGUI textoNombreSlot2;

    [Header("Panel Grande del Pedido")]
    public GameObject panelPedidos;
    public Image imagenTarjetaGrande;
    public TextMeshProUGUI textoDetallePedido;

    [Header("Lista de Ilustraciones/Clientes (Bocetos y Expresiones)")]
    public Sprite bocetoGnomo;
    public Sprite rostroGnomoFeliz;
    public Sprite rostroGnomoSerio;
    public Sprite rostroGnomoEnojado;

    public Sprite bocetoDuarte;
    public Sprite rostroDuarteFeliz;
    public Sprite rostroDuarteSerio;
    public Sprite rostroDuarteEnojado;

    public Sprite bocetoRosa;
    public Sprite rostroRosaFeliz;
    public Sprite rostroRosaSerio;
    public Sprite rostroRosaEnojado;

    [Header("Control del Tiempo, Monedas y Objetivos")]
    public GameTimer referenciaCronometro;
    public NivelObjetivosManager objetivosManager;
    public TextMeshProUGUI textoMonedas;
    private int monedasJugador = 0;

    [Header("Entrega Arrastrable")]
    public PocionArrastrableEntrega pocionArrastrableEnCaldero;

    private List<DatosCliente> listaClientes = new List<DatosCliente>();

    private int indexClienteSlot1 = 0;
    private int indexClienteSlot2 = 1;
    private int siguientePedidoPorAsignar = 2;

    private bool cronometroIniciado = false;
    private bool primerosPedidosLlamados = false;
    private bool finDeClientesNotificado = false;

    void Start()
    {
        CargarClientes();

        if (objetivosManager == null)
        {
            objetivosManager = Object.FindFirstObjectByType<NivelObjetivosManager>();
        }

        if (pocionArrastrableEnCaldero == null)
        {
            pocionArrastrableEnCaldero = Object.FindFirstObjectByType<PocionArrastrableEntrega>();
        }

        if (objetivosManager != null)
        {
            objetivosManager.totalClientesDelDia = listaClientes.Count;
        }

        if (DatosJuego.volviendoDelMinijuego && DatosJuego.partidaIniciada)
        {
            monedasJugador = DatosJuego.monedasGuardadas;
            indexClienteSlot1 = DatosJuego.indexSlot1Guardado;
            indexClienteSlot2 = DatosJuego.indexSlot2Guardado;
            siguientePedidoPorAsignar = DatosJuego.siguientePedidoGuardado;

            if (indexClienteSlot1 < listaClientes.Count)
            {
                listaClientes[indexClienteSlot1].clienteActivo = DatosJuego.slot1ActivoGuardado;
                listaClientes[indexClienteSlot1].tiempoRestantePaciencia = DatosJuego.pacienciaSlot1Guardada;
                if (slotPedido1 != null) slotPedido1.SetActive(DatosJuego.slot1ActivoGuardado);
                if (DatosJuego.slot1ActivoGuardado)
                    ActualizarSlotUI(listaClientes[indexClienteSlot1], barraPacienciaSlot1, imagenRostroSlot1, textoNombreSlot1);
            }

            if (indexClienteSlot2 < listaClientes.Count)
            {
                listaClientes[indexClienteSlot2].clienteActivo = DatosJuego.slot2ActivoGuardado;
                listaClientes[indexClienteSlot2].tiempoRestantePaciencia = DatosJuego.pacienciaSlot2Guardada;
                if (slotPedido2 != null) slotPedido2.SetActive(DatosJuego.slot2ActivoGuardado);
                if (DatosJuego.slot2ActivoGuardado)
                    ActualizarSlotUI(listaClientes[indexClienteSlot2], barraPacienciaSlot2, imagenRostroSlot2, textoNombreSlot2);
            }

            primerosPedidosLlamados = DatosJuego.slot1ActivoGuardado || DatosJuego.slot2ActivoGuardado;

            if (!primerosPedidosLlamados)
            {
                Invoke(nameof(LlegadaPrimerosPedidos), 5f);
                primerosPedidosLlamados = true;
            }

            if (referenciaCronometro != null && !cronometroIniciado)
            {
                referenciaCronometro.IniciarCronometro();
                cronometroIniciado = true;
            }

            if (DatosJuego.pocionTerminadaConExito)
            {
                DatosJuego.hayPocionLista = true;
                DatosJuego.pocionListaParaEntregar = DatosJuego.pocionCocinando;
                DatosJuego.pocionTerminadaConExito = false;
                DatosJuego.pocionCocinando = "";
            }

            if (DatosJuego.hayPocionLista && !string.IsNullOrEmpty(DatosJuego.pocionListaParaEntregar))
            {
                if (pocionArrastrableEnCaldero != null)
                {
                    pocionArrastrableEnCaldero.MostrarPocionLista(DatosJuego.pocionListaParaEntregar);
                }
            }

            ActualizarTextoMonedas();
            DatosJuego.volviendoDelMinijuego = false;
        }
        else
        {
            DatosJuego.ReiniciarDatosPartida();

            if (pocionArrastrableEnCaldero != null)
            {
                pocionArrastrableEnCaldero.OcultarPocion();
            }

            indexClienteSlot1 = 0;
            indexClienteSlot2 = 1;
            siguientePedidoPorAsignar = 2;

            if (panelPedidos != null) panelPedidos.SetActive(false);
            if (slotPedido1 != null) slotPedido1.SetActive(false);
            if (slotPedido2 != null) slotPedido2.SetActive(false);

            ActualizarTextoMonedas();
        }
    }

    void OnDestroy()
    {
        CancelInvoke(nameof(LlegadaPrimerosPedidos));
    }

    public void GuardarEstadoAntesDeMinijuego()
    {
        DatosJuego.partidaIniciada = true;
        DatosJuego.monedasGuardadas = monedasJugador;
        DatosJuego.indexSlot1Guardado = indexClienteSlot1;
        DatosJuego.indexSlot2Guardado = indexClienteSlot2;
        DatosJuego.siguientePedidoGuardado = siguientePedidoPorAsignar;

        if (referenciaCronometro != null)
        {
            referenciaCronometro.GuardarTiempoEnDatosJuego();
        }

        if (indexClienteSlot1 < listaClientes.Count)
        {
            DatosJuego.slot1ActivoGuardado = listaClientes[indexClienteSlot1].clienteActivo;
            DatosJuego.pacienciaSlot1Guardada = listaClientes[indexClienteSlot1].tiempoRestantePaciencia;
        }

        if (indexClienteSlot2 < listaClientes.Count)
        {
            DatosJuego.slot2ActivoGuardado = listaClientes[indexClienteSlot2].clienteActivo;
            DatosJuego.pacienciaSlot2Guardada = listaClientes[indexClienteSlot2].tiempoRestantePaciencia;
        }
    }

    void CargarClientes()
    {
        listaClientes.Clear();

        listaClientes.Add(new DatosCliente
        {
            nombreCliente = "Sr. Gnominges",
            pocionRequerida = "Poción de Jardinería",
            ilustracionTarjetaGrande = bocetoGnomo,
            tiempoPaciencia = 55f,
            spriteFeliz = rostroGnomoFeliz,
            spriteSerio = rostroGnomoSerio,
            spriteEnojado = rostroGnomoEnojado,
            tiempoRestantePaciencia = 55f,
            clienteActivo = false
        });

        listaClientes.Add(new DatosCliente
        {
            nombreCliente = "Sr. Duarte",
            pocionRequerida = "Poción Fuerza de Bellota",
            ilustracionTarjetaGrande = bocetoDuarte,
            tiempoPaciencia = 55f,
            spriteFeliz = rostroDuarteFeliz,
            spriteSerio = rostroDuarteSerio,
            spriteEnojado = rostroDuarteEnojado,
            tiempoRestantePaciencia = 55f,
            clienteActivo = false
        });

        listaClientes.Add(new DatosCliente
        {
            nombreCliente = "Srt. Rosa",
            pocionRequerida = "Poción Dulces Sueños",
            ilustracionTarjetaGrande = bocetoRosa,
            tiempoPaciencia = 55f,
            spriteFeliz = rostroRosaFeliz,
            spriteSerio = rostroRosaSerio,
            spriteEnojado = rostroRosaEnojado,
            tiempoRestantePaciencia = 55f,
            clienteActivo = false
        });

        listaClientes.Add(new DatosCliente
        {
            nombreCliente = "Sr. Gnominges",
            pocionRequerida = "Poción de Jardinería",
            ilustracionTarjetaGrande = bocetoGnomo,
            tiempoPaciencia = 55f,
            spriteFeliz = rostroGnomoFeliz,
            spriteSerio = rostroGnomoSerio,
            spriteEnojado = rostroGnomoEnojado,
            tiempoRestantePaciencia = 55f,
            clienteActivo = false
        });

        listaClientes.Add(new DatosCliente
        {
            nombreCliente = "Sr. Duarte",
            pocionRequerida = "Poción Fuerza de Bellota",
            ilustracionTarjetaGrande = bocetoDuarte,
            tiempoPaciencia = 55f,
            spriteFeliz = rostroDuarteFeliz,
            spriteSerio = rostroDuarteSerio,
            spriteEnojado = rostroDuarteEnojado,
            tiempoRestantePaciencia = 55f,
            clienteActivo = false
        });
    }

    void LlegadaPrimerosPedidos()
    {
        Debug.Log("¡Aparecen los pedidos iniciales!");

        if (slotPedido1 != null && listaClientes.Count > indexClienteSlot1)
        {
            slotPedido1.SetActive(true);
            listaClientes[indexClienteSlot1].clienteActivo = true;
            ActualizarSlotUI(listaClientes[indexClienteSlot1], barraPacienciaSlot1, imagenRostroSlot1, textoNombreSlot1);
        }

        if (slotPedido2 != null && listaClientes.Count > indexClienteSlot2)
        {
            slotPedido2.SetActive(true);
            listaClientes[indexClienteSlot2].clienteActivo = true;
            ActualizarSlotUI(listaClientes[indexClienteSlot2], barraPacienciaSlot2, imagenRostroSlot2, textoNombreSlot2);
        }

        if (referenciaCronometro != null && !cronometroIniciado)
        {
            referenciaCronometro.IniciarCronometro();
            cronometroIniciado = true;
        }
    }

    void Update()
    {
        if (!primerosPedidosLlamados)
        {
            if (objetivosManager != null)
            {
                if (objetivosManager.CronometroActivo)
                {
                    primerosPedidosLlamados = true;
                    LlegadaPrimerosPedidos();
                }
            }
            else
            {
                primerosPedidosLlamados = true;
                Invoke(nameof(LlegadaPrimerosPedidos), 5f);
            }
        }

        if (indexClienteSlot1 < listaClientes.Count && listaClientes[indexClienteSlot1].clienteActivo)
        {
            if (listaClientes[indexClienteSlot1].tiempoRestantePaciencia > 0)
            {
                listaClientes[indexClienteSlot1].tiempoRestantePaciencia -= Time.deltaTime;
                ActualizarSlotUI(listaClientes[indexClienteSlot1], barraPacienciaSlot1, imagenRostroSlot1, textoNombreSlot1);
            }
            else
            {
                Debug.Log("¡El cliente del Slot 1 se fue molesto!");
                AvanzarSiguienteCliente(1, fueAtendido: false);
            }
        }

        if (indexClienteSlot2 < listaClientes.Count && listaClientes[indexClienteSlot2].clienteActivo)
        {
            if (listaClientes[indexClienteSlot2].tiempoRestantePaciencia > 0)
            {
                listaClientes[indexClienteSlot2].tiempoRestantePaciencia -= Time.deltaTime;
                ActualizarSlotUI(listaClientes[indexClienteSlot2], barraPacienciaSlot2, imagenRostroSlot2, textoNombreSlot2);
            }
            else
            {
                Debug.Log("¡El cliente del Slot 2 se fue molesto!");
                AvanzarSiguienteCliente(2, fueAtendido: false);
            }
        }

        VerificarFinDeTodosLosClientes();
    }

    void ActualizarSlotUI(DatosCliente cliente, Image barra, Image rostro, TextMeshProUGUI textoNombre)
    {
        if (barra != null)
        {
            barra.fillAmount = cliente.tiempoRestantePaciencia / 55f;
            float tiempo = cliente.tiempoRestantePaciencia;

            if (tiempo >= 25f)
            {
                barra.color = Color.green;
                if (rostro != null && cliente.spriteFeliz != null) rostro.sprite = cliente.spriteFeliz;
            }
            else if (tiempo >= 10f)
            {
                barra.color = Color.yellow;
                if (rostro != null && cliente.spriteSerio != null) rostro.sprite = cliente.spriteSerio;
            }
            else
            {
                barra.color = Color.red;
                if (rostro != null && cliente.spriteEnojado != null) rostro.sprite = cliente.spriteEnojado;
            }
        }

        if (textoNombre != null)
        {
            textoNombre.text = cliente.nombreCliente;
        }
    }

    void AvanzarSiguienteCliente(int numeroSlot, bool fueAtendido)
    {
        CerrarPedido();

        if (objetivosManager == null)
        {
            objetivosManager = Object.FindFirstObjectByType<NivelObjetivosManager>();
        }

        if (objetivosManager != null)
        {
            if (fueAtendido)
                objetivosManager.RegistrarClienteAtendido();
            else
                objetivosManager.RegistrarClientePerdido();
        }

        if (numeroSlot == 1)
        {
            listaClientes[indexClienteSlot1].clienteActivo = false;

            if (siguientePedidoPorAsignar < listaClientes.Count)
            {
                indexClienteSlot1 = siguientePedidoPorAsignar;
                siguientePedidoPorAsignar++;

                listaClientes[indexClienteSlot1].clienteActivo = true;
                listaClientes[indexClienteSlot1].tiempoRestantePaciencia = 55f;
                if (slotPedido1 != null) slotPedido1.SetActive(true);
                ActualizarSlotUI(listaClientes[indexClienteSlot1], barraPacienciaSlot1, imagenRostroSlot1, textoNombreSlot1);
            }
            else
            {
                if (slotPedido1 != null) slotPedido1.SetActive(false);
            }
        }
        else if (numeroSlot == 2)
        {
            listaClientes[indexClienteSlot2].clienteActivo = false;

            if (siguientePedidoPorAsignar < listaClientes.Count)
            {
                indexClienteSlot2 = siguientePedidoPorAsignar;
                siguientePedidoPorAsignar++;

                listaClientes[indexClienteSlot2].clienteActivo = true;
                listaClientes[indexClienteSlot2].tiempoRestantePaciencia = 55f;
                if (slotPedido2 != null) slotPedido2.SetActive(true);
                ActualizarSlotUI(listaClientes[indexClienteSlot2], barraPacienciaSlot2, imagenRostroSlot2, textoNombreSlot2);
            }
            else
            {
                if (slotPedido2 != null) slotPedido2.SetActive(false);
            }
        }

        VerificarFinDeTodosLosClientes();
    }

    void VerificarFinDeTodosLosClientes()
    {
        if (finDeClientesNotificado) return;
        if (siguientePedidoPorAsignar < listaClientes.Count) return;

        bool slot1Ocupado = indexClienteSlot1 < listaClientes.Count && listaClientes[indexClienteSlot1].clienteActivo;
        bool slot2Ocupado = indexClienteSlot2 < listaClientes.Count && listaClientes[indexClienteSlot2].clienteActivo;

        if (!slot1Ocupado && !slot2Ocupado)
        {
            finDeClientesNotificado = true;
            if (objetivosManager == null)
            {
                objetivosManager = Object.FindFirstObjectByType<NivelObjetivosManager>();
            }
            if (objetivosManager != null)
            {
                objetivosManager.EvaluarResultadosNivel("¡Terminaron los pedidos del día!");
            }
        }
    }

    public void AbrirPedido(int numeroSlot)
    {
        int indexReal = (numeroSlot == 0) ? indexClienteSlot1 : indexClienteSlot2;

        if (panelPedidos != null && indexReal < listaClientes.Count)
        {
            panelPedidos.SetActive(true);

            if (imagenTarjetaGrande != null)
            {
                imagenTarjetaGrande.sprite = listaClientes[indexReal].ilustracionTarjetaGrande;
            }

            if (textoDetallePedido != null)
            {
                textoDetallePedido.text = listaClientes[indexReal].pocionRequerida;
            }
        }
    }

    public void CerrarPedido()
    {
        if (panelPedidos != null) panelPedidos.SetActive(false);
    }

    private int CalcularGananciaPorPaciencia(DatosCliente cliente)
    {
        int gananciaBase = 2;
        int bonoRapidez = 2;

        if (cliente.tiempoRestantePaciencia >= 25f)
        {
            Debug.Log("¡Entrega rápida con barra en verde! +" + bonoRapidez + " monedas extra.");
            return gananciaBase + bonoRapidez;
        }

        return gananciaBase;
    }

    public void EntregarPocionActual(string pocionEntregada)
    {
        Debug.Log("Intentando entregar poción: " + pocionEntregada);

        if (objetivosManager == null)
        {
            objetivosManager = Object.FindFirstObjectByType<NivelObjetivosManager>();
        }

        if (indexClienteSlot1 < listaClientes.Count && listaClientes[indexClienteSlot1].clienteActivo &&
            listaClientes[indexClienteSlot1].pocionRequerida == pocionEntregada)
        {
            int totalGanado = CalcularGananciaPorPaciencia(listaClientes[indexClienteSlot1]);
            monedasJugador += totalGanado;
            if (MusicaManager.Instancia != null)
            {
                MusicaManager.Instancia.ReproducirMonedas();
            }
            if (objetivosManager != null)
            {
                objetivosManager.RegistrarMonedasGanadas(totalGanado);
            }
            ActualizarTextoMonedas();
            AvanzarSiguienteCliente(1, fueAtendido: true);
            return;
        }

        if (indexClienteSlot2 < listaClientes.Count && listaClientes[indexClienteSlot2].clienteActivo &&
            listaClientes[indexClienteSlot2].pocionRequerida == pocionEntregada)
        {
            int totalGanado = CalcularGananciaPorPaciencia(listaClientes[indexClienteSlot2]);
            monedasJugador += totalGanado;
            if (MusicaManager.Instancia != null)
            {
                MusicaManager.Instancia.ReproducirMonedas();
            }
            if (objetivosManager != null)
            {
                objetivosManager.RegistrarMonedasGanadas(totalGanado);
            }
            ActualizarTextoMonedas();
            AvanzarSiguienteCliente(2, fueAtendido: true);
            return;
        }

        Debug.LogWarning("Ningún cliente activo coincide con la poción: " + pocionEntregada);
    }

    public void ActualizarTextoMonedas()
    {
        if (textoMonedas != null)
        {
            textoMonedas.text = monedasJugador.ToString();
        }
    }
}