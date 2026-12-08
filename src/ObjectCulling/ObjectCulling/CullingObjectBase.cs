// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace ObjectCulling;

[Token(Token = "0x2000005")]
public abstract class CullingObjectBase : MonoBehaviour, ICullable
{
    [Token(Token = "0x17000006")]
    public abstract Vector3 Position
    {
        [Token(Token = "0x6000017")]
        get;
    }

    [Token(Token = "0x17000007")]
    public abstract float Radius
    {
        [Token(Token = "0x6000018")]
        get;
        [Token(Token = "0x6000019")]
        set;
    }

    [Token(Token = "0x17000008")]
    public abstract float CullDistanceSqr
    {
        [Token(Token = "0x600001A")]
        get;
    }

    [Token(Token = "0x17000009")]
    public abstract bool CullByDistanceOnly
    {
        [Token(Token = "0x600001B")]
        get;
        [Token(Token = "0x600001C")]
        set;
    }

    [Token(Token = "0x1700000A")]
    public abstract bool IsAutocullVisible
    {
        [Token(Token = "0x600001D")]
        get;
        [Token(Token = "0x600001E")]
        set;
    }

    [Token(Token = "0x1700000B")]
    public abstract bool IsDynamic
    {
        [Token(Token = "0x600001F")]
        get;
    }

    [Token(Token = "0x6000020")]
    public abstract void SetVisibility(bool isVisible);

    [Token(Token = "0x6000021")]
    public abstract void CustomUpdate();

    [Token(Token = "0x6000022")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected CullingObjectBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000022 token=0x6000022 RVA=0x6C3700");
    }
}
