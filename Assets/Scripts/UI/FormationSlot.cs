using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class FormationSlot : MonoBehaviour, IPointerClickHandler
{
    // このスロットのキャラ(Inspectorで設定する)
    [SerializeField] private CharacterData characterData;

    [SerializeField] private Color selectedColor = Color.white;
    [SerializeField] private Color unselectedColor = new Color(0.4f, 0.4f, 0.4f, 1f);

    private FormationManager manager;
    private Image image;

    public CharacterData Data => characterData;
    public bool IsSelected { get; private set; }

    private void Awake()
    {
        image = GetComponent<Image>();
    }

    public void Init(FormationManager owner)
    {
        manager = owner;
    }

    public void SetSelected(bool selected)
    {
        IsSelected = selected;
        image.color = selected ? selectedColor : unselectedColor;
    }

    // クリックされたら、編成管理に知らせる
    public void OnPointerClick(PointerEventData eventData)
    {
        if (manager != null)
        {
            manager.OnSlotClicked(this);
        }
    }
}