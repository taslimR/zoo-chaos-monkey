using UnityEngine;

namespace ZooChaos.UI
{
    /// <summary>
    /// Semantic label attached to interactive controls. Unity's uGUI does not
    /// expose a native TalkBack bridge by default, so this is the stable hook a
    /// future accessibility plugin can read; the label also keeps automated
    /// UI tests and tooling from depending on internal object names.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AccessibilityLabel : MonoBehaviour
    {
        public string Label { get; private set; } = string.Empty;
        public string Role { get; private set; } = "button";

        public void Set(string label, string role = "button")
        {
            Label = label ?? string.Empty;
            Role = string.IsNullOrEmpty(role) ? "button" : role;
        }
    }
}
