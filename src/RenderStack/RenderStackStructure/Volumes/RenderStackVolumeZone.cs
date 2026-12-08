// REVIEWED GAME SOURCE. Volume component behavior recovered from native code.
// Evidence: evidence/renderstack-volume-components-recovery.json and renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Token(Token = "0x2000233")]
[ExecuteAlways]
[DisallowMultipleComponent]
[AddComponentMenu("")]
public sealed class RenderStackVolumeZone : MonoBehaviour
{
    [Token(Token = "0x2000234")]
    public enum Corner
    {
        [Token(Token = "0x4000F88")]
        BottomBackLeft,

        [Token(Token = "0x4000F89")]
        BottomBackRight,

        [Token(Token = "0x4000F8A")]
        BottomFrontLeft,

        [Token(Token = "0x4000F8B")]
        BottomFrontRight,

        [Token(Token = "0x4000F8C")]
        TopBackLeft,

        [Token(Token = "0x4000F8D")]
        TopBackRight,

        [Token(Token = "0x4000F8E")]
        TopFrontLeft,

        [Token(Token = "0x4000F8F")]
        TopFrontRight,
    }

    [Token(Token = "0x4000F80")]
    public const int CornerCount = 8;

    [Token(Token = "0x4000F81")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Vector4 _bottomOpacity = Vector4.one;

    [Token(Token = "0x4000F82")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Vector4 _topOpacity = Vector4.one;

    [Token(Token = "0x4000F83")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [SerializeField]
    [Min(0f)]
    private float _blendDistance;

    [Token(Token = "0x4000F84")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private RenderStackVolume _volume;

    [Token(Token = "0x4000F85")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action<RenderStackVolumeZone> m_BlendChanged;

    [Token(Token = "0x4000F86")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action<RenderStackVolumeZone, VolumeZoneGeometry.Data> m_GeometryChanged;

    [Token(Token = "0x17000662")]
    public RenderStackVolume Volume
    {
        [Token(Token = "0x6000F8B")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x06000F8B nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._volume;
        }
    }

    [Token(Token = "0x17000663")]
    public float BlendDistance
    {
        [Token(Token = "0x6000F8C")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x06000F8C nativeRVA=0x715F40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blendDistance;
        }
        [Token(Token = "0x6000F8D")]
        [Address(RVA = "0x4B4A110", Offset = "0x4B48B10", VA = "0x184B4A110")]
        set
        {
            // Reimplemented token=0x06000F8D nativeRVA=0x4B4A110.
            // Evidence: evidence/renderstack-volume-components-native.json.
            float distance = Mathf.Max(0f, value);
            if (_blendDistance == distance)
            {
                return;
            }
            VolumeZoneGeometry.Data data = Prepare(distance);
            Action<RenderStackVolumeZone, VolumeZoneGeometry.Data> changed = m_GeometryChanged;
            _blendDistance = distance;
            changed?.Invoke(this, data);
        }
    }

    [Token(Token = "0x17000664")]
    public Vector4 BottomOpacity
    {
        [Token(Token = "0x6000F8E")]
        [Address(RVA = "0x1167500", Offset = "0x1165F00", VA = "0x181167500")]
        get
        {
            // Reimplemented token=0x06000F8E nativeRVA=0x1167500.
            // Evidence: evidence/renderstack-volume-components-native.json.
            return _bottomOpacity;
        }
    }

    [Token(Token = "0x17000665")]
    public Vector4 TopOpacity
    {
        [Token(Token = "0x6000F8F")]
        [Address(RVA = "0xCD24C0", Offset = "0xCD0EC0", VA = "0x180CD24C0")]
        get
        {
            // Reimplemented token=0x06000F8F nativeRVA=0xCD24C0.
            // Evidence: evidence/renderstack-volume-components-native.json.
            return _topOpacity;
        }
    }

    [Token(Token = "0x17000666")]
    public byte AllOpaque
    {
        [Token(Token = "0x6000F90")]
        [Address(RVA = "0x4B4A220", Offset = "0x4B48C20", VA = "0x184B4A220")]
        get
        {
            // Reimplemented token=0x06000F90 nativeRVA=0x4B4A220.
            // Evidence: evidence/renderstack-volume-components-native.json.
            return (byte)(
                _bottomOpacity.x == 1f
                && _bottomOpacity.y == 1f
                && _bottomOpacity.z == 1f
                && _bottomOpacity.w == 1f
                && _topOpacity.x == 1f
                && _topOpacity.y == 1f
                && _topOpacity.z == 1f
                && _topOpacity.w == 1f
                    ? 1
                    : 0
            );
        }
    }

    [Token(Token = "0x14000019")]
    internal event Action<RenderStackVolumeZone> BlendChanged
    {
        [Token(Token = "0x6000F91")]
        [Address(RVA = "0x4B4A340", Offset = "0x4B48D40", VA = "0x184B4A340")]
        [CompilerGenerated]
        add
        {
            // Reimplemented token=0x06000F91 nativeRVA=0x4B4A340.
            // Evidence: evidence/renderstack-volume-components-native.json.
            Action<RenderStackVolumeZone> previous = m_BlendChanged;
            Action<RenderStackVolumeZone> snapshot;
            do
            {
                snapshot = previous;
                Action<RenderStackVolumeZone> changed = (Action<RenderStackVolumeZone>)Delegate.Combine(snapshot, value);
                previous = Interlocked.CompareExchange(ref m_BlendChanged, changed, snapshot);
            } while (!ReferenceEquals(previous, snapshot));
        }
        [Token(Token = "0x6000F92")]
        [Address(RVA = "0x4B4A450", Offset = "0x4B48E50", VA = "0x184B4A450")]
        [CompilerGenerated]
        remove
        {
            // Reimplemented token=0x06000F92 nativeRVA=0x4B4A450.
            // Evidence: evidence/renderstack-volume-components-native.json.
            Action<RenderStackVolumeZone> previous = m_BlendChanged;
            Action<RenderStackVolumeZone> snapshot;
            do
            {
                snapshot = previous;
                Action<RenderStackVolumeZone> changed = (Action<RenderStackVolumeZone>)Delegate.Remove(snapshot, value);
                previous = Interlocked.CompareExchange(ref m_BlendChanged, changed, snapshot);
            } while (!ReferenceEquals(previous, snapshot));
        }
    }

    [Token(Token = "0x1400001A")]
    internal event Action<RenderStackVolumeZone, VolumeZoneGeometry.Data> GeometryChanged
    {
        [Token(Token = "0x6000F93")]
        [Address(RVA = "0x4B4A560", Offset = "0x4B48F60", VA = "0x184B4A560")]
        [CompilerGenerated]
        add
        {
            // Reimplemented token=0x06000F93 nativeRVA=0x4B4A560.
            // Evidence: evidence/renderstack-volume-components-native.json.
            Action<RenderStackVolumeZone, VolumeZoneGeometry.Data> previous = m_GeometryChanged;
            Action<RenderStackVolumeZone, VolumeZoneGeometry.Data> snapshot;
            do
            {
                snapshot = previous;
                Action<RenderStackVolumeZone, VolumeZoneGeometry.Data> changed =
                    (Action<RenderStackVolumeZone, VolumeZoneGeometry.Data>)Delegate.Combine(snapshot, value);
                previous = Interlocked.CompareExchange(ref m_GeometryChanged, changed, snapshot);
            } while (!ReferenceEquals(previous, snapshot));
        }
        [Token(Token = "0x6000F94")]
        [Address(RVA = "0x4B4A670", Offset = "0x4B49070", VA = "0x184B4A670")]
        [CompilerGenerated]
        remove
        {
            // Reimplemented token=0x06000F94 nativeRVA=0x4B4A670.
            // Evidence: evidence/renderstack-volume-components-native.json.
            Action<RenderStackVolumeZone, VolumeZoneGeometry.Data> previous = m_GeometryChanged;
            Action<RenderStackVolumeZone, VolumeZoneGeometry.Data> snapshot;
            do
            {
                snapshot = previous;
                Action<RenderStackVolumeZone, VolumeZoneGeometry.Data> changed =
                    (Action<RenderStackVolumeZone, VolumeZoneGeometry.Data>)Delegate.Remove(snapshot, value);
                previous = Interlocked.CompareExchange(ref m_GeometryChanged, changed, snapshot);
            } while (!ReferenceEquals(previous, snapshot));
        }
    }

    [Token(Token = "0x6000F95")]
    [Address(RVA = "0x4B4A780", Offset = "0x4B49180", VA = "0x184B4A780")]
    public void Bind([Optional] RenderStackVolume excluded)
    {
        // Reimplemented token=0x06000F95 nativeRVA=0x4B4A780.
        // Evidence: evidence/renderstack-volume-components-native.json.
        BindTo(FindVolume(excluded));
    }

    [Token(Token = "0x6000F96")]
    [Address(RVA = "0x4B4A7B0", Offset = "0x4B491B0", VA = "0x184B4A7B0")]
    public void SetOpacity(float value)
    {
        // Reimplemented token=0x06000F96 nativeRVA=0x4B4A7B0.
        // Evidence: evidence/renderstack-volume-components-native.json.
        value = Mathf.Clamp01(value);
        Vector4 opacity = new Vector4(value, value, value, value);
        SetOpacity(opacity, opacity);
    }

    [Token(Token = "0x6000F97")]
    [Address(RVA = "0x4B4A870", Offset = "0x4B49270", VA = "0x184B4A870")]
    public void SetOpacity(float bottom, float top)
    {
        // Reimplemented token=0x06000F97 nativeRVA=0x4B4A870.
        // Evidence: evidence/renderstack-volume-components-native.json.
        bottom = Mathf.Clamp01(bottom);
        top = Mathf.Clamp01(top);
        SetOpacity(new Vector4(bottom, bottom, bottom, bottom), new Vector4(top, top, top, top));
    }

    [Token(Token = "0x6000F98")]
    [Address(RVA = "0x4B4A950", Offset = "0x4B49350", VA = "0x184B4A950")]
    public void SetOpacity(Corner corner, float value)
    {
        // Reimplemented token=0x06000F98 nativeRVA=0x4B4A950.
        // Evidence: evidence/renderstack-volume-components-native.json.
        value = Mathf.Clamp01(value);
        int index = (int)corner;
        if (GetOpacity(index) == value)
        {
            return;
        }
        if (index < 4)
        {
            _bottomOpacity[index] = value;
        }
        else
        {
            _topOpacity[index - 4] = value;
        }
        m_BlendChanged?.Invoke(this);
    }

    [Token(Token = "0x6000F99")]
    [Address(RVA = "0x4B4A9E0", Offset = "0x4B493E0", VA = "0x184B4A9E0")]
    public void NotifyTransformChanged()
    {
        // Reimplemented token=0x06000F99 nativeRVA=0x4B4A9E0.
        // Evidence: evidence/renderstack-volume-components-native.json.
        VolumeZoneGeometry.Data data = Prepare();
        m_GeometryChanged?.Invoke(this, data);
    }

    [Token(Token = "0x6000F9A")]
    [Address(RVA = "0x4B4AA90", Offset = "0x4B49490", VA = "0x184B4AA90")]
    public float GetOpacity(Corner corner)
    {
        // Reimplemented token=0x06000F9A nativeRVA=0x4B4AA90.
        // Evidence: evidence/renderstack-volume-components-native.json.
        return GetOpacity((int)corner);
    }

    [Token(Token = "0x6000F9B")]
    [Address(RVA = "0x4B4AAB0", Offset = "0x4B494B0", VA = "0x184B4AAB0")]
    private void SetOpacity(Vector4 bottom, Vector4 top)
    {
        // Reimplemented token=0x06000F9B nativeRVA=0x4B4AAB0.
        // Evidence: evidence/renderstack-volume-components-native.json.
        if (
            _bottomOpacity.x == bottom.x
            && _bottomOpacity.y == bottom.y
            && _bottomOpacity.z == bottom.z
            && _bottomOpacity.w == bottom.w
            && _topOpacity.x == top.x
            && _topOpacity.y == top.y
            && _topOpacity.z == top.z
            && _topOpacity.w == top.w
        )
        {
            return;
        }
        Action<RenderStackVolumeZone> changed = m_BlendChanged;
        _bottomOpacity = bottom;
        _topOpacity = top;
        changed?.Invoke(this);
    }

    [Token(Token = "0x6000F9C")]
    [Address(RVA = "0x4B4AB70", Offset = "0x4B49570", VA = "0x184B4AB70")]
    private void BindTo(RenderStackVolume volume)
    {
        // Reimplemented token=0x06000F9C nativeRVA=0x4B4AB70.
        // Evidence: evidence/renderstack-volume-components-native.json.
        if (!isActiveAndEnabled)
        {
            volume = null;
        }
        if (ReferenceEquals(_volume, volume))
        {
            return;
        }
        if (_volume)
        {
            _volume.Remove(this);
        }
        _volume = volume;
        if (volume)
        {
            volume.Add(this);
        }
    }

    [Token(Token = "0x6000F9D")]
    [Address(RVA = "0x4B4AA90", Offset = "0x4B49490", VA = "0x184B4AA90")]
    private float GetOpacity(int corner)
    {
        // Reimplemented token=0x06000F9D nativeRVA=0x4B4AA90.
        // Evidence: evidence/renderstack-volume-components-native.json.
        return corner < 4 ? _bottomOpacity[corner] : _topOpacity[corner - 4];
    }

    [Token(Token = "0x6000F9E")]
    [Address(RVA = "0x4B4AE60", Offset = "0x4B49860", VA = "0x184B4AE60")]
    private VolumeZoneGeometry.Data Prepare()
    {
        // Reimplemented token=0x06000F9E nativeRVA=0x4B4AE60.
        // Evidence: evidence/renderstack-volume-components-native.json.
        return Prepare(_blendDistance);
    }

    [Token(Token = "0x6000F9F")]
    [Address(RVA = "0x4B4AEE0", Offset = "0x4B498E0", VA = "0x184B4AEE0")]
    private VolumeZoneGeometry.Data Prepare(float blendDistance)
    {
        // Reimplemented token=0x06000F9F nativeRVA=0x4B4AEE0.
        // Evidence: evidence/renderstack-volume-components-native.json.
        Unity.Mathematics.float4x4 localToWorld = transform.localToWorldMatrix;
        Unity.Mathematics.float4x4 worldToLocal = transform.worldToLocalMatrix;
        if (
            VolumeZoneGeometry.TryCreate(
                localToWorld,
                worldToLocal,
                blendDistance,
                _bottomOpacity,
                _topOpacity,
                out VolumeZoneGeometry.Data data,
                out VolumeZoneGeometry.Error error
            )
        )
        {
            return data;
        }
        throw new InvalidOperationException("Volume zone " + name + " has " + VolumeZoneGeometry.Message(error));
    }

    [Token(Token = "0x6000FA0")]
    [Address(RVA = "0x4B4B2B0", Offset = "0x4B49CB0", VA = "0x184B4B2B0")]
    private RenderStackVolume FindVolume([Optional] RenderStackVolume excluded)
    {
        // Reimplemented token=0x06000FA0 nativeRVA=0x4B4B2B0.
        // Evidence: evidence/renderstack-volume-components-native.json.
        if (gameObject.TryGetComponent(out RenderStackVolume volume) && !ReferenceEquals(volume, excluded))
        {
            return null;
        }
        Transform parent = transform.parent;
        while (parent)
        {
            if (parent.gameObject.TryGetComponent(out volume) && !ReferenceEquals(volume, excluded))
            {
                return volume.IsLocal ? volume : null;
            }
            parent = parent.parent;
        }
        return null;
    }

    [Token(Token = "0x6000FA1")]
    [Address(RVA = "0x4B4B4A0", Offset = "0x4B49EA0", VA = "0x184B4B4A0")]
    private void OnEnable()
    {
        // Reimplemented token=0x06000FA1 nativeRVA=0x4B4B4A0.
        // Evidence: evidence/renderstack-volume-components-native.json.
        Bind(null);
    }

    [Token(Token = "0x6000FA2")]
    [Address(RVA = "0x4B4B4D0", Offset = "0x4B49ED0", VA = "0x184B4B4D0")]
    private void OnDisable()
    {
        // Reimplemented token=0x06000FA2 nativeRVA=0x4B4B4D0.
        // Evidence: evidence/renderstack-volume-components-native.json.
        BindTo(null);
    }

    [Token(Token = "0x6000FA3")]
    [Address(RVA = "0x4B4B4E0", Offset = "0x4B49EE0", VA = "0x184B4B4E0")]
    private void OnTransformParentChanged()
    {
        // Reimplemented token=0x06000FA3 nativeRVA=0x4B4B4E0.
        // Evidence: evidence/renderstack-volume-components-native.json.
        foreach (RenderStackVolumeZone zone in GetComponentsInChildren<RenderStackVolumeZone>())
        {
            zone.Bind(null);
            if (zone.isActiveAndEnabled && zone._volume)
            {
                zone.NotifyTransformChanged();
            }
        }
    }

    [Token(Token = "0x6000FA4")]
    [Address(RVA = "0x4B4B6E0", Offset = "0x4B4A0E0", VA = "0x184B4B6E0")]
    public RenderStackVolumeZone()
    {
        // Reimplemented token=0x06000FA4 nativeRVA=0x4B4B6E0.
        // Evidence: evidence/renderstack-volume-components-native.json.
    }
}
