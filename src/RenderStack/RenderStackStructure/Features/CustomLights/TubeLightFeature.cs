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

[Token(Token = "0x2000347")]
public sealed class TubeLightFeature : ITubeLights, IRenderStackObjectHost<TubeLight>, IRenderStackObjectHost, IFeature
{
    [Serializable]
    [Token(Token = "0x2000348")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4001617")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4001618")]
        [FieldOffset(Offset = "0x8")]
        public static Predicate<TubeLight> _003C_003E9__19_0;

        [Token(Token = "0x600161B")]
        [Address(RVA = "0x4A4B480", Offset = "0x4A49E80", VA = "0x184A4B480")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600161B token=0x600161B RVA=0x4A4B480");
        }

        [Token(Token = "0x600161C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600161C token=0x600161C RVA=0x6C2000");
        }

        [Token(Token = "0x600161D")]
        [Address(RVA = "0x4A4B520", Offset = "0x4A49F20", VA = "0x184A4B520")]
        internal bool _003CFlush_003Eb__19_0(TubeLight light)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600161D token=0x600161D RVA=0x4A4B520");
        }
    }

    [Token(Token = "0x4001611")]
    [FieldOffset(Offset = "0x10")]
    private readonly Storage<TubeLight> _storage;

    [Token(Token = "0x4001612")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x4001613")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<TubeLightFeatureRenderer> _renderers;

    [Token(Token = "0x4001614")]
    [FieldOffset(Offset = "0x28")]
    private IBaseLightDrawer<TubeLight> _drawer;

    [Token(Token = "0x4001615")]
    [FieldOffset(Offset = "0x30")]
    private bool _enabledInstancing;

    [Token(Token = "0x4001616")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly TubeLightProfile Profile__BackingField;

    [Token(Token = "0x17000823")]
    public TubeLightProfile Profile
    {
        [Token(Token = "0x6001609")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001609 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x17000824")]
    internal IBaseLightDrawer<TubeLight> Drawer
    {
        [Token(Token = "0x600160A")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600160A nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._drawer;
        }
    }

    [Token(Token = "0x600160B")]
    [Address(RVA = "0x4A49C20", Offset = "0x4A48620", VA = "0x184A49C20")]
    public TubeLightFeature(TubeLightProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600160B token=0x600160B RVA=0x4A49C20");
    }

    [Token(Token = "0x600160C")]
    [Address(RVA = "0x4A4A020", Offset = "0x4A48A20", VA = "0x184A4A020", Slot = "11")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600160C token=0x600160C RVA=0x4A4A020");
    }

    [Token(Token = "0x600160D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600160D token=0x600160D RVA=0x6C2000");
    }

    [Token(Token = "0x600160E")]
    [Address(RVA = "0x4A4A090", Offset = "0x4A48A90", VA = "0x184A4A090", Slot = "14")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600160E token=0x600160E RVA=0x4A4A090");
    }

    [Token(Token = "0x600160F")]
    [Address(RVA = "0x4A4A150", Offset = "0x4A48B50", VA = "0x184A4A150", Slot = "15")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600160F token=0x600160F RVA=0x4A4A150");
    }

    [Token(Token = "0x6001610")]
    [Address(RVA = "0x4A4A3A0", Offset = "0x4A48DA0", VA = "0x184A4A3A0", Slot = "4")]
    public void SetInstancing(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001610 token=0x6001610 RVA=0x4A4A3A0");
    }

    [Token(Token = "0x6001611")]
    [Address(RVA = "0x4A4ABC0", Offset = "0x4A495C0", VA = "0x184A4ABC0", Slot = "5")]
    public void Register(TubeLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001611 token=0x6001611 RVA=0x4A4ABC0");
    }

    [Token(Token = "0x6001612")]
    [Address(RVA = "0x4A4ACC0", Offset = "0x4A496C0", VA = "0x184A4ACC0", Slot = "6")]
    public void Unregister(TubeLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001612 token=0x6001612 RVA=0x4A4ACC0");
    }

    [Token(Token = "0x6001613")]
    [Address(RVA = "0x4A4AD20", Offset = "0x4A49720", VA = "0x184A4AD20", Slot = "7")]
    public void Changed(TubeLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001613 token=0x6001613 RVA=0x4A4AD20");
    }

    [Token(Token = "0x6001614")]
    [Address(RVA = "0x4A4AEA0", Offset = "0x4A498A0", VA = "0x184A4AEA0", Slot = "10")]
    public void Flush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001614 token=0x6001614 RVA=0x4A4AEA0");
    }

    [Token(Token = "0x6001615")]
    [Address(RVA = "0x4A4B020", Offset = "0x4A49A20", VA = "0x184A4B020")]
    internal void Register(TubeLightFeatureRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001615 token=0x6001615 RVA=0x4A4B020");
    }

    [Token(Token = "0x6001616")]
    [Address(RVA = "0x4A4B130", Offset = "0x4A49B30", VA = "0x184A4B130")]
    internal void Unregister(TubeLightFeatureRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001616 token=0x6001616 RVA=0x4A4B130");
    }

    [Token(Token = "0x6001617")]
    [Address(RVA = "0x4A4B190", Offset = "0x4A49B90", VA = "0x184A4B190")]
    private void Add(TubeLight tubeLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001617 token=0x6001617 RVA=0x4A4B190");
    }

    [Token(Token = "0x6001618")]
    [Address(RVA = "0x4A4B1F0", Offset = "0x4A49BF0", VA = "0x184A4B1F0")]
    private void Remove(int index, TubeLight tubeLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001618 token=0x6001618 RVA=0x4A4B1F0");
    }

    [Token(Token = "0x6001619")]
    [Address(RVA = "0x4A4B250", Offset = "0x4A49C50", VA = "0x184A4B250")]
    private void Changed(int index, TubeLight tubeLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001619 token=0x6001619 RVA=0x4A4B250");
    }

    [Token(Token = "0x600161A")]
    [Address(RVA = "0x4A4B2B0", Offset = "0x4A49CB0", VA = "0x184A4B2B0")]
    private Vector3 GetCameraPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600161A token=0x600161A RVA=0x4A4B2B0");
    }
}
