using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.PS5;

public class TouchPad : MonoBehaviour
{

    //[SerializeField] private GameObject box;
    private Camera cam;
    [SerializeField]private int speed = 300;
    [SerializeField]private MineDeector mineDetector;
    public DualSenseGamepad mainPad;

    public bool canMove = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        mainPad = GamePad.instance.GetPad();
    }

    // Update is called once per frame
    void Update()
    {
        if(mainPad != null)
        {
            //box.SetActive(false);
        }

        if (!canMove)
            return;

       // pad.SetLightBarColor(new Color(Mathf.Abs(Mathf.Sin(Time.deltaTime)),255, 23));

        PS5TouchControl touch0 = GamePad.instance.GetPad().touches[0];

        UnityEngine.TouchPhase phase = (UnityEngine.TouchPhase)touch0.phase;

        if (phase == UnityEngine.TouchPhase.Ended || phase == UnityEngine.TouchPhase.Canceled)
        {
            //pad.SetLightBarColor(Color.yellow);
            return;
        }

        int id = touch0.touchId.ReadValue();
        Vector2 position = touch0.position.ReadValue();
        Vector2 delta = touch0.delta;

        Vector3 pos = cam.WorldToScreenPoint(transform.position);
        Vector3 boxpos = new Vector3(pos.x + delta.x * speed, pos.y + delta.y * -speed,pos.z);
        transform.position = cam.ScreenToWorldPoint(boxpos);

        //pad.SetLightBarColor(new Color(transform.position.x,transform.position.y,100));
        

        /*if(phase == TouchPhase.Began)
        {
            pad.SetLightBarColor(new Color(255, 255, 40, Mathf.Sin(Time.deltaTime)));
        }*/

    }

    /*private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Mine"))
        {
            this.gameObject.SetActive(false);
        }
    }*/


    /*private void OnEnable()
    {
        mineDetector.OnCollided += HandleCollision;
        mineDetector.OnNoCollided += HandleNoCollision;
    }*/

 /*   private void HandleNoCollision()
    {
        mainPad.SetLightBarColor(Color.green);
    }

    private void HandleCollision()
    {
        mainPad.SetLightBarColor(Color.red);
    }
*/
   /* private void OnDisable()
    {
        mineDetector.OnCollided -= HandleCollision;
        mineDetector.OnNoCollided -= HandleNoCollision;
    }
*/
}
