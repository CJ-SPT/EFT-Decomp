// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using BattlEye;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001E74")]
internal sealed class AnticheatValidationOperation : IBattlEyeClientRequestHandler
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E75")]
    [CompilerGenerated]
    private struct _003CRunValidation_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x400B280")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B281")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B282")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AnticheatValidationOperation _003C_003E4__this;

        [Token(Token = "0x400B283")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BEClient.LogDelegate logDelegate;

        [Token(Token = "0x400B284")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public BEClient.IsLogLevelEnabledDelegate isLogLevelEnabledDelegate;

        [Token(Token = "0x400B285")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private int _003CframesLeft_003E5__2;

        [Token(Token = "0x400B286")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C58D")]
        [Address(RVA = "0xA17E90", Offset = "0xA16890", VA = "0x180A17E90", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C58D token=0x600C58D RVA=0xA17E90");
        }

        [Token(Token = "0x600C58E")]
        [Address(RVA = "0xA18360", Offset = "0xA16D60", VA = "0x180A18360", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C58E token=0x600C58E RVA=0xA18360");
        }
    }

    [Token(Token = "0x400B27C")]
    private const int FRAMES_COUNT = 10;

    [Token(Token = "0x400B27D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private BEClient.ERestartReason? _restartReason;

    [Token(Token = "0x400B27E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool Succeed__BackingField;

    [Token(Token = "0x400B27F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private string Error__BackingField;

    [Token(Token = "0x17001CFE")]
    public bool Succeed
    {
        [Token(Token = "0x600C585")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C585 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Succeed__BackingField;
        }
        [Token(Token = "0x600C586")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600C586 nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Succeed__BackingField = value;
        }
    }

    [Token(Token = "0x17001CFF")]
    public string Error
    {
        [Token(Token = "0x600C587")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C587 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Error__BackingField;
        }
        [Token(Token = "0x600C588")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C588 token=0x600C588 RVA=0x710A20"); }
    }

    [Token(Token = "0x600C589")]
    [Address(RVA = "0xA17BC0", Offset = "0xA165C0", VA = "0x180A17BC0")]
    [AsyncStateMachine(typeof(_003CRunValidation_003Ed__10))]
    public Task RunValidation(BEClient.LogDelegate logDelegate, BEClient.IsLogLevelEnabledDelegate isLogLevelEnabledDelegate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C589 token=0x600C589 RVA=0xA17BC0");
    }

    [Token(Token = "0x600C58A")]
    [Address(RVA = "0xA17E30", Offset = "0xA16830", VA = "0x180A17E30", Slot = "4")]
    private void BattlEye_002EIBattlEyeClientRequestHandler_002EOnRequestRestart(BEClient.ERestartReason reason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C58A token=0x600C58A RVA=0xA17E30");
    }

    [Token(Token = "0x600C58B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    private void BattlEye_002EIBattlEyeClientRequestHandler_002EOnSendPacket(byte[] bePacket, int packetOffset, int packetLength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C58B token=0x600C58B RVA=0x6C2000");
    }

    [Token(Token = "0x600C58C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AnticheatValidationOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C58C token=0x600C58C RVA=0x6C2000");
    }
}
