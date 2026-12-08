// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x20041A5")]
public sealed class TaskConditionCounter
{
    [Token(Token = "0x40154D2")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<TaskConditionCounter> m_OnValueChanged;

    [Token(Token = "0x40154D3")]
    [FieldOffset(Offset = "0x18")]
    public readonly MongoID Id;

    [Token(Token = "0x40154D4")]
    [FieldOffset(Offset = "0x30")]
    public readonly string Type;

    [Token(Token = "0x40154D5")]
    [FieldOffset(Offset = "0x38")]
    private readonly string _sourceId;

    [Token(Token = "0x40154D6")]
    [FieldOffset(Offset = "0x40")]
    private int _value;

    [Token(Token = "0x40154D7")]
    [FieldOffset(Offset = "0x48")]
    public Condition Template;

    [Token(Token = "0x40154D8")]
    [FieldOffset(Offset = "0x50")]
    public IConditional Conditional;

    [Token(Token = "0x17003E75")]
    public int Value
    {
        [Token(Token = "0x6019026")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        get
        {
            // Reimplemented token=0x06019026 nativeRVA=0x759E00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._value;
        }
        [Token(Token = "0x6019027")]
        [Address(RVA = "0x19D7BE0", Offset = "0x19D65E0", VA = "0x1819D7BE0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019027 token=0x6019027 RVA=0x19D7BE0"); }
    }

    [Token(Token = "0x17003E76")]
    public string SourceId
    {
        [Token(Token = "0x601902A")]
        [Address(RVA = "0x19D7FD0", Offset = "0x19D69D0", VA = "0x1819D7FD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601902A token=0x601902A RVA=0x19D7FD0"); }
    }

    [Token(Token = "0x14000518")]
    public event Action<TaskConditionCounter> OnValueChanged
    {
        [Token(Token = "0x6019024")]
        [Address(RVA = "0x19D79C0", Offset = "0x19D63C0", VA = "0x1819D79C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019024 token=0x6019024 RVA=0x19D79C0"); }
        [Token(Token = "0x6019025")]
        [Address(RVA = "0x19D7AD0", Offset = "0x19D64D0", VA = "0x1819D7AD0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019025 token=0x6019025 RVA=0x19D7AD0"); }
    }

    [Token(Token = "0x6019028")]
    [Address(RVA = "0x19D7C10", Offset = "0x19D6610", VA = "0x1819D7C10")]
    public TaskConditionCounter(TaskConditionCounterDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019028 token=0x6019028 RVA=0x19D7C10");
    }

    [Token(Token = "0x6019029")]
    [Address(RVA = "0x19D7D80", Offset = "0x19D6780", VA = "0x1819D7D80")]
    public TaskConditionCounter(IConditional source, Condition template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019029 token=0x6019029 RVA=0x19D7D80");
    }

    [Token(Token = "0x601902B")]
    [Address(RVA = "0x19D8020", Offset = "0x19D6A20", VA = "0x1819D8020", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601902B token=0x601902B RVA=0x19D8020");
    }

    [Token(Token = "0x601902C")]
    [Address(RVA = "0x19D8100", Offset = "0x19D6B00", VA = "0x1819D8100")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601902C token=0x601902C RVA=0x19D8100");
    }
}
