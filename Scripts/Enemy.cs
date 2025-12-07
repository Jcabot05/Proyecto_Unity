using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float health = 1f;
    public float fallThreshold = -10f;
    
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = new Vector2(-moveSpeed, rb.linearVelocity.y);
        
        // Congelar rotación para mantener posición erguida
        rb.freezeRotation = true;
    }

    void Update()
    {
        // Movimiento constante hacia la izquierda
        rb.linearVelocity = new Vector2(-moveSpeed, rb.linearVelocity.y);
        
        // Mantener la rotación en 0 (posición erguida)
        transform.rotation = Quaternion.identity;
        
        // Si cae mucho, destruir (junto con el jugador)
        if (transform.position.y < fallThreshold)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Arrow")
        {
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Si colisiona con el jugador
        if (collision.gameObject.GetComponent<PlayerController>() != null)
        {
            Debug.Log("Enemigo chocó con el jugador");
            Destroy(collision.gameObject); // Mata al jugador
        }
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
