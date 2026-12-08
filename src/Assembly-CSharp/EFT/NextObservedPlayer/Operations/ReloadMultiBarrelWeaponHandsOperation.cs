// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B5C")]
public class ReloadMultiBarrelWeaponHandsOperation
    : BaseHandsOperation<ReloadMultiBarrelWeaponCommandMessage, ReloadMultiBarrelWeaponHandsOperation.OperationCallbacks>
{
    [Token(Token = "0x2002B5D")]
    public struct OperationCallbacks : IHandsOperationResult
    {
        [Token(Token = "0x400EFBA")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Task MagAppeared__BackingField;

        [Token(Token = "0x400EFBB")]
        [FieldOffset(Offset = "0x8")]
        [CompilerGenerated]
        private Task RemoveShells__BackingField;

        [Token(Token = "0x400EFBC")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Task Complete__BackingField;

        [Token(Token = "0x1700295A")]
        public Task MagAppeared
        {
            [Token(Token = "0x6010F9F")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F9F token=0x6010F9F RVA=0x9B4CF0");
            }
            [Token(Token = "0x6010FA0")]
            [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FA0 token=0x6010FA0 RVA=0xAB4690"); }
        }

        [Token(Token = "0x1700295B")]
        public Task RemoveShells
        {
            [Token(Token = "0x6010FA1")]
            [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FA1 token=0x6010FA1 RVA=0x911A20");
            }
            [Token(Token = "0x6010FA2")]
            [Address(RVA = "0x911A30", Offset = "0x910430", VA = "0x180911A30")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FA2 token=0x6010FA2 RVA=0x911A30"); }
        }

        [Token(Token = "0x1700295C")]
        public Task Complete
        {
            [Token(Token = "0x6010FA3")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FA3 token=0x6010FA3 RVA=0x747140");
            }
            [Token(Token = "0x6010FA4")]
            [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FA4 token=0x6010FA4 RVA=0x700780"); }
        }
    }

    [Token(Token = "0x2002B5E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass4_0
    {
        [Token(Token = "0x400EFBD")]
        [FieldOffset(Offset = "0x10")]
        public SafeTaskCompleteSource removeShells;

        [Token(Token = "0x400EFBE")]
        [FieldOffset(Offset = "0x18")]
        public SafeTaskCompleteSource magAppeared;

        [Token(Token = "0x400EFBF")]
        [FieldOffset(Offset = "0x20")]
        public ReloadMultiBarrelWeaponHandsOperation _003C_003E4__this;

        [Token(Token = "0x400EFC0")]
        [FieldOffset(Offset = "0x28")]
        public SafeTaskCompleteSource addAmmoInMag;

        [Token(Token = "0x6010FA5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FA5 token=0x6010FA5 RVA=0x6C2000");
        }

        [Token(Token = "0x6010FA6")]
        [Address(RVA = "0xFE1E10", Offset = "0xFE0810", VA = "0x180FE1E10")]
        internal void _003CStart_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FA6 token=0x6010FA6 RVA=0xFE1E10");
        }

        [Token(Token = "0x6010FA7")]
        [Address(RVA = "0xFF04E0", Offset = "0xFEEEE0", VA = "0x180FF04E0")]
        internal void _003CStart_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FA7 token=0x6010FA7 RVA=0xFF04E0");
        }

        [Token(Token = "0x6010FA8")]
        [Address(RVA = "0xFF0540", Offset = "0xFEEF40", VA = "0x180FF0540")]
        internal void _003CStart_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FA8 token=0x6010FA8 RVA=0xFF0540");
        }
    }

    [Token(Token = "0x400EFB8")]
    [FieldOffset(Offset = "0x20")]
    private int _shellsCountToUnload;

    [Token(Token = "0x400EFB9")]
    [FieldOffset(Offset = "0x24")]
    private int _ammoCountToLoad;

    [Token(Token = "0x6010F99")]
    [Address(RVA = "0xFEF5D0", Offset = "0xFEDFD0", VA = "0x180FEF5D0")]
    public static ReloadMultiBarrelWeaponHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F99 token=0x6010F99 RVA=0xFEF5D0");
    }

    [Token(Token = "0x6010F9A")]
    [Address(RVA = "0xFEF6B0", Offset = "0xFEE0B0", VA = "0x180FEF6B0", Slot = "12")]
    public override OperationCallbacks Start(ReloadMultiBarrelWeaponCommandMessage input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F9A token=0x6010F9A RVA=0xFEF6B0");
    }

    [Token(Token = "0x6010F9B")]
    [Address(RVA = "0xFF0140", Offset = "0xFEEB40", VA = "0x180FF0140", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F9B token=0x6010F9B RVA=0xFF0140");
    }

    [Token(Token = "0x6010F9C")]
    [Address(RVA = "0xFF01F0", Offset = "0xFEEBF0", VA = "0x180FF01F0")]
    private void SetChamberIndexForLoadAmmo(MongoID?[] ammoToLoad)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F9C token=0x6010F9C RVA=0xFF01F0");
    }

    [Token(Token = "0x6010F9D")]
    [Address(RVA = "0xFF0300", Offset = "0xFEED00", VA = "0x180FF0300")]
    private void SetShellsForUnloadShells(MongoID?[] shellsToUnload)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F9D token=0x6010F9D RVA=0xFF0300");
    }

    [Token(Token = "0x6010F9E")]
    [Address(RVA = "0xFF0430", Offset = "0xFEEE30", VA = "0x180FF0430")]
    public ReloadMultiBarrelWeaponHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F9E token=0x6010F9E RVA=0xFF0430");
    }
}
