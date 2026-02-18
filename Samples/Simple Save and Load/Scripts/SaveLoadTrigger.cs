using UnityEngine;

public class SaveLoadTrigger : MonoBehaviour
{
    private void OnGUI()
    {
        Rect rect = new Rect(10, 100, 200, 200);

        GUILayout.BeginArea(rect);

        if (GUILayout.Button("Save"))
        {
            Save();
        }

        if (GUILayout.Button("Load"))
        {
            Load();
        }
        
        GUILayout.EndArea();
    }

    private void Load()
    {
        
    }

    private void Save()
    {
        
    }
}
