// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B2B")]
public class DischargeAmmoFromUnderbarrelHandsOperation
    : BaseHandsOperation<DischargeAmmoFromUnderbarrelWeaponCommandMessage, DischargeAmmoFromUnderbarrelHandsOperation.OperationCallbacks>
{
    [Token(Token = "0x2002B2C")]
    public struct OperationCallbacks : IHandsOperationResult
    {
        [Token(Token = "0x400EF57")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Task Complete__BackingField;

        [Token(Token = "0x400EF58")]
        [FieldOffset(Offset = "0x8")]
        [CompilerGenerated]
        private Task MagHide__BackingField;

        [Token(Token = "0x17002933")]
        public Task Complete
        {
            [Token(Token = "0x6010EC3")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0", Slot = "4")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EC3 token=0x6010EC3 RVA=0x9B4CF0");
            }
            [Token(Token = "0x6010EC4")]
            [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EC4 token=0x6010EC4 RVA=0xAB4690"); }
        }

        [Token(Token = "0x17002934")]
        public Task MagHide
        {
            [Token(Token = "0x6010EC5")]
            [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EC5 token=0x6010EC5 RVA=0x911A20");
            }
            [Token(Token = "0x6010EC6")]
            [Address(RVA = "0x911A30", Offset = "0x910430", VA = "0x180911A30")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EC6 token=0x6010EC6 RVA=0x911A30"); }
        }
    }

    [Token(Token = "0x2002B2D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass2_0
    {
        [Token(Token = "0x400EF59")]
        [FieldOffset(Offset = "0x10")]
        public SafeTaskCompleteSource magHide;

        [Token(Token = "0x400EF5A")]
        [FieldOffset(Offset = "0x18")]
        public DischargeAmmoFromUnderbarrelHandsOperation _003C_003E4__this;

        [Token(Token = "0x6010EC7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EC7 token=0x6010EC7 RVA=0x6C2000");
        }

        [Token(Token = "0x6010EC8")]
        [Address(RVA = "0xFE4490", Offset = "0xFE2E90", VA = "0x180FE4490")]
        internal void _003CStart_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EC8 token=0x6010EC8 RVA=0xFE4490");
        }
    }

    [Token(Token = "0x6010EBF")]
    [Address(RVA = "0xFE3DF0", Offset = "0xFE27F0", VA = "0x180FE3DF0")]
    public static DischargeAmmoFromUnderbarrelHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EBF token=0x6010EBF RVA=0xFE3DF0");
    }

    [Token(Token = "0x6010EC0")]
    [Address(RVA = "0xFE3ED0", Offset = "0xFE28D0", VA = "0x180FE3ED0", Slot = "12")]
    public override OperationCallbacks Start(DischargeAmmoFromUnderbarrelWeaponCommandMessage input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EC0 token=0x6010EC0 RVA=0xFE3ED0");
    }

    [Token(Token = "0x6010EC1")]
    [Address(RVA = "0xFE4380", Offset = "0xFE2D80", VA = "0x180FE4380", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EC1 token=0x6010EC1 RVA=0xFE4380");
    }

    [Token(Token = "0x6010EC2")]
    [Address(RVA = "0xFE43E0", Offset = "0xFE2DE0", VA = "0x180FE43E0")]
    public DischargeAmmoFromUnderbarrelHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EC2 token=0x6010EC2 RVA=0xFE43E0");
    }
}
