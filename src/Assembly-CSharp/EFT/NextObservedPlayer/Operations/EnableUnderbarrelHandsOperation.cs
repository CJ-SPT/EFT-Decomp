// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B2E")]
public class EnableUnderbarrelHandsOperation
    : BaseHandsOperation<HandsOperationEmptyInput, EnableUnderbarrelHandsOperation.OperationCallbacks>
{
    [Token(Token = "0x2002B2F")]
    public struct OperationCallbacks : IHandsOperationResult
    {
        [Token(Token = "0x400EF5B")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Task Complete__BackingField;

        [Token(Token = "0x17002936")]
        public Task Complete
        {
            [Token(Token = "0x6010ECE")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0", Slot = "4")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010ECE token=0x6010ECE RVA=0x9B4CF0");
            }
            [Token(Token = "0x6010ECF")]
            [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010ECF token=0x6010ECF RVA=0xAB4690"); }
        }
    }

    [Token(Token = "0x17002935")]
    public override bool CanFastForward
    {
        [Token(Token = "0x6010ECA")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "11")]
        get
        {
            // Reimplemented token=0x06010ECA nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6010EC9")]
    [Address(RVA = "0xFE4630", Offset = "0xFE3030", VA = "0x180FE4630")]
    public static EnableUnderbarrelHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EC9 token=0x6010EC9 RVA=0xFE4630");
    }

    [Token(Token = "0x6010ECB")]
    [Address(RVA = "0xFE4710", Offset = "0xFE3110", VA = "0x180FE4710", Slot = "12")]
    public override OperationCallbacks Start(HandsOperationEmptyInput input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010ECB token=0x6010ECB RVA=0xFE4710");
    }

    [Token(Token = "0x6010ECC")]
    [Address(RVA = "0xFE4940", Offset = "0xFE3340", VA = "0x180FE4940", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010ECC token=0x6010ECC RVA=0xFE4940");
    }

    [Token(Token = "0x6010ECD")]
    [Address(RVA = "0xFE49A0", Offset = "0xFE33A0", VA = "0x180FE49A0")]
    public EnableUnderbarrelHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010ECD token=0x6010ECD RVA=0xFE49A0");
    }
}
