using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class PersonaEvacuando : MonoBehaviour
{
    [SerializeField] Transform puntoEncuentro;
    [SerializeField] Transform cuerpo;
    [SerializeField] float alturaRebote = 0.12f;
    [SerializeField] float pasosPorSegundo = 3f;

    [Header("Rutina y evacuacion")]
    [SerializeField] float radioPaseo = 7f;
    [SerializeField] float velocidadMinima = 2.5f;
    [SerializeField] float velocidadMaxima = 4.5f;
    [SerializeField] float radioEncuentro = 4f;

    [Header("Desorientada")]
    [SerializeField] bool desorientada;
    [SerializeField] bool atrapada;
    [SerializeField] Transform jugador;

    NavMeshAgent agente;
    Vector3 positionCuerpo;
    Vector3 puntoInicio;
    float velocidadEvacuar;
    float paradaNormal;
    float espera;
    bool evacuando;
    bool siguiendo;

    public bool Atrapada => atrapada;
    public bool Salvada { get; private set; }

    public bool AlAlcance => evacuando && desorientada && !siguiendo
        && Vector3.Distance(transform.position, jugador.position) < 2.5f;

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
        positionCuerpo = cuerpo.localPosition;
        puntoInicio = transform.position;
        paradaNormal = agente.stoppingDistance;

        velocidadEvacuar = Random.Range(velocidadMinima, velocidadMaxima);
        agente.speed = velocidadEvacuar * 0.5f;
        agente.avoidancePriority = Random.Range(20, 80);
        espera = Random.Range(0f, 3f);
    }

    public void Evacuar()
    {
        evacuando = true;
        agente.speed = velocidadEvacuar;

        if (desorientada)
        {
            agente.ResetPath();
        }
        else
        {
            IrAlEncuentro();
        }
    }

    void IrAlEncuentro()
    {
        // cada persona busca su propio sitio
        Vector2 sitio = Random.insideUnitCircle * radioEncuentro;
        agente.SetDestination(puntoEncuentro.position + new Vector3(sitio.x, 0f, sitio.y));
    }

    void Update()
    {
        if (!evacuando)
        {
            if (!atrapada) Pasear();
        }
        else if (desorientada)
        {
            EsperarGuia();
        }

        float rapidez = agente.velocity.magnitude / agente.speed;
        float rebote = Mathf.Abs(Mathf.Sin(Time.time * pasosPorSegundo * Mathf.PI)) * alturaRebote * rapidez;
        cuerpo.localPosition = positionCuerpo + Vector3.up * rebote;
    }

    // camina entre aulas y pasillo mientras no suena la alarma
    void Pasear()
    {
        if (agente.pathPending || agente.velocity.sqrMagnitude > 0.01f)
        {
            return;
        }

        espera -= Time.deltaTime;
        if (espera > 0f)
        {
            return;
        }
        espera = Random.Range(1f, 4f);

        Vector2 paso = Random.insideUnitCircle * radioPaseo;
        Vector3 destino = puntoInicio + new Vector3(paso.x, 0f, paso.y);
        bool hayPiso = NavMesh.SamplePosition(destino, out NavMeshHit punto, 1f, NavMesh.AllAreas);
        if (hayPiso && Mathf.Abs(punto.position.y - puntoInicio.y) < 1f)
        {
            agente.SetDestination(punto.position);
        }
    }

    void EsperarGuia()
    {
        if (!siguiendo)
        {
            // con E cerca de ella empieza a seguir
            siguiendo = AlAlcance && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;

            // no tapa las puertas al seguir
            if (siguiendo) cuerpo.GetComponentInChildren<Collider>().enabled = false;
            return;
        }

        // al llegar al patio sigue sola
        if (Vector3.Distance(transform.position, puntoEncuentro.position) < radioEncuentro + 2f)
        {
            desorientada = false;
            Salvada = true;
            agente.stoppingDistance = paradaNormal;
            IrAlEncuentro();
            return;
        }

        agente.stoppingDistance = 1.5f;
        agente.SetDestination(jugador.position);
    }
}
