/*
 * Created :    Winter 2022
 * Author :     SeungGeon Kim (keithrek@hanmail.net)
 * Project :    FogWar
 * Filename :   csEyeController.cs (non-static monobehaviour module)
 * 
 * All Content (C) 2022 Unlimited Fischl Works, all rights reserved.
 */



using UnityEngine;  // Monobehaviour



namespace FischlWorks_FogWar
{



    public class csEyeController : MonoBehaviour
    {
        private Vector3 currentSpeed = new Vector3();

        [SerializeField]
        [Range(0, 10)]
        private float acceleration = 6;

        [SerializeField]
        [Range(0, 10)]
        private float speedXLimit = 6;

        [SerializeField]
        [Range(0, 10)]
        private float speedYLimit = 6;



        private void Update()
        {
            
        }
    }



}