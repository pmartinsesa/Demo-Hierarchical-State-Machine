using UnityEngine;

namespace Assets.Scripts.Core
{
    public abstract class State : MonoBehaviour
    {
        protected bool _isActive = false;
        public bool isCompleted = true;

        public abstract void OnEnter();
        public abstract void OnUpdate();
        public abstract void OnExit();

        protected void Update()
        {
            if (_isActive)
                OnUpdate();
        }

        public void Activate() => _isActive = true;
        public void Deactivate() => _isActive = false;
    }
}
