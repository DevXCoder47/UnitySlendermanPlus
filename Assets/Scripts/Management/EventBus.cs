
using System;

public static class EventBus
{
    public static event Action OnPlayerIsDead;

    public static void RaisePlayerIsDead() => OnPlayerIsDead?.Invoke();
}
