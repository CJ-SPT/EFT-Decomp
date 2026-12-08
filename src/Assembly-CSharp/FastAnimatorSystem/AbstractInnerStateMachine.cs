// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace FastAnimatorSystem;

[Token(Token = "0x20013E8")]
public abstract class AbstractInnerStateMachine : AbstractStateMachine
{
    [Token(Token = "0x400792A")]
    [FieldOffset(Offset = "0x30")]
    internal readonly List<AbstractInnerStateMachine> _StatesMachines;

    [Token(Token = "0x400792B")]
    [FieldOffset(Offset = "0x38")]
    internal readonly List<AbstractAnimatorControllerState> _states;

    [Token(Token = "0x400792C")]
    [FieldOffset(Offset = "0x40")]
    private readonly int _defaultStateHash;

    [Token(Token = "0x170012F6")]
    public int StatesCount
    {
        [Token(Token = "0x600810C")]
        [Address(RVA = "0x2331BD0", Offset = "0x23305D0", VA = "0x182331BD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600810C token=0x600810C RVA=0x2331BD0"); }
    }

    [Token(Token = "0x170012F7")]
    public int StatesMachinesCount
    {
        [Token(Token = "0x600810E")]
        [Address(RVA = "0x2331CA0", Offset = "0x23306A0", VA = "0x182331CA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600810E token=0x600810E RVA=0x2331CA0"); }
    }

    [Token(Token = "0x170012F8")]
    public abstract AbstractStateMachine ParentStateMachine
    {
        [Token(Token = "0x6008110")]
        get;
    }

    [Token(Token = "0x170012F9")]
    public int DefaultStateHash
    {
        [Token(Token = "0x6008111")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        get
        {
            // Reimplemented token=0x06008111 nativeRVA=0x759E00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._defaultStateHash;
        }
    }

    [Token(Token = "0x600810A")]
    [Address(RVA = "0x2331860", Offset = "0x2330260", VA = "0x182331860")]
    protected AbstractInnerStateMachine(string name, int hash, int defaultStateHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600810A token=0x600810A RVA=0x2331860");
    }

    [Token(Token = "0x600810B")]
    [Address(RVA = "0x23319E0", Offset = "0x23303E0", VA = "0x1823319E0", Slot = "6")]
    public override void ResetCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600810B token=0x600810B RVA=0x23319E0");
    }

    [Token(Token = "0x600810D")]
    [Address(RVA = "0x2331C20", Offset = "0x2330620", VA = "0x182331C20")]
    public AbstractAnimatorControllerState GetState(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600810D token=0x600810D RVA=0x2331C20");
    }

    [Token(Token = "0x600810F")]
    [Address(RVA = "0x2331CF0", Offset = "0x23306F0", VA = "0x182331CF0")]
    public AbstractInnerStateMachine GetStateMachine(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600810F token=0x600810F RVA=0x2331CF0");
    }

    [Token(Token = "0x6008112")]
    [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
    public IEnumerable<AbstractInnerStateMachine> GetStateMachinesEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008112 token=0x6008112 RVA=0x78C440");
    }

    [Token(Token = "0x6008113")]
    [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
    public IEnumerable<AbstractAnimatorControllerState> GetStatesEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008113 token=0x6008113 RVA=0x72C150");
    }

    [Token(Token = "0x6008114")]
    [Address(RVA = "0x2331D70", Offset = "0x2330770", VA = "0x182331D70")]
    public AbstractAnimatorControllerState FindDefaultState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008114 token=0x6008114 RVA=0x2331D70");
    }

    [Token(Token = "0x6008115")]
    [Address(RVA = "0x2332070", Offset = "0x2330A70", VA = "0x182332070")]
    private AbstractAnimatorControllerState FindDefaultStateRec(AbstractInnerStateMachine stateMachine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008115 token=0x6008115 RVA=0x2332070");
    }

    [Token(Token = "0x6008116")]
    [Address(RVA = "0x23322C0", Offset = "0x2330CC0", VA = "0x1823322C0", Slot = "5")]
    protected override void Dispose(bool disposing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008116 token=0x6008116 RVA=0x23322C0");
    }
}
