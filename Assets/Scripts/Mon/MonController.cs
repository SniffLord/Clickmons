using JetBrains.Annotations;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Collider2D))]
public class MonController : MonoBehaviour, IClickable, IPointerClickHandler
{
    [Header("MonConfig")]
    public MonScriptable monScriptable;
    [SerializeField] private float clickCooldown;
    [SerializeField] private float initialClickCooldown;

    [Header("Objects")]
    [SerializeField] private GameObject root;
    public GameObject sprite;
    [SerializeField] private GameObject particle;
    [SerializeField] private GameObject critParticle;

    [Header("Stats")]
    public string nickname;
    public bool hasAbillity;
    public long currencyIncrementStat;
    public float cpsCritRate;
    public long currencyPerSecondStat;
    public float abillityCooldownStat;

    [Header("Component Control")]
    public Collider2D collision;
    public SpriteRenderer sr;
    public MonAbillity monAbillity;
    private MonBehavior monBehavior;
    private ParticleSystem emitter;
    private float cpsTick = 1f;

    [Header("Upgrade Tracker")]
    public List<int> upgradeCounts;

    float random;

    void Start()
    {
        sprite = gameObject.transform.GetChild(0).gameObject;

        emitter = particle.GetComponent<ParticleSystem>();
        monBehavior = GetComponent<MonBehavior>();
        monAbillity = GetComponent<MonAbillity>();
        collision = GetComponent<Collider2D>();

        sr = sprite.GetComponent<SpriteRenderer>();
        sr.sprite = monScriptable.sprite;

        currencyIncrementStat = monScriptable.baseCurrencyIncrement;
        cpsCritRate = 0;

        if (nickname == string.Empty) { nickname = monScriptable.name; }


    }

    // Update is called once per frame
    void Update()
    {
        random = Random.Range(1f, 100f);

        clickCooldown -= Time.deltaTime;
        cpsTick -= Time.deltaTime;
        monAbillity.enabled = hasAbillity;


        if (cpsTick < 0) {
            cpsTick = 1f;
            if (currencyPerSecondStat > 0)
            {
                if (random >= cpsCritRate)
                {
                    CurrencyManager.instance.AddMoney(currencyPerSecondStat);
                }
                else { CurrencyManager.instance.AddMoney(currencyPerSecondStat*2); SFXManager.instance.playSFX(3); }
                ;
            }
        }

    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left) { ClickAction(); }
        else if (eventData.button == PointerEventData.InputButton.Right){
            UIManager.instance.selectedMon = this;
            UIManager.instance.updateMonData();
            UIManager.instance.openTab(UIManager.instance.monDataTab);
        }

    }

    public void ClickAction() {
        float crit = Random.Range(0, 100);

        if (clickCooldown < 0f){

            clickCooldown = initialClickCooldown;
            if (crit >= MonsManager.instance.globalCritRate) {// regular ahh click
                CurrencyManager.instance.AddMoney(currencyIncrementStat);

                MonsManager.instance.critLastTime = false;
                MonsManager.instance.checkCritStreak();
            }
            else {//Critical click
                CurrencyManager.instance.AddMoney((long)Mathf.Ceil(currencyIncrementStat*2f));
                Instantiate(critParticle,sprite.transform);
                SFXManager.instance.playSFX(3);

                MonsManager.instance.critLastTime = true;
                MonsManager.instance.checkCritStreak();

            }
            

            SFXManager.instance.playSFX(0);

            var shape = emitter.shape;
            shape.texture = monScriptable.sprite.texture;
            emitter.Play();
        }
        else { SFXManager.instance.playSFX(2); }
        
    }


    public void updateNickname(string nick)
    {
        nickname = nick;
    }
}
