using UnityEngine;
using UnityEngine.AI;

// Un foco de fuego. Está apagado hasta que empieza la emergencia.
// Encendido, quema al jugador que entra en su zona.
public class Fuego : MonoBehaviour
{
    [Header("Partes del fuego")]
    [SerializeField] ParticleSystem llamas;
    [SerializeField] ParticleSystem humo;
    [SerializeField] Light luz;
    [SerializeField] AudioSource sonido;
 
    [Header("Luz")]
    [SerializeField] float intensidadLuz = 3f;
    [SerializeField] float velocidadParpadeo = 8f;

    [Header("Propagacion")]
    [SerializeField] float segundosDeRetraso;
    [SerializeField] float tamanoMaximo = 1.5f;
    [SerializeField] float segundosEnCrecer = 40f;

    [Header("Extintor")]
    [SerializeField] float tamanoApagable = 1.25f;
    [SerializeField] float segundosParaApagar = 2f;

    NavMeshObstacle obstaculo;
    float rociado;
    bool encendido;

    public bool Pequeno => transform.localScale.x <= tamanoApagable;
    SaludJugador jugadorDentro;   // el jugador, mientras esté dentro de la zona del fuego
 
    void Awake()
    {
        luz.enabled = false;

        // no recorta el camino hasta que arde
        obstaculo = GetComponent<NavMeshObstacle>();
        obstaculo.enabled = false;
    }

    // La llama el evento "Al Iniciar Emergencia" del GestorEmergencia.
    public void Encender()
    {
        Invoke(nameof(Arder), segundosDeRetraso);
    }

    void Arder()
    {
        encendido = true;
        obstaculo.enabled = true;
        llamas.Play();
        humo.Play();
        luz.enabled = true;
        sonido.Play();
    }
 
    void Update()
    {
        if (!encendido)
        {
            return;
        }

        // crece poco a poco
        float paso = (tamanoMaximo - 1f) / segundosEnCrecer * Time.deltaTime;
        float tamano = Mathf.MoveTowards(transform.localScale.x, tamanoMaximo, paso);
        transform.localScale = Vector3.one * tamano;
        // las llamas se achican mientras se rocia
        llamas.transform.localScale = Vector3.one * tamano * (1f - 0.6f * rociado / segundosParaApagar);
        humo.transform.localScale = Vector3.one * tamano;

        // PerlinNoise da números entre 0 y 1 que cambian suave: la luz titila como una llama.
        float ruido = Mathf.PerlinNoise(Time.time * velocidadParpadeo, 0f);
        luz.intensity = intensidadLuz * (0.6f + 0.4f * ruido);
 
        // Mientras el jugador siga dentro, lo mantiene en llamas.
        if (jugadorDentro != null)
        {
            jugadorDentro.Prender();
        }
    }
 
    // el extintor solo puede con los fuegos pequeños
    public void Rociar(float segundos)
    {
        if (!encendido || !Pequeno) return;
        rociado += segundos;
        if (rociado >= segundosParaApagar) Apagar();
    }

    void Apagar()
    {
        encendido = false;
        llamas.Stop();
        humo.Stop();
        luz.enabled = false;
        sonido.Stop();
        obstaculo.enabled = false;
        GetComponent<Collider>().enabled = false;
    }

    // Unity llama a estas dos funciones cuando algo entra o sale del Box Collider con Is Trigger.
    void OnTriggerEnter(Collider otro)
    {
        SaludJugador salud = otro.GetComponent<SaludJugador>();
        if (salud != null)
        {
            jugadorDentro = salud;
        }
    }
 
    void OnTriggerExit(Collider otro)
    {
        if (otro.GetComponent<SaludJugador>() != null)
        {
            jugadorDentro = null;
        }
    }
}
