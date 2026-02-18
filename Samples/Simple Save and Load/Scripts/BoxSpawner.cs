using UnityEngine;
using UnityEngine.InputSystem;

public class BoxSpawner : MonoBehaviour
{
    [SerializeField] private GameObject _prefab;
    [SerializeField] private InputAction _deleteAction;
    [SerializeField] private InputAction _spawnAction;

    private void Awake()
    {
        _deleteAction.Enable();
        _spawnAction.Enable();
        
        _deleteAction.performed += OnDelete;
        _spawnAction.performed += OnSpawn;
    }

    private void OnSpawn(InputAction.CallbackContext ctx)
    {
        if (!RaycastUnderMouse(out var hit)) return;

        GameObject obj = Instantiate(_prefab, hit.point + Vector3.up * (_prefab.transform.localScale.x + 0.5f), Random.rotationUniform);

        obj.GetComponent<Renderer>().material.color = Random.ColorHSV(0f, 1f, 0.5f, 1f, 0.5f, 1f);
        obj.SetActive(true);
    }

    private void OnDelete(InputAction.CallbackContext ctx)
    {
        if (!RaycastUnderMouse(out var hit)) return;

        GameObject obj = hit.collider.gameObject;

        if (obj.name == _prefab.name + "(Clone)")
        {
            Destroy(obj);
        }
    }

    private void OnGUI()
    {
        Rect rect = new Rect(10, 0, 500, 100);

        GUI.Label(rect, $"Use {_spawnAction.GetBindingDisplayString()} to spawn a cube.\nUse {_deleteAction.GetBindingDisplayString()} to remove a cube.");
    }

    private static bool RaycastUnderMouse(out RaycastHit hit)
    {
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.value);

        return Physics.Raycast(ray, out hit);
    }
}
