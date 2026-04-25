using UnityEngine;

public class bullet_behaviour : MonoBehaviour
{
    public Rigidbody2D rb;


    public float TTL = 5f;
    public float speed;
    public player_attack playerAttack;
    public player_movement pm;
    public Vector2 direction;
    public GameObject player;
    public bool passThrue;
    public bool explode;
    bool boom;
    public float sinceBoom;
    float angled;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.Find("player");
        playerAttack = player.GetComponent<player_attack>();
        pm = player.GetComponent<player_movement>();
        direction = playerAttack.direction;
        angled = pm.angle;
        
        transform.eulerAngles = new Vector3(0,0,angled);
    }

    void Update()
    {
        rb.linearVelocity = direction*speed;

        TTL -= Time.deltaTime;
        if(TTL < 0) Object.Destroy(this.gameObject);
        if(boom)
        {
            sinceBoom +=Time.deltaTime;
        }
        if(sinceBoom>1f)
        {
             Object.Destroy(this.gameObject);
        }

    }
     void OnCollisionEnter2D(Collision2D collision)
    {
        if(explode)
        {
            this.gameObject.transform.GetChild(0).gameObject.SetActive(true);
            transform.gameObject.GetComponent<SpriteRenderer>().enabled = false;
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
            boom = true;
        }
        else
        {
            if(!passThrue || collision.gameObject.tag !="Enemy")
            {

            Object.Destroy(this.gameObject);
            }
        }
    }     
    void OnTriggerEnter2D(Collider2D collision)
    {
                if(explode)
        {
              this.gameObject.transform.GetChild(0).gameObject.SetActive(true);
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
            boom = true;
        }
        else
        {
            if(!passThrue || collision.gameObject.tag !="Enemy")
            {

            Object.Destroy(this.gameObject);
            }

        }

    }
}
