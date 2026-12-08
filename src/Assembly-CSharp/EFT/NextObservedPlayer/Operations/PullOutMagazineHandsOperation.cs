// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B4E")]
public class PullOutMagazineHandsOperation : BaseHandsOperation<PullOutMagCommandMessage, PullOutMagazineHandsOperation.OperationCallbacks>
{
    [Token(Token = "0x2002B4F")]
    public struct OperationCallbacks : IHandsOperationResult
    {
        [Token(Token = "0x400EF90")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Task Complete__BackingField;

        [Token(Token = "0x400EF91")]
        [FieldOffset(Offset = "0x8")]
        [CompilerGenerated]
        private Task MagHide__BackingField;

        [Token(Token = "0x400EF92")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Task MagOut__BackingField;

        [Token(Token = "0x1700294E")]
        public Task Complete
        {
            [Token(Token = "0x6010F59")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0", Slot = "4")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F59 token=0x6010F59 RVA=0x9B4CF0");
            }
            [Token(Token = "0x6010F5A")]
            [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F5A token=0x6010F5A RVA=0xAB4690"); }
        }

        [Token(Token = "0x1700294F")]
        public Task MagHide
        {
            [Token(Token = "0x6010F5B")]
            [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F5B token=0x6010F5B RVA=0x911A20");
            }
            [Token(Token = "0x6010F5C")]
            [Address(RVA = "0x911A30", Offset = "0x910430", VA = "0x180911A30")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F5C token=0x6010F5C RVA=0x911A30"); }
        }

        [Token(Token = "0x17002950")]
        public Task MagOut
        {
            [Token(Token = "0x6010F5D")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F5D token=0x6010F5D RVA=0x747140");
            }
            [Token(Token = "0x6010F5E")]
            [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F5E token=0x6010F5E RVA=0x700780"); }
        }
    }

    [Token(Token = "0x2002B50")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass2_0
    {
        [Token(Token = "0x400EF93")]
        [FieldOffset(Offset = "0x10")]
        public PullOutMagazineHandsOperation _003C_003E4__this;

        [Token(Token = "0x400EF94")]
        [FieldOffset(Offset = "0x18")]
        public PullOutMagCommandMessage input;

        [Token(Token = "0x6010F5F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F5F token=0x6010F5F RVA=0x6C2000");
        }

        [Token(Token = "0x6010F60")]
        [Address(RVA = "0xFEB680", Offset = "0xFEA080", VA = "0x180FEB680")]
        internal void _003CStart_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F60 token=0x6010F60 RVA=0xFEB680");
        }
    }

    [Token(Token = "0x6010F54")]
    [Address(RVA = "0xFEAB20", Offset = "0xFE9520", VA = "0x180FEAB20")]
    public static PullOutMagazineHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F54 token=0x6010F54 RVA=0xFEAB20");
    }

    [Token(Token = "0x6010F55")]
    [Address(RVA = "0xFEAC00", Offset = "0xFE9600", VA = "0x180FEAC00", Slot = "12")]
    public override OperationCallbacks Start(PullOutMagCommandMessage input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F55 token=0x6010F55 RVA=0xFEAC00");
    }

    [Token(Token = "0x6010F56")]
    [Address(RVA = "0xFEB410", Offset = "0xFE9E10", VA = "0x180FEB410", Slot = "14")]
    public override void Transition(Type toOperation, IHandOperation operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F56 token=0x6010F56 RVA=0xFEB410");
    }

    [Token(Token = "0x6010F57")]
    [Address(RVA = "0xFEB550", Offset = "0xFE9F50", VA = "0x180FEB550", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F57 token=0x6010F57 RVA=0xFEB550");
    }

    [Token(Token = "0x6010F58")]
    [Address(RVA = "0xFEB5D0", Offset = "0xFE9FD0", VA = "0x180FEB5D0")]
    public PullOutMagazineHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F58 token=0x6010F58 RVA=0xFEB5D0");
    }
}
