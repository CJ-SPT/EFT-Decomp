// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200006F")]
[AddComponentMenu("")]
[RequireComponent(typeof(Camera))]
public sealed class AmplifyMotionPostProcess : MonoBehaviour
{
    [Token(Token = "0x4000172")]
    [FieldOffset(Offset = "0x20")]
    private AmplifyMotionEffectBase m_instance;

    [Token(Token = "0x17000126")]
    public AmplifyMotionEffectBase Instance
    {
        [Token(Token = "0x6000314")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000314 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_instance;
        }
        [Token(Token = "0x6000315")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000315 token=0x6000315 RVA=0x710A20"); }
    }

    [Token(Token = "0x6000316")]
    [Address(RVA = "0x710A80", Offset = "0x70F480", VA = "0x180710A80")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000316 token=0x6000316 RVA=0x710A80");
    }

    [Token(Token = "0x6000317")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public AmplifyMotionPostProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000317 token=0x6000317 RVA=0x6C3700");
    }
}
