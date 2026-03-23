using Assets.Scripts.Core;
using UnityEngine;

namespace Assets.Scripts.Player
{
    public class PlayerStateMachine : MonoBehaviour
    {
        private State _currentState;
        private LocomotionState _locomotionState;

        private void OnEnable()
        {
            IOController.OnUserPressedButton += SetPlayerState;
        }

        private void OnDisable()
        {
            IOController.OnUserPressedButton -= SetPlayerState;
        }

        private void Awake()
        {
            _locomotionState = GetComponent<LocomotionState>();

            _locomotionState.OnEnter();

            _currentState = _locomotionState;
        }

        private void SetPlayerState(KeyCode pressedKey)
        {
            bool isLocomotionKey = pressedKey == KeyCode.A || pressedKey == KeyCode.D || pressedKey == KeyCode.Space || pressedKey == KeyCode.W || pressedKey == KeyCode.None;
            bool isFightKey = pressedKey == KeyCode.Mouse0;

            _locomotionState.currentKeyPressed = pressedKey;

            //_currentState.OnEnter();
        }
    }
}
