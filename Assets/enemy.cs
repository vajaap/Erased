using UnityEngine;
using UnityEngine.AI;

public class enemy : MonoBehaviour
{
    public Transform target1;
    public float[] distanceToShoot;
    public int type;
    float sinceShot;
    public GameObject bullet0Prefab;
    public GameObject bullet1Prefab;
    public GameObject bullet2Prefab;
    Rigidbody2D rb;
    [Header("Flame Settings")]
    public GameObject flameObject; 
    public float flameRange = 2.5f;
    public float flameOrbitDistance = 1.0f; 
    [Tooltip("Adjust this if the flame points the wrong way (try 90, 180, or -90)")]
    public float flameRotationOffset = 0f; 

    public GameObject deathParticles;
    public float health = 20f;
    public bool poisoned;
    float sincePoison;
    public float poisonDamage;
    public float poisonDuration;
    public float explosionDamage;
    public float hitDamage;
    public Sprite[] maskMiniSprites;
    public GameObject maskMiniDisplay;
    public GameObject dropAMask;
    public GameObject[] droppedMasks;
    public float boja;
    private NavMeshAgent agent;
    public GameObject player;
    public Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.Find("player");
        if (player != null) target1 = player.transform;
        
        // Ensure type 4 is possible
        type = (int)Random.Range(1f, 5.0f); 
        boja = (int)Random.Range(1f, 5.9f);
        
        agent.updateRotation = false;
        agent.updateUpAxis = false;

        if (flameObject != null) flameObject.SetActive(false);
    }

    void Update()
    {
        float horizontalIn = rb.linearVelocity.x;
        float verticalIn= rb.linearVelocity.y; 
            if(verticalIn>0 && horizontalIn==0)
            {
                animator.SetBool("up",true);
                animator.SetBool("right",false);
            }
            else if(verticalIn<0 && horizontalIn==0)
            {
                animator.SetBool("up",true);
                animator.SetBool("right",false);
            }
            else if(horizontalIn>0)
            {
                animator.SetBool("up",false);
                animator.SetBool("right",true);

                transform.localScale = new Vector3(1,1,1);
            }
            else if(horizontalIn<0)
            {
                animator.SetBool("up",false);
                animator.SetBool("right",true);
                transform.localScale = new Vector3(-1,1,1);
               
            }
            else
            {
                
                animator.SetBool("up",false);
                animator.SetBool("right",false);
            }
        if (maskMiniSprites.Length > type)
            maskMiniDisplay.GetComponent<SpriteRenderer>().sprite = maskMiniSprites[type];

        if(poisoned && sincePoison < poisonDuration)
        {
            sincePoison += Time.deltaTime;
            health -= Time.deltaTime * poisonDamage;
        }

        if (target1 == null) return;

        sinceShot += Time.deltaTime;
        agent.SetDestination(target1.position);

        Vector3 diff = target1.position - transform.position;
        float distance = diff.magnitude;

        if (type == 4)
        {
            if (distance <= flameRange)
            {
                RotateAndPositionFlame(diff);
            }
            else
            {
                if (flameObject != null) flameObject.SetActive(false);
            }
        }
        else if (type < distanceToShoot.Length && distance < distanceToShoot[type])
        {
            if (sinceShot > 1f)
            {
                sinceShot = 0f;
                float currentAngle = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;
                PerformAttack(currentAngle, diff.normalized);
            }
        }

        if(health <= 0f)
        {
            if (player != null)
            {
                player.GetComponent<player_movement>().lastType = type;
                player.GetComponent<player_movement>().lastColor = boja;
            }
            Instantiate(dropAMask, transform.position, Quaternion.identity);
            Destroy(this.gameObject);
        }
    }

    void RotateAndPositionFlame(Vector3 diff)
    {
        if (flameObject == null) return;
        if (!flameObject.activeSelf) flameObject.SetActive(true);

        // 1. Position: Move the flame to orbit the enemy
        flameObject.transform.position = transform.position + (diff.normalized * flameOrbitDistance);

        // 2. Rotation: Calculate angle and add the offset
        float angle = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;
        flameObject.transform.rotation = Quaternion.Euler(0, 0, angle + flameRotationOffset);
    }

    void PerformAttack(float angle, Vector2 dir)
    {
        switch (type)
        {
            case 1: SpawnBullet(bullet0Prefab, dir); break;
            case 2:
                float[] offsets = { 0, 20f, -20f };
                foreach (float offset in offsets)
                {
                    float rad = (angle + offset) * Mathf.Deg2Rad;
                    Vector2 spreadDir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
                    SpawnBullet(bullet1Prefab, spreadDir);
                }
                break;
            case 3: SpawnBullet(bullet2Prefab, dir); break;
        }
    }

    void SpawnBullet(GameObject prefab, Vector2 direction)
    {
        Vector3 spawnPos = transform.position + (Vector3)direction * 1.5f;
        GameObject b = Instantiate(prefab, spawnPos, Quaternion.identity);
        Collider2D bCol = b.GetComponent<Collider2D>();
        Collider2D eCol = GetComponent<Collider2D>();
        if (bCol != null && eCol != null) Physics2D.IgnoreCollision(bCol, eCol);
        evilBulletBehaviour bulletScript = b.GetComponent<evilBulletBehaviour>();
        if (bulletScript != null) bulletScript.direction = direction;
    }

    void OnCollisionEnter2D(Collision2D collision) { HandleDamage(collision.collider); }
    void OnTriggerEnter2D(Collider2D collision) { HandleDamage(collision); }

    void OnTriggerStay2D(Collider2D col)
    {

        if(col.gameObject.CompareTag("flames")) health -= 12 * Time.deltaTime;
    }

    void HandleDamage(Collider2D col)
    {
        if(col.gameObject.CompareTag("Bullet"))
        {
            var bullet = col.gameObject.GetComponent<bullet_behaviour>();
            if(bullet != null)
            {
                if(bullet.passThrue) { poisoned = true; sincePoison = 0f; }
                else if(bullet.explode) health -= explosionDamage;
                else health -= hitDamage;
            }
        }
    }
}