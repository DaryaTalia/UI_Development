using TMPro;
using UnityEngine;

public class ButtonFunctions : MonoBehaviour
{
    int count = 0;

    public void Increment()
    {
        count++;
    }

    public void UpdateButtonText(TextMeshProUGUI tmp)
    {
        tmp.text = count.ToString();
    }

    public void ResetCount()
    {
        count = 0;
    }
}
