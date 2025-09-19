using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public abstract class UICustomButton : MonoBehaviour
{
    public UnityAction OnClicked;

    protected Button _button;

    protected virtual void Awake()
    {
        _button = GetComponent<Button>();
    }

    protected virtual void OnEnable() => _button.onClick.AddListener(HandleButtonClick);
    protected virtual void OnDisable() => _button.onClick.RemoveListener(HandleButtonClick);

    protected virtual void HandleButtonClick() { OnClicked?.Invoke(); }
}
