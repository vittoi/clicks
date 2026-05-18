using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WarningUI : MonoBehaviour
{
    [SerializeField] private TMP_Text text;

    [SerializeField] private Button confirmBtn;
    [SerializeField] private Button cancelBtn;

    public void Setup(string text, Action onConfirm, Action onCancel ) {
        confirmBtn.onClick.RemoveAllListeners();
        confirmBtn.onClick.AddListener(()=>onConfirm?.Invoke());
        cancelBtn.onClick.RemoveAllListeners();
        cancelBtn.onClick.AddListener(() => onCancel?.Invoke());

        this.text.text = text;
    }
}
