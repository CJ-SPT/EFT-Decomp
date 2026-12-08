// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B70")]
public class UnderbarrelReloadHandsOperation
    : BaseHandsOperation<UnderbarrelReloadCommandMessage, UnderbarrelReloadHandsOperation.OperationCallbacks>
{
    [Token(Token = "0x2002B71")]
    public struct OperationCallbacks : IHandsOperationResult
    {
        [Token(Token = "0x400EFEB")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Task ShellEject__BackingField;

        [Token(Token = "0x400EFEC")]
        [FieldOffset(Offset = "0x8")]
        [CompilerGenerated]
        private Task MagShow__BackingField;

        [Token(Token = "0x400EFED")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Task AddAmmoInChamber__BackingField;

        [Token(Token = "0x400EFEE")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private Task Complete__BackingField;

        [Token(Token = "0x1700296A")]
        public Task ShellEject
        {
            [Token(Token = "0x6010FF7")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FF7 token=0x6010FF7 RVA=0x9B4CF0");
            }
            [Token(Token = "0x6010FF8")]
            [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FF8 token=0x6010FF8 RVA=0xAB4690"); }
        }

        [Token(Token = "0x1700296B")]
        public Task MagShow
        {
            [Token(Token = "0x6010FF9")]
            [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FF9 token=0x6010FF9 RVA=0x911A20");
            }
            [Token(Token = "0x6010FFA")]
            [Address(RVA = "0x911A30", Offset = "0x910430", VA = "0x180911A30")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FFA token=0x6010FFA RVA=0x911A30"); }
        }

        [Token(Token = "0x1700296C")]
        public Task AddAmmoInChamber
        {
            [Token(Token = "0x6010FFB")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FFB token=0x6010FFB RVA=0x747140");
            }
            [Token(Token = "0x6010FFC")]
            [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FFC token=0x6010FFC RVA=0x700780"); }
        }

        [Token(Token = "0x1700296D")]
        public Task Complete
        {
            [Token(Token = "0x6010FFD")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FFD token=0x6010FFD RVA=0x765DD0");
            }
            [Token(Token = "0x6010FFE")]
            [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FFE token=0x6010FFE RVA=0x759C30"); }
        }
    }

    [Token(Token = "0x2002B72")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass5_0
    {
        [Token(Token = "0x400EFEF")]
        [FieldOffset(Offset = "0x10")]
        public SafeTaskCompleteSource magShow;

        [Token(Token = "0x400EFF0")]
        [FieldOffset(Offset = "0x18")]
        public UnderbarrelReloadHandsOperation _003C_003E4__this;

        [Token(Token = "0x400EFF1")]
        [FieldOffset(Offset = "0x20")]
        public SafeTaskCompleteSource addAmmoInChamber;

        [Token(Token = "0x6010FFF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass5_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FFF token=0x6010FFF RVA=0x6C2000");
        }

        [Token(Token = "0x6011000")]
        [Address(RVA = "0xFE1E10", Offset = "0xFE0810", VA = "0x180FE1E10")]
        internal void _003CStart_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011000 token=0x6011000 RVA=0xFE1E10");
        }

        [Token(Token = "0x6011001")]
        [Address(RVA = "0xFF58A0", Offset = "0xFF42A0", VA = "0x180FF58A0")]
        internal void _003CStart_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011001 token=0x6011001 RVA=0xFF58A0");
        }
    }

    [Token(Token = "0x400EFEA")]
    [FieldOffset(Offset = "0x20")]
    private bool _hasShellInWeapon;

    [Token(Token = "0x17002969")]
    public override bool CanFastForward
    {
        [Token(Token = "0x6010FF3")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "11")]
        get
        {
            // Reimplemented token=0x06010FF3 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6010FF2")]
    [Address(RVA = "0xFF4E20", Offset = "0xFF3820", VA = "0x180FF4E20")]
    public static UnderbarrelReloadHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FF2 token=0x6010FF2 RVA=0xFF4E20");
    }

    [Token(Token = "0x6010FF4")]
    [Address(RVA = "0xFF4F00", Offset = "0xFF3900", VA = "0x180FF4F00", Slot = "12")]
    public override OperationCallbacks Start(UnderbarrelReloadCommandMessage input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FF4 token=0x6010FF4 RVA=0xFF4F00");
    }

    [Token(Token = "0x6010FF5")]
    [Address(RVA = "0xFF5740", Offset = "0xFF4140", VA = "0x180FF5740", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FF5 token=0x6010FF5 RVA=0xFF5740");
    }

    [Token(Token = "0x6010FF6")]
    [Address(RVA = "0xFF57F0", Offset = "0xFF41F0", VA = "0x180FF57F0")]
    public UnderbarrelReloadHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FF6 token=0x6010FF6 RVA=0xFF57F0");
    }
}
