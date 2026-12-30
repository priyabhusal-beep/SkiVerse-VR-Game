using UnityEngine;

public class SkyOnScreen : MonoBehaviour
{
    public Material sky360;
    private Material old;

    void OnEnable()
    {
        old = RenderSettings.skybox;
        RenderSettings.skybox = sky360;
    }

    void OnDisable()
    {
        RenderSettings.skybox = old;
    }
}