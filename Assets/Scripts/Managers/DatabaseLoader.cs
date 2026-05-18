using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DatabaseLoader : MonoBehaviour
{
    [SerializeField] private GameDatabase _gameDatabase;
    public static GameDatabase DB { get; private set; }

    void Awake()
    {
        DB = _gameDatabase;
        DontDestroyOnLoad(this);
    }
}

