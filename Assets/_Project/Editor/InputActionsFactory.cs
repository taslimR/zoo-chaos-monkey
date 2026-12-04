using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ZooChaos.EditorTools
{
    /// <summary>
    /// Generates the shared Input System asset used by the monkey. The runtime
    /// falls back to code-built actions when the asset is missing, but shipping
    /// a real asset keeps rebinding and the Input Debugger usable.
    /// </summary>
    public static class InputActionsFactory
    {
        /// <summary>Project-relative path of the generated input actions asset.</summary>
        public const string AssetPath = "Assets/_Project/Resources/Input/ZooChaosControls.inputactions";

        /// <summary>Creates or refreshes the input actions asset. Safe to call repeatedly.</summary>
        [MenuItem("Tools/Monkey Prank/Build Input Actions", priority = 20)]
        public static void Build()
        {
            string folder = Path.GetDirectoryName(AssetPath);
            if (!string.IsNullOrEmpty(folder))
            {
                Directory.CreateDirectory(folder);
            }

            bool created = false;
            InputActionAsset asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(AssetPath);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<InputActionAsset>();
                asset.name = "ZooChaosControls";
                created = true;
            }
            else
            {
                // Rebuild from scratch so removed actions do not linger.
                foreach (InputActionMap existing in asset.actionMaps)
                {
                    asset.RemoveActionMap(existing);
                }
            }

            InputActionMap map = asset.AddActionMap("Gameplay");

            InputAction move = map.AddAction("Move", InputActionType.Value, expectedControlLayout: "Vector2");
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");
            move.AddBinding("<Gamepad>/leftStick");

            InputAction look = map.AddAction("Look", InputActionType.Value, expectedControlLayout: "Vector2");
            look.AddBinding("<Gamepad>/rightStick");

            InputAction jump = map.AddAction("Jump", InputActionType.Button);
            jump.AddBinding("<Keyboard>/space");
            jump.AddBinding("<Gamepad>/buttonSouth");

            InputAction sprint = map.AddAction("Sprint", InputActionType.Button);
            sprint.AddBinding("<Keyboard>/leftShift");
            sprint.AddBinding("<Gamepad>/leftStickPress");

            InputAction crouch = map.AddAction("Crouch", InputActionType.Button);
            crouch.AddBinding("<Keyboard>/c");
            crouch.AddBinding("<Keyboard>/leftCtrl");
            crouch.AddBinding("<Gamepad>/buttonEast");

            InputAction interact = map.AddAction("Interact", InputActionType.Button);
            interact.AddBinding("<Keyboard>/e");
            interact.AddBinding("<Gamepad>/buttonWest");

            InputAction prank = map.AddAction("Prank", InputActionType.Button);
            prank.AddBinding("<Keyboard>/q");
            prank.AddBinding("<Keyboard>/f");
            prank.AddBinding("<Gamepad>/buttonNorth");

            InputAction throwAction = map.AddAction("Throw", InputActionType.Button);
            throwAction.AddBinding("<Keyboard>/r");
            throwAction.AddBinding("<Gamepad>/rightTrigger");

            InputAction pause = map.AddAction("Pause", InputActionType.Button);
            pause.AddBinding("<Keyboard>/escape");
            pause.AddBinding("<Gamepad>/start");

            // InputActionAsset is JSON-backed, not a Unity serialized asset:
            // write the JSON text and import it instead of using CreateAsset.
            File.WriteAllText(AssetPath, asset.ToJson());

            if (created)
            {
                Object.DestroyImmediate(asset);
            }

            AssetDatabase.ImportAsset(AssetPath, ImportAssetOptions.ForceUpdate);
            AssetDatabase.Refresh();
            Debug.Log($"ZooChaos: input actions written to {AssetPath}");
        }
    }
}
