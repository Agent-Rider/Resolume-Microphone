using UnityEngine;

public class ManipulateFromAudio : MonoBehaviour
{
    public AudioSource source;

    [SerializeField] Vector2 minScale;
    [SerializeField] Vector2 maxScale;

    [SerializeField] VolumeDetector detector;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float volume = detector.GetVolumeFromAudioClip(source.timeSamples, source.clip);

        transform.localScale = Vector2.Lerp(minScale, maxScale, volume);
    }
}
