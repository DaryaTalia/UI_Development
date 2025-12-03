using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class CharacterManager : MonoBehaviour 
{
    public Slider slider;

    void Update()
    {
        slider.value = Mathf.MoveTowards(slider.value, 100.0f, 0.15f);
    }
}
