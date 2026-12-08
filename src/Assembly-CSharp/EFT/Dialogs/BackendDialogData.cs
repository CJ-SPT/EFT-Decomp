// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x20033CC")]
[JsonObject(MemberSerialization.OptIn)]
public sealed class BackendDialogData
{
    [Token(Token = "0x40109C1")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("id")]
    public readonly MongoID Id;

    [Token(Token = "0x40109C2")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("traderId")]
    public readonly MongoID TraderID;

    [Token(Token = "0x40109C3")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("name")]
    public readonly string Name;

    [Token(Token = "0x40109C4")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("nodes")]
    private readonly List<BackendDialogNodeData> _nodes;

    [Token(Token = "0x40109C5")]
    [FieldOffset(Offset = "0x50")]
    [JsonProperty("connections")]
    private readonly List<BackendNodeConnectionData> _connections;

    [Token(Token = "0x40109C6")]
    [FieldOffset(Offset = "0x58")]
    private readonly Dictionary<MongoID, BackendDialogNodeData> _nodesCache;

    [Token(Token = "0x40109C7")]
    [FieldOffset(Offset = "0x60")]
    private readonly List<BackendDialogNodeData> _splitters;

    [Token(Token = "0x40109C8")]
    [FieldOffset(Offset = "0x68")]
    private readonly List<BackendDialogNodeData> _lines;

    [Token(Token = "0x40109C9")]
    [FieldOffset(Offset = "0x70")]
    private readonly Dictionary<MongoID, List<MongoID>> _parents;

    [Token(Token = "0x40109CA")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private TraderDialogTemplate DialogTemplate__BackingField;

    [Token(Token = "0x1700330F")]
    public TraderDialogTemplate DialogTemplate
    {
        [Token(Token = "0x6013A47")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013A47 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DialogTemplate__BackingField;
        }
        [Token(Token = "0x6013A48")]
        [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A48 token=0x6013A48 RVA=0x722910"); }
    }

    [Token(Token = "0x17003310")]
    public IReadOnlyList<BackendDialogNodeData> Lines
    {
        [Token(Token = "0x6013A49")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A49 token=0x6013A49 RVA=0x722830"); }
    }

    [Token(Token = "0x6013A4A")]
    [Address(RVA = "0x127F270", Offset = "0x127DC70", VA = "0x18127F270")]
    [JsonConstructor]
    public BackendDialogData(
        [JsonProperty("id")] MongoID id,
        [JsonProperty("traderId")] MongoID traderID,
        [JsonProperty("name")] string name,
        [JsonProperty("nodes")] List<BackendDialogNodeData> nodes,
        [JsonProperty("connections")] List<BackendNodeConnectionData> connections
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A4A token=0x6013A4A RVA=0x127F270");
    }

    [Token(Token = "0x6013A4B")]
    [Address(RVA = "0x127F6B0", Offset = "0x127E0B0", VA = "0x18127F6B0")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A4B token=0x6013A4B RVA=0x127F6B0");
    }

    [Token(Token = "0x6013A4C")]
    [Address(RVA = "0x1280490", Offset = "0x127EE90", VA = "0x181280490")]
    private void Convert()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A4C token=0x6013A4C RVA=0x1280490");
    }

    [Token(Token = "0x6013A4D")]
    [Address(RVA = "0x12825A0", Offset = "0x1280FA0", VA = "0x1812825A0")]
    private MongoID[] GetSubTraders()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A4D token=0x6013A4D RVA=0x12825A0");
    }

    [Token(Token = "0x6013A4E")]
    [Address(RVA = "0x1282A70", Offset = "0x1281470", VA = "0x181282A70")]
    private Dictionary<string, Dictionary<string, string>> GenerateLocalizationDictionary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A4E token=0x6013A4E RVA=0x1282A70");
    }

    [Token(Token = "0x6013A4F")]
    [Address(RVA = "0x12833C0", Offset = "0x1281DC0", VA = "0x1812833C0")]
    private void AddMainSaveVariable(
        in Dictionary<MongoID, DialogSetVariableAction.SaveStateData> saveVariablesContainer,
        MongoID nodeId,
        int variableValue,
        DialogLineTemplate.ESaveStateType saveType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A4F token=0x6013A4F RVA=0x12833C0");
    }
}
