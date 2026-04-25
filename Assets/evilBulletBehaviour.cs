using UnityEngine;

public class evilBulletBehaviour : MonoBehaviour
{
    public Rigidbody2D rb;
    public float TTL = 5f;
    public float speed;
    public Vector2 direction;
    public bool passThrue;
    public bool explode;
    
    private bool boom;
    private float sinceBoom;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (!boom)
        {
            rb.linearVelocity = direction * speed; // Bullet moves in the assigned direction
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            sinceBoom += Time.deltaTime;
            if (sinceBoom > 1f) Destroy(gameObject); // Cleanup after explosion
        }

        TTL -= Time.deltaTime;
        if (TTL < 0) Destroy(gameObject); // Cleanup after lifetime ends
    }

    void HandleImpact(GameObject other)
    {
        // Don't hit other enemies if passThrue is on
        if (other.CompareTag("Enemy") && passThrue) return;
        // Never explode on an enemy (the shooter)
        if (other.CompareTag("Enemy") && explode) return;

        if (explode)
        {
            transform.GetChild(0).gameObject.SetActive(true);
            transform.gameObject.GetComponent<SpriteRenderer>().enabled = false;
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
            boom = true;
        }
        else if (!passThrue || !other.CompareTag("Enemy"))
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D col) => HandleImpact(col.gameObject);
    void OnTriggerEnter2D(Collider2D other) => HandleImpact(other.gameObject);
}