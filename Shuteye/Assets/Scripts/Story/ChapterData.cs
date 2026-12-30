using System;
using System.Collections.Generic;
using UnityEngine;

// Carries the data for a singular story chapter. Carries speakers, art, and dialogue.
// Doesn't carry anything but data.
[CreateAssetMenu(fileName = "NewChapter", menuName = "Shuteye/Chapter")]
public class ChapterData : ScriptableObject
{
    [Serializable]
    public class Speaker
    {
        public string name;

        [Tooltip("Leave empty to show a placeholder.")]
        public Sprite portrait;
    }

    [Serializable]
    public class Line
    {
        [Tooltip("Who is talking. Leave empty for narration.")]
        public string speaker;
        [Tooltip("Optional. Puts this character on screen even if they aren't talking.")]
        public string showCharacter;

        [TextArea(2, 4)]
        public string text;
    }

    [Header("Art")]
    public string backgroundName = "Background";

    [Tooltip("Leave empty to show a placeholder.")]
    public Sprite background;

    [Header("Characters who appear on screen")]
    public List<Speaker> speakers = new List<Speaker>();

    [Header("Dialogue, in order")]
    public List<Line> lines = new List<Line>();
    
    // Returns null if this name isn't in the speakers list.
    public Speaker FindSpeaker(string speakerName)
    {
        return speakers.Find(s => s.name == speakerName);
    }
}