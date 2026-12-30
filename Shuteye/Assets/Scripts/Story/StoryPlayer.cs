using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

// The VN loop: show a line, wait for a click, show the next one, then finish.
public class StoryPlayer : MonoBehaviour
{
    [Header("What to play")]
    [SerializeField] private ChapterData chapter;

    [Header("Scene objects")]
    [SerializeField] private PlaceholderImage background;
    [SerializeField] private PlaceholderImage character;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text lineText;

    [Header("Runs once, after the last line")]
    // The README says only SceneFlow may load scenes, so this script doesn't.
    // When SceneFlow exists, connect it here in the Inspector.
    [SerializeField] private UnityEvent onFinished;

    private int lineIndex;
    private bool isPlaying;
    
    private void Start()
    {
        if (chapter == null)
        {
            Debug.LogError("StoryPlayer has no chapter assigned.", this);
            return;
        }
        Play(chapter);
    }

    public void Play(ChapterData newChapter)
    {
        chapter = newChapter;
        lineIndex = 0;
        isPlaying = true;

        background.Show(chapter.background, chapter.backgroundName);
        character.Hide(); // nobody is on screen until they first speak
        ShowCurrentLine();
    }

    private void Update()
    {
        if (isPlaying && AdvancePressed())
        {
            lineIndex++;
            ShowCurrentLine();
        }
    }

    private void ShowCurrentLine()
    {
        if (lineIndex >= chapter.lines.Count)
        {
            Finish();
            return;
        }

        ChapterData.Line line = chapter.lines[lineIndex];
        nameText.text = line.speaker;
        lineText.text = line.text;

        // Narration and the player aren't in the speakers list,
        // so whoever was already on screen stays there.
        string onScreen = string.IsNullOrEmpty(line.showCharacter) ? line.speaker : line.showCharacter;
        ChapterData.Speaker speaker = chapter.FindSpeaker(onScreen);
        if (speaker != null)
        {
            character.Show(speaker.portrait, speaker.name);
        }
    }

    private void Finish()
    {
        isPlaying = false;
        Debug.Log("Story finished. Progress to battle.");
        onFinished?.Invoke();
    }

    // Left click, Space or Enter. This project uses the new Input System,
    // so the older Input.GetMouseButtonDown would cause errors.
    private static bool AdvancePressed()
    {
        Mouse mouse = Mouse.current;
        Keyboard keyboard = Keyboard.current;
        
        return (mouse != null && mouse.leftButton.wasPressedThisFrame)
            || (keyboard != null && (keyboard.spaceKey.wasPressedThisFrame
                                  || keyboard.enterKey.wasPressedThisFrame));
    }
}
