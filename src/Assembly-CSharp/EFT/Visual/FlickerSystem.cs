// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Visual;

[Token(Token = "0x20022F5")]
public class FlickerSystem : ComponentSystem<Flicker, FlickerSystem>
{
    [Token(Token = "0x17001FE1")]
    protected override bool HasUpdate
    {
        [Token(Token = "0x600DF89")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600DF89 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17001FE2")]
    protected override bool HasLateUpdate
    {
        [Token(Token = "0x600DF8A")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x0600DF8A nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x600DF8B")]
    [Address(RVA = "0xC61960", Offset = "0xC60360", VA = "0x180C61960", Slot = "12")]
    protected override void UpdateComponent(Flicker component)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF8B token=0x600DF8B RVA=0xC61960");
    }

    [Token(Token = "0x600DF8C")]
    [Address(RVA = "0xC61990", Offset = "0xC60390", VA = "0x180C61990", Slot = "13")]
    protected override void LateUpdateComponent(Flicker component)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF8C token=0x600DF8C RVA=0xC61990");
    }

    [Token(Token = "0x600DF8D")]
    [Address(RVA = "0xC619D0", Offset = "0xC603D0", VA = "0x180C619D0")]
    public FlickerSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF8D token=0x600DF8D RVA=0xC619D0");
    }
}
