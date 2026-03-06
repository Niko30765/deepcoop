using System;
using UnityEngine;

namespace Player.Movement.PlayerCamera
{
    // ! DO NOT USE THIS CLASS, MAYBE IT WILL BE USEFUL IN THE FUTURE
    [Obsolete("Use CameraController initialization in player controller instead")]
    public class CameraService : MonoBehaviour
    {
        public static CameraService Singleton { get; private set; }

        [SerializeField] private GameObject cameraPrefab;

        private void Awake()
        {
            if(Singleton != null && Singleton != this)
            {
                Destroy(gameObject);
                return;
            }
            Singleton = this;
            DontDestroyOnLoad(gameObject);
        }

        public CameraController CreateFor(Transform target)
        {
            if(cameraPrefab == null)
            {
                Debug.LogError("Camera Prefab is null");
                return null;
            }

            var cam = Instantiate(cameraPrefab);
            DontDestroyOnLoad(cam);
            var controller = cam.GetComponent<CameraController>();
            controller.init(target);
            return controller;
        }
    }
}