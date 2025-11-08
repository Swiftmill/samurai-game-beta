using UnityEngine;

namespace SamuraiDuel.System
{
    public class ThirdPersonCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 2f, -4f);
        [SerializeField] private float followSpeed = 10f;
        [SerializeField] private float rotationSpeed = 90f;

        private float yaw;
        private float pitch;

        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            yaw = transform.eulerAngles.y;
            pitch = transform.eulerAngles.x;
        }

        private void LateUpdate()
        {
            if (target == null) return;

            float sensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 1f);
            yaw += Input.GetAxis("Mouse X") * rotationSpeed * sensitivity * Time.deltaTime;
            pitch -= Input.GetAxis("Mouse Y") * rotationSpeed * sensitivity * Time.deltaTime;
            pitch = Mathf.Clamp(pitch, -20f, 70f);

            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 desiredPosition = target.position + rotation * offset;
            transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);
            transform.rotation = rotation;
        }
    }
}
