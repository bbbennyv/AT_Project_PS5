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

    private bool isTriggered;
    

    private void Awake()
    {
        touchpad = GetComponent<TouchPad>();
        senseGamepad = GamePad.instance.GetPad();
    }

    private void Update()
    {

        if (NearestMineDistance() <= disarmRange)
        {
            TriggerEffect(8);
        }
        else
        {
            TriggerEffect();
        }

    }

    public void OnShoot(InputAction.CallbackContext input)
    {
        float triggerValue = input.canceled ? 0 : input.ReadValue<float>() ;

        if (triggerValue >= 0.7f)
        {
            Fire();
        }

        if (triggerValue >= 0.5f && !isTriggered)
        {isTriggered = true; Fire(); }
        else if (triggerValue < 0.2f)
            isTriggered = false;
        

    }

    private void TriggerEffect(int strength = 0,int startPos = 2,int endPos = 8)
    {
        if (GamePad.instance.GetPad() == null)
            return; 
        var effect = new TriggerEffectParam(TriggerEffectMask.L2 | TriggerEffectMask.R2);
        effect.right.mode = TriggerEffectMode.Weapon;

        effect.right.weapon.strength = (byte)strength;
        effect.right.weapon.startPosition = (byte)startPos;
        effect.right.weapon.endPosition = (byte)endPos;
        
        GamePad.instance.GetPad().SetTriggerEffect(effect);
        
    }

    private float NearestMineDistance()
    {
        if (!detector.HasNearest)
            return float.PositiveInfinity;

        Vector2 toMine = detector.NearestMinePosition - (Vector2)transform.position;
        float dist = toMine.magnitude;
        return dist;
    }

    private void Fire()
    {
        if (detector.HasNearest &&
              detector.CurrentMineClosest != null &&
              NearestMineDistance() <= disarmRange)
        {
            Destroy(detector.CurrentMineClosest.gameObject);
        }

    }
}
