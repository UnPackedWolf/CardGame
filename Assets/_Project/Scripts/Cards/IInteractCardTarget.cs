using UnityEngine;

public interface IInteractCardTarget
{
    bool IsValidTarget(Card card);
    bool TryPlayCard(Card card);
    Transform GetTransform();
}