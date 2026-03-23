using Assets.Scripts.Core;
using Assets.Scripts.Player.Enums;
using Assets.Scripts.Player.States.Locomotion;
using UnityEngine;

namespace Assets.Scripts.Player
{
    public class LocomotionState : State
    {
        public AirboneState airboneState;
        public GroundedState groundedState;

        public KeyCode currentKeyPressed = KeyCode.None;

        public State _currentState;
        private bool _isGrounded = false;
        public MotionState motionState = MotionState.IDLE;

        public override void OnEnter()
        {
            Activate();

            ChangeLocomotionState(_isGrounded ? groundedState : airboneState);
            OnUpdate();
        }

        public override void OnUpdate()
        {
            groundedState.currentKeyPressed = currentKeyPressed;
            DefineMotionState(currentKeyPressed);

            if (_isGrounded)
            {
                if (currentKeyPressed == KeyCode.Space)
                {
                    _isGrounded = false;

                    airboneState.SetMotionState(motionState);
                    ChangeLocomotionState(airboneState);
                }

                ChangeLocomotionState(groundedState);
            }
            else
            {
                ChangeLocomotionState(airboneState);

                var canPerformDoubleJump = currentKeyPressed == KeyCode.Space && airboneState.CanJump;
                if (canPerformDoubleJump)
                    airboneState.PerfomJump();
            }
        }

        public override void OnExit()
        {
            airboneState.Deactivate();
            groundedState.Deactivate();

            Deactivate();
        }

        private void DefineMotionState(KeyCode currentKeyPressed)
        {
            motionState = GetCurrentMotionState(currentKeyPressed);

            airboneState.SetMotionState(motionState);
            groundedState.SetMotionState(motionState);
        }

        private MotionState GetCurrentMotionState(KeyCode currentKeyPressed)
        {
            if (currentKeyPressed == KeyCode.Mouse0)
            {
                return MotionState.ATTACKING;
            }

            if (currentKeyPressed == KeyCode.A || currentKeyPressed == KeyCode.D)
            {
                return currentKeyPressed == KeyCode.D ? MotionState.FORWARD : MotionState.BACKWARD;
            }

            return MotionState.IDLE;
        }

        private void ChangeLocomotionState(State newState)
        {
            if (_currentState == newState)
                return;

            _currentState?.OnExit();
            _currentState = newState;
            newState.OnEnter();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (!collision.gameObject.CompareTag("Ground"))
                return;

            _isGrounded = collision.gameObject.CompareTag("Ground");
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            _isGrounded = !collision.gameObject.CompareTag("Ground");
        }
    }
}
