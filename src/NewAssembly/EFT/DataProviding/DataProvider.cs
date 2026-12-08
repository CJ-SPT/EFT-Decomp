// Reconstructed from original NewAssembly metadata and native bodies.
// Evidence: evidence/data-provider-native.json and evidence/data-provider-recovery.json.

using System;
using System.Collections.Generic;
using System.Linq;
using BitPacking;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.DataProviding;

[Token(Token = "0x2000005")]
public sealed class DataProvider
{
    [Token(Token = "0x4000003")]
    [FieldOffset(Offset = "0x0")]
    private static DataProvider _instance;

    [Token(Token = "0x4000004")]
    [FieldOffset(Offset = "0x10")]
    private readonly TypesDictionary<IDataContainer> _permanentData;

    [Token(Token = "0x4000005")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<int, Type> _idToType;

    [Token(Token = "0x4000006")]
    [FieldOffset(Offset = "0x20")]
    private readonly Dictionary<Type, int> _typeToId;

    [Token(Token = "0x4000007")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<Type, EDataLifeTime> _typeToLifeTime;

    [Token(Token = "0x4000008")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<EDataLifeTime, List<IDataContainer>> _dataByLifeTime;

    [Token(Token = "0x4000009")]
    [FieldOffset(Offset = "0x38")]
    private readonly Dictionary<EDataLifeTime, List<ISyncDataContainer>> _syncDataContainers;

    [Token(Token = "0x400000A")]
    [FieldOffset(Offset = "0x40")]
    private int _packetId;

    [Token(Token = "0x17000002")]
    public static DataProvider Instance
    {
        [Token(Token = "0x600000D")]
        [Address(RVA = "0x4874B30", Offset = "0x4873530", VA = "0x184874B30")]
        get { return _instance ?? (_instance = new DataProvider()); }
    }

    [Token(Token = "0x17000003")]
    public Dictionary<Type, IDataContainer>.ValueCollection AllInitedData
    {
        [Token(Token = "0x600000E")]
        [Address(RVA = "0x4874BF0", Offset = "0x48735F0", VA = "0x184874BF0")]
        get { return _permanentData.Values; }
    }

    [Token(Token = "0x17000004")]
    public bool HasDataToTransfer
    {
        [Token(Token = "0x600000F")]
        [Address(RVA = "0x4874C60", Offset = "0x4873660", VA = "0x184874C60")]
        get
        {
            foreach (List<ISyncDataContainer> containers in _syncDataContainers.Values)
            foreach (ISyncDataContainer container in containers)
                if (container.IsUpdated)
                    return true;
            return false;
        }
    }

    [Token(Token = "0x6000010")]
    [Address(RVA = "0x4874FA0", Offset = "0x48739A0", VA = "0x184874FA0")]
    private DataProvider()
    {
        _permanentData = new TypesDictionary<IDataContainer>();
        _idToType = new Dictionary<int, Type>();
        _typeToId = new Dictionary<Type, int>();
        _typeToLifeTime = new Dictionary<Type, EDataLifeTime>();
        _dataByLifeTime = new Dictionary<EDataLifeTime, List<IDataContainer>>();
        _syncDataContainers = new Dictionary<EDataLifeTime, List<ISyncDataContainer>>();
        FillTypeIdDict();
    }

    [Token(Token = "0x6000011")]
    [Address(RVA = "0x48753E0", Offset = "0x4873DE0", VA = "0x1848753E0")]
    private void FillTypeIdDict()
    {
        _idToType.Clear();
        _typeToId.Clear();
        foreach (Type type in GetDataContainersTypes<ISyncDataContainer>())
        {
            int id = type.Name.GetHashCode();
            _idToType.Add(id, type);
            _typeToId.Add(type, id);
        }
    }

    [Token(Token = "0x6000012")]
    private List<Type> GetDataContainersTypes<T>()
        where T : IDataContainer
    {
        var result = new List<Type>();
        foreach (System.Reflection.Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        foreach (Type type in assembly.GetTypes())
            if (type.IsClass && !type.IsAbstract && type.GetInterfaces().Contains(typeof(T)))
                result.Add(type);
        return result;
    }

    [Token(Token = "0x6000013")]
    [Address(RVA = "0x48756A0", Offset = "0x48740A0", VA = "0x1848756A0")]
    public void Serialize(ref IBitWriterStream writerStream, bool isFullUpdate = false)
    {
        writerStream.Write(unchecked(++_packetId));
        foreach (IDataContainer data in _permanentData.Values)
        {
            if (data is ISyncDataContainer container && (container.IsUpdated || isFullUpdate))
            {
                writerStream.Write(true);
                Type type = container.GetType();
                writerStream.Write(_typeToId[type]);
                writerStream.Write(_typeToLifeTime[type]);
                container.Serialize(ref writerStream, isFullUpdate);
                container.IsUpdated = false;
            }
        }
        writerStream.Write(false);
    }

    [Token(Token = "0x6000014")]
    [Address(RVA = "0x4875AE0", Offset = "0x48744E0", VA = "0x184875AE0")]
    public void Deserialize(IBitReaderStream readerStream, [CanBeNull] int sourcePlayerRaidId)
    {
        _packetId = readerStream.ReadInt32();
        while (readerStream.ReadBool())
        {
            int id = readerStream.ReadInt32();
            if (!_idToType.TryGetValue(id, out Type type))
            {
                UnityEngine.Debug.LogError(string.Format("Failed to get type of event {0}", id));
                FillTypeIdDict();
                if (!_idToType.ContainsKey(id))
                    return;
                type = _idToType[id];
            }
            EDataLifeTime lifeTime = readerStream.ReadEnum<EDataLifeTime>();
            CreateData(type, lifeTime);
            ISyncDataContainer container = _permanentData.Get<ISyncDataContainer>(type);
            container?.Deserialize(ref readerStream, sourcePlayerRaidId);
        }
    }

    [Token(Token = "0x6000015")]
    public static bool TryGetData<T>(out T dataContainer)
        where T : class, IDataContainer
    {
        dataContainer = Instance._permanentData.Get<T>();
        return dataContainer != null;
    }

    [Token(Token = "0x6000016")]
    [Address(RVA = "0x4875E00", Offset = "0x4874800", VA = "0x184875E00")]
    public static bool TryGetData(Type containerType, out IDataContainer dataContainer)
    {
        dataContainer = Instance._permanentData.Get<IDataContainer>(containerType);
        return dataContainer != null;
    }

    [Token(Token = "0x6000017")]
    public static T GetData<T>()
        where T : IDataContainer
    {
        return Instance._permanentData.Get<T>();
    }

    [Token(Token = "0x6000018")]
    public static bool CreateData<T>(EDataLifeTime dataLifeTime)
    {
        return Instance.CreateData(typeof(T), dataLifeTime);
    }

    [Token(Token = "0x6000019")]
    [Address(RVA = "0x4875EC0", Offset = "0x48748C0", VA = "0x184875EC0")]
    private bool CreateData(Type type, EDataLifeTime dataLifeTime)
    {
        if (_permanentData.ContainsType(type))
            return false;
        IDataContainer container = (IDataContainer)Activator.CreateInstance(type, nonPublic: false);
        _permanentData.Add(type, container);
        _typeToLifeTime[type] = dataLifeTime;
        if (container is ISyncDataContainer syncContainer)
        {
            if (!_syncDataContainers.ContainsKey(dataLifeTime))
                _syncDataContainers.Add(dataLifeTime, new List<ISyncDataContainer>());
            _syncDataContainers[dataLifeTime].Add(syncContainer);
        }
        if (!_dataByLifeTime.ContainsKey(dataLifeTime))
            _dataByLifeTime.Add(dataLifeTime, new List<IDataContainer>());
        _dataByLifeTime[dataLifeTime].Add(container);
        return true;
    }

    [Token(Token = "0x600001A")]
    [Address(RVA = "0x48763F0", Offset = "0x4874DF0", VA = "0x1848763F0")]
    public void Dispose()
    {
        foreach (IDataContainer container in _permanentData.Values)
            (container as IDisposable)?.Dispose();
        if (_dataByLifeTime.ContainsKey(EDataLifeTime.Raid))
        {
            List<IDataContainer> containers = _dataByLifeTime[EDataLifeTime.Raid];
            for (int i = containers.Count - 1; i >= 0; i--)
                _permanentData.Remove(containers[i]);
            if (_syncDataContainers.ContainsKey(EDataLifeTime.Raid))
            {
                _syncDataContainers[EDataLifeTime.Raid].Clear();
                _syncDataContainers.Remove(EDataLifeTime.Raid);
            }
            _dataByLifeTime[EDataLifeTime.Raid].Clear();
            _dataByLifeTime.Remove(EDataLifeTime.Raid);
        }
    }
}
