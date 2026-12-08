// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace Diz.Jobs;

[Token(Token = "0x2000015")]
public class JobYield
{
    [Token(Token = "0x2000016")]
    public struct Token : IDisposable
    {
        [Token(Token = "0x4000044")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private JobYield _jobYield;

        [Token(Token = "0x600006D")]
        [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
        public Token(JobYield jobYield)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006D token=0x600006D RVA=0xAB4690");
        }

        [Token(Token = "0x600006E")]
        [Address(RVA = "0x2811110", Offset = "0x280FB10", VA = "0x182811110", Slot = "4")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006E token=0x600006E RVA=0x2811110");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000017")]
    [CompilerGenerated]
    private struct _003CYield_003Ed__26 : IAsyncStateMachine
    {
        [Token(Token = "0x4000045")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000046")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4000047")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public JobYield _003C_003E4__this;

        [Token(Token = "0x4000048")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string jobStageName;

        [Token(Token = "0x4000049")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private object _003C_003Eu__1;

        [Token(Token = "0x600006F")]
        [Address(RVA = "0x2811180", Offset = "0x280FB80", VA = "0x182811180", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006F token=0x600006F RVA=0x2811180");
        }

        [Token(Token = "0x6000070")]
        [Address(RVA = "0x2811510", Offset = "0x280FF10", VA = "0x182811510", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000070 token=0x6000070 RVA=0x2811510");
        }
    }

    [Token(Token = "0x400003C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private YieldDelegate _yieldDelegate;

    [Token(Token = "0x400003D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private EJobPriority Priority__BackingField;

    [Token(Token = "0x400003E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private bool IsInProgress__BackingField;

    [Token(Token = "0x400003F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D")]
    [CompilerGenerated]
    private bool IsCanceled__BackingField;

    [Token(Token = "0x4000040")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private string Name__BackingField;

    [Token(Token = "0x4000041")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private string CurrentStageName__BackingField;

    [Token(Token = "0x4000042")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private bool _cancelOnce;

    [Token(Token = "0x4000043")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private Stack<Action> _cancelActions;

    [Token(Token = "0x17000014")]
    public EJobPriority Priority
    {
        [Token(Token = "0x6000057")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000057 token=0x6000057 RVA=0x78F5F0"); }
        [Token(Token = "0x6000058")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000058 token=0x6000058 RVA=0x7D6760"); }
    }

    [Token(Token = "0x17000015")]
    public bool IsInProgress
    {
        [Token(Token = "0x6000059")]
        [Address(RVA = "0x804E80", Offset = "0x803880", VA = "0x180804E80")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000059 token=0x6000059 RVA=0x804E80"); }
        [Token(Token = "0x600005A")]
        [Address(RVA = "0x804E90", Offset = "0x803890", VA = "0x180804E90")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005A token=0x600005A RVA=0x804E90"); }
    }

    [Token(Token = "0x17000016")]
    public bool IsCanceled
    {
        [Token(Token = "0x600005B")]
        [Address(RVA = "0xC1C430", Offset = "0xC1AE30", VA = "0x180C1C430")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005B token=0x600005B RVA=0xC1C430"); }
        [Token(Token = "0x600005C")]
        [Address(RVA = "0xC1C440", Offset = "0xC1AE40", VA = "0x180C1C440")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005C token=0x600005C RVA=0xC1C440"); }
    }

    [Token(Token = "0x17000017")]
    public string Name
    {
        [Token(Token = "0x600005D")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005D token=0x600005D RVA=0x710A10"); }
        [Token(Token = "0x600005E")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005E token=0x600005E RVA=0x710A20"); }
    }

    [Token(Token = "0x17000018")]
    public string CurrentStageName
    {
        [Token(Token = "0x600005F")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005F token=0x600005F RVA=0x7246A0"); }
        [Token(Token = "0x6000060")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000060 token=0x6000060 RVA=0x7246B0"); }
    }

    [Token(Token = "0x6000061")]
    [Address(RVA = "0x28108C0", Offset = "0x280F2C0", VA = "0x1828108C0")]
    public JobYield([Optional] string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000061 token=0x6000061 RVA=0x28108C0");
    }

    [Token(Token = "0x6000062")]
    [Address(RVA = "0x28109E0", Offset = "0x280F3E0", VA = "0x1828109E0")]
    public JobYield WithPriority(EJobPriority priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000062 token=0x6000062 RVA=0x28109E0");
    }

    [Token(Token = "0x6000063")]
    [Address(RVA = "0x2810AF0", Offset = "0x280F4F0", VA = "0x182810AF0")]
    [AsyncStateMachine(typeof(_003CYield_003Ed__26))]
    public Task Yield([Optional] string jobStageName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000063 token=0x6000063 RVA=0x2810AF0");
    }

    [Token(Token = "0x6000064")]
    [Address(RVA = "0x2810CF0", Offset = "0x280F6F0", VA = "0x182810CF0")]
    public Token Begin()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000064 token=0x6000064 RVA=0x2810CF0");
    }

    [Token(Token = "0x6000065")]
    [Address(RVA = "0x2810E10", Offset = "0x280F810", VA = "0x182810E10")]
    public void End()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000065 token=0x6000065 RVA=0x2810E10");
    }

    [Token(Token = "0x6000066")]
    [Address(RVA = "0x2810E70", Offset = "0x280F870", VA = "0x182810E70")]
    public bool ForceFinish()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000066 token=0x6000066 RVA=0x2810E70");
    }

    [Token(Token = "0x6000067")]
    [Address(RVA = "0x2810ED0", Offset = "0x280F8D0", VA = "0x182810ED0")]
    public void Cancel(bool once = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000067 token=0x6000067 RVA=0x2810ED0");
    }

    [Token(Token = "0x6000068")]
    [Address(RVA = "0x2810EE0", Offset = "0x280F8E0", VA = "0x182810EE0")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000068 token=0x6000068 RVA=0x2810EE0");
    }

    [Token(Token = "0x6000069")]
    [Address(RVA = "0x2810F50", Offset = "0x280F950", VA = "0x182810F50")]
    private void TryToCancel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000069 token=0x6000069 RVA=0x2810F50");
    }

    [Token(Token = "0x600006A")]
    [Address(RVA = "0x2810FC0", Offset = "0x280F9C0", VA = "0x182810FC0")]
    public void AddCancelAction(Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006A token=0x600006A RVA=0x2810FC0");
    }

    [Token(Token = "0x600006B")]
    [Address(RVA = "0x2811020", Offset = "0x280FA20", VA = "0x182811020")]
    private void ExecuteCancelActions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006B token=0x600006B RVA=0x2811020");
    }

    [Token(Token = "0x600006C")]
    [Address(RVA = "0x28110B0", Offset = "0x280FAB0", VA = "0x1828110B0")]
    private void ClearCancelActions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006C token=0x600006C RVA=0x28110B0");
    }
}
