using UnityEngine;

public class player_movement : MonoBehaviour
{
    public Rigidbody2D rb;

    float verticalIn;
    float horizontalIn; 
    public float moveSpeedRun = 0.1f;
    public float moveSpeedDash = 0.1f;
    public float dashDuration;
    float moveSpeed = 0.1f;
    public Vector2 mousePos;
    Vector3 worldPoint;
    bool dashing;
    float sinceDash;
    public float dashColldown;
    public float dashRestoreTime = 1f;
    public float mask;
    public float angle;
    public GameObject rotationAxies;
    public Animator animator;
    public float lastType=1;
    public float lastColor=0;
    AudioSource audioSource;
    public AudioSource sorc;
    public AudioSource wolkll;
    public AudioClip walkl;
    public AudioClip dash;
    public AudioClip damage;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody2D>();
        sorc.PlayOneShot(walkl);
        wolkll.Pause();
    }

    void Update()
    {
            verticalIn = Input.GetAxis("Vertical");
            horizontalIn = Input.GetAxis("Horizontal"); 
            worldPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos = new Vector2(worldPoint.x, worldPoint.y);			
            if(verticalIn>0 && horizontalIn==0)
            {
                animator.SetBool("up",true);
                animator.SetBool("right",false);
                animator.SetBool("down",false);
                wolkll.UnPause();
            }
            else if(verticalIn<0 && horizontalIn==0)
            {
                animator.SetBool("up",false);
                animator.SetBool("right",false);
                animator.SetBool("down",true);
                wolkll.UnPause();
            }
            else if(horizontalIn>0)
            {
                animator.SetBool("up",false);
                animator.SetBool("right",true);
                animator.SetBool("down",false);
                wolkll.UnPause();

                transform.localScale = new Vector3(1,1,1);
                 rotationAxies.transform.localScale = new Vector3(1,1,1);
            }
            else if(horizontalIn<0)
            {
                animator.SetBool("up",false);
                animator.SetBool("right",true);
                animator.SetBool("down",false);
                wolkll.UnPause();
                transform.localScale = new Vector3(-1,1,1);
                rotationAxies.transform.localScale = new Vector3(-1,1,1);
            }
            else
            {
                
                animator.SetBool("up",false);
                animator.SetBool("right",false);
                animator.SetBool("down",false);
                wolkll.Pause();
            }

            if(mask == 1 || mask == 2 || mask == 3 || mask == 5)
            {
                if(dashing)
                {
                    transform.gameObject.layer = 23;
                    sinceDash += Time.deltaTime;
                    moveSpeed = moveSpeedDash;
                    if(sinceDash>= dashDuration)
                    {
                        transform.gameObject.layer = 24;
                        dashing = false;
                    }
                }
                else
                {
                    moveSpeed = moveSpeedRun;
                }

            }
            else
            {
                moveSpeed = moveSpeedRun;
            }
            Vector2 direction = mousePos - new Vector2(transform.position.x,transform.position.y);
            angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            rotationAxies.transform.eulerAngles = new Vector3(0,0,angle);

            if(verticalIn!=0 && horizontalIn != 0)
            {
                moveSpeed = moveSpeed/1.414f;
            }

            rb.linearVelocity = new Vector2(horizontalIn*moveSpeed, verticalIn*moveSpeed);

            if(Input.GetButtonDown("Jump") && !dashing && ( verticalIn!=0 || horizontalIn != 0) && dashColldown>=1)
            {
                sorc.PlayOneShot(dash);
                dashing = true;
                sinceDash = 0f;
                dashColldown = -1f*dashDuration;
            }


            dashColldown += Time.deltaTime / dashRestoreTime;
    }
}
