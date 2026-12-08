// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x2000EE7")]
public class FloatingObjectManager : ComponentSystem<FloatingObject, FloatingObjectManager>
{
    [Token(Token = "0x17000FAD")]
    protected override bool HasUpdate
    {
        [Token(Token = "0x600656C")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600656C nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17000FAE")]
    protected override bool HasLateUpdate
    {
        [Token(Token = "0x600656D")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x0600656D nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x600656E")]
    [Address(RVA = "0x1C02710", Offset = "0x1C01110", VA = "0x181C02710", Slot = "12")]
    protected override void UpdateComponent(FloatingObject component)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600656E token=0x600656E RVA=0x1C02710");
    }

    [Token(Token = "0x600656F")]
    [Address(RVA = "0x2091380", Offset = "0x208FD80", VA = "0x182091380", Slot = "13")]
    protected override void LateUpdateComponent(FloatingObject component)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600656F token=0x600656F RVA=0x2091380");
    }

    [Token(Token = "0x6006570")]
    [Address(RVA = "0x20913C0", Offset = "0x208FDC0", VA = "0x1820913C0")]
    public FloatingObjectManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006570 token=0x6006570 RVA=0x20913C0");
    }
}
