using UnityEngine;
using UnityEngine.InputSystem;

// Extintor que se recoge y rocia con clic izquierdo
public class Extintor : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] ControladorPrimeraPersona controlador;
    [SerializeField] Transform camara;
    [SerializeField] ParticleSystem chorro;

    [Header("Uso")]
    [SerializeField] Vector3 posicionEnMano = new Vector3(0.33f, -0.42f, 0.75f);
    [SerializeField] float tamanoEnMano = 0.6f;
    [SerializeField] float alcance = 4f;
    [SerializeField] float grosor = 0.35f;

    float recogidoEn;

    public bool Recogido { get; private set; }
    public string Aviso { get; private set; } = "";

    public void Recoger()
    {
        Recogido = true;
        recogidoEn = Time.time;
        transform.SetParent(camara, false);
        transform.localPosition = posicionEnMano;
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one * tamanoEnMano;
    }

    void Update()
    {
        bool rocia = Recogido && controlador.enabled && Mouse.current != null && Mouse.current.leftButton.isPressed;

        if (rocia && !chorro.isEmitting) chorro.Play();
        else if (!rocia && chorro.isEmitting) chorro.Stop();

        Aviso = Recogido && Time.time < recogidoEn + 4f ? "Mantén clic izquierdo para rociar" : "";
        if (rocia) Apuntar();
    }

    // raycast con grosor desde la camara hacia donde se mira
    void Apuntar()
    {
        bool toca = Physics.SphereCast(camara.position, grosor, camara.forward, out RaycastHit golpe,
            alcance, Physics.AllLayers, QueryTriggerInteraction.Collide);

        if (toca && golpe.collider.TryGetComponent(out Fuego fuego))
        {
            fuego.Rociar(Time.deltaTime);
            if (!fuego.Pequeno) Aviso = "Fuego demasiado grande: ¡evacúa!";
        }
    }
}
