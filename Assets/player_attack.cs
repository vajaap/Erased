using UnityEngine;

public class player_attack : MonoBehaviour
{
    public Vector2 mousePos;
    Vector3 worldPoint;
    public Vector2 direction;
    public Vector2 playerLocation;
    public GameObject bullet0Prefab;
    public GameObject bullet1Prefab;
    public GameObject bullet2Prefab;
    float sinceShot;
    public float shotColldown = 0.2f;
    public bool automatic;
    bool shotReady;
    public float shotCapacity = 1f;
    public float capacityPerShot;
    public float shotRestoreTime;
    public bool shooting;
    bool stopIt;
    public float mask;
    public GameObject flame;
    bool shot;
    bool flamethrower;
    bool trishot;
    bool magija;
    public float flamethrowerTTL = 10f;
    public player_movement pm;
    float angle;
    public float[] capacityPerShotArr = {0.1f, 0.2f, 0.3f,0.3f,0.5f ,0.5f};

    void Start()
    {
    }

    void Update()
    {
            angle = pm.angle;
            worldPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos = new Vector2(worldPoint.x, worldPoint.y);	
            playerLocation = transform.position;		
            direction = new Vector2(mousePos.x-playerLocation.x,mousePos.y-playerLocation.y);
            direction = direction.normalized;

            capacityPerShot = capacityPerShotArr[(int)mask];
            if(mask == 0)
            {                flamethrower =false;
                shot = false;
                magija = false;
                automatic = false;
                trishot = false;

            }
            if(mask == 1)
            {
                flamethrower =false;
                shot = true;
                magija = false;
                automatic = true;
                trishot = false;
            }
            else if(mask == 2)
            {
                flamethrower =false;
                shot = true;
                magija = false;
                automatic = false;
                trishot = true;
            }
            else if(mask == 3)
            {
                flamethrower =false;
                shot = true;
                magija = true;
                automatic = false;
                trishot = false;
            }
            else if(mask == 4)
            {
                flamethrower = true;
                shot = false;
                magija = false;
                automatic = false;
                trishot = false;
            }



                if(!stopIt)
                {
                    shooting = Input.GetButton("Fire1");
                }
                if(!Input.GetButton("Fire1"))
                {
                    stopIt = false;
                }

            if(shot)
            {
                if(shooting && shotCapacity>0 &&((sinceShot>shotColldown && automatic) || (!automatic && shotReady)))
                {
                    if(magija)
                    {
                        Instantiate(bullet2Prefab, playerLocation+direction*0.9f, Quaternion.identity);
                    }
                    else if(!trishot)
                    {
                        Instantiate(bullet0Prefab, playerLocation+direction*0.9f, Quaternion.identity);
                    }             
                    else
                    {
                        Instantiate(bullet1Prefab, playerLocation+direction*0.9f, Quaternion.identity);
                        direction = new Vector2(Mathf.Cos((angle+10f) * Mathf.Deg2Rad), Mathf.Sin((angle+10f) * Mathf.Deg2Rad));
                        Instantiate(bullet1Prefab, playerLocation+direction*0.9f, Quaternion.identity);
                        direction = new Vector2(Mathf.Cos((angle-10f) * Mathf.Deg2Rad), Mathf.Sin((angle-10f) * Mathf.Deg2Rad));
                        Instantiate(bullet1Prefab, playerLocation+direction*0.9f, Quaternion.identity);
                        direction = new Vector2(Mathf.Cos((angle+20f) * Mathf.Deg2Rad), Mathf.Sin((angle+20f) * Mathf.Deg2Rad));
                        Instantiate(bullet1Prefab, playerLocation+direction*0.9f, Quaternion.identity);
                        direction = new Vector2(Mathf.Cos((angle-20f) * Mathf.Deg2Rad), Mathf.Sin((angle-20f) * Mathf.Deg2Rad));
                        Instantiate(bullet1Prefab, playerLocation+direction*0.9f, Quaternion.identity);
                    }       
                    shotReady = false;
                    sinceShot = 0f;
                    shotCapacity -= capacityPerShot;
            
                    if(shotCapacity<=0 || !automatic)
                    {
                        shooting = false;
                        stopIt = true;
                    } 
                }
                if(!shooting)
                {
                    shotReady = true;
                    shotCapacity += Time.deltaTime/shotRestoreTime;

                }

            }
            else if(flamethrower)
            {
                if(shooting && shotCapacity >0)
                {
                    flame.SetActive(true);
                    shotCapacity -= Time.deltaTime/flamethrowerTTL;
                }
                else 
                {
                    if(shotCapacity <=0)
                    {
                        stopIt = true;
                        shooting = false;
                    }
                    flame.SetActive(false);
                    shotCapacity += Time.deltaTime/shotRestoreTime;
                }
            }         
            
            
            sinceShot += Time.deltaTime;
            if(shotCapacity>1f) 
            {
                shotCapacity = 1f;
            }
    }
}
