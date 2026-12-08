// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Token(Token = "0x2000232")]
public sealed class RenderStackVolumeSystem : IDisposable
{
    [Token(Token = "0x4000F61")]
    private const float PositionEpsilonSq = 1E-08f;

    [Token(Token = "0x4000F62")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly ProfilerMarker UpdateMarker;

    [Token(Token = "0x4000F63")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly ProfilerMarker RebuildMarker;

    [Token(Token = "0x4000F64")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly List<RenderStackVolume> _volumes;

    [Token(Token = "0x4000F65")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly List<RenderStackPlayerVolume> _playerVolumes;

    [Token(Token = "0x4000F66")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly List<RenderStackVolumeZone> _zoneBuffer;

    [Token(Token = "0x4000F67")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly Dictionary<Type, Type> _errors;

    [Token(Token = "0x4000F68")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly VolumeSpatialData _spatial;

    [Token(Token = "0x4000F69")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly VolumeBlendQuery _query;

    [Token(Token = "0x4000F6A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly Action _invalidateProperties;

    [Token(Token = "0x4000F6B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly Action _invalidateValues;

    [Token(Token = "0x4000F6C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private VolumePropertySet _properties;

    [Token(Token = "0x4000F6D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private RenderStack _renderStack;

    [Token(Token = "0x4000F6E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private Transform _source;

    [Token(Token = "0x4000F6F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private RenderStackVolume _globalVolume;

    [Token(Token = "0x4000F70")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private bool _globalAssigned;

    [Token(Token = "0x4000F71")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x71")]
    private bool _structureDirty;

    [Token(Token = "0x4000F72")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x72")]
    private bool _propertiesDirty;

    [Token(Token = "0x4000F73")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x73")]
    private bool _geometryDirty;

    [Token(Token = "0x4000F74")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
    private bool _bindingsDirty;

    [Token(Token = "0x4000F75")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x75")]
    private bool _valuesDirty;

    [Token(Token = "0x4000F76")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x76")]
    private bool _blendsDirty;

    [Token(Token = "0x4000F77")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x77")]
    private bool _resolved;

    [Token(Token = "0x4000F78")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private bool _resolvedWithSource;

    [Token(Token = "0x4000F79")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x79")]
    private bool _disposed;

    [Token(Token = "0x4000F7A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    private float3 _resolvedPosition;

    [Token(Token = "0x4000F7B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private uint _resolvedGeometryVersion;

    [Token(Token = "0x4000F7C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private static Action<RenderStackVolumeSystem> m_Attached;

    [Token(Token = "0x4000F7D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private Action m_Disposed;

    [Token(Token = "0x4000F7E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private Action m_GlobalRemoved;

    [Token(Token = "0x4000F7F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private Action<IReadOnlyDictionary<Type, Type>> m_BuildComplete;

    [Token(Token = "0x1700065D")]
    public IReadOnlyList<RenderStackVolume> Volumes
    {
        [Token(Token = "0x6000F66")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F66 token=0x6000F66 RVA=0x747140"); }
    }

    [Token(Token = "0x1700065E")]
    public RenderStack Stack
    {
        [Token(Token = "0x6000F67")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x06000F67 nativeRVA=0x722750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._renderStack;
        }
    }

    [Token(Token = "0x1700065F")]
    public RenderStackVolume GlobalVolume
    {
        [Token(Token = "0x6000F68")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x06000F68 nativeRVA=0x722830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._globalVolume;
        }
        [Token(Token = "0x6000F69")]
        [Address(RVA = "0x4B46750", Offset = "0x4B45150", VA = "0x184B46750")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F69 token=0x6000F69 RVA=0x4B46750"); }
    }

    [Token(Token = "0x17000660")]
    public IReadOnlyList<RenderStackPlayerVolume> PlayerVolumes
    {
        [Token(Token = "0x6000F6A")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F6A token=0x6000F6A RVA=0x765DD0"); }
    }

    [Token(Token = "0x17000661")]
    public Transform Source
    {
        [Token(Token = "0x6000F6B")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x06000F6B nativeRVA=0x7227C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._source;
        }
        [Token(Token = "0x6000F6C")]
        [Address(RVA = "0x4B468C0", Offset = "0x4B452C0", VA = "0x184B468C0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F6C token=0x6000F6C RVA=0x4B468C0"); }
    }

    [Token(Token = "0x14000015")]
    internal static event Action<RenderStackVolumeSystem> Attached
    {
        [Token(Token = "0x6000F6D")]
        [Address(RVA = "0x4B46A30", Offset = "0x4B45430", VA = "0x184B46A30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F6D token=0x6000F6D RVA=0x4B46A30"); }
        [Token(Token = "0x6000F6E")]
        [Address(RVA = "0x4B46BA0", Offset = "0x4B455A0", VA = "0x184B46BA0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F6E token=0x6000F6E RVA=0x4B46BA0"); }
    }

    [Token(Token = "0x14000016")]
    public event Action Disposed
    {
        [Token(Token = "0x6000F6F")]
        [Address(RVA = "0x4B46D10", Offset = "0x4B45710", VA = "0x184B46D10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F6F token=0x6000F6F RVA=0x4B46D10"); }
        [Token(Token = "0x6000F70")]
        [Address(RVA = "0x4B46E10", Offset = "0x4B45810", VA = "0x184B46E10")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F70 token=0x6000F70 RVA=0x4B46E10"); }
    }

    [Token(Token = "0x14000017")]
    internal event Action GlobalRemoved
    {
        [Token(Token = "0x6000F71")]
        [Address(RVA = "0x4B46F10", Offset = "0x4B45910", VA = "0x184B46F10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F71 token=0x6000F71 RVA=0x4B46F10"); }
        [Token(Token = "0x6000F72")]
        [Address(RVA = "0x4B47010", Offset = "0x4B45A10", VA = "0x184B47010")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F72 token=0x6000F72 RVA=0x4B47010"); }
    }

    [Token(Token = "0x14000018")]
    internal event Action<IReadOnlyDictionary<Type, Type>> BuildComplete
    {
        [Token(Token = "0x6000F73")]
        [Address(RVA = "0x4B47110", Offset = "0x4B45B10", VA = "0x184B47110")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F73 token=0x6000F73 RVA=0x4B47110"); }
        [Token(Token = "0x6000F74")]
        [Address(RVA = "0x4B47230", Offset = "0x4B45C30", VA = "0x184B47230")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F74 token=0x6000F74 RVA=0x4B47230"); }
    }

    [Token(Token = "0x6000F75")]
    [Address(RVA = "0x4B47350", Offset = "0x4B45D50", VA = "0x184B47350")]
    public RenderStackVolumeSystem([Optional] Transform source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F75 token=0x6000F75 RVA=0x4B47350");
    }

    [Token(Token = "0x6000F76")]
    [Address(RVA = "0x4B478F0", Offset = "0x4B462F0", VA = "0x184B478F0")]
    internal void Attach(RenderStack renderStack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F76 token=0x6000F76 RVA=0x4B478F0");
    }

    [Token(Token = "0x6000F77")]
    [Address(RVA = "0x4B47B30", Offset = "0x4B46530", VA = "0x184B47B30")]
    internal void Add(RenderStackVolume volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F77 token=0x6000F77 RVA=0x4B47B30");
    }

    [Token(Token = "0x6000F78")]
    [Address(RVA = "0x4B47E20", Offset = "0x4B46820", VA = "0x184B47E20")]
    internal void Remove(RenderStackVolume volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F78 token=0x6000F78 RVA=0x4B47E20");
    }

    [Token(Token = "0x6000F79")]
    [Address(RVA = "0x4B48070", Offset = "0x4B46A70", VA = "0x184B48070")]
    public void AddPlayerVolume(RenderStackPlayerVolume volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F79 token=0x6000F79 RVA=0x4B48070");
    }

    [Token(Token = "0x6000F7A")]
    [Address(RVA = "0x4B482E0", Offset = "0x4B46CE0", VA = "0x184B482E0")]
    public void RemovePlayerVolume(RenderStackPlayerVolume volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F7A token=0x6000F7A RVA=0x4B482E0");
    }

    [Token(Token = "0x6000F7B")]
    [Address(RVA = "0x4B48370", Offset = "0x4B46D70", VA = "0x184B48370")]
    public void NotifyZonesChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F7B token=0x6000F7B RVA=0x4B48370");
    }

    [Token(Token = "0x6000F7C")]
    [Address(RVA = "0x4B48790", Offset = "0x4B47190", VA = "0x184B48790")]
    internal void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F7C token=0x6000F7C RVA=0x4B48790");
    }

    [Token(Token = "0x6000F7D")]
    [Address(RVA = "0x4B48EC0", Offset = "0x4B478C0", VA = "0x184B48EC0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F7D token=0x6000F7D RVA=0x4B48EC0");
    }

    [Token(Token = "0x6000F7E")]
    [Address(RVA = "0x4B496F0", Offset = "0x4B480F0", VA = "0x184B496F0")]
    private void RebuildData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F7E token=0x6000F7E RVA=0x4B496F0");
    }

    [Token(Token = "0x6000F7F")]
    [Address(RVA = "0x4B49840", Offset = "0x4B48240", VA = "0x184B49840")]
    private void Build()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F7F token=0x6000F7F RVA=0x4B49840");
    }

    [Token(Token = "0x6000F80")]
    [Address(RVA = "0x4B49BB0", Offset = "0x4B485B0", VA = "0x184B49BB0")]
    private void BindStates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F80 token=0x6000F80 RVA=0x4B49BB0");
    }

    [Token(Token = "0x6000F81")]
    [Address(RVA = "0x4B49BF0", Offset = "0x4B485F0", VA = "0x184B49BF0")]
    private void OnCamerasChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F81 token=0x6000F81 RVA=0x4B49BF0");
    }

    [Token(Token = "0x6000F82")]
    [Address(RVA = "0x4B49C00", Offset = "0x4B48600", VA = "0x184B49C00")]
    private void InvalidateValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F82 token=0x6000F82 RVA=0x4B49C00");
    }

    [Token(Token = "0x6000F83")]
    private void SetVolume<T>(ref T field, T value)
        where T : RenderStackVolume
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F83 token=0x6000F83 RVA=unavailable");
    }

    [Token(Token = "0x6000F84")]
    [Address(RVA = "0x4B49C10", Offset = "0x4B48610", VA = "0x184B49C10")]
    private void Subscribe(RenderStackVolume volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F84 token=0x6000F84 RVA=0x4B49C10");
    }

    [Token(Token = "0x6000F85")]
    [Address(RVA = "0x4B49C60", Offset = "0x4B48660", VA = "0x184B49C60")]
    private void Unsubscribe(RenderStackVolume volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F85 token=0x6000F85 RVA=0x4B49C60");
    }

    [Token(Token = "0x6000F86")]
    [Address(RVA = "0x4B49CB0", Offset = "0x4B486B0", VA = "0x184B49CB0")]
    private void RemoveDestroyedPlayerVolumes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F86 token=0x6000F86 RVA=0x4B49CB0");
    }

    [Token(Token = "0x6000F87")]
    [Address(RVA = "0x4B49E80", Offset = "0x4B48880", VA = "0x184B49E80")]
    private void SortPlayerVolumes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F87 token=0x6000F87 RVA=0x4B49E80");
    }

    [Token(Token = "0x6000F88")]
    [Address(RVA = "0x4B4A010", Offset = "0x4B48A10", VA = "0x184B4A010")]
    private void InvalidateProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F88 token=0x6000F88 RVA=0x4B4A010");
    }

    [Token(Token = "0x6000F89")]
    [Address(RVA = "0x4B4A020", Offset = "0x4B48A20", VA = "0x184B4A020")]
    private void Invalidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F89 token=0x6000F89 RVA=0x4B4A020");
    }

    [Token(Token = "0x6000F8A")]
    [Address(RVA = "0x4B4A060", Offset = "0x4B48A60", VA = "0x184B4A060")]
    static RenderStackVolumeSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F8A token=0x6000F8A RVA=0x4B4A060");
    }
}
