using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public static ShopManager instance { get; private set; }
    PlayerData playerData;
    [SerializeField] private GameObject panel;
    [SerializeField] private Transform container;

    [SerializeField] Rules rules;
    List<Rarity> rarities;
    List<Upgrade> upgrades;
    [SerializeField] private UpgradeView upgradePrefab;
    private List<UpgradeView> bindedUpgrades = new List<UpgradeView>();
    int maxUpgrades = 3;
    bool choose;
    System.Random rng;

    #region set
    void Awake()
    {
        instance = this;
    }
    void Start()
    {
        rarities = new List<Rarity>(rules.rarities);
        upgrades = new List<Upgrade>(rules.upgrades);


    }
    void OnEnable()
    {

        GameManager.OnGameStart += SetPlData;
    }
    void OnDisable()
    {
        GameManager.OnGameStart -= SetPlData;
    }

    void SetPlData()
    {
        playerData = GameManager.instance.playerData;
    }
    #endregion set

    public void SelectAnUpgrade(UpgradeView view)
    {
        EnableInteract(false);
        view.upgrade.skill.DoUpgrade(view, playerData);
        GameManager.instance.ChangeState(new Shuffle(GameManager.instance));
    }
    void EnableInteract(bool enable)
    {
        for (int i = 0; i < bindedUpgrades.Count; i++)
        {
            bindedUpgrades[i].EnableSelect(enable);
        }
    }

    public void OpenShop()
    {
        BindUpgrades();
        SetUpgrades();
        panel.SetActive(true);
        EnableInteract(true);

    }
    public void CloseShop()
    {
        panel.SetActive(false);
        EnableInteract(false);

    }

    void BindUpgrades()
    {
        if (bindedUpgrades.Count >= maxUpgrades) return;
        for (int i = 0; i < maxUpgrades; i++)
        {
            UpgradeView Obj = Instantiate(upgradePrefab, container.transform);
            bindedUpgrades.Add(Obj);
        }

    }

    void SetUpgrades()
    {
        rng = new System.Random(Random.Range(0, 10000));

        for (int i = 0; i < bindedUpgrades.Count; i++)
        {
            Rarity rarity = rarities[rng.Next(0, rarities.Count)];
            Upgrade upgrade = upgrades[rng.Next(0, upgrades.Count)];

            bindedUpgrades[i].SetUpgradeView(rarity, upgrade);

        }

    }

}
