using UnityEngine;
using UnityEngine.InputSystem;

// Slides a UI layer as the mouse moves. Closer layers should move farther.
public class ParallaxLayer : MonoBehaviour
{
    [SerializeField] private float distance = 20f;
    [SerializeField] private float speed = 5f;

    private RectTransform rect;
    private Vector2 startPosition;

    private void Awake()
    {
        rect = (RectTransform)transform;
        startPosition = rect.anchoredPosition;
    }

    private void Update()
    {
        if (Mouse.current == null) return;

        // -1 is the left or bottom edge of the screen, 1 is the right or top.
        Vector2 mouse = Mouse.current.position.ReadValue();
        float x = Mathf.Clamp(mouse.x / Screen.width * 2f - 1f, -1f, 1f);
        float y = Mathf.Clamp(mouse.y / Screen.height * 2f - 1f, -1f, 1f);
        
        Vector2 target = startPosition - new Vector2(x, y) * distance;
        rect.anchoredPosition = Vector2.Lerp(rect.anchoredPosition, target, speed * Time.deltaTime);
    }
}