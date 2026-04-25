using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class animaicijaSktripta : MonoBehaviour
{

    public Sprite[] images;
    int i;
    float lastScrol;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        lastScrol += Time.deltaTime;
        if(Input.GetKeyDown("w") || 5f<lastScrol)
        {
            i+=1; 
            if(i==7)
            {
                
        SceneManager.LoadScene(2);
         i =6;
            }
            lastScrol = 0f;
            gameObject.GetComponent<Image>().sprite = images[i];
        }
    }
}
