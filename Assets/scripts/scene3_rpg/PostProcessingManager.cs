using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PostProcessingManager : MonoBehaviour
{
    public static PostProcessingManager Instance;

    public Volume postVolume;
    private Vignette vignette;
    private FilmGrain grain;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (postVolume.profile.TryGet(out vignette))
            vignette.intensity.value = 0f;

        if (postVolume.profile.TryGet(out grain))
            grain.intensity.value = 0f;
    }

    public void EnableGrainAndVignette(float value = 0.4f)
    {
        if (vignette != null) vignette.intensity.value = value;
        if (grain != null) grain.intensity.value = value;
    }
}
