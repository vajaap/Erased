using UnityEngine;

public class MaskSkript : MonoBehaviour
{
 
    public float speed =1f;  
    public float height =2f; 
    public Sprite[] maskSprites;
    public float maskType;
    public float maskColor;
    public GameObject E;
    public mask_manager mm;
    public player_movement pm;
    bool canPress;
    private Vector2 startPosition;

    void Start()
    {
        startPosition = transform.position;
        mm=  GameObject.Find("player").GetComponent<mask_manager>();
        pm=  GameObject.Find("player").GetComponent<player_movement>();
        maskType = pm.lastType;
        maskColor = pm.lastColor;
    }

    void Update()
    {
        transform.gameObject.GetComponent<SpriteRenderer>().sprite = maskSprites[(int)maskType];
        float movement = Mathf.Sin(Time.time * speed) * height; 
      
        transform.position = new Vector2(transform.position.x, startPosition.y + movement);

        if(canPress)
        {
            if(Input.GetKeyDown("e"))
            {
                mm.currentMask = maskType;
                mm.currentBoja = maskColor;
                mm.health = 20; 
                Object.Destroy(this.gameObject);
            }
        }

    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag=="Player")
        {
            canPress=true;
            E.gameObject.SetActive(true);
 
        }

    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.tag=="Player")
        {
            canPress = false;
            E.gameObject.SetActive(false);
        }
    }
}