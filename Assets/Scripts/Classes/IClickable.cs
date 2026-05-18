using UnityEngine;

public interface IClickable
{
    void OnClick();
    bool ConsumeClick { get; } // Se true, bloqueia clique no chão
}
