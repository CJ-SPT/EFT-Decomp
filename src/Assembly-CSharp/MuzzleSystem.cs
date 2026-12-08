// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000DDE")]
public class MuzzleSystem : ComponentSystem<MuzzleManager, MuzzleSystem>
{
    [Token(Token = "0x400548E")]
    [FieldOffset(Offset = "0x30")]
    private Camera _cam;

    [Token(Token = "0x17000E19")]
    protected override bool HasUpdate
    {
        [Token(Token = "0x6005E5B")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "6")]
        get
        {
            // Reimplemented token=0x06005E5B nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17000E1A")]
    protected override bool HasLateUpdate
    {
        [Token(Token = "0x6005E5C")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
        get
        {
            // Reimplemented token=0x06005E5C nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6005E5D")]
    [Address(RVA = "0x1FDB260", Offset = "0x1FD9C60", VA = "0x181FDB260", Slot = "12")]
    protected override void UpdateComponent(MuzzleManager component)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E5D token=0x6005E5D RVA=0x1FDB260");
    }

    [Token(Token = "0x6005E5E")]
    [Address(RVA = "0x1FDB340", Offset = "0x1FD9D40", VA = "0x181FDB340", Slot = "11")]
    protected override void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E5E token=0x6005E5E RVA=0x1FDB340");
    }

    [Token(Token = "0x6005E5F")]
    [Address(RVA = "0x1FDB520", Offset = "0x1FD9F20", VA = "0x181FDB520", Slot = "13")]
    protected override void LateUpdateComponent(MuzzleManager component)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E5F token=0x6005E5F RVA=0x1FDB520");
    }

    [Token(Token = "0x6005E60")]
    [Address(RVA = "0x1FDB8C0", Offset = "0x1FDA2C0", VA = "0x181FDB8C0")]
    public MuzzleSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E60 token=0x6005E60 RVA=0x1FDB8C0");
    }
}
