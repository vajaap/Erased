using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
/*
1- basic mask - auto shoot,normani dash
2- plague mask - shoot kriz pirce+pioison,normani dash
3- magic mask - ecploding  shots,normani dash
                                                                                                     4- ender mask - teleport sa shock wave
5- demon mask - flamethrower + normal dash

*/




public class mask_manager : MonoBehaviour
{

    public Sprite[] maskSprites;
    public Sprite[] maskMiniSprites;

    public Image maskDisplay;
    public GameObject maskMiniDisplay;
    public float currentMask = 1f;
    public float currentBoja = 0f;
    public player_attack pa;
    public player_movement pm;
    
    public GameObject flame;
    public GameObject Did;

    public float health = 20f;
    public float sinceLoss=0f;
    public float maxWithout = 3f;
    public float maloLakse = 0.5f;
    public float sinceGotShot;
    public float sinceded;
    bool umrosi;
    void Start()
    {
        
    }

    void Update()
    {
        sinceGotShot += Time.deltaTime;
 
        if(Input.GetKeyDown("r"))
        {
           Application.LoadLevel(Application.loadedLevel);
        }
        if(umrosi)
        {
        sinceded+=Time.deltaTime;
        if(sinceded > 3)
        {
            Application.LoadLevel(Application.loadedLevel);

        }
        }
        
        if(sinceLoss>maxWithout)
        {
            
                    Did.SetActive(true);
            //tu se umire permenently
            umrosi = true;
        }
        if(currentMask == 0)
        {
            sinceLoss+=Time.deltaTime;
        }
        else
        {
            sinceLoss = 0f;
        }
        if(health <=0)
        {
            currentMask = 0;
            currentBoja = 0;
            flame.SetActive(false);
        }


        maskMiniDisplay.GetComponent<SpriteRenderer>().sprite = maskMiniSprites[(int)currentMask];
        maskDisplay.sprite = maskSprites[(int)currentMask];
        pa.mask = currentMask;
        pm.mask = currentMask;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(maloLakse<sinceGotShot)
        {


        if(collision.gameObject.tag == "evilBullet")
        {
            health -=3;
        }
        if(collision.gameObject.tag == "evilExplosin")
        {
            health -= 5;
        }
        }
    }

        void OnTriggerEnter2D(Collider2D collision)
    {
        if(maloLakse<sinceGotShot)
        {


        if(collision.gameObject.tag == "evilBullet")
        {
            health -=3;
        }
        if(collision.gameObject.tag == "evilExplosin")
        {
            health -= 5;
        }
        }
    }


    
    void OnCollisionStay2D(Collision2D collision)
    {

        if(collision.gameObject.tag == "flame")
        {
            health -=5*Time.deltaTime;
        }
    
    }

        void OnTriggerStay2D(Collider2D collision)
    {

        if(collision.gameObject.tag == "flame")
        {
            health -=5*Time.deltaTime;
        }
    }
}

