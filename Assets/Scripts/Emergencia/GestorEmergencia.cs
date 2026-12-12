using System;
using UnityEngine;
using UnityEngine.Events;

public class GestorEmergencia : MonoBehaviour
{

    [SerializeField] float segundosAntesDeEmpezar = 5f;
    [SerializeField] UnityEvent alIniciarEmergencia;

    public bool Iniciada { get; private set; }

    void Start()
    {
        Invoke(nameof(IniciarEmergencia), segundosAntesDeEmpezar);
    }

    public void IniciarEmergencia()
    {
        // solo una vez aunque se pulse antes de tiempo
        if (Iniciada) return;
        Iniciada = true;

        Debug.Log("!Empezo la emergencia!");
        alIniciarEmergencia.Invoke();
    }
}
