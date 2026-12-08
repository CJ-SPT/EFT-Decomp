// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B49")]
public class MalfunctionHandsOperation : BaseHandsOperation<MalfunctionCommandMessage, MalfunctionHandsOperation.OperationCallbacks>
{
    [Token(Token = "0x2002B4A")]
    public struct OperationCallbacks : IHandsOperationResult
    {
        [Token(Token = "0x400EF88")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Task Complete__BackingField;

        [Token(Token = "0x400EF89")]
        [FieldOffset(Offset = "0x8")]
        [CompilerGenerated]
        private Task ShellEject__BackingField;

        [Token(Token = "0x400EF8A")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Task RemoveAmmo__BackingField;

        [Token(Token = "0x1700294A")]
        public Task Complete
        {
            [Token(Token = "0x6010F41")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0", Slot = "4")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F41 token=0x6010F41 RVA=0x9B4CF0");
            }
            [Token(Token = "0x6010F42")]
            [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F42 token=0x6010F42 RVA=0xAB4690"); }
        }

        [Token(Token = "0x1700294B")]
        public Task ShellEject
        {
            [Token(Token = "0x6010F43")]
            [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F43 token=0x6010F43 RVA=0x911A20");
            }
            [Token(Token = "0x6010F44")]
            [Address(RVA = "0x911A30", Offset = "0x910430", VA = "0x180911A30")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F44 token=0x6010F44 RVA=0x911A30"); }
        }

        [Token(Token = "0x1700294C")]
        public Task RemoveAmmo
        {
            [Token(Token = "0x6010F45")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F45 token=0x6010F45 RVA=0x747140");
            }
            [Token(Token = "0x6010F46")]
            [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F46 token=0x6010F46 RVA=0x700780"); }
        }
    }

    [Token(Token = "0x2002B4B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass2_0
    {
        [Token(Token = "0x400EF8B")]
        [FieldOffset(Offset = "0x10")]
        public SafeTaskCompleteSource onShellEject;

        [Token(Token = "0x400EF8C")]
        [FieldOffset(Offset = "0x18")]
        public MalfunctionHandsOperation _003C_003E4__this;

        [Token(Token = "0x400EF8D")]
        [FieldOffset(Offset = "0x20")]
        public MalfunctionCommandMessage input;

        [Token(Token = "0x400EF8E")]
        [FieldOffset(Offset = "0x28")]
        public SafeTaskCompleteSource removeAmmo;

        [Token(Token = "0x400EF8F")]
        [FieldOffset(Offset = "0x30")]
        public SafeTaskCompleteSource onComplete;

        [Token(Token = "0x6010F47")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F47 token=0x6010F47 RVA=0x6C2000");
        }

        [Token(Token = "0x6010F48")]
        [Address(RVA = "0xFE1E10", Offset = "0xFE0810", VA = "0x180FE1E10")]
        internal void _003CStart_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F48 token=0x6010F48 RVA=0xFE1E10");
        }

        [Token(Token = "0x6010F49")]
        [Address(RVA = "0xFEA400", Offset = "0xFE8E00", VA = "0x180FEA400")]
        internal void _003CStart_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F49 token=0x6010F49 RVA=0xFEA400");
        }

        [Token(Token = "0x6010F4A")]
        [Address(RVA = "0xFEA4C0", Offset = "0xFE8EC0", VA = "0x180FEA4C0")]
        internal void _003CStart_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F4A token=0x6010F4A RVA=0xFEA4C0");
        }
    }

    [Token(Token = "0x6010F3D")]
    [Address(RVA = "0xFE9970", Offset = "0xFE8370", VA = "0x180FE9970")]
    public static MalfunctionHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F3D token=0x6010F3D RVA=0xFE9970");
    }

    [Token(Token = "0x6010F3E")]
    [Address(RVA = "0xFE9A50", Offset = "0xFE8450", VA = "0x180FE9A50", Slot = "12")]
    public override OperationCallbacks Start(MalfunctionCommandMessage input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F3E token=0x6010F3E RVA=0xFE9A50");
    }

    [Token(Token = "0x6010F3F")]
    [Address(RVA = "0xFEA2A0", Offset = "0xFE8CA0", VA = "0x180FEA2A0", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F3F token=0x6010F3F RVA=0xFEA2A0");
    }

    [Token(Token = "0x6010F40")]
    [Address(RVA = "0xFEA350", Offset = "0xFE8D50", VA = "0x180FEA350")]
    public MalfunctionHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F40 token=0x6010F40 RVA=0xFEA350");
    }
}
