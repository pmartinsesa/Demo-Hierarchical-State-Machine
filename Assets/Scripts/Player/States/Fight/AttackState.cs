using Assets.Scripts.Core;
using UnityEngine;

namespace Assets.Scripts.Player.States.Fight
{
    public class AttackState : State
    {
        private Animator _animator;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            if (_animator == null)
                Debug.LogError("Animator component not found on " + gameObject.name);
        }

        public override void OnEnter()
        {
            Activate();
            PerformAttack("Attack01");

            OnUpdate();
        }

        public override void OnUpdate() { }

        public override void OnExit()
        {
            Deactivate();
        }

        public void PerformAttack(string attackName)
        {
            _animator.Play(attackName);
        }
    }
}