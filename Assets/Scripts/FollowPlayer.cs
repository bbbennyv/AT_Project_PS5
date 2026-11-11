using UnityEngine;
using UnityEngine.InputSystem.PS5;

public class FollowPlayer : MonoBehaviour
{


    [SerializeField] GameObject player;
    private TouchPad touchpad;
    private DualSenseGamepad senseGamepad;
    private Transform playerPos;

    /*private void Start()
    {
        touchpad = player.GetComponent<TouchPad>();
    }*/
    void Update()
    {

        //senseGamepad = touchpad.mainPad;
        Vector3 finalCameraPos = new Vector3 (player.gameObject.transform.position.x, player.gameObject.transform.position.y, -10);

        this.transform.position = finalCameraPos;

    }
}
