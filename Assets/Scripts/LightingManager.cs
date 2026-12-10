using UnityEngine;

public class LightingManager : MonoBehaviour
{
    [SerializeField] private Light sun;
    [SerializeField] private LightingPreset startPreset;
    [SerializeField] private float transitionSpeed = 0.5f;

    private LightingPreset target;
    private Material sky;

    void Start()
    {
        // Copia del cielo para no modificar el archivo SkyWorld
        sky = new Material(RenderSettings.skybox);
        RenderSettings.skybox = sky;

        target = startPreset;
        Blend(target, 1);   // salto instantáneo
    }

    void Update()
    {
        Blend(target, transitionSpeed * Time.deltaTime);   // transición suave
    }

    public void SetTarget(LightingPreset preset)
    {
        target = preset;
    }

    private void Blend(LightingPreset p, float t)
    {
        // Sol (ejemplos completos)
        sun.transform.rotation = Quaternion.Slerp(sun.transform.rotation, Quaternion.Euler(p.sunRotation), t);
        sun.color = Color.Lerp(sun.color, p.sunColor, t);
        sun.intensity = Mathf.Lerp(sun.intensity, p.sunIntensity, t);

        // Ambiente y niebla
        RenderSettings.ambientLight = Color.Lerp(RenderSettings.ambientLight, p.ambientColor, t);
        RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, p.fogColor, t);
        RenderSettings.fogDensity = Mathf.Lerp(RenderSettings.fogDensity, p.fogDensity, t);

        // Cielo (ejemplo completo + 3 para ti)
        sky.SetFloat("_Exposure", Mathf.Lerp(sky.GetFloat("_Exposure"), p.skyExposure, t));
        sky.SetColor("_SkyTint", Color.Lerp(sky.GetColor("_SkyTint"), p.skyTint, t));
        sky.SetColor("_GroundColor", Color.Lerp(sky.GetColor("_GroundColor"), p.skyGround, t));
        sky.SetFloat("_AtmosphereThickness", Mathf.Lerp(sky.GetFloat("_AtmosphereThickness"), p.atmosphereThickness, t));
    }
}