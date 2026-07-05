using UnityEngine;

/// <summary>
/// TRANSFORMACION: ROTACION
/// Gira el objeto de forma constante alrededor del eje elegido.
/// - Eje Z (0,0,1) = giro plano tipo reloj (clasico en 2D).
/// - Eje Y (0,1,0) = vuelta tipo item de videojuego.
/// </summary>
public class RotacionObjeto : MonoBehaviour
{
    [Tooltip("Eje de giro. Z = giro plano 2D, Y = vuelta tipo item.")]
    public Vector3 eje = new Vector3(0f, 0f, 1f);

    [Tooltip("Grados por segundo. Negativo = sentido contrario.")]
    public float velocidad = 90f;

    void Update()
    {
        // Cada frame gira un poquito: velocidad (grados/seg) * tiempo del frame
        transform.Rotate(eje.normalized * velocidad * Time.deltaTime);
    }
}
