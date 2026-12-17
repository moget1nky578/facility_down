using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Light2D))]
public class FieldOfView : MonoBehaviour
{
    private Light2D viewLight;

    // Свойства для проверки видимости врагов и лута
    public float ViewDistance => viewLight != null ? viewLight.pointLightOuterRadius : 12f;
    public float ViewAngle => viewLight != null ? viewLight.pointLightOuterAngle : 95f;

    private void Awake()
    {
        viewLight = GetComponent<Light2D>();
    }

    public void SetViewStats(float outerRadius, float outerAngle)
    {
        if (viewLight == null) return;

        viewLight.pointLightOuterRadius = outerRadius;
        viewLight.pointLightOuterAngle = outerAngle;
        viewLight.pointLightInnerAngle = outerAngle * 0.65f;
    }
}
