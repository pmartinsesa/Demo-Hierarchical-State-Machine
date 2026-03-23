using Assets.Scripts.Core;
using UnityEngine;

namespace Assets.Scripts.Player.States.Locomotion
{
    public class IdleState : State
    {
        public Animator animator;

        public override void OnEnter()
        {
            Activate();
            animator.Play("Idle");
            OnUpdate();

        }

        public override void OnUpdate()
        {
        }

        public override void OnExit()
        {
            Deactivate();
        }
    }
}
