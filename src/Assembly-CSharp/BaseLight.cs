// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

[Token(Token = "0x2000D19")]
public abstract class BaseLight : MonoBehaviour
{
    [Token(Token = "0x4004D4D")]
    [FieldOffset(Offset = "0x20")]
    [MinValue(0f)]
    [SerializeField]
    [FormerlySerializedAs("m_Intensity")]
    protected float _intensity;

    [Token(Token = "0x4004D4E")]
    [FieldOffset(Offset = "0x24")]
    protected float PrevIntensity;

    [Token(Token = "0x17000D84")]
    protected bool NeedToTurnOn
    {
        [Token(Token = "0x60059B8")]
        [Address(RVA = "0x1F47720", Offset = "0x1F46120", VA = "0x181F47720")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059B8 token=0x60059B8 RVA=0x1F47720"); }
    }

    [Token(Token = "0x17000D85")]
    protected bool NeedToTurnOff
    {
        [Token(Token = "0x60059B9")]
        [Address(RVA = "0x1F47780", Offset = "0x1F46180", VA = "0x181F47780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059B9 token=0x60059B9 RVA=0x1F47780"); }
    }

    [Token(Token = "0x17000D86")]
    public abstract float m_Intensity
    {
        [Token(Token = "0x60059BB")]
        get;
        [Token(Token = "0x60059BC")]
        set;
    }

    [Token(Token = "0x60059BA")]
    [Address(RVA = "0x1F477E0", Offset = "0x1F461E0", VA = "0x181F477E0")]
    protected void UpdatePrevIntensity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059BA token=0x60059BA RVA=0x1F477E0");
    }

    [Token(Token = "0x60059BD")]
    [Address(RVA = "0x1F477F0", Offset = "0x1F461F0", VA = "0x181F477F0")]
    protected BaseLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059BD token=0x60059BD RVA=0x1F477F0");
    }
}
