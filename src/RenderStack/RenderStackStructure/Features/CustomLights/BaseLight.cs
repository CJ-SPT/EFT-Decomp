// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Core.Attributes;
using UnityEngine;
using UnityEngine.Serialization;

namespace RenderStackStructure.Features.CustomLights;

[Token(Token = "0x200033A")]
public abstract class BaseLight : RenderStackObject
{
    [Token(Token = "0x40015B8")]
    [FieldOffset(Offset = "0x20")]
    [MinValue(0f)]
    [SerializeField]
    [FormerlySerializedAs("m_Intensity")]
    protected float _intensity;

    [Token(Token = "0x17000811")]
    internal bool IsLit
    {
        [Token(Token = "0x60015AC")]
        [Address(RVA = "0x4A42F30", Offset = "0x4A41930", VA = "0x184A42F30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015AC token=0x60015AC RVA=0x4A42F30"); }
    }

    [Token(Token = "0x17000812")]
    public abstract float m_Intensity
    {
        [Token(Token = "0x60015AD")]
        get;
        [Token(Token = "0x60015AE")]
        set;
    }

    [Token(Token = "0x60015AF")]
    [Address(RVA = "0x1F477F0", Offset = "0x1F461F0", VA = "0x181F477F0")]
    protected BaseLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015AF token=0x60015AF RVA=0x1F477F0");
    }
}
