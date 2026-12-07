using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class CardView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer cardSr;
    [SerializeField] private SpriteRenderer backSr;
    [SerializeField] private SpriteRenderer suitSr;
    [SerializeField] private TextMeshPro textNumb1;
    [SerializeField] private TextMeshPro textNumb2;
    [SerializeField] private SortingGroup group;
    [SerializeField] private Rigidbody2D rb;
    public Card card;
    float speed = 12f;
    float minDist = 0.05f;

    public void SetCard(Card newCard)
    {
        suitSr.sprite = newCard.suit.sprite;
        textNumb1.text = newCard.simbol;
        textNumb2.text = newCard.simbol;

        card = newCard;


    }

    public void TurnFace(bool up)
    {
        backSr.enabled = !up;

    }
    public void Override(int i)
    {
        group.sortingOrder = i;

    }

    public bool Move(Vector2 alvo)
    {
        float d = Vector2.Distance(transform.position, alvo);
        if (d <= minDist)
        {
            rb.linearVelocity = Vector2.zero;
            transform.position = alvo;
            return false;
        }
        else
        {
            rb.linearVelocity = alvo * speed * Time.deltaTime;
            return true;
        }

    }

}
