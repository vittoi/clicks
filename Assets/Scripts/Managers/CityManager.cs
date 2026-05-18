using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CityManager : MonoBehaviour
{
    public static CityManager Instance;
    [HideInInspector]public bool onCity = true;

    void Awake() => Instance = this;
}
