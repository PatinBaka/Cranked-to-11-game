using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeView : MonoBehaviour
{

    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descript;
    [SerializeField] private Image iconImg;
    [SerializeField] private Image backImg;
    [SerializeField] private Button selectBut;

    public Rarity rarity;
    public Upgrade upgrade;

    public float value;

    void Start()
    {
        selectBut.onClick.AddListener(Select);
    }

    void Select()
    {
        ShopManager.instance.SelectAnUpgrade(this);
    }
    public void EnableSelect(bool enable)
    {
        selectBut.interactable = enable;
    }

    public void SetUpgradeView(Rarity newRar, Upgrade newUpg)
    {
        rarity = newRar;
        upgrade = newUpg;
        value = Mathf.Round((float)upgrade.value * rarity.percent);


        iconImg.sprite = upgrade.icon;
        switch (upgrade.suitN)
        {
            case SuitName.Clubs:
                iconImg.color = GameManager.instance.rules.suits[0].color;
                break;
            case SuitName.Hearts:
                iconImg.color = GameManager.instance.rules.suits[1].color;
                break;
            case SuitName.Spades:
                iconImg.color = GameManager.instance.rules.suits[2].color;
                break;
            case SuitName.Diamonds:
                iconImg.color = GameManager.instance.rules.suits[3].color;
                break;
            case SuitName.None:
                break;
        }


        backImg.color = rarity.color;

        nameText.text = rarity.Name;
        descript.text = "Amount = " + value;

    }
}
