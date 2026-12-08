// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B39")]
public class InsertMagazineHandsOperation
    : BaseHandsOperation<InsertMagazineCommandMessage, InsertMagazineHandsOperation.OperationCallbacks>
{
    [Token(Token = "0x2002B3A")]
    public struct OperationCallbacks : IHandsOperationResult
    {
        [Token(Token = "0x400EF6C")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Task Complete__BackingField;

        [Token(Token = "0x400EF6D")]
        [FieldOffset(Offset = "0x8")]
        [CompilerGenerated]
        private Task MagShow__BackingField;

        [Token(Token = "0x400EF6E")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Task MagIn__BackingField;

        [Token(Token = "0x1700293C")]
        public Task Complete
        {
            [Token(Token = "0x6010EF9")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0", Slot = "4")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EF9 token=0x6010EF9 RVA=0x9B4CF0");
            }
            [Token(Token = "0x6010EFA")]
            [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EFA token=0x6010EFA RVA=0xAB4690"); }
        }

        [Token(Token = "0x1700293D")]
        public Task MagShow
        {
            [Token(Token = "0x6010EFB")]
            [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EFB token=0x6010EFB RVA=0x911A20");
            }
            [Token(Token = "0x6010EFC")]
            [Address(RVA = "0x911A30", Offset = "0x910430", VA = "0x180911A30")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EFC token=0x6010EFC RVA=0x911A30"); }
        }

        [Token(Token = "0x1700293E")]
        public Task MagIn
        {
            [Token(Token = "0x6010EFD")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EFD token=0x6010EFD RVA=0x747140");
            }
            [Token(Token = "0x6010EFE")]
            [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EFE token=0x6010EFE RVA=0x700780"); }
        }
    }

    [Token(Token = "0x2002B3B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x400EF6F")]
        [FieldOffset(Offset = "0x10")]
        public InsertMagazineHandsOperation _003C_003E4__this;

        [Token(Token = "0x400EF70")]
        [FieldOffset(Offset = "0x18")]
        public InsertMagazineCommandMessage input;

        [Token(Token = "0x6010EFF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EFF token=0x6010EFF RVA=0x6C2000");
        }

        [Token(Token = "0x6010F00")]
        [Address(RVA = "0xFE70E0", Offset = "0xFE5AE0", VA = "0x180FE70E0")]
        internal void _003CStart_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F00 token=0x6010F00 RVA=0xFE70E0");
        }

        [Token(Token = "0x6010F01")]
        [Address(RVA = "0xFE7270", Offset = "0xFE5C70", VA = "0x180FE7270")]
        internal void _003CStart_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010F01 token=0x6010F01 RVA=0xFE7270");
        }
    }

    [Token(Token = "0x400EF67")]
    [FieldOffset(Offset = "0x20")]
    private SafeTaskCompleteSource _complete;

    [Token(Token = "0x400EF68")]
    [FieldOffset(Offset = "0x28")]
    private SafeTaskCompleteSource _magShow;

    [Token(Token = "0x400EF69")]
    [FieldOffset(Offset = "0x30")]
    private SafeTaskCompleteSource _magIn;

    [Token(Token = "0x400EF6A")]
    [FieldOffset(Offset = "0x38")]
    private int _ammoInChamberResult;

    [Token(Token = "0x400EF6B")]
    [FieldOffset(Offset = "0x3C")]
    private bool _inMisfireMalfunction;

    [Token(Token = "0x6010EF4")]
    [Address(RVA = "0xFE62F0", Offset = "0xFE4CF0", VA = "0x180FE62F0")]
    public static InsertMagazineHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EF4 token=0x6010EF4 RVA=0xFE62F0");
    }

    [Token(Token = "0x6010EF5")]
    [Address(RVA = "0xFE6340", Offset = "0xFE4D40", VA = "0x180FE6340", Slot = "12")]
    public override OperationCallbacks Start(InsertMagazineCommandMessage input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EF5 token=0x6010EF5 RVA=0xFE6340");
    }

    [Token(Token = "0x6010EF6")]
    [Address(RVA = "0xFE6C60", Offset = "0xFE5660", VA = "0x180FE6C60")]
    private void CompleteOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EF6 token=0x6010EF6 RVA=0xFE6C60");
    }

    [Token(Token = "0x6010EF7")]
    [Address(RVA = "0xFE6DB0", Offset = "0xFE57B0", VA = "0x180FE6DB0", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EF7 token=0x6010EF7 RVA=0xFE6DB0");
    }

    [Token(Token = "0x6010EF8")]
    [Address(RVA = "0xFE6E50", Offset = "0xFE5850", VA = "0x180FE6E50")]
    public InsertMagazineHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EF8 token=0x6010EF8 RVA=0xFE6E50");
    }
}
