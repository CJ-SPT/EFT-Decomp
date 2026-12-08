// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B53")]
public sealed class RechamberHandsOperation : BaseHandsOperation<RechamberCommandMessage, RechamberHandsOperation.OperationCallbacks>
{
    [Token(Token = "0x2002B54")]
    public struct OperationCallbacks : IHandsOperationResult
    {
        [Token(Token = "0x400EF9C")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Task ShellEject__BackingField;

        [Token(Token = "0x400EF9D")]
        [FieldOffset(Offset = "0x8")]
        [CompilerGenerated]
        private Task DellAmmo__BackingField;

        [Token(Token = "0x400EF9E")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Task AddAmmo__BackingField;

        [Token(Token = "0x400EF9F")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private Task Complete__BackingField;

        [Token(Token = "0x17002951")]
        public Task ShellEject
        {
            [Token(Token = "0x6010F6E")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F6E token=0x6010F6E RVA=0x9B4CF0");
            }
            [Token(Token = "0x6010F6F")]
            [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F6F token=0x6010F6F RVA=0xAB4690"); }
        }

        [Token(Token = "0x17002952")]
        public Task DellAmmo
        {
            [Token(Token = "0x6010F70")]
            [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F70 token=0x6010F70 RVA=0x911A20");
            }
            [Token(Token = "0x6010F71")]
            [Address(RVA = "0x911A30", Offset = "0x910430", VA = "0x180911A30")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F71 token=0x6010F71 RVA=0x911A30"); }
        }

        [Token(Token = "0x17002953")]
        public Task AddAmmo
        {
            [Token(Token = "0x6010F72")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F72 token=0x6010F72 RVA=0x747140");
            }
            [Token(Token = "0x6010F73")]
            [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F73 token=0x6010F73 RVA=0x700780"); }
        }

        [Token(Token = "0x17002954")]
        public Task Complete
        {
            [Token(Token = "0x6010F74")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F74 token=0x6010F74 RVA=0x765DD0");
            }
            [Token(Token = "0x6010F75")]
            [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F75 token=0x6010F75 RVA=0x759C30"); }
        }
    }

    [Token(Token = "0x400EF95")]
    [FieldOffset(Offset = "0x20")]
    private bool _hasShellToUnload;

    [Token(Token = "0x400EF96")]
    [FieldOffset(Offset = "0x21")]
    private bool _hasAmmoToUnload;

    [Token(Token = "0x400EF97")]
    [FieldOffset(Offset = "0x22")]
    private bool _hasAmmoToLoad;

    [Token(Token = "0x400EF98")]
    [FieldOffset(Offset = "0x23")]
    private bool _inMisfireMalfunction;

    [Token(Token = "0x400EF99")]
    [FieldOffset(Offset = "0x28")]
    private readonly SafeTaskCompleteSource _shellEject;

    [Token(Token = "0x400EF9A")]
    [FieldOffset(Offset = "0x30")]
    private readonly SafeTaskCompleteSource _dellAmmo;

    [Token(Token = "0x400EF9B")]
    [FieldOffset(Offset = "0x38")]
    private readonly SafeTaskCompleteSource _addAmmo;

    [Token(Token = "0x6010F66")]
    [Address(RVA = "0xFEBCE0", Offset = "0xFEA6E0", VA = "0x180FEBCE0")]
    public static RechamberHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F66 token=0x6010F66 RVA=0xFEBCE0");
    }

    [Token(Token = "0x6010F67")]
    [Address(RVA = "0xFEBD30", Offset = "0xFEA730", VA = "0x180FEBD30", Slot = "12")]
    public override OperationCallbacks Start(RechamberCommandMessage input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F67 token=0x6010F67 RVA=0xFEBD30");
    }

    [Token(Token = "0x6010F68")]
    [Address(RVA = "0xFEC4E0", Offset = "0xFEAEE0", VA = "0x180FEC4E0")]
    private void CompleteOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F68 token=0x6010F68 RVA=0xFEC4E0");
    }

    [Token(Token = "0x6010F69")]
    [Address(RVA = "0xFEC600", Offset = "0xFEB000", VA = "0x180FEC600", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F69 token=0x6010F69 RVA=0xFEC600");
    }

    [Token(Token = "0x6010F6A")]
    [Address(RVA = "0xFEC860", Offset = "0xFEB260", VA = "0x180FEC860")]
    public RechamberHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F6A token=0x6010F6A RVA=0xFEC860");
    }

    [Token(Token = "0x6010F6B")]
    [Address(RVA = "0xFECAF0", Offset = "0xFEB4F0", VA = "0x180FECAF0")]
    [CompilerGenerated]
    private void _003CStart_003Eb__9_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F6B token=0x6010F6B RVA=0xFECAF0");
    }

    [Token(Token = "0x6010F6C")]
    [Address(RVA = "0xFECB70", Offset = "0xFEB570", VA = "0x180FECB70")]
    [CompilerGenerated]
    private void _003CStart_003Eb__9_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F6C token=0x6010F6C RVA=0xFECB70");
    }

    [Token(Token = "0x6010F6D")]
    [Address(RVA = "0xFECC10", Offset = "0xFEB610", VA = "0x180FECC10")]
    [CompilerGenerated]
    private void _003CStart_003Eb__9_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F6D token=0x6010F6D RVA=0xFECC10");
    }
}
