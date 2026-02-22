using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(Outline))]
public class CharacterIconVisual : MonoBehaviour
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
        imageCharacterIcon.sprite = this.hero.GetCharacterSO().Icon;
    }

    public void OnClick()
    {
        CardSelectionManager.Instance.SetSelectedHero(this.hero);
    }

}