using UnityEngine;

public class MovimientoCaida : MonoBehaviour
{
    public float velocidadInicial = 3f;
    public float aceleracion = 0.1f; // Qué tan rápido aumenta la dificultad

    void Update()
    {
        // FÓRMULA DE DIFICULTAD:
        // Velocidad = Base + (TiempoJugado * Aceleración)
        // Time.timeSinceLevelLoad es el tiempo desde que cargó la escena (0, 1, 2, 3...)
        float velocidadActual = velocidadInicial + (Time.timeSinceLevelLoad * aceleracion);

        // Opcional: Poner un límite para que no sea IMPOSIBLE
        // Mathf.Clamp(valor, minimo, maximo)
        velocidadActual = Mathf.Clamp(velocidadActual, velocidadInicial, 15f);

        // Movemos el objeto hacia abajo
        transform.Translate(Vector2.down * velocidadActual * Time.deltaTime);
    }
}