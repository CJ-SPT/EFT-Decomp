// RECONSTRUCTED GAME SOURCE. Original declarations and native-backed managed bodies.
// Evidence: evidence/renderstack-volume-system-recovery.json and evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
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
    private static readonly ProfilerMarker UpdateMarker = new ProfilerMarker("[rs] Volumes.Update");

    [Token(Token = "0x4000F63")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly ProfilerMarker RebuildMarker = new ProfilerMarker("[rs] Volumes.Rebuild");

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
        get
        {
            // Reimplemented token=0x06000F66 nativeRVA=0x747140.
            // Evidence: evidence/renderstack-volume-system-recovery.json.
            return _volumes;
        }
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
        set
        {
            // Reimplemented token=0x06000F69 nativeRVA=0x4B46750.
            // Evidence: evidence/renderstack-volume-system-recovery.json.
            if (value && !value.IsGlobal)
            {
                throw new ArgumentException("value", "GlobalVolume must be a global volume");
            }
            SetVolume(ref _globalVolume, value);
            _globalAssigned = true;
        }
    }

    [Token(Token = "0x17000660")]
    public IReadOnlyList<RenderStackPlayerVolume> PlayerVolumes
    {
        [Token(Token = "0x6000F6A")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000F6A nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-volume-system-recovery.json.
            return _playerVolumes;
        }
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
        set
        {
            // Reimplemented token=0x06000F6C nativeRVA=0x4B468C0.
            // Evidence: evidence/renderstack-volume-system-recovery.json.
            if (_source == value)
            {
                return;
            }
            _source = value;
            _resolved = false;
        }
    }

    [Token(Token = "0x14000015")]
    internal static event Action<RenderStackVolumeSystem> Attached
    {
        [Token(Token = "0x6000F6D")]
        [Address(RVA = "0x4B46A30", Offset = "0x4B45430", VA = "0x184B46A30")]
        [CompilerGenerated]
        add
        {
            // Reimplemented token=0x06000F6D nativeRVA=0x4B46A30.
            // Evidence: evidence/renderstack-volume-system-recovery.json.
            Action<RenderStackVolumeSystem> current = m_Attached;
            Action<RenderStackVolumeSystem> previous;
            do
            {
                previous = current;
                Action<RenderStackVolumeSystem> updated = (Action<RenderStackVolumeSystem>)Delegate.Combine(previous, value);
                current = Interlocked.CompareExchange(ref m_Attached, updated, previous);
            } while (!ReferenceEquals(current, previous));
        }
        [Token(Token = "0x6000F6E")]
        [Address(RVA = "0x4B46BA0", Offset = "0x4B455A0", VA = "0x184B46BA0")]
        [CompilerGenerated]
        remove
        {
            // Reimplemented token=0x06000F6E nativeRVA=0x4B46BA0.
            // Evidence: evidence/renderstack-volume-system-recovery.json.
            Action<RenderStackVolumeSystem> current = m_Attached;
            Action<RenderStackVolumeSystem> previous;
            do
            {
                previous = current;
                Action<RenderStackVolumeSystem> updated = (Action<RenderStackVolumeSystem>)Delegate.Remove(previous, value);
                current = Interlocked.CompareExchange(ref m_Attached, updated, previous);
            } while (!ReferenceEquals(current, previous));
        }
    }

    [Token(Token = "0x14000016")]
    public event Action Disposed
    {
        [Token(Token = "0x6000F6F")]
        [Address(RVA = "0x4B46D10", Offset = "0x4B45710", VA = "0x184B46D10")]
        [CompilerGenerated]
        add
        {
            // Reimplemented token=0x06000F6F nativeRVA=0x4B46D10.
            // Evidence: evidence/renderstack-volume-system-recovery.json.
            Action current = m_Disposed;
            Action previous;
            do
            {
                previous = current;
                Action updated = (Action)Delegate.Combine(previous, value);
                current = Interlocked.CompareExchange(ref m_Disposed, updated, previous);
            } while (!ReferenceEquals(current, previous));
        }
        [Token(Token = "0x6000F70")]
        [Address(RVA = "0x4B46E10", Offset = "0x4B45810", VA = "0x184B46E10")]
        [CompilerGenerated]
        remove
        {
            // Reimplemented token=0x06000F70 nativeRVA=0x4B46E10.
            // Evidence: evidence/renderstack-volume-system-recovery.json.
            Action current = m_Disposed;
            Action previous;
            do
            {
                previous = current;
                Action updated = (Action)Delegate.Remove(previous, value);
                current = Interlocked.CompareExchange(ref m_Disposed, updated, previous);
            } while (!ReferenceEquals(current, previous));
        }
    }

    [Token(Token = "0x14000017")]
    internal event Action GlobalRemoved
    {
        [Token(Token = "0x6000F71")]
        [Address(RVA = "0x4B46F10", Offset = "0x4B45910", VA = "0x184B46F10")]
        [CompilerGenerated]
        add
        {
            // Reimplemented token=0x06000F71 nativeRVA=0x4B46F10.
            // Evidence: evidence/renderstack-volume-system-recovery.json.
            Action current = m_GlobalRemoved;
            Action previous;
            do
            {
                previous = current;
                Action updated = (Action)Delegate.Combine(previous, value);
                current = Interlocked.CompareExchange(ref m_GlobalRemoved, updated, previous);
            } while (!ReferenceEquals(current, previous));
        }
        [Token(Token = "0x6000F72")]
        [Address(RVA = "0x4B47010", Offset = "0x4B45A10", VA = "0x184B47010")]
        [CompilerGenerated]
        remove
        {
            // Reimplemented token=0x06000F72 nativeRVA=0x4B47010.
            // Evidence: evidence/renderstack-volume-system-recovery.json.
            Action current = m_GlobalRemoved;
            Action previous;
            do
            {
                previous = current;
                Action updated = (Action)Delegate.Remove(previous, value);
                current = Interlocked.CompareExchange(ref m_GlobalRemoved, updated, previous);
            } while (!ReferenceEquals(current, previous));
        }
    }

    [Token(Token = "0x14000018")]
    internal event Action<IReadOnlyDictionary<Type, Type>> BuildComplete
    {
        [Token(Token = "0x6000F73")]
        [Address(RVA = "0x4B47110", Offset = "0x4B45B10", VA = "0x184B47110")]
        [CompilerGenerated]
        add
        {
            // Reimplemented token=0x06000F73 nativeRVA=0x4B47110.
            // Evidence: evidence/renderstack-volume-system-recovery.json.
            Action<IReadOnlyDictionary<Type, Type>> current = m_BuildComplete;
            Action<IReadOnlyDictionary<Type, Type>> previous;
            do
            {
                previous = current;
                Action<IReadOnlyDictionary<Type, Type>> updated =
                    (Action<IReadOnlyDictionary<Type, Type>>)Delegate.Combine(previous, value);
                current = Interlocked.CompareExchange(ref m_BuildComplete, updated, previous);
            } while (!ReferenceEquals(current, previous));
        }
        [Token(Token = "0x6000F74")]
        [Address(RVA = "0x4B47230", Offset = "0x4B45C30", VA = "0x184B47230")]
        [CompilerGenerated]
        remove
        {
            // Reimplemented token=0x06000F74 nativeRVA=0x4B47230.
            // Evidence: evidence/renderstack-volume-system-recovery.json.
            Action<IReadOnlyDictionary<Type, Type>> current = m_BuildComplete;
            Action<IReadOnlyDictionary<Type, Type>> previous;
            do
            {
                previous = current;
                Action<IReadOnlyDictionary<Type, Type>> updated = (Action<IReadOnlyDictionary<Type, Type>>)Delegate.Remove(previous, value);
                current = Interlocked.CompareExchange(ref m_BuildComplete, updated, previous);
            } while (!ReferenceEquals(current, previous));
        }
    }

    [Token(Token = "0x6000F75")]
    [Address(RVA = "0x4B47350", Offset = "0x4B45D50", VA = "0x184B47350")]
    public RenderStackVolumeSystem([Optional] Transform source)
    {
        // Reimplemented token=0x06000F75 nativeRVA=0x4B47350.
        // Evidence: evidence/renderstack-volume-system-recovery.json.
        _volumes = new List<RenderStackVolume>();
        _playerVolumes = new List<RenderStackPlayerVolume>();
        _zoneBuffer = new List<RenderStackVolumeZone>();
        _errors = new Dictionary<Type, Type>();
        _spatial = new VolumeSpatialData();
        _query = new VolumeBlendQuery();
        _properties = new VolumePropertySet();
        _bindingsDirty = true;
        _source = source;
        _invalidateProperties = InvalidateProperties;
        _invalidateValues = InvalidateValues;
    }

    [Token(Token = "0x6000F76")]
    [Address(RVA = "0x4B478F0", Offset = "0x4B462F0", VA = "0x184B478F0")]
    internal void Attach(RenderStack renderStack)
    {
        // Reimplemented token=0x06000F76 nativeRVA=0x4B478F0.
        // Evidence: evidence/renderstack-volume-system-recovery.json.
        if (_disposed)
        {
            throw new ObjectDisposedException("RenderStackVolumeSystem");
        }
        if (renderStack == null)
        {
            throw new ArgumentNullException("renderStack");
        }
        if (!ReferenceEquals(renderStack.Volumes, this))
        {
            throw new InvalidOperationException("Volume system must belong to its RenderStack");
        }
        if (_renderStack != null)
        {
            throw new InvalidOperationException("Volume system already belongs to a RenderStack");
        }
        _renderStack = renderStack;
        renderStack.CamerasChanged += OnCamerasChanged;
        m_Attached?.Invoke(this);
    }

    [Token(Token = "0x6000F77")]
    [Address(RVA = "0x4B47B30", Offset = "0x4B46530", VA = "0x184B47B30")]
    internal void Add(RenderStackVolume volume)
    {
        // Reimplemented token=0x06000F77 nativeRVA=0x4B47B30.
        // Evidence: evidence/renderstack-volume-system-recovery.json.
        if (_disposed)
        {
            throw new ObjectDisposedException("RenderStackVolumeSystem");
        }
        if (volume.IsGlobal && !_globalAssigned && _globalVolume)
        {
            throw new InvalidOperationException("Volume system already contains Global Volume '" + _globalVolume.name + "'");
        }
        _volumes.Add(volume);
        if (volume.IsLocal)
        {
            volume.ConfigurationChanged += Invalidate;
            volume.ValuesChanged += InvalidateValues;
        }
        else if (!_globalAssigned)
        {
            SetVolume(ref _globalVolume, volume);
        }
        Invalidate();
    }

    [Token(Token = "0x6000F78")]
    [Address(RVA = "0x4B47E20", Offset = "0x4B46820", VA = "0x184B47E20")]
    internal void Remove(RenderStackVolume volume)
    {
        // Reimplemented token=0x06000F78 nativeRVA=0x4B47E20.
        // Evidence: evidence/renderstack-volume-system-recovery.json.
        if (!_volumes.Remove(volume))
        {
            return;
        }
        if (volume.IsLocal)
        {
            volume.ConfigurationChanged -= Invalidate;
            volume.ValuesChanged -= InvalidateValues;
        }
        bool globalRemoved = !_globalAssigned && (object)_globalVolume != null && _globalVolume == volume;
        if (globalRemoved)
        {
            SetVolume(ref _globalVolume, (RenderStackVolume)null);
        }
        Invalidate();
        if (globalRemoved && !_disposed)
        {
            m_GlobalRemoved?.Invoke();
        }
    }

    [Token(Token = "0x6000F79")]
    [Address(RVA = "0x4B48070", Offset = "0x4B46A70", VA = "0x184B48070")]
    public void AddPlayerVolume(RenderStackPlayerVolume volume)
    {
        // Reimplemented token=0x06000F79 nativeRVA=0x4B48070.
        // Evidence: evidence/renderstack-volume-system-recovery.json.
        if (_disposed)
        {
            throw new ObjectDisposedException("RenderStackVolumeSystem");
        }
        if (!volume)
        {
            throw new ArgumentNullException("volume");
        }
        if (_playerVolumes.Contains(volume))
        {
            return;
        }
        _playerVolumes.Add(volume);
        Subscribe(volume);
        _propertiesDirty = true;
    }

    [Token(Token = "0x6000F7A")]
    [Address(RVA = "0x4B482E0", Offset = "0x4B46CE0", VA = "0x184B482E0")]
    public void RemovePlayerVolume(RenderStackPlayerVolume volume)
    {
        // Reimplemented token=0x06000F7A nativeRVA=0x4B482E0.
        // Evidence: evidence/renderstack-volume-system-recovery.json.
        if (_playerVolumes.Remove(volume))
        {
            Unsubscribe(volume);
            _propertiesDirty = true;
        }
    }

    [Token(Token = "0x6000F7B")]
    [Address(RVA = "0x4B48370", Offset = "0x4B46D70", VA = "0x184B48370")]
    public void NotifyZonesChanged()
    {
        // Reimplemented token=0x06000F7B nativeRVA=0x4B48370.
        // Evidence: evidence/renderstack-volume-system-recovery.json.
        _zoneBuffer.Clear();
        foreach (RenderStackVolume volume in _volumes)
        {
            _zoneBuffer.AddRange(volume.Zones);
        }
        foreach (RenderStackVolumeZone zone in _zoneBuffer)
        {
            zone.BindTo(zone.FindVolume());
        }
        _zoneBuffer.Clear();
        if (!_structureDirty && _spatial.ZoneCount != 0)
        {
            _geometryDirty = true;
            _resolved = false;
        }
    }

    [Token(Token = "0x6000F7C")]
    [Address(RVA = "0x4B48790", Offset = "0x4B47190", VA = "0x184B48790")]
    internal void Update()
    {
        // Reimplemented token=0x06000F7C nativeRVA=0x4B48790.
        // Evidence: evidence/renderstack-volume-system-recovery.json.
        using (UpdateMarker.Auto())
        {
            if ((object)_globalVolume != null && !_globalVolume)
            {
                SetVolume(ref _globalVolume, (RenderStackVolume)null);
            }
            RemoveDestroyedPlayerVolumes();
            if (_structureDirty || _propertiesDirty || _geometryDirty)
            {
                RebuildData();
            }
            if (_properties.IsEmpty)
            {
                return;
            }
            if (_bindingsDirty)
            {
                BindStates();
            }
            bool baselineChanged = _properties.BaselineChanged();
            bool withSource = _source;
            bool withZones = withSource && _spatial.ZoneCount > 0;
            float3 position = withZones ? (float3)_source.position : default;
            bool playersChanged = _query.SetPlayers(_properties.Players);
            bool queryZones = !_resolved || withSource != _resolvedWithSource || _resolvedGeometryVersion != _spatial.Version;
            if (!queryZones && withZones)
            {
                queryZones = math.lengthsq(_resolvedPosition - position) > PositionEpsilonSq;
            }
            if (queryZones || _blendsDirty || playersChanged)
            {
                int hitCount = withZones && queryZones ? _spatial.Find(position) : 0;
                _query.Resolve(_spatial, _properties, position, hitCount, queryZones);
                _properties.Blend(_query.Blends);
                _resolvedPosition = position;
                _resolvedGeometryVersion = _spatial.Version;
                _resolvedWithSource = withSource;
                _resolved = true;
            }
            else if (_valuesDirty)
            {
                _properties.Blend(_query.Blends);
            }
            else if (baselineChanged)
            {
                _properties.Evaluate();
            }
            else
            {
                return;
            }
            _valuesDirty = false;
            _blendsDirty = false;
            _properties.Apply();
        }
    }

    [Token(Token = "0x6000F7D")]
    [Address(RVA = "0x4B48EC0", Offset = "0x4B478C0", VA = "0x184B48EC0", Slot = "4")]
    public void Dispose()
    {
        // Reimplemented token=0x06000F7D nativeRVA=0x4B48EC0.
        // Evidence: evidence/renderstack-volume-system-recovery.json.
        if (_disposed)
        {
            return;
        }
        _disposed = true;
        if (_renderStack != null)
        {
            _renderStack.CamerasChanged -= OnCamerasChanged;
        }
        _spatial.Dispose();
        _query.Dispose();
        for (int i = _volumes.Count - 1; i >= 0; i--)
        {
            RenderStackVolume volume = _volumes[i];
            volume.ConfigurationChanged -= Invalidate;
            volume.ValuesChanged -= InvalidateValues;
            volume.Unregister();
        }
        _volumes.Clear();
        _zoneBuffer.Clear();
        SetVolume(ref _globalVolume, (RenderStackVolume)null);
        foreach (RenderStackPlayerVolume volume in _playerVolumes)
        {
            Unsubscribe(volume);
        }
        _playerVolumes.Clear();
        _source = null;
        _properties.Dispose();
        _errors.Clear();
        _renderStack = null;
        m_Disposed?.Invoke();
        m_Disposed = null;
        m_GlobalRemoved = null;
        m_BuildComplete = null;
    }

    [Token(Token = "0x6000F7E")]
    [Address(RVA = "0x4B496F0", Offset = "0x4B480F0", VA = "0x184B496F0")]
    private void RebuildData()
    {
        // Reimplemented token=0x06000F7E nativeRVA=0x4B496F0.
        // Evidence: evidence/renderstack-volume-system-recovery.json.
        using (RebuildMarker.Auto())
        {
            if (_structureDirty || _propertiesDirty)
            {
                Build();
            }
            else if (_geometryDirty)
            {
                _spatial.Rebuild();
                _resolved = false;
            }
            _geometryDirty = false;
        }
    }

    [Token(Token = "0x6000F7F")]
    [Address(RVA = "0x4B49840", Offset = "0x4B48240", VA = "0x184B49840")]
    private void Build()
    {
        // Reimplemented token=0x06000F7F nativeRVA=0x4B49840.
        // Evidence: evidence/renderstack-volume-system-recovery.json.
        bool resetZones = _structureDirty || !_spatial.Volumes.IsCreated;
        if (resetZones)
        {
            VolumePropertySet previous = _properties;
            _properties = new VolumePropertySet();
            try
            {
                _properties.Build(_volumes, _renderStack);
                SortPlayerVolumes();
                _properties.SetVolumes(_globalVolume, _playerVolumes, _renderStack, _errors);
                _spatial.Build(_volumes, _properties.Ranges);
            }
            finally
            {
                previous.Dispose();
            }
            _resolved = false;
            _bindingsDirty = false;
        }
        else
        {
            SortPlayerVolumes();
            _properties.SetVolumes(_globalVolume, _playerVolumes, _renderStack, _errors);
            if (_geometryDirty)
            {
                _spatial.Rebuild();
                _resolved = false;
            }
        }
        _query.Prepare(_volumes.Count, _properties.StateCount, _properties.Data.Length, resetZones);
        _structureDirty = false;
        _propertiesDirty = false;
        _blendsDirty = true;
        m_BuildComplete?.Invoke(_errors);
    }

    [Token(Token = "0x6000F80")]
    [Address(RVA = "0x4B49BB0", Offset = "0x4B485B0", VA = "0x184B49BB0")]
    private void BindStates()
    {
        // Reimplemented token=0x06000F80 nativeRVA=0x4B49BB0.
        // Evidence: evidence/renderstack-volume-system-recovery.json.
        _properties.Bind(_renderStack);
        _bindingsDirty = false;
        _resolved = false;
    }

    [Token(Token = "0x6000F81")]
    [Address(RVA = "0x4B49BF0", Offset = "0x4B485F0", VA = "0x184B49BF0")]
    private void OnCamerasChanged()
    {
        // Reimplemented token=0x06000F81 nativeRVA=0x4B49BF0.
        // Evidence: evidence/renderstack-volume-system-recovery.json.
        _bindingsDirty = true;
    }

    [Token(Token = "0x6000F82")]
    [Address(RVA = "0x4B49C00", Offset = "0x4B48600", VA = "0x184B49C00")]
    private void InvalidateValues()
    {
        // Reimplemented token=0x06000F82 nativeRVA=0x4B49C00.
        // Evidence: evidence/renderstack-volume-system-recovery.json.
        _valuesDirty = true;
    }

    [Token(Token = "0x6000F83")]
    private void SetVolume<T>(ref T field, T value)
        where T : RenderStackVolume
    {
        // Reimplemented token=0x06000F83; native variants in evidence/renderstack-volume-system-native.json.
        // Evidence: evidence/renderstack-volume-system-recovery.json.
        if (_disposed && value)
        {
            throw new ObjectDisposedException("RenderStackVolumeSystem");
        }
        if (((object)field == null && (object)value == null) || (value && field == value))
        {
            return;
        }
        if ((object)field != null)
        {
            Unsubscribe(field);
        }
        field = value;
        if (field)
        {
            Subscribe(field);
        }
        _propertiesDirty = true;
    }

    [Token(Token = "0x6000F84")]
    [Address(RVA = "0x4B49C10", Offset = "0x4B48610", VA = "0x184B49C10")]
    private void Subscribe(RenderStackVolume volume)
    {
        // Reimplemented token=0x06000F84 nativeRVA=0x4B49C10.
        // Evidence: evidence/renderstack-volume-system-recovery.json.
        volume.ConfigurationChanged += _invalidateProperties;
        volume.ValuesChanged += _invalidateValues;
    }

    [Token(Token = "0x6000F85")]
    [Address(RVA = "0x4B49C60", Offset = "0x4B48660", VA = "0x184B49C60")]
    private void Unsubscribe(RenderStackVolume volume)
    {
        // Reimplemented token=0x06000F85 nativeRVA=0x4B49C60.
        // Evidence: evidence/renderstack-volume-system-recovery.json.
        volume.ConfigurationChanged -= _invalidateProperties;
        volume.ValuesChanged -= _invalidateValues;
    }

    [Token(Token = "0x6000F86")]
    [Address(RVA = "0x4B49CB0", Offset = "0x4B486B0", VA = "0x184B49CB0")]
    private void RemoveDestroyedPlayerVolumes()
    {
        // Reimplemented token=0x06000F86 nativeRVA=0x4B49CB0.
        // Evidence: evidence/renderstack-volume-system-recovery.json.
        for (int i = _playerVolumes.Count - 1; i >= 0; i--)
        {
            RenderStackPlayerVolume volume = _playerVolumes[i];
            if (!volume)
            {
                _playerVolumes.RemoveAt(i);
                Unsubscribe(volume);
                _propertiesDirty = true;
            }
        }
    }

    [Token(Token = "0x6000F87")]
    [Address(RVA = "0x4B49E80", Offset = "0x4B48880", VA = "0x184B49E80")]
    private void SortPlayerVolumes()
    {
        // Reimplemented token=0x06000F87 nativeRVA=0x4B49E80.
        // Evidence: evidence/renderstack-volume-system-recovery.json.
        for (int i = 1; i < _playerVolumes.Count; i++)
        {
            RenderStackPlayerVolume volume = _playerVolumes[i];
            int index = i;
            while (index > 0 && _playerVolumes[index - 1].Priority < volume.Priority)
            {
                _playerVolumes[index] = _playerVolumes[index - 1];
                index--;
            }
            _playerVolumes[index] = volume;
        }
    }

    [Token(Token = "0x6000F88")]
    [Address(RVA = "0x4B4A010", Offset = "0x4B48A10", VA = "0x184B4A010")]
    private void InvalidateProperties()
    {
        // Reimplemented token=0x06000F88 nativeRVA=0x4B4A010.
        // Evidence: evidence/renderstack-volume-system-recovery.json.
        _propertiesDirty = true;
    }

    [Token(Token = "0x6000F89")]
    [Address(RVA = "0x4B4A020", Offset = "0x4B48A20", VA = "0x184B4A020")]
    private void Invalidate()
    {
        // Reimplemented token=0x06000F89 nativeRVA=0x4B4A020.
        // Evidence: evidence/renderstack-volume-system-recovery.json.
        if (!_structureDirty)
        {
            _structureDirty = true;
            _geometryDirty = false;
            _resolved = false;
            _spatial.Invalidate();
        }
    }

    // Original generated static initializer: token=0x06000F8A, nativeRVA=0x4B4A060.
    // Its two marker assignments are field initializers above, preserving original BeforeFieldInit.
    // Evidence: evidence/renderstack-volume-system-recovery.json.
}
