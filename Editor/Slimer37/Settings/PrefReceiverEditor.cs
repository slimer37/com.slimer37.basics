using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Slimer37.Settings
{
    [CustomEditor(typeof(PrefReceiver))]
    public class PrefReceiverEditor : Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new();
            InspectorElement.FillDefaultInspector(root, serializedObject, this);
            return root;
        }
    }
}