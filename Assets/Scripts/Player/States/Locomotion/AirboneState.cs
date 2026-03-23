using Assets.Scripts.Core;
using Assets.Scripts.Player.Enums;
using DG.Tweening;
using UnityEngine;

namespace Assets.Scripts.Player.States.Locomotion
{
    public class AirboneState : State
    {
        public float jumpForce = 7.5f;
        public float airSpeed = 7.5f;
        public int maxJumps = 2;

        private bool _isFalling = true;
        private MotionState _motionState = MotionState.IDLE;
        private Animator _animator;
        private Rigidbody2D _rigidbody;
        private int _currentJumpCount = 0;
        private Vector3 _startLocalScale;

        private void Awake()
        {
            _startLocalScale = transform.localScale;

            _animator = GetComponent<Animator>();
            if(_animator == null)
                Debug.LogError($"Animator não encontrado em {gameObject.name}!");

            _rigidbody = GetComponent<Rigidbody2D>();
            if(_rigidbody == null)
                Debug.LogError($"Rigidbody2D não encontrado em {gameObject.name}!");
        }

        public override void OnEnter()
        {
            Activate();

            _isFalling = _rigidbody?.linearVelocityY < 0;
            if(!_isFalling)
                PerfomJump();

            OnUpdate();
        }

        public override void OnUpdate()
        {     
            _isFalling = _rigidbody?.linearVelocityY < 0;
            _animator.Play(_isFalling ? "Fall" : "Jump");

            switch (_motionState)
            {
                case MotionState.FORWARD:
                    transform.Translate(Vector2.right * Time.deltaTime * airSpeed);
                    transform.DOScaleX(_startLocalScale.x, 0.1f);
                    break;
                case MotionState.BACKWARD:
                    transform.Translate(Vector2.left * Time.deltaTime * airSpeed);
                    transform.DOScaleX(-_startLocalScale.x, 0.1f);
                    break;
                case MotionState.IDLE:
                    break;
            }
        }

        public override void OnExit()
        {
            _currentJumpCount = 0;
            Deactivate();
        }

        public void PerfomJump() 
        {
            if (_rigidbody == null || _animator == null)
                return;

            _animator?.Play("Jump");
            _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, 0f);
            _rigidbody?.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            transform.DOScaleY(_startLocalScale.y - 0.7f, 0.3f)
                    .SetEase(Ease.OutBounce)
                    .From().OnComplete(() => transform.DOScaleY(_startLocalScale.y, .2f));
            _currentJumpCount++;
        }

        public bool CanJump => _currentJumpCount < maxJumps;
        public void SetMotionState(MotionState motionState) => _motionState = motionState;
    }
}
