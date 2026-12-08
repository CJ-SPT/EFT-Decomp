// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace Diz.Jobs;

[Token(Token = "0x2000006")]
internal struct JobContinuation
{
    [Token(Token = "0x4000006")]
    [FieldOffset(Offset = "0x0")]
    public Action action;

    [Token(Token = "0x4000007")]
    [FieldOffset(Offset = "0x8")]
    public JobYield jobYield;

    [Token(Token = "0x4000008")]
    [FieldOffset(Offset = "0x10")]
    public string jobStageName;

    [Token(Token = "0x4000009")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool wasExecuted__BackingField;

    [Token(Token = "0x17000002")]
    public bool wasExecuted
    {
        [Token(Token = "0x600000B")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=0x8BBC40"); }
        [Token(Token = "0x600000C")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000C token=0x600000C RVA=0x9624D0"); }
    }

    [Token(Token = "0x600000D")]
    [Address(RVA = "0x280C760", Offset = "0x280B160", VA = "0x18280C760")]
    public JobContinuation(Action action, [CanBeNull] JobYield jobYield)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000D token=0x600000D RVA=0x280C760");
    }

    [Token(Token = "0x600000E")]
    [Address(RVA = "0x280C880", Offset = "0x280B280", VA = "0x18280C880")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000E token=0x600000E RVA=0x280C880");
    }
}
