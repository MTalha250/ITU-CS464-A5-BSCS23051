using System;
using UnityEngine;

// One row of a level's look: the sun, the ambient that fills the shadows, and the fog.
[Serializable]
public struct LevelLook
{
    public string mood;
    public Color sun;
    public float intensity;
    public Color ambient;
    public Color fog;
    public float fogDensity;      // Exponential Squared: 90% fogged at 1.52 / density
}
