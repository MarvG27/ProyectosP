using UnityEngine;

public class Generador : MonoBehaviour
{
    public GameObject[] objeto;
    public float tiempoEntreSpawn = 1.5f;

    // Aquí guardaremos la referencia a tu caja
    private BoxCollider2D cajaDeSpawn;

    void Start()
    {
        // 1. Buscamos el BoxCollider2D que le pusiste a este objeto
        cajaDeSpawn = GetComponent<BoxCollider2D>();

        // (Seguridad) Por si se te olvidó ponerlo
        if (cajaDeSpawn == null)
        {
            Debug.LogError("¡Oye! Este script necesita un BoxCollider2D para saber dónde generar.");
        }

        InvokeRepeating("Elegir", 1f, tiempoEntreSpawn);
    }

    void Elegir()
    {
        // Si no hay caja, no hacemos nada para evitar errores
        if (cajaDeSpawn == null) return;

        // 2. PREGUNTAMOS LOS LÍMITES DE LA CAJA
        // bounds.min.x es el borde izquierdo
        // bounds.max.x es el borde derecho
        float xIzquierda = cajaDeSpawn.bounds.min.x;
        float xDerecha = cajaDeSpawn.bounds.max.x;

        // 3. Elegimos un punto al azar entre esos dos bordes
        float xAleatoria = Random.Range(xIzquierda, xDerecha);

        // Usamos la altura (Y) donde está el objeto actualmente
        float alturaY = transform.position.y;

        // Z siempre en 0 para que se vea
        Vector3 posicionNacimiento = new Vector3(xAleatoria, alturaY, 0f);

        // Instanciamos
        int resultado = Random.Range(0, objeto.Length);
        Instantiate(objeto[resultado], posicionNacimiento, Quaternion.identity);
    }
}