using System;
using System.Collections.Generic;
using EFT.DataProviding;

namespace EFT.GlobalEvents;

public class GlobalEventsController
{
    private static GlobalEventsController _instance;
    public static GlobalEventsController Instance
    {
        get
        {
            if (_instance == null)
                _instance = new GlobalEventsController();
            return _instance;
        }
    }
    public static event Action<BaseEvent> OnEventInvoked;
    private bool _isInited;
    private Dictionary<Type, List<Action<BaseEvent>>> _eventsSubscribes = new();

    public void Initialize()
    {
        if (_isInited)
            return;
        DataProvider.CreateData<CommonEventData>(EDataLifeTime.ApplicationLifecycle);
        BaseEvent.InvokeAction += _instance.OnBaseEventInvoked;
        _isInited = true;
    }

    private void OnBaseEventInvoked(Type eventType, BaseEvent invokedEvent)
    {
        OnEventInvoked?.Invoke(invokedEvent);
        if (_eventsSubscribes.TryGetValue(eventType, out List<Action<BaseEvent>> callbacks))
        {
            for (int i = callbacks.Count - 1; i >= 0; i--)
                callbacks[i](invokedEvent);
        }
    }

    public T CreateCommonEvent<T>()
        where T : BaseEvent => DataProvider.GetData<CommonEventData>().Create<T>();

    public static T CreateEvent<T>()
        where T : BaseEvent => DataProvider.GetData<CommonEventData>().Create<T>();

    public static bool TryGetEvents<T>(out List<T> eventList)
        where T : BaseEvent => DataProvider.GetData<CommonEventData>().TryGet(out eventList);

    public static bool TryGetEvents(string eventName, out List<IEvent> eventList) =>
        DataProvider.GetData<CommonEventData>().TryGet(eventName, out eventList);

    public G CreateEvent<T, G>()
        where T : CommonEventData
        where G : BaseEvent => DataProvider.GetData<T>().Create<G>();

    public Action SubscribeOnEvent<T>(Action<T> callback)
        where T : BaseEvent
    {
        Type type = typeof(T);
        if (!_eventsSubscribes.ContainsKey(type))
            _eventsSubscribes[type] = new List<Action<BaseEvent>>();
        Action<BaseEvent> callbackAction = e => callback((T)e);
        _eventsSubscribes[type].Add(callbackAction);
        return () => _eventsSubscribes[type].Remove(callbackAction);
    }

    public void ApplyEvents() => DataProvider.GetData<CommonEventData>().Apply();

    public void ClearEvents() => DataProvider.GetData<CommonEventData>().Clear();

    public GlobalEventsController() { }
}
