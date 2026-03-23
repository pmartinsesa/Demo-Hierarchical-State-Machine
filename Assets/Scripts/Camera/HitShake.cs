using Assets.Scripts.Enemy;
using Unity.Cinemachine;
using UnityEngine;

namespace Assets.Scripts.Camera
{
    public class HitShake : MonoBehaviour   
    {
        public CinemachineCamera virtualCamera;
        public CinemachineBasicMultiChannelPerlin perlin;

        private void OnEnable()
        {
            Slime.OnSlimeDamaged += ShakingCamera;
        }

        private void OnDisable()
        {
            Slime.OnSlimeDamaged -= ShakingCamera;
        }

        private void ShakingCamera() {
            perlin.AmplitudeGain = 1f;
            Invoke(nameof(StopShaking), 0.5f);
        }

        private void StopShaking() {
            perlin.AmplitudeGain = 0f;
        }
    }
}
