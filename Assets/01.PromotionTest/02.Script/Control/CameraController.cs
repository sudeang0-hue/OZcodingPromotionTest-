using UnityEngine;

namespace PromotionTest
{
    public class CameraController : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private InputConnector inputConnector;
        [SerializeField] private Transform followTarget;

        [Header("Camera Settings")]
        [SerializeField] private float rotateSpeed = 120f;  //회전 속도
        [SerializeField] private float distance = 4f;       // 타겟과 카메라의 거리
        [SerializeField] private float heightOffset = 1.5f; // 높이(상하) 셋팅
        [SerializeField] private float minPitch = -30f;
        [SerializeField] private float maxPitch = 60f;
        
        private float yaw;
        private float pitch;
        
       
        private void Awake()
        {
            setting();
        }
      
        private void LateUpdate()
        {
            if (inputConnector == null) return;
            if (followTarget == null) return;

            RotateCamera();
            FollowTarget();
        }
        private void setting()
        {
            if (inputConnector == null)
            {
                inputConnector = FindFirstObjectByType<InputConnector>();
            }

            if (followTarget != null)
            {
                yaw = followTarget.eulerAngles.y;
            }
        }
        private void RotateCamera()
        {
            Vector2 lookValue = inputConnector.lookValue;
            yaw += lookValue.x * rotateSpeed * Time.deltaTime;
            pitch -= lookValue.y * rotateSpeed * Time.deltaTime;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        private void FollowTarget()
        {
            Quaternion cameraRotation = Quaternion.Euler(pitch, yaw, 0f);

            Vector3 targetPosition = followTarget.position + Vector3.up * heightOffset;
            Vector3 cameraPosition = targetPosition - cameraRotation * Vector3.forward * distance;

            transform.position = cameraPosition;
            transform.rotation = cameraRotation;
        }
        
    }
}