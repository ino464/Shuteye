using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Shows real art if there is any, if not, shows a colored box with a name on it
// Once an artist sprite is given, it shows it. Placeholder disappears.
[RequireComponent(typeof(Image))]
public class PlaceholderImage : MonoBehaviour
{
    [SerializeField] private TMP_Text label;

    public void Show(Sprite art, string placeholderName)
    {
        gameObject.SetActive(true);

        bool hasArt = art != null;
        Image image = GetComponent<Image>();
        image.sprite = art;
        image.preserveAspect = hasArt;
        image.color = hasArt ? Color.white : ColorFor(placeholderName);
        
        if (label != null)
        {
            label.gameObject.SetActive(!hasArt);
            label.text = placeholderName;
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    // The same name always gets the same color, so characters are easy to tell apart.
    private static Color ColorFor(string placeholderName)
    {
        int total = 0;
        foreach (char c in placeholderName ?? "")
        {
            total = (total * 31 + c) % 360;
        }
        return Color.HSVToRGB(total / 360f, 0.45f, 0.6f);
    }
}