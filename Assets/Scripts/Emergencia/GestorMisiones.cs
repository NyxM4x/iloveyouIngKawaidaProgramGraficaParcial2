using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Misiones, cronometro y pantalla de resultados
public class GestorMisiones : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] GestorEmergencia emergencia;
    [SerializeField] SaludJugador salud;
    [SerializeField] ControladorPrimeraPersona controlador;

    [Header("Alarma y puerta")]
    [SerializeField] Transform pulsador;
    [SerializeField] Transform bisagra;
    [SerializeField] NavMeshObstacle obstaculoPuerta;
    [SerializeField] Bounds aulaPuerta;
    [SerializeField] Extintor extintor;

    [Header("Tiempo")]
    [SerializeField] float segundosParaRescatar = 240f;

    [Header("Interfaz")]
    [SerializeField] TMP_Text textoMisiones;
    [SerializeField] TMP_Text textoAviso;
    [SerializeField] TMP_Text textoResultados;
    [SerializeField] GameObject fondoResultados;

    PersonaEvacuando[] personas;
    int totalAtrapadas;
    int salvadas;
    float tiempo;
    bool alarmaPulsada;
    bool puertaCerrada;
    bool terminado;

    void Start()
    {
        personas = FindObjectsByType<PersonaEvacuando>(FindObjectsInactive.Exclude);
        totalAtrapadas = personas.Count(p => p.Atrapada);
        obstaculoPuerta.enabled = false;
        fondoResultados.SetActive(false);
        textoAviso.text = "";
    }

    void Update()
    {
        if (puertaCerrada)
        {
            bisagra.localRotation = Quaternion.RotateTowards(bisagra.localRotation, Quaternion.identity, 300f * Time.deltaTime);
        }

        if (terminado)
        {
            // al morir la R ya la atiende SaludJugador
            if (!salud.Derrotado && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            return;
        }

        if (emergencia.Iniciada) tiempo += Time.deltaTime;
        salvadas = personas.Count(p => p.Atrapada && p.Salvada);

        if (salud.Derrotado) Terminar(salud.Asfixiado ? "FRACASO: TE ASFIXIASTE" : "FRACASO: TE QUEMASTE");
        else if (salvadas == totalAtrapadas) Terminar("ÉXITO: EVACUACIÓN COMPLETA");
        else if (tiempo >= segundosParaRescatar) Terminar("FRACASO: SE ACABÓ EL TIEMPO");
        else
        {
            Interactuar();
            textoMisiones.text = ListaMisiones();
            if (emergencia.Iniciada) textoMisiones.text += "\nTiempo " + Reloj(segundosParaRescatar - tiempo);
        }
    }

    void Interactuar()
    {
        bool pulsaE = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
        textoAviso.text = "";

        PersonaEvacuando cercana = personas.FirstOrDefault(p => p.AlAlcance);
        if (cercana != null)
        {
            textoAviso.text = cercana.Atrapada ? "E - Rescatar" : "E - Guiar";
        }
        else if (!emergencia.Iniciada && Cerca(pulsador))
        {
            textoAviso.text = "E - Pulsar la alarma";
            if (pulsaE)
            {
                alarmaPulsada = true;
                emergencia.IniciarEmergencia();
            }
        }
        else if (emergencia.Iniciada && !puertaCerrada && Cerca(bisagra))
        {
            if (AlguienEnElAula())
            {
                textoAviso.text = "Aún hay alguien dentro del aula";
                return;
            }

            textoAviso.text = "E - Cerrar la puerta";
            if (pulsaE)
            {
                puertaCerrada = true;
                obstaculoPuerta.enabled = true;
            }
        }
        else if (!extintor.Recogido && Cerca(extintor.transform))
        {
            textoAviso.text = "E - Coger el extintor";
            if (pulsaE) extintor.Recoger();
        }

        if (textoAviso.text == "") textoAviso.text = extintor.Aviso;
    }

    bool Cerca(Transform objeto)
    {
        Vector3 distancia = objeto.position - controlador.transform.position;
        bool mismoPiso = distancia.y > -0.5f && distancia.y < 2f;
        return mismoPiso && new Vector2(distancia.x, distancia.z).magnitude < 2f;
    }

    // evita encerrar a alguien al cerrar
    bool AlguienEnElAula()
    {
        return aulaPuerta.Contains(controlador.transform.position + Vector3.up)
            || personas.Any(p => aulaPuerta.Contains(p.transform.position + Vector3.up));
    }

    void Terminar(string titulo)
    {
        terminado = true;
        if (!salud.Derrotado)
        {
            controlador.enabled = false;
            salud.Detener();
        }

        textoMisiones.text = "";
        textoAviso.text = "";
        textoResultados.text = titulo
            + "\n\nTiempo de evacuación: " + Reloj(tiempo)
            + "\nPersonas salvadas: " + salvadas + "/" + totalAtrapadas
            + "\n\n" + ListaMisiones()
            + "\n\nPulsa R para reiniciar";
        textoResultados.gameObject.SetActive(true);
        fondoResultados.SetActive(true);
    }

    string ListaMisiones()
    {
        return Marca(alarmaPulsada) + " Pulsar la alarma"
            + "\n" + Marca(puertaCerrada) + " Cerrar la puerta del aula con fuego"
            + "\n" + Marca(salvadas == totalAtrapadas) + " Rescatar atrapadas " + salvadas + "/" + totalAtrapadas;
    }

    static string Marca(bool hecha) => hecha ? "[X]" : "[  ]";

    static string Reloj(float segundos)
    {
        int total = Mathf.CeilToInt(segundos);
        return total / 60 + ":" + (total % 60).ToString("00");
    }
}
