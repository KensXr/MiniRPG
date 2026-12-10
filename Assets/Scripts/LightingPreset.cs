using UnityEngine;

[CreateAssetMenu(fileName = "Preset", menuName = "MiniRPG/Lighting Preset")]
public class LightingPreset : ScriptableObject    
{
    public Vector3 sunRotation;
    public Color sunColor;  
    public float sunIntensity;
    public Color ambientColor; 
    public Color fogColor;  
    public float fogDensity;
    public float skyExposure; 
    public Color skyTint; 
    public Color skyGround;  
    public float atmosphereThickness;                     
}
