using UnityEngine;
using UnityEngine.InputSystem;

public class MicManager : MonoBehaviour
{
    [SerializeField] VolumeDetector detector;

    public void OnMic1()
    {
        detector.ChangeMic(0);
    }
    public void OnMic2()
    {
        detector.ChangeMic(1);
    }
    public void OnMic3()
    {
        detector.ChangeMic(2);
    }
    public void OnMic4()
    {
        detector.ChangeMic(3);
    }
}
