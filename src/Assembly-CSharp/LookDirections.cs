// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20006C4")]
public class LookDirections : MonoBehaviour
{
    [Token(Token = "0x40028AD")]
    [FieldOffset(Offset = "0x20")]
    public bool UseLookSide;

    [Token(Token = "0x40028AE")]
    [FieldOffset(Offset = "0x24")]
    public Vector3 dir;

    [Token(Token = "0x17000858")]
    public Vector3 Position
    {
        [Token(Token = "0x600324E")]
        [Address(RVA = "0x11FD4B0", Offset = "0x11FBEB0", VA = "0x1811FD4B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600324E token=0x600324E RVA=0x11FD4B0"); }
    }

    [Token(Token = "0x17000859")]
    public bool HaveLookSide
    {
        [Token(Token = "0x600324F")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        get
        {
            // Reimplemented token=0x0600324F nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UseLookSide;
        }
    }

    [Token(Token = "0x1700085A")]
    public int LookIndexes
    {
        [Token(Token = "0x6003250")]
        [Address(RVA = "0x1BEBF50", Offset = "0x1BEA950", VA = "0x181BEBF50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003250 token=0x6003250 RVA=0x1BEBF50"); }
    }

    [Token(Token = "0x6003251")]
    [Address(RVA = "0x1BEBF60", Offset = "0x1BEA960", VA = "0x181BEBF60")]
    public void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003251 token=0x6003251 RVA=0x1BEBF60");
    }

    [Token(Token = "0x6003252")]
    [Address(RVA = "0xC3AF50", Offset = "0xC39950", VA = "0x180C3AF50")]
    public int GetOwnerId()
    {
        // Reimplemented token=0x06003252 nativeRVA=0xC3AF50.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return -1;
    }

    [Token(Token = "0x6003253")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetOwner(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003253 token=0x6003253 RVA=0x6C2000");
    }

    [Token(Token = "0x6003254")]
    [Address(RVA = "0x1BEC0F0", Offset = "0x1BEAAF0", VA = "0x181BEC0F0")]
    public void NormalizeLookSide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003254 token=0x6003254 RVA=0x1BEC0F0");
    }

    [Token(Token = "0x6003255")]
    [Address(RVA = "0x1BEC180", Offset = "0x1BEAB80", VA = "0x181BEC180")]
    public LookDirections()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003255 token=0x6003255 RVA=0x1BEC180");
    }
}
