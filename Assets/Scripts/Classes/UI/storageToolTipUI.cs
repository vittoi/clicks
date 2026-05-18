using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class storageToolTipUI : MonoBehaviour
{
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text text;

    public void Setup(string name, ResourceType type, int amount, int capacity) { 
        title.text = name;
        text.text = $"{type}: {amount}/{capacity}";
    }
}
