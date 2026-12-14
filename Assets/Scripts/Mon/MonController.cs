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
    [SerializeField] private GameObject sprite;
    [SerializeField] private GameObject particle;

    [Header("Stats")]
    public string nickname;
    [SerializeField] private int currencyIncrementStat;
    [SerializeField] private int currencyPerSecondStat;
    [SerializeField] private float abillityCooldownStat;

    private MonBehavior monBehavior;
    private ParticleSystem emitter;
    private SpriteRenderer sr;
    void Start()
    {
        sprite = gameObject.transform.GetChild(0).gameObject;

        emitter = particle.GetComponent<ParticleSystem>();
        monBehavior = GetComponent<MonBehavior>();

        sr = sprite.GetComponent<SpriteRenderer>();
        sr.sprite = monScriptable.sprite;
    }

    // Update is called once per frame
    void Update()
    {
        clickCooldown -= Time.deltaTime;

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
        if (clickCooldown < 0f){

            clickCooldown = initialClickCooldown;
            CurrencyManager.instance.AddMoney(1);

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
