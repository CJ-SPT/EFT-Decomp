// REIMPLEMENTED GAME SOURCE. Native-backed presenter helper with retained reviewed leaves.
// Evidence: evidence/renderstack-presenters-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure;

[Token(Token = "0x200001E")]
public class EmptyUpscaler : IUpscaler
{
    [Token(Token = "0x17000026")]
    public DynamicRenderTarget HighResTarget
    {
        [Token(Token = "0x600007C")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600007C nativeRVA=0x6C36F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x17000027")]
    public DynamicRenderTarget LowResTarget
    {
        [Token(Token = "0x600007D")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "5")]
        get
        {
            // Reimplemented token=0x0600007D nativeRVA=0x6C36F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x17000028")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x600007E")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600007E; native variants in evidence/renderstack-presenters-native.json.
            // Evidence: evidence/renderstack-presenters-recovery.json.
            return DepthTextureMode.None;
        }
    }

    [Token(Token = "0x17000029")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x600007F")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "7")]
        get
        {
            // Reimplemented token=0x0600007F nativeRVA=0x6C36F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x6000080")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "8")]
    public bool IsEmpty()
    {
        // Reimplemented token=0x06000080 nativeRVA=0x746A10.
        // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x6000081")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public void PrepareRender(FeatureContext featureContext)
    {
        // Reimplemented token=0x06000081; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
    }

    [Token(Token = "0x6000082")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    public void Render(FeatureContext featureContext)
    {
        // Reimplemented token=0x06000082; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
    }

    [Token(Token = "0x6000083")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    public void Dispose()
    {
        // Reimplemented token=0x06000083; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
    }

    [Token(Token = "0x6000084")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public void NotifySizeChanged(Vector2Int newSize)
    {
        // Reimplemented token=0x06000084; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
    }

    [Token(Token = "0x6000085")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public EmptyUpscaler()
    {
        // Reimplemented token=0x06000085; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
    }
}
