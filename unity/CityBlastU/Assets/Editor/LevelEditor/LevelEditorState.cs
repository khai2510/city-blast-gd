using UnityEngine;

namespace CityBlast.LevelEd
{
    // U-130a: Unity's Undo watches this number; the window keeps the document that belongs to each number
    public class LevelEditorState : ScriptableObject { public int rev; }
}
