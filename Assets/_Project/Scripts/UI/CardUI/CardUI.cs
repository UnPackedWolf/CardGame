using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardUI : MonoBehaviour {
    
    public TextMeshProUGUI NameText => nameText;
    public TextMeshProUGUI DescriptionText => descriptionText;
    public TextMeshProUGUI StaminaCostText => staminaCostText;
    public TextMeshProUGUI UseCountText => useCountText;

    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI descriptionText;
    [SerializeField] TextMeshProUGUI staminaCostText;
    [SerializeField] TextMeshProUGUI useCountText;
    [SerializeField] Image sprite;
    [SerializeField] CardSO cardSO;

    void Start() {
        if(cardSO != null) Init(cardSO);
    }

    public void Init(CardSO cardSO) {
        nameText.text = cardSO.cardName;
        descriptionText.text = cardSO.description;
        staminaCostText.text = cardSO.staminaCost > 0 ? cardSO.staminaCost.ToString() + " SP" : "";
        sprite.sprite = cardSO.sprite;
        
        var useCount = cardSO.useLimit.ToString();
        useCountText.text = cardSO.useLimit > 0 ? useCount + " DR"  : "";
    }

}