using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PopulationUI : MonoBehaviour
{
    [SerializeField] private TMP_Text actualAndMaxText;
    [SerializeField] private TMP_Text availableText;

    public void Setup(string actualAndMax, string available) {
        actualAndMaxText.text = actualAndMax;
        availableText.text = available;
    }
}
