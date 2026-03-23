using Assets.Scripts.Core;
using DG.Tweening;
using UnityEngine;

namespace Assets.Scripts.Player.States.Locomotion
{
    public class RunState : State
    {
        public float speed = 7.5f;
        private bool _isRunningForward = true;

        private Animator _animator;
        private Vector3 _startLocalState;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            if (_animator == null)
                Debug.LogError($"Animator não encontrado em {gameObject.name}!");

            _startLocalState = transform.localScale;
        }

        public override void OnEnter()
        {
           Activate();
            _animator.Play("Run");
        }

        public override void OnUpdate()
        {
            var direction = _isRunningForward ? Vector2.right : Vector2.left;
            transform.Translate(direction * Time.deltaTime * speed);
            transform.DOScaleX(_isRunningForward ? _startLocalState.x : -_startLocalState.x, 0.1f);
        }

        public override void OnExit()
        {
            Deactivate();
        }

        public void SetDirection(bool isForward) => _isRunningForward = isForward;
    }
}
