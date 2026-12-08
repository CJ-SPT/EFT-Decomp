// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x20033DD")]
[JsonObject(MemberSerialization.OptIn)]
public sealed class BackendDialogNodeData
{
    [Token(Token = "0x20033DE")]
    [JsonConverter(typeof(EnumConverter<EBackendDialogNodeType>))]
    public enum EBackendDialogNodeType
    {
        [Token(Token = "0x4010A04")]
        [JsonEnumName("splitter")]
        Splitter,

        [Token(Token = "0x4010A05")]
        [JsonEnumName("npc")]
        Npc,

        [Token(Token = "0x4010A06")]
        [JsonEnumName("player")]
        Player,
    }

    [Token(Token = "0x20033DF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass21_0
    {
        [Token(Token = "0x4010A07")]
        [FieldOffset(Offset = "0x10")]
        public MongoID output;

        [Token(Token = "0x6013AB7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AB7 token=0x6013AB7 RVA=0x6C2000");
        }

        [Token(Token = "0x6013AB8")]
        [Address(RVA = "0x1284B90", Offset = "0x1283590", VA = "0x181284B90")]
        internal bool _003CInit_003Eb__0(BackendNodeConnectionData con)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AB8 token=0x6013AB8 RVA=0x1284B90");
        }
    }

    [Token(Token = "0x40109F5")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("id")]
    public readonly MongoID ID;

    [Token(Token = "0x40109F6")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("type")]
    public readonly EBackendDialogNodeType Type;

    [Token(Token = "0x40109F7")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("text")]
    public readonly string Text;

    [Token(Token = "0x40109F8")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("clientIcon")]
    public readonly DialogLineTemplate.EDialogLineIconType? IconType;

    [Token(Token = "0x40109F9")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("checkpointType")]
    public readonly DialogLineTemplate.ESaveStateType CheckpointType;

    [Token(Token = "0x40109FA")]
    [FieldOffset(Offset = "0x44")]
    [JsonProperty("random")]
    public readonly uint? Random;

    [Token(Token = "0x40109FB")]
    [FieldOffset(Offset = "0x4C")]
    [JsonProperty("randomGroupId")]
    public readonly int? RandomGroupId;

    [Token(Token = "0x40109FC")]
    [FieldOffset(Offset = "0x58")]
    [JsonProperty("conditionGroup")]
    public readonly BackendDialogNodeMainConditionData MainCondition;

    [Token(Token = "0x40109FD")]
    [FieldOffset(Offset = "0x60")]
    [JsonProperty("actions")]
    public readonly IReadOnlyList<DialogAction> Actions;

    [Token(Token = "0x40109FE")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private BackendCombinedAnimationData Playback__BackingField;

    [Token(Token = "0x40109FF")]
    [FieldOffset(Offset = "0x70")]
    public readonly bool IsSplitter;

    [Token(Token = "0x4010A00")]
    [FieldOffset(Offset = "0x78")]
    [JsonProperty("confirmationKey")]
    public readonly string ConfirmationKey;

    [Token(Token = "0x4010A01")]
    [FieldOffset(Offset = "0x80")]
    [JsonProperty("outputs")]
    private readonly MongoID[] _outputs;

    [Token(Token = "0x4010A02")]
    [FieldOffset(Offset = "0x88")]
    private readonly List<MongoID> _children;

    [Token(Token = "0x17003336")]
    [JsonProperty("playback")]
    public BackendCombinedAnimationData Playback
    {
        [Token(Token = "0x6013AB1")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013AB1 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Playback__BackingField;
        }
        [Token(Token = "0x6013AB2")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AB2 token=0x6013AB2 RVA=0x722840"); }
    }

    [Token(Token = "0x17003337")]
    public IEnumerable<MongoID> Children
    {
        [Token(Token = "0x6013AB3")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AB3 token=0x6013AB3 RVA=0x7229D0"); }
    }

    [Token(Token = "0x6013AB4")]
    [Address(RVA = "0x1284350", Offset = "0x1282D50", VA = "0x181284350")]
    [JsonConstructor]
    public BackendDialogNodeData(
        [JsonProperty("id")] MongoID id,
        [JsonProperty("type")] EBackendDialogNodeType type,
        [JsonProperty("outputs")] MongoID[] outputs,
        [JsonProperty("text")] string text,
        [JsonProperty("clientIcon")] string iconType,
        [JsonProperty("random")] uint? random,
        [JsonProperty("conditionGroup")] BackendDialogNodeMainConditionData mainCondition,
        [JsonProperty("actions")] IReadOnlyList<DialogAction> actions,
        [JsonProperty("checkpointType")] DialogLineTemplate.ESaveStateType checkpointType,
        [JsonProperty("playback")] BackendCombinedAnimationData playback,
        [JsonProperty("confirmationKey")] string confirmationKey
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AB4 token=0x6013AB4 RVA=0x1284350");
    }

    [Token(Token = "0x6013AB5")]
    [Address(RVA = "0x12848A0", Offset = "0x12832A0", VA = "0x1812848A0")]
    public void Init(IReadOnlyList<BackendNodeConnectionData> connections)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AB5 token=0x6013AB5 RVA=0x12848A0");
    }

    [Token(Token = "0x6013AB6")]
    [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
    public void SetAnimationData(BackendCombinedAnimationData animationData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AB6 token=0x6013AB6 RVA=0x722840");
    }
}
