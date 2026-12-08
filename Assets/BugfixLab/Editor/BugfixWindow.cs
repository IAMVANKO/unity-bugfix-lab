using System;
using UnityEditor;
using UnityEngine;

namespace BugfixLab
{
    internal sealed class BugfixWindow : EditorWindow
    {
        private static readonly string[] Names =
            { "Movement", "Jump buffer", "Camera", "Health", "Pickup" };

        private static readonly string[] Steps =
        {
            "Move for one second at 30 and 120 FPS. Compare distances.",
            "Press jump 80 ms before landing. Buffer: 120 ms.",
            "Start at 0.9, target 1.0, and take one 100 ms step.",
            "Apply 24 damage to a character with 10 HP.",
            "Send two pickup callbacks for the same item."
        };

        private int selected;
        private bool hasRun;
        private Result before;
        private Result after;

        [MenuItem("Tools/Bugfix Lab")]
        private static void ShowLab()
        {
            var window = GetWindow<BugfixWindow>("Bugfix Lab");
            window.minSize = new Vector2(570, 250);
        }

        private void OnGUI()
        {
            EditorGUILayout.Space(12);
            EditorGUILayout.LabelField("Bugfix Lab / C#", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Five reproducible examples. No scene or external assets required.", MessageType.None);
            int next = GUILayout.Toolbar(selected, Names);
            if (next != selected) { selected = next; hasRun = false; }
            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField(Steps[selected], EditorStyles.wordWrappedLabel);

            if (GUILayout.Button("Run before / after"))
            {
                before = Lab.Run((Case)selected, false);
                after = Lab.Run((Case)selected, true);
                hasRun = true;
            }

            if (!hasRun) return;
            ShowResult("Before", before);
            ShowResult("After", after);
        }

        private static void ShowResult(string label, Result result)
        {
            EditorGUILayout.HelpBox(
                FormattableString.Invariant($"{label}: {result.Actual:0.###} {result.Unit} | expected {result.Expected:0.###} | {(result.Pass ? "PASS" : "FAIL")}"),
                result.Pass ? MessageType.Info : MessageType.Warning);
        }
    }
}
