using UnityEngine;

namespace PolyStasis
{
    /// Mouse / touch orbit camera. Drag to rotate, scroll/pinch to zoom.
    public class CameraOrbit : MonoBehaviour
    {
        [Header("Orbit")]
        [SerializeField] private float yaw = -0.08f;
        [SerializeField] private float pitch = 0.48f;
        [SerializeField] private float zoom = 15f;
        [SerializeField] private float zoomMin = 8f;
        [SerializeField] private float zoomMax = 38f;
        [SerializeField] private float sensitivity = 0.006f;
        [SerializeField] private float pitchMin = 0.15f;
        [SerializeField] private float pitchMax = 1.05f;
        [SerializeField] private Vector3 lookTarget = new Vector3(0f, -0.4f, 0f);

        [Header("Smooth")]
        [SerializeField] private float smoothSpeed = 8f;

        private Vector3 targetPos;
        private bool dragging;
        private Vector2 lastPointer;
        private Vector2 touch0Start, touch1Start;
        private float pinchStartDist;
        private float pinchStartZoom;

        private void Start()
        {
            targetPos = SphericalToCartesian(yaw, pitch, zoom);
            transform.position = targetPos;
        }

        private void Update()
        {
            HandleInput();
            transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed * Time.deltaTime);
            transform.LookAt(lookTarget);
        }

        private void HandleInput()
        {
            // Mouse
            if (Input.GetMouseButtonDown(0))
            {
                dragging = true;
                lastPointer = Input.mousePosition;
            }
            if (Input.GetMouseButtonUp(0)) dragging = false;

            if (dragging)
            {
                Vector2 delta = (Vector2)Input.mousePosition - lastPointer;
                if (delta.sqrMagnitude > 1f)
                {
                    yaw -= delta.x * sensitivity;
                    pitch = Mathf.Clamp(pitch + delta.y * sensitivity * 0.7f, pitchMin, pitchMax);
                }
                lastPointer = Input.mousePosition;
                targetPos = SphericalToCartesian(yaw, pitch, zoom);
            }

            // Scroll
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.001f)
            {
                zoom = Mathf.Clamp(zoom - scroll * 5f, zoomMin, zoomMax);
                targetPos = SphericalToCartesian(yaw, pitch, zoom);
            }

            // Touch pinch
            if (Input.touchCount == 2)
            {
                Touch t0 = Input.GetTouch(0);
                Touch t1 = Input.GetTouch(1);
                if (t0.phase == TouchPhase.Began || t1.phase == TouchPhase.Began)
                {
                    touch0Start = t0.position;
                    touch1Start = t1.position;
                    pinchStartDist = Vector2.Distance(t0.position, t1.position);
                    pinchStartZoom = zoom;
                }
                if (t0.phase == TouchPhase.Moved || t1.phase == TouchPhase.Moved)
                {
                    float dist = Vector2.Distance(t0.position, t1.position);
                    if (pinchStartDist > 0.1f)
                    {
                        float scale = dist / pinchStartDist;
                        zoom = Mathf.Clamp(pinchStartZoom / scale, zoomMin, zoomMax);
                        targetPos = SphericalToCartesian(yaw, pitch, zoom);
                    }
                }
            }
        }

        private Vector3 SphericalToCartesian(float y, float p, float z)
        {
            return new Vector3(
                Mathf.Sin(y) * z,
                Mathf.Sin(p) * z,
                Mathf.Cos(y) * z
            );
        }
    }
}
