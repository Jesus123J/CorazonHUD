using UnityEngine;

/// <summary>
/// Animacion clasica de item de videojuego (tipo Mario / Zelda) para el corazon:
/// - FLOTA suavemente arriba y abajo.
/// - GIRA sobre su eje Y como los items que dan vueltas.
/// - LATE con doble pulso "ba-dum" como un corazon real.
/// - La SOMBRA en el piso se encoge cuando el corazon sube.
/// - Ademas puedes moverlo con las FLECHAS o WASD.
/// Todo se ajusta desde el Inspector.
/// </summary>
public class CorazonMovimiento : MonoBehaviour
{
    [Header("Flotacion (sube y baja)")]
    public float alturaFlotacion = 0.35f;
    public float velocidadFlotacion = 2f;

    [Header("Giro tipo item (vuelta sobre eje Y)")]
    public bool giroItem = true;
    public float velocidadGiro = 120f;

    [Header("Latido ba-dum")]
    public bool latido = true;
    [Range(0f, 0.5f)] public float fuerzaLatido = 0.15f;
    public float latidosPorSegundo = 1.1f;

    [Header("Mover con teclado (flechas / WASD)")]
    public float velocidadTeclado = 5f;

    [Header("Sombra (se asigna sola)")]
    public Transform sombra;
    [Tooltip("Que tan abajo del objeto queda la sombra.")]
    public float distanciaSombra = 1.2f;

    private Vector3 posicionBase;
    private Vector3 escalaBase;
    private Vector3 escalaSombraBase;

    void Start()
    {
        posicionBase = transform.position;
        escalaBase = transform.localScale;
        if (sombra != null)
            escalaSombraBase = sombra.localScale;
    }

    void Update()
    {
        // ---------- Mover con teclado ----------
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        posicionBase += new Vector3(h, v, 0f) * velocidadTeclado * Time.deltaTime;

        // ---------- Flotacion ----------
        float onda = Mathf.Sin(Time.time * velocidadFlotacion);           // -1 a 1
        float alturaActual = (onda * 0.5f + 0.5f) * alturaFlotacion;      // 0 a altura
        transform.position = posicionBase + Vector3.up * alturaActual;

        // ---------- Giro tipo item ----------
        if (giroItem)
            transform.Rotate(0f, velocidadGiro * Time.deltaTime, 0f);

        // ---------- Latido doble (ba-dum) ----------
        float pulso = 1f;
        if (latido)
        {
            float t = (Time.time * latidosPorSegundo) % 1f;
            float beat = Golpe(t, 0f) + Golpe(t, 0.22f) * 0.6f;
            pulso = 1f + beat * fuerzaLatido;
        }
        transform.localScale = escalaBase * pulso;

        // ---------- Sombra ----------
        if (sombra != null)
        {
            sombra.position = new Vector3(posicionBase.x, posicionBase.y - distanciaSombra, 0f);
            // Cuanto mas alto flota el corazon, mas chica y tenue la sombra
            float factor = 1f - (alturaActual / Mathf.Max(alturaFlotacion, 0.01f)) * 0.35f;
            sombra.localScale = escalaSombraBase * factor;
        }
    }

    // Campana suave: vale 1 justo en "centro" y cae rapido a 0 (forma del pulso del latido)
    private float Golpe(float t, float centro)
    {
        float d = (t - centro) / 0.06f;
        return Mathf.Exp(-d * d);
    }
}
