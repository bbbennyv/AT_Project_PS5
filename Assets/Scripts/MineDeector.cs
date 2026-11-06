using System;
using UnityEngine;
using UnityEngine.InputSystem.PS5;

public class MineDeector : MonoBehaviour
{
    public event Action OnCollided;
    public event Action OnNoCollided;

    private bool in_range = false;
    private void Update()
    {
        //var pad = DualSenseGamepad.GetBySlotIndex(0);
        

    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Mine"))
        {
            in_range = true;
            OnCollided?.Invoke();
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Mine"))
        {
            in_range = false;
            OnNoCollided?.Invoke();
        }
    }



}
