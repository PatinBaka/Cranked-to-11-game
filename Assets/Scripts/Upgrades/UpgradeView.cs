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
        value = Mathf.Round((float)upgrade.value * rarity.percent / 100f);


        iconImg.sprite = upgrade.icon;
        if (upgrade.suit != null)
            iconImg.color = upgrade.suit.color;



        backImg.color = rarity.color;

        nameText.text = rarity.Name;
        descript.text = "Amount = " + value;

    }
}
