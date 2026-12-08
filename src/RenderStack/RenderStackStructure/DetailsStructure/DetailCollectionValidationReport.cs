// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002D0")]
internal sealed class DetailCollectionValidationReport
{
    [Token(Token = "0x400129D")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<string> _errors;

    [Token(Token = "0x400129E")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly int PrototypeCount__BackingField;

    [Token(Token = "0x400129F")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private int DrawCount__BackingField;

    [Token(Token = "0x17000751")]
    public int PrototypeCount
    {
        [Token(Token = "0x60012DD")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060012DD nativeRVA=0x78F5F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.PrototypeCount__BackingField;
        }
    }

    [Token(Token = "0x17000752")]
    public int DrawCount
    {
        [Token(Token = "0x60012DE")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060012DE nativeRVA=0x7DDD20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.DrawCount__BackingField;
        }
        [Token(Token = "0x60012DF")]
        [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060012DF nativeRVA=0x7DDD30.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.DrawCount__BackingField = value;
        }
    }

    [Token(Token = "0x17000753")]
    public int DrawBudget
    {
        [Token(Token = "0x60012E0")]
        [Address(RVA = "0xF1B600", Offset = "0xF1A000", VA = "0x180F1B600")]
        get
        {
            // Reimplemented token=0x060012E0 nativeRVA=0xF1B600.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return 32;
        }
    }

    [Token(Token = "0x17000754")]
    public IReadOnlyList<string> Errors
    {
        [Token(Token = "0x60012E1")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012E1 token=0x60012E1 RVA=0x747140"); }
    }

    [Token(Token = "0x17000755")]
    public bool HasErrors
    {
        [Token(Token = "0x60012E2")]
        [Address(RVA = "0x4B7CA90", Offset = "0x4B7B490", VA = "0x184B7CA90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012E2 token=0x60012E2 RVA=0x4B7CA90"); }
    }

    [Token(Token = "0x17000756")]
    public string ErrorText
    {
        [Token(Token = "0x60012E3")]
        [Address(RVA = "0x4B7CAE0", Offset = "0x4B7B4E0", VA = "0x184B7CAE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012E3 token=0x60012E3 RVA=0x4B7CAE0"); }
    }

    [Token(Token = "0x60012DC")]
    [Address(RVA = "0x4B7C9C0", Offset = "0x4B7B3C0", VA = "0x184B7C9C0")]
    public DetailCollectionValidationReport(int prototypeCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012DC token=0x60012DC RVA=0x4B7C9C0");
    }

    [Token(Token = "0x60012E4")]
    [Address(RVA = "0x4B7CB30", Offset = "0x4B7B530", VA = "0x184B7CB30")]
    public void AddError(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012E4 token=0x60012E4 RVA=0x4B7CB30");
    }

    [Token(Token = "0x60012E5")]
    [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
    public void SetDrawCount(int drawCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012E5 token=0x60012E5 RVA=0x7DDD30");
    }
}
