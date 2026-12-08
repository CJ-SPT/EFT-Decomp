// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.GlobalEvents;
using Il2CppDummyDll;

namespace EFT.Passcodes;

[Token(Token = "0x2003268")]
public sealed class ClientNetworkPasscodeController : ClientPasscodeController
{
    [Token(Token = "0x2003269")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass5_0
    {
        [Token(Token = "0x401052D")]
        [FieldOffset(Offset = "0x10")]
        public Action unsubAttempt;

        [Token(Token = "0x401052E")]
        [FieldOffset(Offset = "0x18")]
        public Action unsubHints;

        [Token(Token = "0x6013217")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass5_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013217 token=0x6013217 RVA=0x6C2000");
        }

        [Token(Token = "0x6013218")]
        [Address(RVA = "0x1216FA0", Offset = "0x12159A0", VA = "0x181216FA0")]
        internal void _003C_002Ector_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013218 token=0x6013218 RVA=0x1216FA0");
        }
    }

    [Token(Token = "0x4010528")]
    [FieldOffset(Offset = "0x30")]
    private readonly Action _unsubscribe;

    [Token(Token = "0x4010529")]
    [FieldOffset(Offset = "0x38")]
    private int _nextRequestId;

    [Token(Token = "0x401052A")]
    [FieldOffset(Offset = "0x40")]
    private string _pendingPasscodeId;

    [Token(Token = "0x401052B")]
    [FieldOffset(Offset = "0x48")]
    private bool _awaitingResponse;

    [Token(Token = "0x401052C")]
    [FieldOffset(Offset = "0x49")]
    private bool _isInit;

    [Token(Token = "0x6013210")]
    [Address(RVA = "0x12163A0", Offset = "0x1214DA0", VA = "0x1812163A0")]
    public ClientNetworkPasscodeController(PasscodeLocationSettings passcodeLocationSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013210 token=0x6013210 RVA=0x12163A0");
    }

    [Token(Token = "0x6013211")]
    [Address(RVA = "0x1216670", Offset = "0x1215070", VA = "0x181216670", Slot = "6")]
    protected override bool HandleSubmitPasscode(Player player, PasscodeTerminal terminal, string passcode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013211 token=0x6013211 RVA=0x1216670");
    }

    [Token(Token = "0x6013212")]
    [Address(RVA = "0x1216860", Offset = "0x1215260", VA = "0x181216860")]
    private void OnPasscodeAttemptResult(PasscodeAttemptResultEvent resultEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013212 token=0x6013212 RVA=0x1216860");
    }

    [Token(Token = "0x6013213")]
    [Address(RVA = "0x1216A40", Offset = "0x1215440", VA = "0x181216A40")]
    private void PlayObserverTerminalSounds(string passcodeId, bool successful, int terminalNetId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013213 token=0x6013213 RVA=0x1216A40");
    }

    [Token(Token = "0x6013214")]
    [Address(RVA = "0x1216C40", Offset = "0x1215640", VA = "0x181216C40")]
    private void OnPasscodeInitSync(PasscodeInitSyncEvent initSyncEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013214 token=0x6013214 RVA=0x1216C40");
    }

    [Token(Token = "0x6013215")]
    [Address(RVA = "0x1216E80", Offset = "0x1215880", VA = "0x181216E80")]
    private static bool IsTargetPlayer(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013215 token=0x6013215 RVA=0x1216E80");
    }

    [Token(Token = "0x6013216")]
    [Address(RVA = "0xCA0860", Offset = "0xC9F260", VA = "0x180CA0860", Slot = "5")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013216 token=0x6013216 RVA=0xCA0860");
    }
}
