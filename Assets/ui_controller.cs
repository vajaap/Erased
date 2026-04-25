using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class ui_controller : MonoBehaviour
{
    
    public player_movement pm;
    public Slider dashSlider;
    public player_attack pa;
    public Slider shootSlider;
    public mask_manager mm;
    public Slider healthSlider;
    void Start()
    {
        
    }

    void Update()
    {
        dashSlider.value = pm.dashColldown;
        shootSlider.value = pa.shotCapacity;
        healthSlider.value = mm.health;
    }
}
