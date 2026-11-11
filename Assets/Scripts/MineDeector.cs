using UnityEngine;
using UnityEngine.InputSystem.PS5;
using System;

public class MineDeector : MonoBehaviour
{

    public event Action OnMineTriggered;
    [SerializeField] AudioSource audioSource;
    private float Maxdetectrange = 6f;
    private float triggerRadius = 1f;

    private Color farColour = Color.green;
    private Color nearColour = Color.red;

    private TouchPad touchpad;
    private DualSenseGamepad senseGamepad;
    private void Awake()
    {
        touchpad = GetComponent<TouchPad>();
    }


    private bool triggered;

    private void LateUpdate()
    {
        senseGamepad = touchpad.mainPad;
        float nearest = GetNearestMine();
        float closeness = 1f - Mathf.Clamp01(nearest / Maxdetectrange);
    
        Color c = Color.Lerp(farColour, nearColour, closeness);

        //Add colour changing logic via function
        senseGamepad.SetLightBarColor(c);
        audioSource.gamepadSpeakerOutputType = GamepadSpeakerOutputType.Vibration;
        audioSource.panStereo = 0f;
        //SetColourLightBar(c);

        if (nearest <= triggerRadius && !triggered)
        {
            triggered = true;
            OnMineTriggered?.Invoke();
        }
        else if (nearest > triggerRadius)
        {
            triggered = false;
            audioSource.PlayOnGamepad(senseGamepad.slotIndex);
        }
    }
    private float GetNearestMine()
    {
        float bestsqr = float.MaxValue;
        Vector2 p = transform.position;

        foreach (var mine in Mine.All)
        {
            Vector2 m = mine.transform.position;
            float sqr = (m - p).sqrMagnitude;
            if (sqr < bestsqr)
            {
                bestsqr = sqr;
            }
        }
        return Mathf.Sqrt(bestsqr);
    }

}
