using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// Lecture 11: one script writes the level's look in Awake, from the row for the scene's build index.
// Row 0 is the menu, rows 1-5 the levels, row 6 the credits.
public class LevelLighting : MonoBehaviour
{
    [SerializeField] Light sun;
    [SerializeField] LevelLook[] looks = new LevelLook[7];

    void Awake()
    {
        int index = Mathf.Clamp(SceneManager.GetActiveScene().buildIndex, 0, looks.Length - 1);
        LevelLook look = looks[index];
        RenderSettings.ambientMode = AmbientMode.Flat;          // on Skybox the ambient colour is ignored
        RenderSettings.ambientLight = look.ambient;
        RenderSettings.fog = look.fogDensity > 0f;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = look.fog;
        RenderSettings.fogDensity = look.fogDensity;
        if (sun == null) return;
        sun.color = look.sun;
        sun.intensity = look.intensity;
    }
}
