using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Sequence = DG.Tweening.Sequence;

// Кнопка меню: анімує наведення і клік, а потім повідомляє EventBus
public class BaseButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private ButtonType _type;
    [SerializeField] private Button _button;
    [SerializeField] private RectTransform _rectTransform;
    [SerializeField] private float _hoverScale = 1.2f;
    [SerializeField] private float _hoverDuration = 0.1f;
    [SerializeField] private float _clickDuration = 3f;
    [SerializeField] private Image _image;
    [SerializeField] private Sprite _hoverSprite;
    [SerializeField] private Sprite _normalSprite;

    private EventBus _eventBus;
    private Tween _hoverTween;
    private Sequence _clickSequence;

    private void OnEnable()
    {
        _eventBus = GameManager.Instance.EventBus;
        _button.onClick.AddListener(PlayClickAnimation);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(PlayClickAnimation);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _image.sprite = _hoverSprite;
        PlayHoverAnimation(_hoverScale, Ease.OutQuad);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _image.sprite = _normalSprite;
        PlayHoverAnimation(1f, Ease.InQuad);
    }

    private void PlayHoverAnimation(float targetScale, Ease ease)
    {
        _hoverTween?.Kill();
        _hoverTween = _rectTransform.DOScale(targetScale, _hoverDuration)
            .SetEase(ease)
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    // Подія надсилається лише після завершення анімації
    private void PlayClickAnimation()
    {
        _clickSequence?.Kill();
        _button.interactable = false;

        _clickSequence = DOTween.Sequence()
            .SetUpdate(true)
            .SetLink(gameObject)
            .Append(_rectTransform.DOScale(0f, _clickDuration))
            .OnComplete(SendClickEvent);
    }

    private void SendClickEvent()
    {
        _eventBus.TriggerButtonClick(_type);
    }
}
