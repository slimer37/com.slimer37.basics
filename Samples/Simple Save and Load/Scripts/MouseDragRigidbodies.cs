using UnityEngine;
using UnityEngine.InputSystem;

public class MouseDragRigidbodies : MonoBehaviour
{
    [SerializeField] private float _forceMultiplier;
    [SerializeField] private LineRenderer _line;
    [SerializeField] private Camera _cam;

    private Rigidbody _dragTarget;
    private Vector3 _localForcePosition;
    private float _distanceFromCam;

    private Vector3 _inputForce;

    private void DrawLine()
    {
        _line.SetPosition(0, GetWorldDragStartPoint());
        _line.SetPosition(1, GetWorldDragStartPoint() + _inputForce / _forceMultiplier);
    }

    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            _dragTarget = FindRigidbodyUnderCursor(_cam, out Vector3 point);

            if (_dragTarget)
            {
                _distanceFromCam = _cam.transform.InverseTransformPoint(point).z;
                _localForcePosition = _dragTarget.transform.InverseTransformPoint(point);
                _line.enabled = true;
            }
        }

        if (!_dragTarget) return;

        if (Mouse.current.leftButton.isPressed)
        {
            Vector3 position = Mouse.current.position.value;
            position.z = _distanceFromCam;
            _inputForce = (_cam.ScreenToWorldPoint(position) - GetWorldDragStartPoint()) * _forceMultiplier;

            DrawLine();
        }
        else
        {
            _dragTarget = null;
            _line.enabled = false;
        }
    }

    private Vector3 GetWorldDragStartPoint()
    {
        return _dragTarget.transform.TransformPoint(_localForcePosition);
    }

    private void FixedUpdate()
    {
        if (!_dragTarget) return;
        
        _dragTarget.AddForceAtPosition(_inputForce, GetWorldDragStartPoint());
    }

    private static Rigidbody FindRigidbodyUnderCursor(Camera camera, out Vector3 point)
    {
        Ray ray = camera.ScreenPointToRay(Mouse.current.position.value);

        point = default;

        if (Physics.Raycast(ray, out var hit))
        {
            point = hit.point;

            return hit.rigidbody;
        }

        return null;
    }
}
