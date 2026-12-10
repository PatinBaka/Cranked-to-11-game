using System;
using TMPro;
using UnityEngine;


public class BoxValue : MonoBehaviour
{
    [SerializeField] private TextMeshPro label;
    [SerializeField] private SpriteRenderer img;
    Action onDestroy;

    public void SetLabel(Sprite icon, string newText, Action action = null)
    {
        if (icon != null)
            img.sprite = icon;

        label.text = newText;
        onDestroy = action;

    }

    public void DestroySelf()
    {
        onDestroy?.Invoke();
        Destroy(gameObject);
    }
}
