using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Camera
{
    public class Parallax : MonoBehaviour
    {
        public GameObject mainCamera;
        public List<GameObject> backgroundLayers;
        public float parallaxEffectMultiplier = 0.05f;

        private void Update()
        {
            for(int i = 0; i < backgroundLayers.Count; i++)
            {
                var parallaxEffect = (i + 1) * parallaxEffectMultiplier;
                
                Vector3 newPosition = mainCamera.transform.position * parallaxEffect;
                newPosition.z = backgroundLayers[i].transform.position.z;
                newPosition.y = backgroundLayers[i].transform.position.y;

                backgroundLayers[i].transform.position = newPosition;
            }
        }
    }
}
