using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float playerJumpForce = 20f;
    public float playerSpeed = 5f;
    public Sprite[] mySprites;
    public Sprite arrowSprite;
    public float arrowSpeed = 10f;
    public float fallThreshold = -10f;
    private int index = 0;

    private Rigidbody2D myrigidbody2D;
    private SpriteRenderer mySpriteRenderer;

    void Start()
    {
        myrigidbody2D = GetComponent<Rigidbody2D>();
        mySpriteRenderer = GetComponent<SpriteRenderer>();
        StartCoroutine(WalkCoRutine());
        
        // Crear CoinCounter si no existe
        if (FindObjectOfType<CoinCounter>() == null)
        {
            GameObject coinCounterObj = new GameObject("CoinCounter");
            coinCounterObj.AddComponent<CoinCounter>();
            Debug.Log("CoinCounter creado automáticamente");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            myrigidbody2D.linearVelocity = new Vector2(myrigidbody2D.linearVelocity.x,playerJumpForce);
        }
        myrigidbody2D.linearVelocity = new Vector2(playerSpeed, myrigidbody2D.linearVelocity.y);
        if (Input.GetKeyDown(KeyCode.E))
        {
            ShootArrow();
        }
        
        // Detectar si el jugador se cae
        if (transform.position.y < fallThreshold)
        {
            PlayerDeath();
        }
    }

    void ShootArrow()
    {
        if (arrowSprite == null) return;
        
        AudioManager.PlayShootSound();
        
        GameObject arrow = new GameObject("Arrow");
        arrow.transform.position = transform.position + Vector3.right;
        
        SpriteRenderer sr = arrow.AddComponent<SpriteRenderer>();
        sr.sprite = arrowSprite;
        
        Rigidbody2D rb = arrow.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.linearVelocity = new Vector2(arrowSpeed, 0);
        
        BoxCollider2D collider = arrow.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        
        Destroy(arrow, 5f);
    }

    IEnumerator WalkCoRutine()
    {
        yield return new WaitForSeconds(0.05f);
        mySpriteRenderer.sprite = mySprites[index];
        index++;
        if (index == 8)
        {
            index = 0;
        }
        StartCoroutine(WalkCoRutine());
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("ItemGood"))
        {
            CoinCounter.AddCoin();
            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("ItemBad"))
        {
            Destroy(collision.gameObject);
            PlayerDeath();
        }
        else if (collision.CompareTag("DeathZone"))
        {
            PlayerDeath();
        }
        else if (collision.gameObject.GetComponent<Enemy>() != null)
        {
            Debug.Log("Colisión trigger detectada con enemigo: " + collision.gameObject.name);
            PlayerDeath();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Colisión normal detectada con: " + collision.gameObject.name);
        Enemy enemy = collision.gameObject.GetComponent<Enemy>();
        if (enemy != null)
        {
            Debug.Log("Colisión normal con enemigo detectada");
            PlayerDeath();
        }
    }

    void PlayerDeath()
    {
        Debug.Log("Jugador muerto");
        AudioManager.PlayDeathSound();
        GameOverManager.ShowGameOver();
        // Desactivar el gameobject en lugar de destruirlo inmediatamente
        gameObject.SetActive(false);
    }

}