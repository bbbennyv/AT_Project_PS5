using UnityEngine;
using UnityEngine.InputSystem.PS5;
using UnityEngine.Rendering;

public class DirectionalVibration : MonoBehaviour
{
    [SerializeField] private MineDeector detector;
    [SerializeField] private AudioSource vibrationSource;
    [SerializeField] private float minVolume = 0;
    [SerializeField] private float maxVolume = 1;
    [SerializeField] private float panFadeDistance = 1f;

    private TouchPad touchpad;
    private DualSenseGamepad senseGamepad;
    private float targetVolume;

    private void Awake()
    {
        touchpad = GetComponent<TouchPad>();
    }

    private void Start()
    {
        senseGamepad = GamePad.instance.GetPad();

    }

    // Update is called once per frame
    void LateUpdate()
    {
        bool inRange = detector.HasNearest;
        vibrationSource.gamepadSpeakerOutputType = GamepadSpeakerOutputType.Vibration;
        if (inRange)
        {
            float targetPan = GetTargetPan();


            //Debug.Log("HERE");
            //vibrationSource.volume = 0f;
            vibrationSource.panStereo = targetPan;

            /*vibrationSource.panStereo = Mathf.Lerp(
                vibrationSource.panStereo, targetPan, 0.1f);*/

            float targetVolume = Mathf.Lerp(minVolume, maxVolume, detector.Closeness);

            vibrationSource.volume = GetTargetVolume();
            //Debug.Log($"Distance: {Vector2.Distance(detector.NearestMinePosition, transform.position)} | Volume: {targetVolume}");
            /* }
             else
             {
                 vibrationSource.volume = Mathf.Lerp(vibrationSource.volume, 0f, 0.1f);

                     vibrationSource.Stop();
                     vibrationSource.volume = 0f;
             }*/
        }
        else if (!inRange)
        {

            vibrationSource.PlayOnGamepad(GamePad.instance.GetPad().slotIndex);
            vibrationSource.loop = true;
        }
    }


    private float GetTargetPan()
    {
        Vector2 toMine = detector.NearestMinePosition - (Vector2)transform.position;
        float dist = toMine.magnitude;
        Vector2 dir = dist > 0.0001f
        ? toMine / dist
        : Vector2.zero;

        return dir.x;

    }

    private float GetTargetVolume()
    {
        Vector2 toMine = detector.NearestMinePosition - (Vector2)transform.position;
        float dist = toMine.magnitude;

        float detectionRange = MineDeector.instance.GetMaxDetectRange();

        float t = 1f - (dist / detectionRange);
        float vol = Mathf.Lerp(0.2f, 0.9f, t);

        return vol;
    }
}
