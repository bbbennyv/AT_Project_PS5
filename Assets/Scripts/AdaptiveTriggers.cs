using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.PS5;

public class AdaptiveTriggers : MonoBehaviour
{
    [Header("refs")]
    [SerializeField] private MineDeector detector;

    [Header("Value Settings")]
    [SerializeField] private float disarmRange = 2f;
    
    private TouchPad touchpad;
    private DualSenseGamepad senseGamepad;

    

    private void Awake()
    {
        touchpad = GetComponent<TouchPad>();
        senseGamepad = GamePad.instance.GetPad();
    }

    private void Update()
    {
        if (NearestMineDistance() <= disarmRange)
        {
            TriggerEffect(GamePad.instance.GetPad(), 8);
        }
        else
        {
            TriggerEffect(GamePad.instance.GetPad(), 0);
        }

    }

    public void OnShoot(InputAction.CallbackContext input)
    {
        float triggerValue = GamePad.instance.GetPad()
       .rightTrigger.ReadValue();
        Debug.Log($"Trigger value: {triggerValue}");

        if (triggerValue >= 0.9f && input.performed)
        {
            Debug.Log("SHOT!");
        }

    }

    private void TriggerEffect(DualSenseGamepad pad,int strength,int startPos = 2,int endPos = 8)
    {
        if (pad == null)
            return; 
        var effect = new TriggerEffectParam(TriggerEffectMask.L2 | TriggerEffectMask.R2);
        effect.right.mode = TriggerEffectMode.Weapon;

        effect.right.weapon.strength = (byte)strength;
        effect.right.weapon.startPosition = (byte)startPos;
        effect.right.weapon.endPosition = (byte)endPos;
        
        pad.SetTriggerEffect(effect);
        
    }

    private float NearestMineDistance()
    {
        if (!detector.HasNearest)
            return float.PositiveInfinity;

        Vector2 toMine = detector.NearestMinePosition - (Vector2)transform.position;
        float dist = toMine.magnitude;
        return dist;
    }


}
