// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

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
    private readonly List<IImageEffect> _imageEffects;

    [Token(Token = "0x4001897")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<Type, IImageEffect> _effectsByType;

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
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018C7 token=0x60018C7 RVA=0x4A783D0"); }
    }

    [Token(Token = "0x17000920")]
    private bool HasEnabledEffects
    {
        [Token(Token = "0x60018C8")]
        [Address(RVA = "0x4A78410", Offset = "0x4A76E10", VA = "0x184A78410")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018C8 token=0x60018C8 RVA=0x4A78410"); }
    }

    [Token(Token = "0x60018C9")]
    [Address(RVA = "0x4A78590", Offset = "0x4A76F90", VA = "0x184A78590")]
    public ImageEffects(FeatureContext featureContext, InjectionPoint injectionPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018C9 token=0x60018C9 RVA=0x4A78590");
    }

    [Token(Token = "0x60018CA")]
    [Address(RVA = "0x4A78AB0", Offset = "0x4A774B0", VA = "0x184A78AB0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018CA token=0x60018CA RVA=0x4A78AB0");
    }

    [Token(Token = "0x60018CB")]
    [Address(RVA = "0x4A78D90", Offset = "0x4A77790", VA = "0x184A78D90")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018CB token=0x60018CB RVA=0x4A78D90");
    }

    [Token(Token = "0x60018CC")]
    [Address(RVA = "0x4A78FF0", Offset = "0x4A779F0", VA = "0x184A78FF0")]
    public void Add(IImageEffect imageEffect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018CC token=0x60018CC RVA=0x4A78FF0");
    }

    [Token(Token = "0x60018CD")]
    [Address(RVA = "0x4A790B0", Offset = "0x4A77AB0", VA = "0x184A790B0")]
    public IImageEffect Get(Type imageEffectType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018CD token=0x60018CD RVA=0x4A790B0");
    }

    [Token(Token = "0x60018CE")]
    [Address(RVA = "0x4A79260", Offset = "0x4A77C60", VA = "0x184A79260")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018CE token=0x60018CE RVA=0x4A79260");
    }

    [Token(Token = "0x60018CF")]
    [Address(RVA = "0x4A79730", Offset = "0x4A78130", VA = "0x184A79730")]
    public void CreateTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018CF token=0x60018CF RVA=0x4A79730");
    }
}
