using UnityEngine;

// Put this on any object with a collider. Press E on it to read the text.
public class ReadableNote : MonoBehaviour, IEscapeUsable
{
    [TextArea(3, 8)]
    public string text = "";

    public void Use()
    {
        EscapeGame.Instance.ShowNote(text);
    }
}
