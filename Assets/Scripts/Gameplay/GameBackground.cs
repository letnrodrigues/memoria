using System.Collections.Generic;
using UnityEngine;

public class GameBackground : MonoBehaviour
{
    [SerializeField] private List<Sprite> sprites;

    private SpriteRenderer _spriteRenderer;

    public void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetBackgroundById(int id)
    {
        // use a default id of 0 if the given ID isn't valid
        int validId = id < sprites.Count ? id : 0;

        _spriteRenderer.sprite = sprites[id];
    }
}
