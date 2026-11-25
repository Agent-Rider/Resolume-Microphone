using UnityEngine;

public class ManipulateFromAudio : MonoBehaviour
{
    public AudioSource source;

    [SerializeField] Vector2 minScale;
    [SerializeField] Vector2 maxScale;

    [SerializeField] VolumeDetector detector;

    [SerializeField] float volume_threshold = 1.0f;

    private float last_volume = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float volume = detector.GetVolumeFromAudioClip(source.timeSamples, source.clip);

        if(volume < volume_threshold)
        {
            volume = 0;
        }

        if(volume < last_volume)
        {
            //Add scale smoothing here
        }
        else
        {
            transform.localScale = Vector2.Lerp(minScale, maxScale, volume);
        }


        //last_volume = volume;
    }
}
