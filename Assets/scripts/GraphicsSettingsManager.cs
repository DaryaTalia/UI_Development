using UnityEngine;

public class GraphicsSettingsManager : MonoBehaviour
{
    public void SetGraphicLevel(int value)
    {
        QualitySettings.SetQualityLevel(value);
    }

    public void SetLowGraphics()
    {
        QualitySettings.SetQualityLevel(0);
    }

    public void SetMidGraphics()
    {
        QualitySettings.SetQualityLevel(1);
    }

    public void SetHighGraphics()
    {
        QualitySettings.SetQualityLevel(2);
    }
}
