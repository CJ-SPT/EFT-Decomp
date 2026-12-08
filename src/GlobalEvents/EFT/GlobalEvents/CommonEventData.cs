using System;
using System.Collections.Generic;
using System.Reflection;
using BitPacking;
using EFT.DataProviding;
using Newtonsoft.Json;

namespace EFT.GlobalEvents;

[Obfuscation(Exclude = true)]
public class CommonEventData : ISyncDataContainer, IDataContainer, IDisposable
{
    private const int POOL_SIZE = 20;
    public bool IsUpdated { get; set; }
    private readonly Dictionary<Type, List<IEvent>> _events = new();

    [JsonIgnore]
    private readonly Dictionary<Type, List<IEvent>> _eventsToApply = new();

    [JsonIgnore]
    private readonly Dictionary<Type, ObjectPool<IEvent>> _pools = new();

    [JsonIgnore]
    private readonly Dictionary<Type, int> _serializeSentEventMap = new();

    [JsonIgnore]
    private readonly Dictionary<int, Type> _deserializeSentEventMap = new();

    [JsonIgnore]
    private readonly Dictionary<string, Type> _nameEventMap = new();
    private int _nextEventID;

    private Type Outgoing => typeof(ISyncFromClientEvent);
    private Type Incoming => typeof(ISyncFromServerEvent);

    public CommonEventData()
    {
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            foreach (Type type in assembly.GetTypes())
            {
                if (typeof(IEvent).IsAssignableFrom(type) && type.IsClass && !type.IsAbstract)
                    Add(type);
            }
        }
    }

    private void Add<T>()
        where T : IEvent => Add(typeof(T));

    private void Add(Type type)
    {
        if (!_pools.ContainsKey(type))
            _pools.Add(type, new ObjectPool<IEvent>(POOL_SIZE, () => (IEvent)Activator.CreateInstance(type)));
        if (!_nameEventMap.ContainsKey(type.Name))
            _nameEventMap.Add(type.Name, type);
        if (type.IsInterface || type.IsValueType)
            return;
        int id = type.Name.GetHashCode();
        if (!_serializeSentEventMap.ContainsKey(type) && Outgoing.IsAssignableFrom(type))
            _serializeSentEventMap.Add(type, id);
        if (!_deserializeSentEventMap.ContainsKey(id) && Incoming.IsAssignableFrom(type))
            _deserializeSentEventMap.Add(id, type);
    }

    public T Create<T>()
        where T : BaseEvent
    {
        T result = (T)Create(typeof(T));
        result.ID = _nextEventID;
        _nextEventID = unchecked(_nextEventID + 1);
        return result;
    }

    private IEvent Create(Type type)
    {
        if (!_pools.ContainsKey(type))
            Add(type);
        return _pools[type].Withdraw();
    }

    public void Dispatch(Dictionary<string, object> eventData)
    {
        eventData.TryGetValue("Event", out object value);
        string eventName = Convert.ToString(value);
        if (!_nameEventMap.ContainsKey(eventName))
        {
            UnityEngine.Debug.LogError("Not found event from Json, key: " + eventName);
            return;
        }
        Type type = _nameEventMap[eventName];
        IEvent result = Create(type);
        result.ParseParams(eventData);
        Dispatch(type, result);
    }

    public void Dispatch<T>(T eventObject)
        where T : IEvent => Dispatch(typeof(T), eventObject);

    public void Dispatch(Type type, IEvent eventObject)
    {
        if (!_eventsToApply.ContainsKey(type))
            _eventsToApply.Add(type, new List<IEvent> { eventObject });
        else if (_eventsToApply[type] != null)
            _eventsToApply[type].Add(eventObject);
        else
            _eventsToApply[type] = new List<IEvent> { eventObject };
    }

    public bool TryGet<T>(out List<T> eventList)
        where T : IEvent => TryGet(typeof(T), out eventList);

    public bool TryGet(string eventName, out List<IEvent> eventList) => TryGet(_nameEventMap[eventName], out eventList);

    private bool TryGet<T>(Type type, out List<T> eventList)
    {
        if (!_events.TryGetValue(type, out List<IEvent> events) || events.Count == 0)
        {
            eventList = null;
            return false;
        }
        eventList = new List<T>(events.Count);
        foreach (IEvent item in events)
            eventList.Add((T)item);
        return true;
    }

    public void Apply()
    {
        foreach (KeyValuePair<Type, List<IEvent>> pair in _eventsToApply)
        {
            if (_serializeSentEventMap.ContainsKey(pair.Key) && pair.Value != null && pair.Value.Count > 0)
                IsUpdated = true;
            if (!_events.ContainsKey(pair.Key))
                _events.Add(pair.Key, new List<IEvent>(pair.Value));
            else
                _events[pair.Key].AddRange(pair.Value);
            pair.Value?.Clear();
        }
    }

    public void Clear()
    {
        foreach (KeyValuePair<Type, List<IEvent>> pair in _events)
        {
            foreach (IEvent item in pair.Value)
            {
                if (_pools.TryGetValue(pair.Key, out ObjectPool<IEvent> pool))
                    pool.Return(item);
            }
            pair.Value?.Clear();
        }
    }

    public void Serialize(ref IBitWriterStream writerStream, bool isFullUpdate = false)
    {
        var events = new List<ISyncEvent>();
        foreach (KeyValuePair<Type, List<IEvent>> pair in _events)
        {
            if (_serializeSentEventMap.ContainsKey(pair.Key) && pair.Value.Count > 0)
            {
                foreach (IEvent item in pair.Value)
                    events.Add(item as ISyncEvent);
            }
        }
        foreach (ISyncEvent item in events)
        {
            writerStream.Write(true);
            writerStream.Write(_serializeSentEventMap[item.GetType()]);
            item.Serialize(ref writerStream);
        }
        writerStream.Write(false);
    }

    public void Deserialize(ref IBitReaderStream readerStream, int sourcePlayerRaideId)
    {
        while (readerStream.ReadBool())
        {
            int id = readerStream.ReadInt32();
            if (_deserializeSentEventMap.ContainsKey(id))
            {
                Type type = _deserializeSentEventMap[id];
                ISyncEvent item = (ISyncEvent)Create(type);
                item.Deserialize(ref readerStream);
                if (item is ISyncFromClientEvent fromClient)
                    fromClient.OriginPlayerRaidId = sourcePlayerRaideId;
                if (item is BaseEvent baseEvent)
                    baseEvent.Invoke();
                else
                    Dispatch(type, item);
            }
        }
    }

    public void Dispose()
    {
        foreach (KeyValuePair<Type, List<IEvent>> pair in _events)
        {
            foreach (IEvent item in pair.Value)
                _pools[item.GetType()].Dispose();
            pair.Value?.Clear();
        }
        _events.Clear();
        foreach (ObjectPool<IEvent> pool in _pools.Values)
            pool.Dispose();
        _pools.Clear();
    }
}
