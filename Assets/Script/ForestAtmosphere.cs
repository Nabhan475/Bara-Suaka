using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ForestAtmosphere : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Light2D ambientLight;
    [SerializeField] private AudioSource forestAudio;
    [SerializeField] private Vector2 enterBurnedArea = new Vector2(-59f, -44f);
    [SerializeField] private Vector2 leaveBurnedArea = new Vector2(22f, 31f);

    private Color forestLight;
    private float forestIntensity;
    private float forestVolume;

    private void Awake()
    {
        if (ambientLight)
        {
            forestLight = ambientLight.color;
            forestIntensity = ambientLight.intensity;
        }
        if (forestAudio) forestVolume = forestAudio.volume;
    }

    private void LateUpdate()
    {
        if (!player) return;

        float x = player.position.x;
        float entry = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(enterBurnedArea.x, enterBurnedArea.y, x));
        float exit = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(leaveBurnedArea.x, leaveBurnedArea.y, x));
        float burned = entry * (1f - exit);

        if (ambientLight)
        {
            ambientLight.color = Color.Lerp(forestLight, forestLight * new Color(1f, .87f, .74f), burned);
            ambientLight.intensity = forestIntensity * Mathf.Lerp(1f, .89f, burned);
        }
        if (forestAudio)
            forestAudio.volume = forestVolume * Mathf.Lerp(1f, .46f, burned);
    }
}