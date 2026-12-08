using System;
using System.Collections.Generic;
using EFT.DataProviding;

namespace EFT.GlobalEvents;

public abstract class BaseEvent : IEvent
{
    public int ID;
    public static event Action<Type, BaseEvent> InvokeAction;

    public virtual void Invoke()
    {
        DataProvider.GetData<CommonEventData>().Dispatch(GetType(), this);
        InvokeAction?.Invoke(GetType(), this);
    }

    public abstract void Reset();

    public virtual void ParseParams(Dictionary<string, object> data) { }

    protected BaseEvent() { }
}
