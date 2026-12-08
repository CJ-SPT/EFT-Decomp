// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D6B")]
[ExecuteAlways]
public class DistortionObject : MonoBehaviour
{
    [Token(Token = "0x4005048")]
    [FieldOffset(Offset = "0x20")]
    private Renderer _renderer;

    [Token(Token = "0x4005049")]
    [FieldOffset(Offset = "0x28")]
    private Material _material;

    [Token(Token = "0x17000DE6")]
    public Renderer GetRenderer
    {
        [Token(Token = "0x6005C15")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06005C15 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._renderer;
        }
    }

    [Token(Token = "0x17000DE7")]
    public Material GetMaterial
    {
        [Token(Token = "0x6005C16")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06005C16 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._material;
        }
    }

    [Token(Token = "0x6005C17")]
    [Address(RVA = "0x1F87B30", Offset = "0x1F86530", VA = "0x181F87B30")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C17 token=0x6005C17 RVA=0x1F87B30");
    }

    [Token(Token = "0x6005C18")]
    [Address(RVA = "0x1F87EE0", Offset = "0x1F868E0", VA = "0x181F87EE0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C18 token=0x6005C18 RVA=0x1F87EE0");
    }

    [Token(Token = "0x6005C19")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public DistortionObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C19 token=0x6005C19 RVA=0x6C3700");
    }
}
