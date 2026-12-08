// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B1C")]
public class BoltActionReloadAfterFireHandsOperation
    : BaseHandsOperation<BoltActionReloadAfterFireCommandMessage, BoltActionReloadAfterFireHandsOperation.OperationCallbacks>
{
    [Token(Token = "0x2002B1D")]
    public struct OperationCallbacks : IHandsOperationResult
    {
        [Token(Token = "0x400EF48")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Task ShellEject__BackingField;

        [Token(Token = "0x400EF49")]
        [FieldOffset(Offset = "0x8")]
        [CompilerGenerated]
        private Task Complete__BackingField;

        [Token(Token = "0x1700292A")]
        public Task ShellEject
        {
            [Token(Token = "0x6010E8A")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E8A token=0x6010E8A RVA=0x9B4CF0");
            }
            [Token(Token = "0x6010E8B")]
            [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E8B token=0x6010E8B RVA=0xAB4690"); }
        }

        [Token(Token = "0x1700292B")]
        public Task Complete
        {
            [Token(Token = "0x6010E8C")]
            [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20", Slot = "4")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E8C token=0x6010E8C RVA=0x911A20");
            }
            [Token(Token = "0x6010E8D")]
            [Address(RVA = "0x911A30", Offset = "0x910430", VA = "0x180911A30")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E8D token=0x6010E8D RVA=0x911A30"); }
        }
    }

    [Token(Token = "0x2002B1E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass2_0
    {
        [Token(Token = "0x400EF4A")]
        [FieldOffset(Offset = "0x10")]
        public SafeTaskCompleteSource shellEject;

        [Token(Token = "0x400EF4B")]
        [FieldOffset(Offset = "0x18")]
        public BoltActionReloadAfterFireHandsOperation _003C_003E4__this;

        [Token(Token = "0x400EF4C")]
        [FieldOffset(Offset = "0x20")]
        public SafeTaskCompleteSource complete;

        [Token(Token = "0x6010E8E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E8E token=0x6010E8E RVA=0x6C2000");
        }

        [Token(Token = "0x6010E8F")]
        [Address(RVA = "0xFE1E10", Offset = "0xFE0810", VA = "0x180FE1E10")]
        internal void _003CStart_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E8F token=0x6010E8F RVA=0xFE1E10");
        }

        [Token(Token = "0x6010E90")]
        [Address(RVA = "0xFE1E70", Offset = "0xFE0870", VA = "0x180FE1E70")]
        internal void _003CStart_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E90 token=0x6010E90 RVA=0xFE1E70");
        }
    }

    [Token(Token = "0x6010E86")]
    [Address(RVA = "0xFE16D0", Offset = "0xFE00D0", VA = "0x180FE16D0")]
    public static BoltActionReloadAfterFireHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E86 token=0x6010E86 RVA=0xFE16D0");
    }

    [Token(Token = "0x6010E87")]
    [Address(RVA = "0xFE17B0", Offset = "0xFE01B0", VA = "0x180FE17B0", Slot = "12")]
    public override OperationCallbacks Start(BoltActionReloadAfterFireCommandMessage input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E87 token=0x6010E87 RVA=0xFE17B0");
    }

    [Token(Token = "0x6010E88")]
    [Address(RVA = "0xFE1CE0", Offset = "0xFE06E0", VA = "0x180FE1CE0", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E88 token=0x6010E88 RVA=0xFE1CE0");
    }

    [Token(Token = "0x6010E89")]
    [Address(RVA = "0xFE1D60", Offset = "0xFE0760", VA = "0x180FE1D60")]
    public BoltActionReloadAfterFireHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E89 token=0x6010E89 RVA=0xFE1D60");
    }
}
