using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IResourcesUI
{
    public abstract void InitializeTexts();
    public abstract void updateUI(ResourceType type);
    public abstract void updateAllUI();
}
