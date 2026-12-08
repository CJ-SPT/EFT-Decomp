// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B3D")]
public class LoadAmmoToCamoraHandsOperation
    : BaseHandsOperation<LoadAmmoToCamoraCommandMessage, LoadAmmoToCamoraHandsOperation.OperationCallbacks>
{
    [Token(Token = "0x2002B3E")]
    public struct OperationCallbacks : IHandsOperationResult
    {
        [Token(Token = "0x400EF72")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Task Complete__BackingField;

        [Token(Token = "0x400EF73")]
        [FieldOffset(Offset = "0x8")]
        [CompilerGenerated]
        private Task AddAmmoInChamber__BackingField;

        [Token(Token = "0x400EF74")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Task AddAmmoInMag__BackingField;

        [Token(Token = "0x1700293F")]
        public Task Complete
        {
            [Token(Token = "0x6010F0A")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0", Slot = "4")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F0A token=0x6010F0A RVA=0x9B4CF0");
            }
            [Token(Token = "0x6010F0B")]
            [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F0B token=0x6010F0B RVA=0xAB4690"); }
        }

        [Token(Token = "0x17002940")]
        public Task AddAmmoInChamber
        {
            [Token(Token = "0x6010F0C")]
            [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F0C token=0x6010F0C RVA=0x911A20");
            }
            [Token(Token = "0x6010F0D")]
            [Address(RVA = "0x911A30", Offset = "0x910430", VA = "0x180911A30")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F0D token=0x6010F0D RVA=0x911A30"); }
        }

        [Token(Token = "0x17002941")]
        public Task AddAmmoInMag
        {
            [Token(Token = "0x6010F0E")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F0E token=0x6010F0E RVA=0x747140");
            }
            [Token(Token = "0x6010F0F")]
            [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F0F token=0x6010F0F RVA=0x700780"); }
        }
    }

    [Token(Token = "0x2002B3F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass3_0
    {
        [Token(Token = "0x400EF75")]
        [FieldOffset(Offset = "0x10")]
        public SafeTaskCompleteSource addAmmoInChamber;

        [Token(Token = "0x400EF76")]
        [FieldOffset(Offset = "0x18")]
        public LoadAmmoToCamoraHandsOperation _003C_003E4__this;

        [Token(Token = "0x400EF77")]
        [FieldOffset(Offset = "0x20")]
        public SafeTaskCompleteSource addAmmoInMag;

        [Token(Token = "0x6010F10")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass3_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F10 token=0x6010F10 RVA=0x6C2000");
        }

        [Token(Token = "0x6010F11")]
        [Address(RVA = "0xFE1E10", Offset = "0xFE0810", VA = "0x180FE1E10")]
        internal void _003CStart_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F11 token=0x6010F11 RVA=0xFE1E10");
        }

        [Token(Token = "0x6010F12")]
        [Address(RVA = "0xFE7D60", Offset = "0xFE6760", VA = "0x180FE7D60")]
        internal void _003CStart_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F12 token=0x6010F12 RVA=0xFE7D60");
        }
    }

    [Token(Token = "0x400EF71")]
    private const int DEFAULT_CAMORA_WITH_SHELL_INDEX = -1;

    [Token(Token = "0x6010F06")]
    [Address(RVA = "0xFE7480", Offset = "0xFE5E80", VA = "0x180FE7480")]
    public static LoadAmmoToCamoraHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F06 token=0x6010F06 RVA=0xFE7480");
    }

    [Token(Token = "0x6010F07")]
    [Address(RVA = "0xFE7560", Offset = "0xFE5F60", VA = "0x180FE7560", Slot = "12")]
    public override OperationCallbacks Start(LoadAmmoToCamoraCommandMessage input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F07 token=0x6010F07 RVA=0xFE7560");
    }

    [Token(Token = "0x6010F08")]
    [Address(RVA = "0xFE7C50", Offset = "0xFE6650", VA = "0x180FE7C50", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F08 token=0x6010F08 RVA=0xFE7C50");
    }

    [Token(Token = "0x6010F09")]
    [Address(RVA = "0xFE7CB0", Offset = "0xFE66B0", VA = "0x180FE7CB0")]
    public LoadAmmoToCamoraHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F09 token=0x6010F09 RVA=0xFE7CB0");
    }
}
