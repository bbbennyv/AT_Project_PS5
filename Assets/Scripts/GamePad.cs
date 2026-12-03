using System;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.PS5;

public class GamePad : MonoBehaviour
{
    public static GamePad instance;

    PlayerInput pi;
    DualSenseGamepad pad;

    void Awake()
    {
        pi = GetComponent<PlayerInput>();
        instance = this;
    }
    void OnEnable()
    {
        InputSystem.onDeviceChange += OnDeviceChange;

        foreach (var d in InputSystem.devices)
            TryPair(d);
    }

    void OnDisable() => InputSystem.onDeviceChange -= OnDeviceChange;
    

    void TryPair(InputDevice d)
    {
        if (d.layout != "PS5DualSenseGamepad") return;
        if(pi.devices.Contains(d)) return;

        pi.SwitchCurrentControlScheme("PS5",d);
    }

    void OnDeviceChange(InputDevice device, InputDeviceChange change)
    {
        if (change == InputDeviceChange.Added || change == InputDeviceChange.Reconnected)
        {
            TryPair(device);

            pad = DualSenseGamepad.GetBySlotIndex(0);
        }
    }

    public DualSenseGamepad GetPad()
    {
        return pad;
    }

}
