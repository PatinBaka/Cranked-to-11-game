using UnityEngine;
using UnityEngine.EventSystems;

public class DiceManager : MonoBehaviour, IPointerClickHandler
{
    public static DiceManager instance { get; private set; }

    [SerializeField] private Rules rules;
    System.Random rng;
    private int lastDNumber;

    void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Dice Rolling");
        lastDNumber = ThrowDice();
        GameManager.instance.ChangeState(new Dealing(GameManager.instance, lastDNumber));

    }

    int ThrowDice()
    {

        rng = new System.Random(Random.Range(0, 100));
        int d = rng.Next(rules.minCardsGet, rules.maxCardsGet);
        return d;


    }

}
