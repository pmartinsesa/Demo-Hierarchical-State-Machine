using Assets.Scripts.Core;
using Assets.Scripts.Player.Enums;
using UnityEngine;

namespace Assets.Scripts.Player.States.Fight
{
    public class FightState : State
    {
        public KeyCode currentKeyPressed = KeyCode.None;
        public AttackState attackState;
        public MotionState motionState;

        private State _currentState;

        private bool hasToAttackCombo = false;

        private int combosCount = 0;

        public override void OnEnter()
        {
            Activate();
            isCompleted = false;

            ChangeFightState(attackState);
            currentKeyPressed = KeyCode.None;
            OnUpdate();
        }

        public override void OnUpdate()
        {
            if (!isCompleted && currentKeyPressed == KeyCode.Mouse0 && combosCount < 1) {
                hasToAttackCombo = true;
            }
        }

        public override void OnExit()
        {
            isCompleted = true;
            hasToAttackCombo = false;
            combosCount = 0;

            Deactivate();
        }

        private void ChangeFightState(State newState)
        {
            _currentState?.OnExit();
            _currentState = newState;
            _currentState.OnEnter();
        }

        public void SetAttackCompleted() 
        {
            if (hasToAttackCombo) {
                hasToAttackCombo = false;
                attackState.PerformAttack("Attack02");
                combosCount++;
            } else {
                OnExit();
            }
        }

        public void SetMotionState(MotionState motionState) => this.motionState = motionState;
    }
}
