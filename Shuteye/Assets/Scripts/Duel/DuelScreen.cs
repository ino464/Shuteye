using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Stub duel screen. It shows sample data, and the buttons only print messages.
// Issue #8 will pass in the real DuelState and make the buttons change it.
public class DuelScreen : MonoBehaviour
{
    [Header("Text")]
    [SerializeField] private TMP_Text infoText;
    [SerializeField] private TMP_Text opponentHealthText;
    [SerializeField] private TMP_Text resourceText;
    [SerializeField] private TMP_Text titleText;
    
    [Header("This Duel")]
    [SerializeField] private string DuelTitle = "The 1st Chamber";

    [Header("Buttons")]
    [SerializeField] private Button[] chamberButtons = new Button[6]; // in order, 1 to 6
    [SerializeField] private Button hitButton;
    [SerializeField] private Button standButton;
    [SerializeField] private Button foldButton;

    [Header("Chamber colors")]
    [SerializeField] private Color emptyColor = Color.gray;
    [SerializeField] private Color loadedColor = Color.yellow;
    [SerializeField] private Color liveColor = Color.red;
    [SerializeField] private Color liveAndLoadedColor = Color.green;

    [Header("Sample data, for testing only")]
    [SerializeField, Range(1, 6)] private int sampleBullet = 1;
    [SerializeField, Range(1, 6)] private int sampleRoll = 4;

    private void Start()
    {
        for (int i = 0; i < chamberButtons.Length; i++)
        {
            int chamber = i + 1;
            chamberButtons[i].onClick.AddListener(() => Debug.Log("Chamber " + chamber + " pressed"));
        }
        hitButton.onClick.AddListener(() => Debug.Log("Hit pressed"));
        standButton.onClick.AddListener(() => Debug.Log("Stand pressed"));
        foldButton.onClick.AddListener(() => Debug.Log("Fold pressed"));

        DuelState sample = new DuelState(new DuelSide(1), new DuelSide(3));
        sample.player.SetLoaded(sampleBullet, true);
        sample.rolledChamber = sampleRoll;
        sample.phase = DuelPhase.Choosing;
        Show(sample);
        titleText.text = DuelTitle;
    }

    // Updates everything on screen to match the duel.
    public void Show(DuelState duel)
    {
        infoText.text = "Round " + duel.roundNumber + "\nTime: 10\nPhase: " + duel.phase;
        opponentHealthText.text = duel.opponent.currentHealth + "/" + duel.opponent.maxHealth;
        resourceText.text = "Resource Points: " + duel.player.resourcePoints;

        for (int i = 0; i < chamberButtons.Length; i++)
        {
            int chamber = i + 1;
            bool loaded = duel.player.IsLoaded(chamber);
            bool live = chamber == duel.rolledChamber;
            chamberButtons[i].image.color = ColorFor(loaded, live);
        }

        // You can only hit with a bullet in the live chamber.
        hitButton.interactable = duel.rolledChamber != DuelState.NotRolled
            && duel.player.IsLoaded(duel.rolledChamber);
    }

    private Color ColorFor(bool loaded, bool live)
    {
        if (loaded && live) return liveAndLoadedColor;
        if (live) return liveColor;
        return loaded ? loadedColor : emptyColor;
    }
}