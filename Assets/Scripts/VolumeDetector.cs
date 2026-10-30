using UnityEngine;

public class VolumeDetector : MonoBehaviour
{
    public int sample_window = 64;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public float GetVolume(int clip_position, AudioClip clip)
    {
        //get start position for audio clip
        int start_position = clip_position - sample_window;

        if(start_position < 0)
        {
            return 0;
        }

        //initialise array for audio data
        float[] wave_data = new float[sample_window];
        //fill array from audio clip
        clip.GetData(wave_data, start_position);

        //calculate volume of clip
        float total_volume = 0;

        for (int i = 0; i < sample_window; i++)
        {
            total_volume += Mathf.Abs(wave_data[i]); //Abs converts values so that 0 < range rather than range < 0 < range
        }

        float mean_volume = total_volume / sample_window;

        return mean_volume;

    }
}
