using UnityEngine;

public class enemyspawn : MonoBehaviour
{
    int a;
    public GameObject enemySpawn;
    bool spawned = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag=="Player")
        {
        a = (int)Random.Range(-10.0f, 10.0f);

        if(a%2==0 && !spawned)
        {
            spawned = true;
            Instantiate(enemySpawn, transform.position, Quaternion.identity);
        }
        }
    }
}
