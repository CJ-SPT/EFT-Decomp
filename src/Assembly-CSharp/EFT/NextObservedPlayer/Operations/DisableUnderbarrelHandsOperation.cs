// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B22")]
public class DisableUnderbarrelHandsOperation
    : BaseHandsOperation<HandsOperationEmptyInput, DisableUnderbarrelHandsOperation.OperationCallbacks>
{
    [Token(Token = "0x2002B23")]
    public struct OperationCallbacks : IHandsOperationResult
    {
        [Token(Token = "0x400EF4D")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Task Complete__BackingField;

        [Token(Token = "0x1700292D")]
        public Task Complete
        {
            [Token(Token = "0x6010EA3")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0", Slot = "4")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EA3 token=0x6010EA3 RVA=0x9B4CF0");
            }
            [Token(Token = "0x6010EA4")]
            [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EA4 token=0x6010EA4 RVA=0xAB4690"); }
        }
    }

    [Token(Token = "0x1700292C")]
    public override bool CanFastForward
    {
        [Token(Token = "0x6010E9F")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "11")]
        get
        {
            // Reimplemented token=0x06010E9F nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6010E9E")]
    [Address(RVA = "0xFE27C0", Offset = "0xFE11C0", VA = "0x180FE27C0")]
    public static DisableUnderbarrelHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E9E token=0x6010E9E RVA=0xFE27C0");
    }

    [Token(Token = "0x6010EA0")]
    [Address(RVA = "0xFE28A0", Offset = "0xFE12A0", VA = "0x180FE28A0", Slot = "12")]
    public override OperationCallbacks Start(HandsOperationEmptyInput input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EA0 token=0x6010EA0 RVA=0xFE28A0");
    }

    [Token(Token = "0x6010EA1")]
    [Address(RVA = "0xFE2AD0", Offset = "0xFE14D0", VA = "0x180FE2AD0", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EA1 token=0x6010EA1 RVA=0xFE2AD0");
    }

    [Token(Token = "0x6010EA2")]
    [Address(RVA = "0xFE2B30", Offset = "0xFE1530", VA = "0x180FE2B30")]
    public DisableUnderbarrelHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EA2 token=0x6010EA2 RVA=0xFE2B30");
    }
}
