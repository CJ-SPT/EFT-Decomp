// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B28")]
public class DischargeAmmoFromChamberHandsOperation
    : BaseHandsOperation<DischargeAmmoFromChamberCommandMessage, DischargeAmmoFromChamberHandsOperation.OperationCallbacks>
{
    [Token(Token = "0x2002B29")]
    public struct OperationCallbacks : IHandsOperationResult
    {
        [Token(Token = "0x400EF52")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Task Complete__BackingField;

        [Token(Token = "0x400EF53")]
        [FieldOffset(Offset = "0x8")]
        [CompilerGenerated]
        private Task MagHide__BackingField;

        [Token(Token = "0x17002931")]
        public Task Complete
        {
            [Token(Token = "0x6010EB9")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0", Slot = "4")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EB9 token=0x6010EB9 RVA=0x9B4CF0");
            }
            [Token(Token = "0x6010EBA")]
            [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EBA token=0x6010EBA RVA=0xAB4690"); }
        }

        [Token(Token = "0x17002932")]
        public Task MagHide
        {
            [Token(Token = "0x6010EBB")]
            [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EBB token=0x6010EBB RVA=0x911A20");
            }
            [Token(Token = "0x6010EBC")]
            [Address(RVA = "0x911A30", Offset = "0x910430", VA = "0x180911A30")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EBC token=0x6010EBC RVA=0x911A30"); }
        }
    }

    [Token(Token = "0x2002B2A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass2_0
    {
        [Token(Token = "0x400EF54")]
        [FieldOffset(Offset = "0x10")]
        public SafeTaskCompleteSource magHide;

        [Token(Token = "0x400EF55")]
        [FieldOffset(Offset = "0x18")]
        public DischargeAmmoFromChamberHandsOperation _003C_003E4__this;

        [Token(Token = "0x400EF56")]
        [FieldOffset(Offset = "0x20")]
        public DischargeAmmoFromChamberCommandMessage input;

        [Token(Token = "0x6010EBD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EBD token=0x6010EBD RVA=0x6C2000");
        }

        [Token(Token = "0x6010EBE")]
        [Address(RVA = "0xFE3C30", Offset = "0xFE2630", VA = "0x180FE3C30")]
        internal void _003CStart_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EBE token=0x6010EBE RVA=0xFE3C30");
        }
    }

    [Token(Token = "0x6010EB5")]
    [Address(RVA = "0xFE3530", Offset = "0xFE1F30", VA = "0x180FE3530")]
    public static DischargeAmmoFromChamberHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EB5 token=0x6010EB5 RVA=0xFE3530");
    }

    [Token(Token = "0x6010EB6")]
    [Address(RVA = "0xFE3610", Offset = "0xFE2010", VA = "0x180FE3610", Slot = "12")]
    public override OperationCallbacks Start(DischargeAmmoFromChamberCommandMessage input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EB6 token=0x6010EB6 RVA=0xFE3610");
    }

    [Token(Token = "0x6010EB7")]
    [Address(RVA = "0xFE3B20", Offset = "0xFE2520", VA = "0x180FE3B20", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EB7 token=0x6010EB7 RVA=0xFE3B20");
    }

    [Token(Token = "0x6010EB8")]
    [Address(RVA = "0xFE3B80", Offset = "0xFE2580", VA = "0x180FE3B80")]
    public DischargeAmmoFromChamberHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EB8 token=0x6010EB8 RVA=0xFE3B80");
    }
}
