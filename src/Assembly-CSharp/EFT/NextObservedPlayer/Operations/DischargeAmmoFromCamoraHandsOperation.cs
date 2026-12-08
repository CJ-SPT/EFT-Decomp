// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B25")]
public class DischargeAmmoFromCamoraHandsOperation
    : BaseHandsOperation<DischargeAmmoFromCamoraCommandMessage, DischargeAmmoFromCamoraHandsOperation.OperationCallbacks>
{
    [Token(Token = "0x2002B26")]
    public struct OperationCallbacks : IHandsOperationResult
    {
        [Token(Token = "0x400EF4E")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Task Complete__BackingField;

        [Token(Token = "0x400EF4F")]
        [FieldOffset(Offset = "0x8")]
        [CompilerGenerated]
        private Task MagShow__BackingField;

        [Token(Token = "0x1700292F")]
        public Task Complete
        {
            [Token(Token = "0x6010EAF")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0", Slot = "4")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EAF token=0x6010EAF RVA=0x9B4CF0");
            }
            [Token(Token = "0x6010EB0")]
            [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EB0 token=0x6010EB0 RVA=0xAB4690"); }
        }

        [Token(Token = "0x17002930")]
        public Task MagShow
        {
            [Token(Token = "0x6010EB1")]
            [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EB1 token=0x6010EB1 RVA=0x911A20");
            }
            [Token(Token = "0x6010EB2")]
            [Address(RVA = "0x911A30", Offset = "0x910430", VA = "0x180911A30")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EB2 token=0x6010EB2 RVA=0x911A30"); }
        }
    }

    [Token(Token = "0x2002B27")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass2_0
    {
        [Token(Token = "0x400EF50")]
        [FieldOffset(Offset = "0x10")]
        public DischargeAmmoFromCamoraHandsOperation _003C_003E4__this;

        [Token(Token = "0x400EF51")]
        [FieldOffset(Offset = "0x18")]
        public SafeTaskCompleteSource magShow;

        [Token(Token = "0x6010EB3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EB3 token=0x6010EB3 RVA=0x6C2000");
        }

        [Token(Token = "0x6010EB4")]
        [Address(RVA = "0xFE33F0", Offset = "0xFE1DF0", VA = "0x180FE33F0")]
        internal void _003CStart_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EB4 token=0x6010EB4 RVA=0xFE33F0");
        }
    }

    [Token(Token = "0x6010EAB")]
    [Address(RVA = "0xFE2D70", Offset = "0xFE1770", VA = "0x180FE2D70")]
    public static DischargeAmmoFromCamoraHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EAB token=0x6010EAB RVA=0xFE2D70");
    }

    [Token(Token = "0x6010EAC")]
    [Address(RVA = "0xFE2E50", Offset = "0xFE1850", VA = "0x180FE2E50", Slot = "12")]
    public override OperationCallbacks Start(DischargeAmmoFromCamoraCommandMessage input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EAC token=0x6010EAC RVA=0xFE2E50");
    }

    [Token(Token = "0x6010EAD")]
    [Address(RVA = "0xFE32E0", Offset = "0xFE1CE0", VA = "0x180FE32E0", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EAD token=0x6010EAD RVA=0xFE32E0");
    }

    [Token(Token = "0x6010EAE")]
    [Address(RVA = "0xFE3340", Offset = "0xFE1D40", VA = "0x180FE3340")]
    public DischargeAmmoFromCamoraHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EAE token=0x6010EAE RVA=0xFE3340");
    }
}
