using System;
using UnityEngine;

namespace Assets.Scripts.Player
{
    public class IOController : MonoBehaviour
    {
        public static event Action<KeyCode> OnUserPressedButton;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                OnUserPressed(KeyCode.Mouse0);
                return;
            }
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W))
            {
                OnUserPressed(KeyCode.Space);
                return;
            } 
            if (Input.GetKey(KeyCode.A))
            {
                OnUserPressed(KeyCode.A);
                return;
            } 
            if(Input.GetKey(KeyCode.D))
            {
                OnUserPressed(KeyCode.D);
                return;
            }

            OnUserPressed(KeyCode.None);
        }

        public void OnUserPressed(KeyCode pressedKey) 
        {
            OnUserPressedButton?.Invoke(pressedKey);
        }
    }
}
