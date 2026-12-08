// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x20033D3")]
public sealed class BackendQuestStatusConditionData : BackendDialogNodeConditionData
{
    [Token(Token = "0x40109DB")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private string QuestId__BackingField;

    [Token(Token = "0x40109DC")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private IReadOnlyList<EQuestStatus> Status__BackingField;

    [Token(Token = "0x1700331F")]
    [JsonProperty("questId")]
    public string QuestId
    {
        [Token(Token = "0x6013A79")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013A79 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.QuestId__BackingField;
        }
        [Token(Token = "0x6013A7A")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A7A token=0x6013A7A RVA=0x7246B0"); }
    }

    [Token(Token = "0x17003320")]
    [JsonProperty("status")]
    public IReadOnlyList<EQuestStatus> Status
    {
        [Token(Token = "0x6013A7B")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013A7B nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Status__BackingField;
        }
        [Token(Token = "0x6013A7C")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A7C token=0x6013A7C RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17003321")]
    public override EConditionType Type
    {
        [Token(Token = "0x6013A7D")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A7D token=0x6013A7D RVA=0xB5B000"); }
    }

    [Token(Token = "0x6013A7E")]
    [Address(RVA = "0x1283C50", Offset = "0x1282650", VA = "0x181283C50", Slot = "5")]
    public override DialogCondition ToDialogCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A7E token=0x6013A7E RVA=0x1283C50");
    }

    [Token(Token = "0x6013A7F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BackendQuestStatusConditionData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A7F token=0x6013A7F RVA=0x6C2000");
    }
}
