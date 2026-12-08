// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.NextObservedPlayer.Operations;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A62")]
public class DryShotFireHandsOperation : BaseHandsOperation<DryShotFirearmCommandMessage, DryShotFireHandsOperation.OperationCallbacks>
{
    [Token(Token = "0x2002A63")]
    public struct OperationCallbacks : IHandsOperationResult
    {
        [Token(Token = "0x400E975")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Task Complete__BackingField;

        [Token(Token = "0x400E976")]
        [FieldOffset(Offset = "0x8")]
        [CompilerGenerated]
        private Task Sound__BackingField;

        [Token(Token = "0x1700280A")]
        public Task Complete
        {
            [Token(Token = "0x60108A8")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0", Slot = "4")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108A8 token=0x60108A8 RVA=0x9B4CF0");
            }
            [Token(Token = "0x60108A9")]
            [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108A9 token=0x60108A9 RVA=0xAB4690"); }
        }

        [Token(Token = "0x1700280B")]
        public Task Sound
        {
            [Token(Token = "0x60108AA")]
            [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108AA token=0x60108AA RVA=0x911A20");
            }
            [Token(Token = "0x60108AB")]
            [Address(RVA = "0x911A30", Offset = "0x910430", VA = "0x180911A30")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108AB token=0x60108AB RVA=0x911A30"); }
        }
    }

    [Token(Token = "0x400E974")]
    [FieldOffset(Offset = "0x20")]
    private SafeTaskCompleteSource _sound;

    [Token(Token = "0x60108A3")]
    [Address(RVA = "0xF4D3A0", Offset = "0xF4BDA0", VA = "0x180F4D3A0")]
    public static DryShotFireHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108A3 token=0x60108A3 RVA=0xF4D3A0");
    }

    [Token(Token = "0x60108A4")]
    [Address(RVA = "0xF4D540", Offset = "0xF4BF40", VA = "0x180F4D540", Slot = "12")]
    public override OperationCallbacks Start(DryShotFirearmCommandMessage input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108A4 token=0x60108A4 RVA=0xF4D540");
    }

    [Token(Token = "0x60108A5")]
    [Address(RVA = "0xF4D8D0", Offset = "0xF4C2D0", VA = "0x180F4D8D0", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108A5 token=0x60108A5 RVA=0xF4D8D0");
    }

    [Token(Token = "0x60108A6")]
    [Address(RVA = "0xF4D930", Offset = "0xF4C330", VA = "0x180F4D930")]
    public DryShotFireHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108A6 token=0x60108A6 RVA=0xF4D930");
    }

    [Token(Token = "0x60108A7")]
    [Address(RVA = "0xF4DAA0", Offset = "0xF4C4A0", VA = "0x180F4DAA0")]
    [CompilerGenerated]
    private void _003CStart_003Eb__3_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108A7 token=0x60108A7 RVA=0xF4DAA0");
    }
}
