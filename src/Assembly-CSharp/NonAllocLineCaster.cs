// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000CEA")]
public static class NonAllocLineCaster
{
    [Token(Token = "0x4004C99")]
    private const int MIN_HITS_COUNT = 3;

    [Token(Token = "0x4004C9A")]
    [FieldOffset(Offset = "0x0")]
    private static RaycastHit _nearestHit;

    [Token(Token = "0x4004C9B")]
    [FieldOffset(Offset = "0x30")]
    private static readonly RaycastHit[] _nearestRayHits;

    [Token(Token = "0x4004C9C")]
    [FieldOffset(Offset = "0x38")]
    private static RaycastHit[] _allRayHits;

    [Token(Token = "0x60058F4")]
    [Address(RVA = "0x1F33DF0", Offset = "0x1F327F0", VA = "0x181F33DF0")]
    public static bool GetNearestHit(Vector3 startPos, Vector3 endPos, out RaycastHit hitInfo, int layerMask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058F4 token=0x60058F4 RVA=0x1F33DF0");
    }

    [Token(Token = "0x60058F5")]
    [Address(RVA = "0x1F33F50", Offset = "0x1F32950", VA = "0x181F33F50")]
    public static bool GetNearestHit(Vector3 startPos, Vector3 endPos, out RaycastHit hitInfo, float maxDistance, int layerMask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058F5 token=0x60058F5 RVA=0x1F33F50");
    }

    [Token(Token = "0x60058F6")]
    [Address(RVA = "0x1F341F0", Offset = "0x1F32BF0", VA = "0x181F341F0")]
    public static RaycastHit[] GetAllHits(Vector3 startPos, Vector3 endPos, int layerMask, int maxHits = 5)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058F6 token=0x60058F6 RVA=0x1F341F0");
    }

    [Token(Token = "0x60058F7")]
    public static bool TryGetComponentFromRaycast<T>(Vector3 startPos, Vector3 endPos, float maxDistance, int layerMask, out T component)
        where T : MonoBehaviour
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058F7 token=0x60058F7 RVA=unavailable");
    }

    [Token(Token = "0x60058F8")]
    [Address(RVA = "0x1F34620", Offset = "0x1F33020", VA = "0x181F34620")]
    static NonAllocLineCaster()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058F8 token=0x60058F8 RVA=0x1F34620");
    }
}
