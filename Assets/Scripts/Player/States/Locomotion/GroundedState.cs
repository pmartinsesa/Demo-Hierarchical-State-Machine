using Assets.Scripts.Core;
using Assets.Scripts.Player.Enums;
using Assets.Scripts.Player.States.Fight;
using UnityEngine;

namespace Assets.Scripts.Player.States.Locomotion
{
    public class GroundedState : State
    {
        public IdleState idleState;
        public RunState runState;
        public FightState fightState;

        private State _currentState;

        public KeyCode currentKeyPressed = KeyCode.None;
        public MotionState _motionState = MotionState.IDLE;

        public override void OnEnter()
        {
            Activate();

            ChangeGroundedState(idleState);
            OnUpdate();
        }

        public override void OnUpdate()
        {
            fightState.currentKeyPressed = currentKeyPressed;

            if (!fightState.isCompleted)
                return;

            if (_motionState == MotionState.ATTACKING)
            {
                if(_currentState != fightState)
                {
                    ChangeGroundedState(fightState);
                }
            }
            if (_motionState == MotionState.IDLE)
            {
                ChangeGroundedState(idleState);
            }
            else if (_motionState == MotionState.FORWARD || _motionState == MotionState.BACKWARD)
            {
                runState.SetDirection(_motionState == MotionState.FORWARD);
                ChangeGroundedState(runState);
            }
        }

        public override void OnExit()
        {
            idleState.Deactivate();
            runState.Deactivate();
            fightState.Deactivate();

            Deactivate();
        }

        private void ChangeGroundedState(State newState)
        {
            _currentState?.OnExit();
            _currentState = newState;
            newState.OnEnter();
        }

        public void SetMotionState(MotionState motionState) => _motionState = motionState;
    }
}
