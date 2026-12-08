// RECOVERED GAME SOURCE. Original native-backed image-effect and profiler orchestration.
// Evidence: evidence/renderstack-image-effects-recovery.json.
// Original Token/Address/FieldOffset attributes and reviewed leaf comments are retained.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003B0")]
public class ImageEffects
{
    [Token(Token = "0x4001894")]
    [FieldOffset(Offset = "0x10")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x4001895")]
    [FieldOffset(Offset = "0x18")]
    private readonly InjectionPoint _injectionPoint;

    [Token(Token = "0x4001896")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<IImageEffect> _imageEffects = new List<IImageEffect>();

    [Token(Token = "0x4001897")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<Type, IImageEffect> _effectsByType = new Dictionary<Type, IImageEffect>(32);

    [Token(Token = "0x4001898")]
    [FieldOffset(Offset = "0x30")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x4001899")]
    [FieldOffset(Offset = "0x38")]
    private RenderTexture _tex1;

    [Token(Token = "0x400189A")]
    [FieldOffset(Offset = "0x40")]
    private RenderTexture _tex2;

    [Token(Token = "0x400189B")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private readonly ImageEffectContext Context__BackingField;

    [Token(Token = "0x1700091E")]
    public ImageEffectContext Context
    {
        [Token(Token = "0x60018C6")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060018C6 nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Context__BackingField;
        }
    }

    [Token(Token = "0x1700091F")]
    public static string ImageEffectsCollectionName
    {
        [Token(Token = "0x60018C7")]
        [Address(RVA = "0x4A783D0", Offset = "0x4A76DD0", VA = "0x184A783D0")]
        get
        {
            // Reimplemented token=0x060018C7; native variants in evidence/renderstack-image-effects-native.json.
            // Evidence: evidence/renderstack-image-effects-recovery.json.
            return "_imageEffects";
        }
    }

    [Token(Token = "0x17000920")]
    private bool HasEnabledEffects
    {
        [Token(Token = "0x60018C8")]
        [Address(RVA = "0x4A78410", Offset = "0x4A76E10", VA = "0x184A78410")]
        get
        {
            // Reimplemented token=0x060018C8; native variants in evidence/renderstack-image-effects-native.json.
            // Evidence: evidence/renderstack-image-effects-recovery.json.
            foreach (IImageEffect effect in _imageEffects)
            {
                if (effect.IsEnabled)
                {
                    return true;
                }
            }
            return false;
        }
    }

    [Token(Token = "0x60018C9")]
    [Address(RVA = "0x4A78590", Offset = "0x4A76F90", VA = "0x184A78590")]
    public ImageEffects(FeatureContext featureContext, InjectionPoint injectionPoint)
    {
        // Reimplemented token=0x060018C9; native variants in evidence/renderstack-image-effects-native.json.
        // Evidence: evidence/renderstack-image-effects-recovery.json.
        _featureContext = featureContext;
        _injectionPoint = injectionPoint;
        _commandBuffer = new CommandBuffer { name = "Image Effects" };
        Context__BackingField = new ImageEffectContext(_featureContext, _commandBuffer, _injectionPoint);
        CreateTextures();
        _featureContext.AddCommandBuffer(_injectionPoint, _commandBuffer);
    }

    [Token(Token = "0x60018CA")]
    [Address(RVA = "0x4A78AB0", Offset = "0x4A774B0", VA = "0x184A78AB0")]
    public void Dispose()
    {
        // Reimplemented token=0x060018CA; native variants in evidence/renderstack-image-effects-native.json.
        // Evidence: evidence/renderstack-image-effects-recovery.json.
        foreach (IImageEffect effect in _imageEffects)
        {
            effect.Dispose();
        }
        _imageEffects.Clear();
        _effectsByType.Clear();
        RenderStackStructure.Utils.RenderStackUtils.ReleaseAndDestroyRt(ref _tex1);
        RenderStackStructure.Utils.RenderStackUtils.ReleaseAndDestroyRt(ref _tex2);
        _featureContext.RemoveCommandBuffer(_injectionPoint, _commandBuffer);
        _commandBuffer.Dispose();
    }

    [Token(Token = "0x60018CB")]
    [Address(RVA = "0x4A78D90", Offset = "0x4A77790", VA = "0x184A78D90")]
    public void NotifySizeChanged()
    {
        // Reimplemented token=0x060018CB; native variants in evidence/renderstack-image-effects-native.json.
        // Evidence: evidence/renderstack-image-effects-recovery.json.
        CreateTextures();
        RenderTextureDescriptor descriptor = _featureContext.GetActiveTargetDescriptor(_injectionPoint);
        Vector2Int size = new Vector2Int(descriptor.width, descriptor.height);
        foreach (IImageEffect effect in _imageEffects)
        {
            effect.NotifySizeChanged(size);
        }
    }

    [Token(Token = "0x60018CC")]
    [Address(RVA = "0x4A78FF0", Offset = "0x4A779F0", VA = "0x184A78FF0")]
    public void Add(IImageEffect imageEffect)
    {
        // Reimplemented token=0x060018CC; native variants in evidence/renderstack-image-effects-native.json.
        // Evidence: evidence/renderstack-image-effects-recovery.json.
        _imageEffects.Add(imageEffect);
        _effectsByType.Clear();
    }

    [Token(Token = "0x60018CD")]
    [Address(RVA = "0x4A790B0", Offset = "0x4A77AB0", VA = "0x184A790B0")]
    public IImageEffect Get(Type imageEffectType)
    {
        // Reimplemented token=0x060018CD; native variants in evidence/renderstack-image-effects-native.json.
        // Evidence: evidence/renderstack-image-effects-recovery.json.
        if (!_effectsByType.TryGetValue(imageEffectType, out IImageEffect result))
        {
            for (int i = 0; i < _imageEffects.Count; i++)
            {
                IImageEffect effect = _imageEffects[i];
                if (imageEffectType.IsAssignableFrom(effect.GetType()))
                {
                    result = effect;
                    break;
                }
            }
            _effectsByType.Add(imageEffectType, result);
        }
        return result;
    }

    [Token(Token = "0x60018CE")]
    [Address(RVA = "0x4A79260", Offset = "0x4A77C60", VA = "0x184A79260")]
    public void Render()
    {
        // Reimplemented token=0x060018CE; native variants in evidence/renderstack-image-effects-native.json.
        // Evidence: evidence/renderstack-image-effects-recovery.json.
        RenderTexture source = _tex1;
        RenderTexture destination = _tex2;
        _commandBuffer.Clear();
        if (!HasEnabledEffects)
        {
            return;
        }
        _commandBuffer.Blit(_featureContext.GetCurrentActive(_injectionPoint), source);
        foreach (IImageEffect effect in _imageEffects)
        {
            if (!effect.IsEnabled)
            {
                continue;
            }
            string name = RenderStackStructure.Utils.ProfilerMarkers.Get(effect.GetType()).Item1;
            _commandBuffer.BeginSample(name);
            Context.Prepare(source, destination);
            RenderResult result = effect.Render(Context);
            _commandBuffer.EndSample(name);
            if (result != RenderResult.Skip)
            {
                RenderTexture temporary = destination;
                destination = source;
                source = temporary;
            }
        }
        _commandBuffer.Blit(source, _featureContext.GetCameraTarget(_injectionPoint));
    }

    [Token(Token = "0x60018CF")]
    [Address(RVA = "0x4A79730", Offset = "0x4A78130", VA = "0x184A79730")]
    public void CreateTextures()
    {
        // Reimplemented token=0x060018CF; native variants in evidence/renderstack-image-effects-native.json.
        // Evidence: evidence/renderstack-image-effects-recovery.json.
        RenderStackStructure.Utils.RenderStackUtils.ReleaseAndDestroyRt(ref _tex1);
        RenderStackStructure.Utils.RenderStackUtils.ReleaseAndDestroyRt(ref _tex2);
        RenderTextureDescriptor descriptor = _featureContext.GetActiveTargetDescriptor(_injectionPoint);
        _tex1 = new RenderTexture(descriptor) { name = "ImgEffectsTex1" };
        _tex2 = new RenderTexture(descriptor) { name = "ImgEffectsTex2" };
        _tex1.Create();
        _tex2.Create();
    }
}
