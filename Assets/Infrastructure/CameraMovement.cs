using UnityEngine;

namespace Infrastructure
{
    public class CameraMovement : MonoBehaviour
    {
        [SerializeField] private float _speed = 10f;
        [SerializeField] private Camera _cam;

        private void Update()
        {
            MoveCameraToCursor();
        }

        private void MoveCameraToCursor()
        {
            Vector3 mouseWorldPos = _cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, _cam.nearClipPlane));

            Vector3 targetPos = new Vector3(mouseWorldPos.x, mouseWorldPos.y, transform.position.z);

            transform.position = Vector3.Lerp(transform.position, targetPos, _speed * Time.deltaTime);
        }
    }
}
