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

        var effect = new TriggerEffectParam(TriggerEffectMask.L2 | TriggerEffectMask.R2);

        


        if(NearestMineDistance() <= disarmRange)
        {
            effect.right.mode = TriggerEffectMode.Weapon;
            effect.right.weapon.startPosition = 2;
            effect.right.weapon.endPosition = 8;
            effect.right.weapon.strength = 8;
            senseGamepad.SetTriggerEffect(effect);
        }
        else
        {
            effect.right.weapon.strength = 0;
            senseGamepad.SetTriggerEffect(effect);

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
