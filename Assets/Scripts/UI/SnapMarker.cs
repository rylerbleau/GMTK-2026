using UnityEngine;

public class SnapMarker : MonoBehaviour
{
    [SerializeField] private GameObject spriteGameObject;
    private SpriteRenderer sprite;

    private void Awake()
    {
        sprite = spriteGameObject.GetComponent<SpriteRenderer>();
    }

    public void SetColour(Color colour)
    {
        sprite.color = colour;
    }
}
