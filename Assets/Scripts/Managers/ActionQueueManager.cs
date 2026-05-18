using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionQueueManager : MonoBehaviour
{
    public static ActionQueueManager Instance;
    private ActionQueue playerActions;


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

    }

    public void setPlayerQueue(ActionQueue playerActions) { 
        this.playerActions = playerActions;
    }

    public Queue<Process> getPlayerQueue()
    {
        return playerActions.getQueue();
    }

    public void cancelPlayerProcess(string id)
    {
        playerActions.CancelProcess(id);
    }
}
