// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.PbrSkyStructure;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.DistantShadowsStructure;

[Token(Token = "0x20002AE")]
public sealed class DistantShadows : IDistantShadows, IFeature
{
    [Token(Token = "0x40011F4")]
    [FieldOffset(Offset = "0x10")]
    private readonly DistantShadowScanner _scanner;

    [Token(Token = "0x40011F5")]
    [FieldOffset(Offset = "0x18")]
    private readonly DistantShadowSun _sun;

    [Token(Token = "0x40011F6")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<DistantShadowsRenderer> _renderers;

    [Token(Token = "0x40011F7")]
    [FieldOffset(Offset = "0x28")]
    private readonly List<IDistantShadowCasters> _sources;

    [Token(Token = "0x40011F8")]
    [FieldOffset(Offset = "0x30")]
    private DistantShadowCaster[] _casters;

    [Token(Token = "0x40011F9")]
    [FieldOffset(Offset = "0x38")]
    private ISky _sky;

    [Token(Token = "0x40011FA")]
    [FieldOffset(Offset = "0x40")]
    private Camera _updateCamera;

    [Token(Token = "0x40011FB")]
    [FieldOffset(Offset = "0x48")]
    private DistantShadowCache _cache;

    [Token(Token = "0x40011FC")]
    [FieldOffset(Offset = "0x50")]
    private float _lightOffset;

    [Token(Token = "0x40011FD")]
    [FieldOffset(Offset = "0x54")]
    private float _depth;

    [Token(Token = "0x40011FE")]
    [FieldOffset(Offset = "0x58")]
    private float _farVegetationLight;

    [Token(Token = "0x40011FF")]
    [FieldOffset(Offset = "0x5C")]
    private bool _scanned;

    [Token(Token = "0x4001200")]
    [FieldOffset(Offset = "0x5D")]
    private bool _isUpdateDue;

    [Token(Token = "0x4001201")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private readonly DistantShadowsProfile Profile__BackingField;

    [Token(Token = "0x4001202")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x4001203")]
    [FieldOffset(Offset = "0x69")]
    [CompilerGenerated]
    private bool IsActive__BackingField;

    [Token(Token = "0x17000714")]
    public DistantShadowsProfile Profile
    {
        [Token(Token = "0x600120C")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600120C nativeRVA=0x7227C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x17000715")]
    public bool IsEnabled
    {
        [Token(Token = "0x600120D")]
        [Address(RVA = "0x714AA0", Offset = "0x7134A0", VA = "0x180714AA0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600120D nativeRVA=0x714AA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x600120E")]
        [Address(RVA = "0x10C6AA0", Offset = "0x10C54A0", VA = "0x1810C6AA0", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600120E nativeRVA=0x10C6AA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x17000716")]
    public DistantShadowsStatus Status
    {
        [Token(Token = "0x600120F")]
        [Address(RVA = "0x4B70C20", Offset = "0x4B6F620", VA = "0x184B70C20", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600120F token=0x600120F RVA=0x4B70C20"); }
    }

    [Token(Token = "0x17000717")]
    internal bool IsActive
    {
        [Token(Token = "0x6001210")]
        [Address(RVA = "0x1FED7B0", Offset = "0x1FEC1B0", VA = "0x181FED7B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001210 nativeRVA=0x1FED7B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsActive__BackingField;
        }
        [Token(Token = "0x6001211")]
        [Address(RVA = "0x44D2210", Offset = "0x44D0C10", VA = "0x1844D2210")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001211 nativeRVA=0x44D2210.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsActive__BackingField = value;
        }
    }

    [Token(Token = "0x17000718")]
    private bool HasSunShadows
    {
        [Token(Token = "0x6001212")]
        [Address(RVA = "0x4B70C90", Offset = "0x4B6F690", VA = "0x184B70C90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001212 token=0x6001212 RVA=0x4B70C90"); }
    }

    [Token(Token = "0x6001213")]
    [Address(RVA = "0x4B70E20", Offset = "0x4B6F820", VA = "0x184B70E20")]
    internal DistantShadows(DistantShadowsProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001213 token=0x6001213 RVA=0x4B70E20");
    }

    [Token(Token = "0x6001214")]
    [Address(RVA = "0x4B711A0", Offset = "0x4B6FBA0", VA = "0x184B711A0", Slot = "12")]
    public void Initialize(IFeatureSet featureSet, ICameraRegistry cameraRegistry)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001214 token=0x6001214 RVA=0x4B711A0");
    }

    [Token(Token = "0x6001215")]
    [Address(RVA = "0x4B712A0", Offset = "0x4B6FCA0", VA = "0x184B712A0", Slot = "11")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001215 token=0x6001215 RVA=0x4B712A0");
    }

    [Token(Token = "0x6001216")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001216 token=0x6001216 RVA=0x6C2000");
    }

    [Token(Token = "0x6001217")]
    [Address(RVA = "0x4B71310", Offset = "0x4B6FD10", VA = "0x184B71310", Slot = "14")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001217 token=0x6001217 RVA=0x4B71310");
    }

    [Token(Token = "0x6001218")]
    [Address(RVA = "0x4B71600", Offset = "0x4B70000", VA = "0x184B71600", Slot = "15")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001218 token=0x6001218 RVA=0x4B71600");
    }

    [Token(Token = "0x6001219")]
    [Address(RVA = "0x4B717F0", Offset = "0x4B701F0", VA = "0x184B717F0", Slot = "7")]
    public void Add(IDistantShadowCasters casters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001219 token=0x6001219 RVA=0x4B717F0");
    }

    [Token(Token = "0x600121A")]
    [Address(RVA = "0x4B718A0", Offset = "0x4B702A0", VA = "0x184B718A0", Slot = "8")]
    public void Remove(IDistantShadowCasters casters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600121A token=0x600121A RVA=0x4B718A0");
    }

    [Token(Token = "0x600121B")]
    [Address(RVA = "0x4B71910", Offset = "0x4B70310", VA = "0x184B71910", Slot = "9")]
    public void SetLightVolume(float lightOffset, float depth)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600121B token=0x600121B RVA=0x4B71910");
    }

    [Token(Token = "0x600121C")]
    [Address(RVA = "0x4B71A60", Offset = "0x4B70460", VA = "0x184B71A60", Slot = "10")]
    public void Rescan()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600121C token=0x600121C RVA=0x4B71A60");
    }

    [Token(Token = "0x600121D")]
    [Address(RVA = "0x4B71A70", Offset = "0x4B70470", VA = "0x184B71A70")]
    internal void Register(DistantShadowsRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600121D token=0x600121D RVA=0x4B71A70");
    }

    [Token(Token = "0x600121E")]
    [Address(RVA = "0x4B71B10", Offset = "0x4B70510", VA = "0x184B71B10")]
    internal void Unregister(DistantShadowsRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600121E token=0x600121E RVA=0x4B71B10");
    }

    [Token(Token = "0x600121F")]
    [Address(RVA = "0x4B71BA0", Offset = "0x4B705A0", VA = "0x184B71BA0")]
    internal void PrepareUpdate(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600121F token=0x600121F RVA=0x4B71BA0");
    }

    [Token(Token = "0x6001220")]
    [Address(RVA = "0x4B71E50", Offset = "0x4B70850", VA = "0x184B71E50")]
    private bool CanUpdate(DistantShadowsRenderer source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001220 token=0x6001220 RVA=0x4B71E50");
    }

    [Token(Token = "0x6001221")]
    [Address(RVA = "0x4B71FF0", Offset = "0x4B709F0", VA = "0x184B71FF0")]
    private void Update(DistantShadowsRenderer source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001221 token=0x6001221 RVA=0x4B71FF0");
    }

    [Token(Token = "0x6001222")]
    [Address(RVA = "0x4B72340", Offset = "0x4B70D40", VA = "0x184B72340")]
    private void Scan()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001222 token=0x6001222 RVA=0x4B72340");
    }

    [Token(Token = "0x6001223")]
    [Address(RVA = "0x4B723D0", Offset = "0x4B70DD0", VA = "0x184B723D0")]
    private void UpdateCache(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001223 token=0x6001223 RVA=0x4B723D0");
    }

    [Token(Token = "0x6001224")]
    [Address(RVA = "0x4B72500", Offset = "0x4B70F00", VA = "0x184B72500")]
    private void Invalidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001224 token=0x6001224 RVA=0x4B72500");
    }

    [Token(Token = "0x6001225")]
    [Address(RVA = "0x4B72520", Offset = "0x4B70F20", VA = "0x184B72520")]
    private void Suspend()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001225 token=0x6001225 RVA=0x4B72520");
    }

    [Token(Token = "0x6001226")]
    [Address(RVA = "0x4B72660", Offset = "0x4B71060", VA = "0x184B72660")]
    private void SetUpdate(DistantShadowsRenderer source, CommandBuffer commands)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001226 token=0x6001226 RVA=0x4B72660");
    }

    [Token(Token = "0x6001227")]
    [Address(RVA = "0x4B727E0", Offset = "0x4B711E0", VA = "0x184B727E0")]
    private DistantShadowsRenderer FindSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001227 token=0x6001227 RVA=0x4B727E0");
    }

    [Token(Token = "0x6001228")]
    [Address(RVA = "0x4B72A20", Offset = "0x4B71420", VA = "0x184B72A20")]
    private bool IsSource(DistantShadowsRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001228 token=0x6001228 RVA=0x4B72A20");
    }

    [Token(Token = "0x6001229")]
    [Address(RVA = "0x4B72C40", Offset = "0x4B71640", VA = "0x184B72C40")]
    private void Release()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001229 token=0x6001229 RVA=0x4B72C40");
    }
}
