// RECOVERED GAME SOURCE. Original native-backed image-effect and profiler orchestration.
// Evidence: evidence/renderstack-image-effects-recovery.json.
// Original Token/Address/FieldOffset attributes and reviewed leaf comments are retained.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003AF")]
public class ImageEffectContext
{
    [Token(Token = "0x400188F")]
    [FieldOffset(Offset = "0x10")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x4001890")]
    [FieldOffset(Offset = "0x18")]
    private readonly InjectionPoint _injectionPoint;

    [Token(Token = "0x4001891")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly CommandBuffer CommandBuffer__BackingField;

    [Token(Token = "0x4001892")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private RenderTexture Source__BackingField;

    [Token(Token = "0x4001893")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private RenderTexture Destination__BackingField;

    [Token(Token = "0x17000919")]
    public CommandBuffer CommandBuffer
    {
        [Token(Token = "0x60018BB")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060018BB nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.CommandBuffer__BackingField;
        }
    }

    [Token(Token = "0x1700091A")]
    public TargetPool TargetPool
    {
        [Token(Token = "0x60018BC")]
        [Address(RVA = "0x277D120", Offset = "0x277BB20", VA = "0x18277D120")]
        get
        {
            // Reimplemented token=0x060018BC; native variants in evidence/renderstack-image-effects-native.json.
            // Evidence: evidence/renderstack-image-effects-recovery.json.
            return _featureContext.TargetPool;
        }
    }

    [Token(Token = "0x1700091B")]
    public Camera Camera
    {
        [Token(Token = "0x60018BD")]
        [Address(RVA = "0x19FEF00", Offset = "0x19FD900", VA = "0x1819FEF00")]
        get
        {
            // Reimplemented token=0x060018BD; native variants in evidence/renderstack-image-effects-native.json.
            // Evidence: evidence/renderstack-image-effects-recovery.json.
            return _featureContext.Camera;
        }
    }

    [Token(Token = "0x1700091C")]
    public RenderTexture Source
    {
        [Token(Token = "0x60018BE")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060018BE nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Source__BackingField;
        }
        [Token(Token = "0x60018BF")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060018BF; native variants in evidence/renderstack-image-effects-native.json.
            // Evidence: evidence/renderstack-image-effects-recovery.json.
            Source__BackingField = value;
        }
    }

    [Token(Token = "0x1700091D")]
    public RenderTexture Destination
    {
        [Token(Token = "0x60018C0")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060018C0 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Destination__BackingField;
        }
        [Token(Token = "0x60018C1")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060018C1; native variants in evidence/renderstack-image-effects-native.json.
            // Evidence: evidence/renderstack-image-effects-recovery.json.
            Destination__BackingField = value;
        }
    }

    [Token(Token = "0x60018C2")]
    [Address(RVA = "0x4A781F0", Offset = "0x4A76BF0", VA = "0x184A781F0")]
    public ImageEffectContext(FeatureContext featureContext, CommandBuffer commandBuffer, InjectionPoint injectionPoint)
    {
        // Reimplemented token=0x060018C2; native variants in evidence/renderstack-image-effects-native.json.
        // Evidence: evidence/renderstack-image-effects-recovery.json.
        _featureContext = featureContext;
        _injectionPoint = injectionPoint;
        CommandBuffer__BackingField = commandBuffer;
    }

    [Token(Token = "0x60018C3")]
    [Address(RVA = "0x1EB5470", Offset = "0x1EB3E70", VA = "0x181EB5470")]
    public void Prepare(RenderTexture source, RenderTexture destination)
    {
        // Reimplemented token=0x060018C3; native variants in evidence/renderstack-image-effects-native.json.
        // Evidence: evidence/renderstack-image-effects-recovery.json.
        Source = source;
        Destination = destination;
    }

    [Token(Token = "0x60018C4")]
    [Address(RVA = "0x4A78310", Offset = "0x4A76D10", VA = "0x184A78310")]
    public Vector2Int GetTargetSize()
    {
        // Reimplemented token=0x060018C4; native variants in evidence/renderstack-image-effects-native.json.
        // Evidence: evidence/renderstack-image-effects-recovery.json.
        RenderTextureDescriptor descriptor = _featureContext.GetActiveTargetDescriptor(_injectionPoint);
        return new Vector2Int(descriptor.width, descriptor.height);
    }

    [Token(Token = "0x60018C5")]
    [Address(RVA = "0x4A78370", Offset = "0x4A76D70", VA = "0x184A78370")]
    public RenderTextureDescriptor GetActiveTargetDescriptor()
    {
        // Reimplemented token=0x060018C5; native variants in evidence/renderstack-image-effects-native.json.
        // Evidence: evidence/renderstack-image-effects-recovery.json.
        return _featureContext.GetActiveTargetDescriptor(_injectionPoint);
    }
}
