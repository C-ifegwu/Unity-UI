using UnityEngine;

public class EnvironmentController : MonoBehaviour
{
    [Header("Lighting References")]
    public Light sunLight;
    public Light[] fireLights; // The [] makes this a list (array) of lights
    public GameObject firePitsParent; // The parent object holding all fires

    // --- TOGGLE LOGIC ---
    public void ToggleFire(bool isOn)
    {
        if (firePitsParent != null)
        {
            // This turns the entire "Fire pits" parent object on or off
            firePitsParent.SetActive(isOn); 
        }
    }

    // --- SLIDER LOGIC ---
    public void SetFireBrightness(float brightness)
    {
        // This loops through every light in your list and changes its brightness
        foreach (Light fire in fireLights)
        {
            if (fire != null)
            {
                fire.intensity = brightness;
            }
        }
    }

    // --- BUTTON LOGIC ---
    public void SetDayTime()
    {
        if (sunLight != null) { sunLight.intensity = 1.0f; }
    }

    public void SetNightTime()
    {
        if (sunLight != null) { sunLight.intensity = 0.1f; }
    }
}