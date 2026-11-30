using UnityEngine;

/// Gives a stairwell lamp an unreliable, slightly dying flicker.
[RequireComponent(typeof(Light))]
public class PodyezdFlicker : MonoBehaviour
{
    Light lamp;
    float baseIntensity;
    float seed;

    void Awake()
    {
        lamp = GetComponent<Light>();
        baseIntensity = lamp.intensity;
        seed = Random.value * 100f;
    }

    void Update()
    {
        float n = Mathf.PerlinNoise(seed, Time.time * 2.7f);
        lamp.intensity = baseIntensity * (n < .2f ? .3f : .85f + .3f * n);
    }
}
