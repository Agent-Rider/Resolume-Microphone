using UnityEngine;

public class ManipulateFromMic : MonoBehaviour
{
    public AudioSource source;

    [SerializeField] Vector2 minScale;
    [SerializeField] Vector2 maxScale;

    [SerializeField] VolumeDetector detector;

    [SerializeField] float volume_threshold = 1.0f;
    [SerializeField] float volume_multiplier = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float volume = detector.GetVolumeFromMic() * volume_multiplier;

        if (volume < volume_threshold)
        {
            volume = 0;
        }

        transform.localScale = Vector2.Lerp(minScale, maxScale, volume);
    }
}
