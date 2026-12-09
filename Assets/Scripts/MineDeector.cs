using UnityEngine;
using UnityEngine.InputSystem.PS5;
using System;

public class MineDeector : MonoBehaviour
{
    public static MineDeector instance;
    public bool HasNearest { get; private set; }
    public float Closeness { get; private set; }
    public Vector2 NearestMinePosition { get; private set; }

    public event Action<GameObject> OnMineTriggered;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioSource vibrationSource;
    private float Maxdetectrange = 5f;
    private float triggerRadius = 1f;

    private Color farColour = Color.green;
    private Color nearColour = Color.red;

    public Mine CurrentMineClosest;

    private TouchPad touchpad;
    private DualSenseGamepad senseGamepad;
    private void Awake()
    {
        touchpad = GetComponent<TouchPad>();
        instance = this;
    }

    private void Start()
    {
        senseGamepad = GamePad.instance.GetPad();

    }
    private bool triggered;

    private void LateUpdate()
    {
        float nearest = GetNearestMine();
        float closeness = 1f - Mathf.Clamp01(nearest / Maxdetectrange);

        Color c = Color.Lerp(farColour, nearColour, closeness);

        //Add colour changing logic via function
        GamePad.instance.GetPad().SetLightBarColor(c);
        audioSource.gamepadSpeakerOutputType = GamepadSpeakerOutputType.Speaker;
        audioSource.panStereo = 0f;
        vibrationSource.gamepadSpeakerOutputType = GamepadSpeakerOutputType.Vibration;
        vibrationSource.panStereo = 0f;
        //SetColourLightBar(c);

        if (nearest <= triggerRadius && !triggered)
        {
            triggered = true;
            touchpad.canMove = false;
            OnMineTriggered?.Invoke(this.gameObject);
        }
        else if (nearest > triggerRadius)
        {
            triggered = false;
            audioSource.PlayOnGamepad(GamePad.instance.GetPad().slotIndex);
            vibrationSource.PlayOnGamepad(GamePad.instance.GetPad().slotIndex);
        }
        Closeness = closeness;
    }
    private float GetNearestMine()
    {
        float bestsqr = float.MaxValue;
        Vector2 p = transform.position;
        Vector2 bestPos = Vector2.zero;
        CurrentMineClosest = null;
        foreach (var mine in Mine.All)
        {
            Vector2 m = mine.transform.position;
            float sqr = (m - p).sqrMagnitude;
            if (sqr < bestsqr && sqr <= Maxdetectrange * Maxdetectrange)
            {
                bestsqr = sqr;
                bestPos = m;
                CurrentMineClosest = mine;        
            }
        }
        NearestMinePosition = bestPos;
        HasNearest = bestsqr < float.MaxValue;
        //Debug.Log(HasNearest);
        return Mathf.Sqrt(bestsqr);
    }

    public float GetMaxDetectRange()
    {
        return Maxdetectrange;
    }

}
