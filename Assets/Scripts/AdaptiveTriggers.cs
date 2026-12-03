using Unity.VisualScripting;
using UnityEngine;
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
    }

    private void Update()
    {
        senseGamepad = touchpad.mainPad;


        if (NearestMineDistance() <= disarmRange)
        {
            TriggerEffect(senseGamepad, 8);
        }
        else
        {
            TriggerEffect(senseGamepad, 0);
        }

    }

    private void TriggerEffect(DualSenseGamepad pad,int strength,int startPos = 2,int endPos = 8)
    {
        if (pad != null)
        {    
            var effect = new TriggerEffectParam(TriggerEffectMask.L2 | TriggerEffectMask.R2);
            effect.right.mode = TriggerEffectMode.Weapon;

            effect.right.weapon.strength = (byte)strength;
            effect.right.weapon.startPosition = (byte)startPos;
            effect.right.weapon.endPosition = (byte)endPos;
        
            pad.SetTriggerEffect(effect);
        }
    }

    private float NearestMineDistance()
    {
        if (!detector.HasNearest)
            return float.PositiveInfinity;

        Vector2 toMine = detector.NearestMinePosition - (Vector2)transform.position;
        float dist = toMine.magnitude;
        Debug.Log($"Dist {dist}");
        return dist;
    }


}
