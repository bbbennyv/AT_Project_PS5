using UnityEngine;
using UnityEngine.InputSystem.PS5;

public class TouchPad : MonoBehaviour
{

    [SerializeField] private GameObject box;
    private int speed = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        var pad = DualSenseGamepad.GetBySlotIndex(0);
        if(pad != null)
        {
            //box.SetActive(false);
        }

        PS5TouchControl touch0 = pad.touches[0];
        PS5TouchControl touch1 = pad.touches[1];

        TouchPhase phase = (TouchPhase)touch0.phase;

        if (phase == TouchPhase.Ended || phase == TouchPhase.Canceled)
        {
            return;
        }

        int id = touch0.touchId.ReadValue();
        Vector2 position = touch0.position.ReadValue();
        Vector2 delta = touch0.delta;

        box.transform.position = new Vector3(position.x * speed,position.y * speed * -1,0);

    }
}
