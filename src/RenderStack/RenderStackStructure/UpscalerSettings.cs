// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure;

[Token(Token = "0x2000022")]
public abstract class UpscalerSettings : ScriptableObject
{
    [Token(Token = "0x40000A6")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private CameraPurpose _cameraPurpose;

    [Token(Token = "0x1700002E")]
    public CameraPurpose CameraPurpose
    {
        [Token(Token = "0x6000093")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000093 token=0x6000093 RVA=0x765DD0"); }
    }

    [Token(Token = "0x6000094")]
    public abstract bool IsSupported();

    [Token(Token = "0x6000095")]
    public abstract IUpscaler Create(FeatureContext context);

    [Token(Token = "0x6000096")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    protected UpscalerSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000096 token=0x6000096 RVA=0x9624C0");
    }
}
