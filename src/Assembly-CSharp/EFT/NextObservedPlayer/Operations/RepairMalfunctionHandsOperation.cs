// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B64")]
public class RepairMalfunctionHandsOperation
    : BaseHandsOperation<RepairMalfunctionCommandMessage, RepairMalfunctionHandsOperation.OperationCallbacks>
{
    [Token(Token = "0x2002B65")]
    public struct OperationCallbacks : IHandsOperationResult
    {
        [Token(Token = "0x400EFCE")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Task Complete__BackingField;

        [Token(Token = "0x400EFCF")]
        [FieldOffset(Offset = "0x8")]
        [CompilerGenerated]
        private Task RemoveAmmoFromChamber__BackingField;

        [Token(Token = "0x400EFD0")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Task AddAmmoInChamber__BackingField;

        [Token(Token = "0x400EFD1")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private Task MalfunctionOff__BackingField;

        [Token(Token = "0x400EFD2")]
        [FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private Task ShellEject__BackingField;

        [Token(Token = "0x17002962")]
        public Task Complete
        {
            [Token(Token = "0x6010FC3")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0", Slot = "4")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FC3 token=0x6010FC3 RVA=0x9B4CF0");
            }
            [Token(Token = "0x6010FC4")]
            [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FC4 token=0x6010FC4 RVA=0xAB4690"); }
        }

        [Token(Token = "0x17002963")]
        public Task RemoveAmmoFromChamber
        {
            [Token(Token = "0x6010FC5")]
            [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FC5 token=0x6010FC5 RVA=0x911A20");
            }
            [Token(Token = "0x6010FC6")]
            [Address(RVA = "0x911A30", Offset = "0x910430", VA = "0x180911A30")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FC6 token=0x6010FC6 RVA=0x911A30"); }
        }

        [Token(Token = "0x17002964")]
        public Task AddAmmoInChamber
        {
            [Token(Token = "0x6010FC7")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FC7 token=0x6010FC7 RVA=0x747140");
            }
            [Token(Token = "0x6010FC8")]
            [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FC8 token=0x6010FC8 RVA=0x700780"); }
        }

        [Token(Token = "0x17002965")]
        public Task MalfunctionOff
        {
            [Token(Token = "0x6010FC9")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FC9 token=0x6010FC9 RVA=0x765DD0");
            }
            [Token(Token = "0x6010FCA")]
            [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FCA token=0x6010FCA RVA=0x759C30"); }
        }

        [Token(Token = "0x17002966")]
        public Task ShellEject
        {
            [Token(Token = "0x6010FCB")]
            [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FCB token=0x6010FCB RVA=0x710A10");
            }
            [Token(Token = "0x6010FCC")]
            [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FCC token=0x6010FCC RVA=0x710A20"); }
        }
    }

    [Token(Token = "0x2002B66")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass2_0
    {
        [Token(Token = "0x400EFD3")]
        [FieldOffset(Offset = "0x10")]
        public SafeTaskCompleteSource removeAmmoFromChamber;

        [Token(Token = "0x400EFD4")]
        [FieldOffset(Offset = "0x18")]
        public SafeTaskCompleteSource addAmmoInChamber;

        [Token(Token = "0x400EFD5")]
        [FieldOffset(Offset = "0x20")]
        public RepairMalfunctionCommandMessage input;

        [Token(Token = "0x400EFD6")]
        [FieldOffset(Offset = "0x28")]
        public RepairMalfunctionHandsOperation _003C_003E4__this;

        [Token(Token = "0x400EFD7")]
        [FieldOffset(Offset = "0x30")]
        public SafeTaskCompleteSource shellEject;

        [Token(Token = "0x400EFD8")]
        [FieldOffset(Offset = "0x38")]
        public SafeTaskCompleteSource malfunctionOff;

        [Token(Token = "0x6010FCD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FCD token=0x6010FCD RVA=0x6C2000");
        }

        [Token(Token = "0x6010FCE")]
        [Address(RVA = "0xFE1E10", Offset = "0xFE0810", VA = "0x180FE1E10")]
        internal void _003CStart_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FCE token=0x6010FCE RVA=0xFE1E10");
        }

        [Token(Token = "0x6010FCF")]
        [Address(RVA = "0xFF2B90", Offset = "0xFF1590", VA = "0x180FF2B90")]
        internal void _003CStart_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FCF token=0x6010FCF RVA=0xFF2B90");
        }

        [Token(Token = "0x6010FD0")]
        [Address(RVA = "0xFF2C60", Offset = "0xFF1660", VA = "0x180FF2C60")]
        internal void _003CStart_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FD0 token=0x6010FD0 RVA=0xFF2C60");
        }

        [Token(Token = "0x6010FD1")]
        [Address(RVA = "0xFF2CC0", Offset = "0xFF16C0", VA = "0x180FF2CC0")]
        internal void _003CStart_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FD1 token=0x6010FD1 RVA=0xFF2CC0");
        }
    }

    [Token(Token = "0x6010FBF")]
    [Address(RVA = "0xFF1BE0", Offset = "0xFF05E0", VA = "0x180FF1BE0")]
    public static RepairMalfunctionHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FBF token=0x6010FBF RVA=0xFF1BE0");
    }

    [Token(Token = "0x6010FC0")]
    [Address(RVA = "0xFF1CC0", Offset = "0xFF06C0", VA = "0x180FF1CC0", Slot = "12")]
    public override OperationCallbacks Start(RepairMalfunctionCommandMessage input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FC0 token=0x6010FC0 RVA=0xFF1CC0");
    }

    [Token(Token = "0x6010FC1")]
    [Address(RVA = "0xFF27D0", Offset = "0xFF11D0", VA = "0x180FF27D0", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FC1 token=0x6010FC1 RVA=0xFF27D0");
    }

    [Token(Token = "0x6010FC2")]
    [Address(RVA = "0xFF28A0", Offset = "0xFF12A0", VA = "0x180FF28A0")]
    public RepairMalfunctionHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FC2 token=0x6010FC2 RVA=0xFF28A0");
    }
}
