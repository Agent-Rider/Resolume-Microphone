using UnityEngine;
using TMPro;

public class VolumeDetector : MonoBehaviour
{
    public int sample_window = 64;
    private string[] microphones;
    [SerializeField] int currentMic = 0;
    private AudioClip micStream;
    private bool inputChange = false;

    [SerializeField] TMP_Text micText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Microphone.devices.Length > 0)
        {
            microphones = Microphone.devices;

            for (int i = 0; i < microphones.Length; i++)
            {
                Debug.Log("Mic " + i + " = " + microphones[i]);
            }
        }

        inputChange = true;
    }

    // Update is called once per frame
    void Update()
    {
        if(inputChange)
        {
            MicrophoneToAudioClip();
            micText.text = "Current Mic: " + currentMic;
            inputChange = false;
        }
    }

    public void ChangeMic(int mic)
    {
        if (mic < microphones.Length)
        {
            currentMic = mic; // - 1;
                              //Debug.Log(currentMic);
            inputChange = true;
        }
    }

    public void MicrophoneToAudioClip()
    {
        micStream = Microphone.Start(microphones[currentMic], true, 20, AudioSettings.outputSampleRate);
    }

    public float GetVolumeFromMic()
    {
        return GetVolumeFromAudioClip(Microphone.GetPosition(microphones[currentMic]), micStream);
    }

    public float GetVolumeFromAudioClip(int clip_position, AudioClip clip)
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
