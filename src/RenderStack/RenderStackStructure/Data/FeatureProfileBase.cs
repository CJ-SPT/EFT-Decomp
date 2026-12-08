// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.Data;

[Token(Token = "0x200039F")]
public abstract class FeatureProfileBase : ScriptableObject
{
    [Token(Token = "0x4001876")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private CameraPurpose _cameraPurpose;

    [Token(Token = "0x17000903")]
    public CameraPurpose CameraPurpose
    {
        [Token(Token = "0x6001865")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001865 token=0x6001865 RVA=0x765DD0"); }
    }

    [Token(Token = "0x6001866")]
    public abstract IFeature Create();

    [Token(Token = "0x6001867")]
    public static T Create<T>(CameraPurpose cameraPurpose)
        where T : FeatureProfileBase
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001867 token=0x6001867 RVA=unavailable");
    }

    [Token(Token = "0x6001868")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    protected FeatureProfileBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001868 token=0x6001868 RVA=0x9624C0");
    }
}
