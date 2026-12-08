// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RenderStackStructure.DistantShadowsStructure;

[Token(Token = "0x20002AB")]
internal sealed class DistantShadowScanner
{
    [Token(Token = "0x40011DE")]
    [FieldOffset(Offset = "0x0")]
    private static readonly ProfilerMarker ScanMarker;

    [Token(Token = "0x40011DF")]
    [FieldOffset(Offset = "0x10")]
    private readonly float _minimumCasterSize;

    [Token(Token = "0x40011E0")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<GameObject> _roots;

    [Token(Token = "0x40011E1")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<LODGroup> _groups;

    [Token(Token = "0x40011E2")]
    [FieldOffset(Offset = "0x28")]
    private readonly List<Material> _materials;

    [Token(Token = "0x60011F8")]
    [Address(RVA = "0x4B6EBA0", Offset = "0x4B6D5A0", VA = "0x184B6EBA0")]
    public DistantShadowScanner(float minimumCasterSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011F8 token=0x60011F8 RVA=0x4B6EBA0");
    }

    [Token(Token = "0x60011F9")]
    [Address(RVA = "0x4B6EDB0", Offset = "0x4B6D7B0", VA = "0x184B6EDB0")]
    public DistantShadowCaster[] Scan()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011F9 token=0x60011F9 RVA=0x4B6EDB0");
    }

    [Token(Token = "0x60011FA")]
    [Address(RVA = "0x4B6F050", Offset = "0x4B6DA50", VA = "0x184B6F050")]
    private List<DistantShadowCaster> Collect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011FA token=0x60011FA RVA=0x4B6F050");
    }

    [Token(Token = "0x60011FB")]
    [Address(RVA = "0x4B6F1D0", Offset = "0x4B6DBD0", VA = "0x184B6F1D0")]
    private void AddScene(Scene scene, List<DistantShadowCaster> casters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011FB token=0x60011FB RVA=0x4B6F1D0");
    }

    [Token(Token = "0x60011FC")]
    [Address(RVA = "0x4B6F650", Offset = "0x4B6E050", VA = "0x184B6F650")]
    private void AddGroup(LODGroup group, List<DistantShadowCaster> casters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011FC token=0x60011FC RVA=0x4B6F650");
    }

    [Token(Token = "0x60011FD")]
    [Address(RVA = "0x4B6F9A0", Offset = "0x4B6E3A0", VA = "0x184B6F9A0")]
    private static bool HasShadowCaster(Renderer[] renderers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011FD token=0x60011FD RVA=0x4B6F9A0");
    }

    [Token(Token = "0x60011FE")]
    [Address(RVA = "0x4B6FAE0", Offset = "0x4B6E4E0", VA = "0x184B6FAE0")]
    private void AddRenderer(Renderer renderer, List<DistantShadowCaster> casters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011FE token=0x60011FE RVA=0x4B6FAE0");
    }

    [Token(Token = "0x60011FF")]
    [Address(RVA = "0x4B700E0", Offset = "0x4B6EAE0", VA = "0x184B700E0")]
    private static DistantShadowCaster[] Sort(List<DistantShadowCaster> casters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011FF token=0x60011FF RVA=0x4B700E0");
    }

    [Token(Token = "0x6001200")]
    [Address(RVA = "0x4B70360", Offset = "0x4B6ED60", VA = "0x184B70360")]
    private static long SortKey(Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001200 token=0x6001200 RVA=0x4B70360");
    }

    [Token(Token = "0x6001201")]
    [Address(RVA = "0x4B703D0", Offset = "0x4B6EDD0", VA = "0x184B703D0")]
    static DistantShadowScanner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001201 token=0x6001201 RVA=0x4B703D0");
    }
}
