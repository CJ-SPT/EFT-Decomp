// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D24")]
[ExecuteInEditMode]
public class FogEllipsoid : MonoBehaviour
{
    [Token(Token = "0x2000D25")]
    public enum Blend
    {
        [Token(Token = "0x4004D98")]
        Additive,

        [Token(Token = "0x4004D99")]
        Multiplicative,
    }

    [Token(Token = "0x4004D8E")]
    [FieldOffset(Offset = "0x20")]
    public Blend m_Blend;

    [Token(Token = "0x4004D8F")]
    [FieldOffset(Offset = "0x24")]
    public float m_Density;

    [Token(Token = "0x4004D90")]
    [FieldOffset(Offset = "0x28")]
    [MinValue(0f)]
    public float m_Radius;

    [Token(Token = "0x4004D91")]
    [FieldOffset(Offset = "0x2C")]
    [MinValue(0f)]
    public float m_Stretch;

    [Token(Token = "0x4004D92")]
    [FieldOffset(Offset = "0x30")]
    [Range(0f, 1f)]
    public float m_Feather;

    [Token(Token = "0x4004D93")]
    [FieldOffset(Offset = "0x34")]
    [Range(0f, 1f)]
    public float m_NoiseAmount;

    [Token(Token = "0x4004D94")]
    [FieldOffset(Offset = "0x38")]
    public float m_NoiseSpeed;

    [Token(Token = "0x4004D95")]
    [FieldOffset(Offset = "0x3C")]
    [MinValue(0f)]
    public float m_NoiseScale;

    [Token(Token = "0x4004D96")]
    [FieldOffset(Offset = "0x40")]
    private bool m_AddedToLightManager;

    [Token(Token = "0x60059F4")]
    [Address(RVA = "0x1F4B550", Offset = "0x1F49F50", VA = "0x181F4B550")]
    private void AddToLightManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059F4 token=0x60059F4 RVA=0x1F4B550");
    }

    [Token(Token = "0x60059F5")]
    [Address(RVA = "0x1F4B550", Offset = "0x1F49F50", VA = "0x181F4B550")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059F5 token=0x60059F5 RVA=0x1F4B550");
    }

    [Token(Token = "0x60059F6")]
    [Address(RVA = "0x1F4B550", Offset = "0x1F49F50", VA = "0x181F4B550")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059F6 token=0x60059F6 RVA=0x1F4B550");
    }

    [Token(Token = "0x60059F7")]
    [Address(RVA = "0x1F4B5A0", Offset = "0x1F49FA0", VA = "0x181F4B5A0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059F7 token=0x60059F7 RVA=0x1F4B5A0");
    }

    [Token(Token = "0x60059F8")]
    [Address(RVA = "0x1F4B5F0", Offset = "0x1F49FF0", VA = "0x181F4B5F0")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059F8 token=0x60059F8 RVA=0x1F4B5F0");
    }

    [Token(Token = "0x60059F9")]
    [Address(RVA = "0x1F4B950", Offset = "0x1F4A350", VA = "0x181F4B950")]
    public FogEllipsoid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059F9 token=0x60059F9 RVA=0x1F4B950");
    }
}
