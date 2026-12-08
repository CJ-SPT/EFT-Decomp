// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D1A")]
public class LightManager<T> : MonoBehaviour
{
    [Token(Token = "0x4004D4F")]
    [FieldOffset(Offset = "0x0")]
    private static LightManager<T> s_Instance;

    [Token(Token = "0x4004D50")]
    [FieldOffset(Offset = "0x0")]
    private HashSet<T> m_Container;

    [Token(Token = "0x17000D87")]
    private static LightManager<T> Instance
    {
        [Token(Token = "0x60059BE")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059BE token=0x60059BE RVA=unavailable"); }
    }

    [Token(Token = "0x60059BF")]
    public static HashSet<T> Get()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059BF token=0x60059BF RVA=unavailable");
    }

    [Token(Token = "0x60059C0")]
    public static bool Add(T t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059C0 token=0x60059C0 RVA=unavailable");
    }

    [Token(Token = "0x60059C1")]
    public static void Remove(T t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059C1 token=0x60059C1 RVA=unavailable");
    }

    [Token(Token = "0x60059C2")]
    public LightManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059C2 token=0x60059C2 RVA=unavailable");
    }
}

[Token(Token = "0x2000DC2")]
[ExecuteInEditMode]
public class LightManager : OnRenderObjectConnector
{
    [Token(Token = "0x4005403")]
    [FieldOffset(Offset = "0x0")]
    private static readonly HashSet<IRenderer> Renderers;

    [Token(Token = "0x4005404")]
    [FieldOffset(Offset = "0x20")]
    private readonly CommandBufferManager _cbManager;

    [Token(Token = "0x6005DFC")]
    [Address(RVA = "0x1FCE8B0", Offset = "0x1FCD2B0", VA = "0x181FCE8B0", Slot = "6")]
    public override void ManualOnRenderObject(Camera currentCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DFC token=0x6005DFC RVA=0x1FCE8B0");
    }

    [Token(Token = "0x6005DFD")]
    [Address(RVA = "0x1FCEC30", Offset = "0x1FCD630", VA = "0x181FCEC30")]
    public static void Add(IRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DFD token=0x6005DFD RVA=0x1FCEC30");
    }

    [Token(Token = "0x6005DFE")]
    [Address(RVA = "0x1FCECD0", Offset = "0x1FCD6D0", VA = "0x181FCECD0")]
    public static void Remove(IRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DFE token=0x6005DFE RVA=0x1FCECD0");
    }

    [Token(Token = "0x6005DFF")]
    [Address(RVA = "0x1FCED60", Offset = "0x1FCD760", VA = "0x181FCED60")]
    public LightManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DFF token=0x6005DFF RVA=0x1FCED60");
    }

    [Token(Token = "0x6005E00")]
    [Address(RVA = "0x1FCEE60", Offset = "0x1FCD860", VA = "0x181FCEE60")]
    static LightManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E00 token=0x6005E00 RVA=0x1FCEE60");
    }
}
