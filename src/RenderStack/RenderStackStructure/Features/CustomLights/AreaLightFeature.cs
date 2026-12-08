// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Core.Collections;
using UnityEngine;

namespace RenderStackStructure.Features.CustomLights;

[Token(Token = "0x2000330")]
public sealed class AreaLightFeature : IAreaLights, IRenderStackObjectHost<AreaLight>, IRenderStackObjectHost, IFeature
{
    [Serializable]
    [Token(Token = "0x2000331")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400157F")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4001580")]
        [FieldOffset(Offset = "0x8")]
        public static Predicate<AreaLight> _003C_003E9__25_0;

        [Token(Token = "0x6001570")]
        [Address(RVA = "0x4A3E4F0", Offset = "0x4A3CEF0", VA = "0x184A3E4F0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001570 token=0x6001570 RVA=0x4A3E4F0");
        }

        [Token(Token = "0x6001571")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001571 token=0x6001571 RVA=0x6C2000");
        }

        [Token(Token = "0x6001572")]
        [Address(RVA = "0x4A3E590", Offset = "0x4A3CF90", VA = "0x184A3E590")]
        internal bool _003CFlush_003Eb__25_0(AreaLight light)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001572 token=0x6001572 RVA=0x4A3E590");
        }
    }

    [Token(Token = "0x4001573")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int TransformInvDiffuseId;

    [Token(Token = "0x4001574")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int TransformInvSpecularId;

    [Token(Token = "0x4001575")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int AmpDiffAmpSpecFresnelId;

    [Token(Token = "0x4001576")]
    [FieldOffset(Offset = "0x10")]
    private static Texture2D _transformInvTextureSpecular;

    [Token(Token = "0x4001577")]
    [FieldOffset(Offset = "0x18")]
    private static Texture2D _transformInvTextureDiffuse;

    [Token(Token = "0x4001578")]
    [FieldOffset(Offset = "0x20")]
    private static Texture2D _ampDiffAmpSpecFresnel;

    [Token(Token = "0x4001579")]
    [FieldOffset(Offset = "0x10")]
    private readonly Storage<AreaLight> _storage;

    [Token(Token = "0x400157A")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x400157B")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<AreaLightFeatureRenderer> _renderers;

    [Token(Token = "0x400157C")]
    [FieldOffset(Offset = "0x28")]
    private IBaseLightDrawer<AreaLight> _drawer;

    [Token(Token = "0x400157D")]
    [FieldOffset(Offset = "0x30")]
    private bool _enabledInstancing;

    [Token(Token = "0x400157E")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly AreaLightProfile Profile__BackingField;

    [Token(Token = "0x17000803")]
    public AreaLightProfile Profile
    {
        [Token(Token = "0x600155D")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600155D nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x17000804")]
    internal IBaseLightDrawer<AreaLight> Drawer
    {
        [Token(Token = "0x600155E")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600155E nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._drawer;
        }
    }

    [Token(Token = "0x600155F")]
    [Address(RVA = "0x4A3C8B0", Offset = "0x4A3B2B0", VA = "0x184A3C8B0")]
    public AreaLightFeature(AreaLightProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600155F token=0x600155F RVA=0x4A3C8B0");
    }

    [Token(Token = "0x6001560")]
    [Address(RVA = "0x4A3D040", Offset = "0x4A3BA40", VA = "0x184A3D040", Slot = "11")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001560 token=0x6001560 RVA=0x4A3D040");
    }

    [Token(Token = "0x6001561")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001561 token=0x6001561 RVA=0x6C2000");
    }

    [Token(Token = "0x6001562")]
    [Address(RVA = "0x4A3D0B0", Offset = "0x4A3BAB0", VA = "0x184A3D0B0", Slot = "14")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001562 token=0x6001562 RVA=0x4A3D0B0");
    }

    [Token(Token = "0x6001563")]
    [Address(RVA = "0x4A3D170", Offset = "0x4A3BB70", VA = "0x184A3D170", Slot = "15")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001563 token=0x6001563 RVA=0x4A3D170");
    }

    [Token(Token = "0x6001564")]
    [Address(RVA = "0x4A3D3C0", Offset = "0x4A3BDC0", VA = "0x184A3D3C0", Slot = "4")]
    public void SetInstancing(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001564 token=0x6001564 RVA=0x4A3D3C0");
    }

    [Token(Token = "0x6001565")]
    [Address(RVA = "0x4A3DBE0", Offset = "0x4A3C5E0", VA = "0x184A3DBE0", Slot = "5")]
    public void Register(AreaLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001565 token=0x6001565 RVA=0x4A3DBE0");
    }

    [Token(Token = "0x6001566")]
    [Address(RVA = "0x4A3DCE0", Offset = "0x4A3C6E0", VA = "0x184A3DCE0", Slot = "6")]
    public void Unregister(AreaLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001566 token=0x6001566 RVA=0x4A3DCE0");
    }

    [Token(Token = "0x6001567")]
    [Address(RVA = "0x4A3DD40", Offset = "0x4A3C740", VA = "0x184A3DD40", Slot = "7")]
    public void Changed(AreaLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001567 token=0x6001567 RVA=0x4A3DD40");
    }

    [Token(Token = "0x6001568")]
    [Address(RVA = "0x4A3DEC0", Offset = "0x4A3C8C0", VA = "0x184A3DEC0", Slot = "10")]
    public void Flush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001568 token=0x6001568 RVA=0x4A3DEC0");
    }

    [Token(Token = "0x6001569")]
    [Address(RVA = "0x4A3E040", Offset = "0x4A3CA40", VA = "0x184A3E040")]
    internal void Register(AreaLightFeatureRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001569 token=0x6001569 RVA=0x4A3E040");
    }

    [Token(Token = "0x600156A")]
    [Address(RVA = "0x4A3E150", Offset = "0x4A3CB50", VA = "0x184A3E150")]
    internal void Unregister(AreaLightFeatureRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600156A token=0x600156A RVA=0x4A3E150");
    }

    [Token(Token = "0x600156B")]
    [Address(RVA = "0x4A3E1B0", Offset = "0x4A3CBB0", VA = "0x184A3E1B0")]
    private void Add(AreaLight areaLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600156B token=0x600156B RVA=0x4A3E1B0");
    }

    [Token(Token = "0x600156C")]
    [Address(RVA = "0x4A3E210", Offset = "0x4A3CC10", VA = "0x184A3E210")]
    private void Remove(int index, AreaLight areaLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600156C token=0x600156C RVA=0x4A3E210");
    }

    [Token(Token = "0x600156D")]
    [Address(RVA = "0x4A3E270", Offset = "0x4A3CC70", VA = "0x184A3E270")]
    private void Changed(int index, AreaLight areaLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600156D token=0x600156D RVA=0x4A3E270");
    }

    [Token(Token = "0x600156E")]
    [Address(RVA = "0x4A3E2D0", Offset = "0x4A3CCD0", VA = "0x184A3E2D0")]
    private Vector3 GetCameraPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600156E token=0x600156E RVA=0x4A3E2D0");
    }

    [Token(Token = "0x600156F")]
    [Address(RVA = "0x4A3E430", Offset = "0x4A3CE30", VA = "0x184A3E430")]
    static AreaLightFeature()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600156F token=0x600156F RVA=0x4A3E430");
    }
}
