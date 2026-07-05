using UnityEngine;

/// <summary>
/// TRANSFORMACION: TRASLACION
/// Mueve el objeto de ida y vuelta (ping-pong) a lo largo de una direccion,
/// partiendo de su posicion inicial.
/// - Direccion (1,0,0) = horizontal.
/// - Direccion (0,1,0) = vertical.
/// </summary>
public class TraslacionObjeto : MonoBehaviour
{
    [Tooltip("Direccion del recorrido. X = horizontal, Y = vertical.")]
    public Vector3 direccion = new Vector3(1f, 0f, 0f);

    [Tooltip("Largo total del recorrido en unidades.")]
    public float distancia = 3f;

    [Tooltip("Velocidad del recorrido en unidades por segundo.")]
    public float velocidad = 2f;

    private Vector3 posicionInicial;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        // PingPong hace que el valor vaya de 0 a distancia y regrese, una y otra vez.
        // Restamos distancia/2 para que el recorrido quede centrado en la posicion inicial.
        float desplazamiento = Mathf.PingPong(Time.time * velocidad, distancia) - distancia * 0.5f;
        transform.position = posicionInicial + direccion.normalized * desplazamiento;
    }
}
