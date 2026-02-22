using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(Outline))]
public class CharacterDeckIconVisual : MonoBehaviour
{
    [SerializeField] private Image imageCharacterIcon;
    private Outline outline;
    private BaseHeroCharacter hero;
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        outline = GetComponent<Outline>();
    }

    public void SetSelected(bool isSelected)
    {
        outline.enabled = isSelected;   
    }

    public void SetInfo(BaseHeroCharacter hero)
    {
        this.hero = hero;
        imageCharacterIcon.sprite = this.hero.GetCharacterSO().Avatar;
        imageCharacterIcon.preserveAspect = true;
        RectTransform rt = imageCharacterIcon.rectTransform;

        if (hero.GetCharacterSO().Name == "Scoundrel")
        {
            rt.sizeDelta = new Vector2(180f, 180f);
        }
        else if (hero.GetCharacterSO().Name == "Brute")
        {
            rt.sizeDelta = new Vector2(150f, 150f);
        }
    }

    public void OnClick()
    {
        DeckSelectionManager.Instance.SetSelectedHero(hero);
    }

}