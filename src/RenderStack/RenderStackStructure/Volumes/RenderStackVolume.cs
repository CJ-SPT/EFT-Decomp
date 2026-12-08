// Reviewed volume component lifecycle, property lookup, interpolation and original declarations.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Animations;

namespace RenderStackStructure.Volumes;

[Token(Token = "0x2000229")]
[ExecuteAlways]
[DefaultExecutionOrder(-50)]
[DisallowMultipleComponent]
[AddComponentMenu("RenderStack/Volume")]
public class RenderStackVolume : MonoBehaviour
{
    [Token(Token = "0x4000F45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeReference]
    private List<RenderStackVolumeProperty> _properties = new List<RenderStackVolumeProperty>();

    [Token(Token = "0x4000F46")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    [NotKeyable]
    private int _priority;

    [Token(Token = "0x4000F47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly List<RenderStackVolumeZone> _zones = new List<RenderStackVolumeZone>();

    [Token(Token = "0x4000F48")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private RenderStackVolumeSystem _registeredSystem;

    [Token(Token = "0x4000F49")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private Dictionary<Type, RenderStackVolumeProperty> _lookup;

    [Token(Token = "0x4000F4A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static Action m_EnabledChanged;

    [Token(Token = "0x4000F4B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action m_ConfigurationChanged;

    [Token(Token = "0x4000F4C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action m_ValuesChanged;

    [Token(Token = "0x1700064C")]
    public IReadOnlyList<RenderStackVolumeProperty> Properties
    {
        [Token(Token = "0x6000F1E")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000F1E; native variants in evidence/renderstack-volume-base-native.json.
            // Evidence: evidence/renderstack-volume-base-recovery.json.
            return _properties;
        }
    }

    [Token(Token = "0x1700064D")]
    public virtual bool IsGlobal
    {
        [Token(Token = "0x6000F1F")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
        get
        {
            // Reimplemented token=0x06000F1F nativeRVA=0x6C3680.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700064E")]
    public virtual bool IsLocal
    {
        [Token(Token = "0x6000F20")]
        [Address(RVA = "0x4B44960", Offset = "0x4B43360", VA = "0x184B44960", Slot = "5")]
        get
        {
            // Reimplemented token=0x06000F20; native variants in evidence/renderstack-volume-base-native.json.
            // Evidence: evidence/renderstack-volume-base-recovery.json.
            return !IsGlobal;
        }
    }

    [Token(Token = "0x1700064F")]
    public int Priority
    {
        [Token(Token = "0x6000F21")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        get
        {
            // Reimplemented token=0x06000F21 nativeRVA=0x75EB90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._priority;
        }
        [Token(Token = "0x6000F22")]
        [Address(RVA = "0x4B44990", Offset = "0x4B43390", VA = "0x184B44990")]
        set
        {
            // Reimplemented token=0x06000F22; native variants in evidence/renderstack-volume-base-native.json.
            // Evidence: evidence/renderstack-volume-base-recovery.json.
            if (_priority != value)
            {
                _priority = value;
                m_ConfigurationChanged?.Invoke();
            }
        }
    }

    [Token(Token = "0x17000650")]
    public IReadOnlyList<RenderStackVolumeZone> Zones
    {
        [Token(Token = "0x6000F23")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000F23; native variants in evidence/renderstack-volume-base-native.json.
            // Evidence: evidence/renderstack-volume-base-recovery.json.
            return _zones;
        }
    }

    [Token(Token = "0x17000651")]
    internal bool IsSceneInstance
    {
        [Token(Token = "0x6000F24")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10")]
        get
        {
            // Reimplemented token=0x06000F24 nativeRVA=0x746A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x14000012")]
    public static event Action EnabledChanged
    {
        [Token(Token = "0x6000F25")]
        [Address(RVA = "0x4B449C0", Offset = "0x4B433C0", VA = "0x184B449C0")]
        [CompilerGenerated]
        add
        {
            // Reimplemented token=0x06000F25; native variants in evidence/renderstack-volume-base-native.json.
            // Evidence: evidence/renderstack-volume-base-recovery.json.
            Action current = m_EnabledChanged;
            Action previous;
            do
            {
                previous = current;
                Action updated = (Action)Delegate.Combine(previous, value);
                current = Interlocked.CompareExchange(ref m_EnabledChanged, updated, previous);
            } while (!ReferenceEquals(current, previous));
        }
        [Token(Token = "0x6000F26")]
        [Address(RVA = "0x4B44AD0", Offset = "0x4B434D0", VA = "0x184B44AD0")]
        [CompilerGenerated]
        remove
        {
            // Reimplemented token=0x06000F26; native variants in evidence/renderstack-volume-base-native.json.
            // Evidence: evidence/renderstack-volume-base-recovery.json.
            Action current = m_EnabledChanged;
            Action previous;
            do
            {
                previous = current;
                Action updated = (Action)Delegate.Remove(previous, value);
                current = Interlocked.CompareExchange(ref m_EnabledChanged, updated, previous);
            } while (!ReferenceEquals(current, previous));
        }
    }

    [Token(Token = "0x14000013")]
    internal event Action ConfigurationChanged
    {
        [Token(Token = "0x6000F27")]
        [Address(RVA = "0x4B44BE0", Offset = "0x4B435E0", VA = "0x184B44BE0")]
        [CompilerGenerated]
        add
        {
            // Reimplemented token=0x06000F27; native variants in evidence/renderstack-volume-base-native.json.
            // Evidence: evidence/renderstack-volume-base-recovery.json.
            Action current = m_ConfigurationChanged;
            Action previous;
            do
            {
                previous = current;
                Action updated = (Action)Delegate.Combine(previous, value);
                current = Interlocked.CompareExchange(ref m_ConfigurationChanged, updated, previous);
            } while (!ReferenceEquals(current, previous));
        }
        [Token(Token = "0x6000F28")]
        [Address(RVA = "0x4B44CD0", Offset = "0x4B436D0", VA = "0x184B44CD0")]
        [CompilerGenerated]
        remove
        {
            // Reimplemented token=0x06000F28; native variants in evidence/renderstack-volume-base-native.json.
            // Evidence: evidence/renderstack-volume-base-recovery.json.
            Action current = m_ConfigurationChanged;
            Action previous;
            do
            {
                previous = current;
                Action updated = (Action)Delegate.Remove(previous, value);
                current = Interlocked.CompareExchange(ref m_ConfigurationChanged, updated, previous);
            } while (!ReferenceEquals(current, previous));
        }
    }

    [Token(Token = "0x14000014")]
    internal event Action ValuesChanged
    {
        [Token(Token = "0x6000F29")]
        [Address(RVA = "0x4B44DC0", Offset = "0x4B437C0", VA = "0x184B44DC0")]
        [CompilerGenerated]
        add
        {
            // Reimplemented token=0x06000F29; native variants in evidence/renderstack-volume-base-native.json.
            // Evidence: evidence/renderstack-volume-base-recovery.json.
            Action current = m_ValuesChanged;
            Action previous;
            do
            {
                previous = current;
                Action updated = (Action)Delegate.Combine(previous, value);
                current = Interlocked.CompareExchange(ref m_ValuesChanged, updated, previous);
            } while (!ReferenceEquals(current, previous));
        }
        [Token(Token = "0x6000F2A")]
        [Address(RVA = "0x4B44EB0", Offset = "0x4B438B0", VA = "0x184B44EB0")]
        [CompilerGenerated]
        remove
        {
            // Reimplemented token=0x06000F2A; native variants in evidence/renderstack-volume-base-native.json.
            // Evidence: evidence/renderstack-volume-base-recovery.json.
            Action current = m_ValuesChanged;
            Action previous;
            do
            {
                previous = current;
                Action updated = (Action)Delegate.Remove(previous, value);
                current = Interlocked.CompareExchange(ref m_ValuesChanged, updated, previous);
            } while (!ReferenceEquals(current, previous));
        }
    }

    [Token(Token = "0x6000F2B")]
    public bool TryGet<T>(out T property)
        where T : RenderStackVolumeProperty
    {
        // Reimplemented token=0x06000F2B; native variants in evidence/renderstack-volume-base-native.json.
        // Evidence: evidence/renderstack-volume-base-recovery.json.
        property = Get(typeof(T)) as T;
        return property != null;
    }

    [Token(Token = "0x6000F2C")]
    [Address(RVA = "0x4B44FA0", Offset = "0x4B439A0", VA = "0x184B44FA0")]
    public void Lerp(RenderStackVolume start, RenderStackVolume end, float t)
    {
        // Reimplemented token=0x06000F2C; native variants in evidence/renderstack-volume-base-native.json.
        // Evidence: evidence/renderstack-volume-base-recovery.json.
        if (!start)
        {
            throw new ArgumentNullException(nameof(start));
        }
        if (!end)
        {
            throw new ArgumentNullException(nameof(end));
        }
        t = Mathf.Clamp01(t);
        RequirePropertiesOf(start);
        RequirePropertiesOf(end);
        bool changed = false;
        foreach (RenderStackVolumeProperty property in _properties)
        {
            if (property != null)
            {
                Type type = property.GetType();
                changed |= property.Lerp(start.Get(type), end.Get(type), t);
            }
        }
        if (changed)
        {
            m_ConfigurationChanged?.Invoke();
        }
        m_ValuesChanged?.Invoke();
    }

    [Token(Token = "0x6000F2D")]
    [Address(RVA = "0x1036810", Offset = "0x1035210", VA = "0x181036810")]
    public void NotifyValuesChanged()
    {
        // Reimplemented token=0x06000F2D; native variants in evidence/renderstack-volume-base-native.json.
        // Evidence: evidence/renderstack-volume-base-recovery.json.
        m_ValuesChanged?.Invoke();
    }

    [Token(Token = "0x6000F2E")]
    [Address(RVA = "0x1D5E410", Offset = "0x1D5CE10", VA = "0x181D5E410")]
    public void NotifyPropertiesChanged()
    {
        // Reimplemented token=0x06000F2E; native variants in evidence/renderstack-volume-base-native.json.
        // Evidence: evidence/renderstack-volume-base-recovery.json.
        m_ConfigurationChanged?.Invoke();
    }

    [Token(Token = "0x6000F2F")]
    [Address(RVA = "0x4B453E0", Offset = "0x4B43DE0", VA = "0x184B453E0")]
    internal void Add(RenderStackVolumeZone zone)
    {
        // Reimplemented token=0x06000F2F; native variants in evidence/renderstack-volume-base-native.json.
        // Evidence: evidence/renderstack-volume-base-recovery.json.
        _zones.Add(zone);
        m_ConfigurationChanged?.Invoke();
    }

    [Token(Token = "0x6000F30")]
    [Address(RVA = "0x4B45450", Offset = "0x4B43E50", VA = "0x184B45450")]
    internal void Remove(RenderStackVolumeZone zone)
    {
        // Reimplemented token=0x06000F30; native variants in evidence/renderstack-volume-base-native.json.
        // Evidence: evidence/renderstack-volume-base-recovery.json.
        _zones.Remove(zone);
        m_ConfigurationChanged?.Invoke();
    }

    [Token(Token = "0x6000F31")]
    [Address(RVA = "0x4B454D0", Offset = "0x4B43ED0", VA = "0x184B454D0")]
    public void Register()
    {
        // Reimplemented token=0x06000F31; native variants in evidence/renderstack-volume-base-native.json.
        // Evidence: evidence/renderstack-volume-base-recovery.json.
        Register(RenderStackInstance.VolumeSystem);
    }

    [Token(Token = "0x6000F32")]
    [Address(RVA = "0x4B45540", Offset = "0x4B43F40", VA = "0x184B45540")]
    public void Register(RenderStackVolumeSystem volumeSystem)
    {
        // Reimplemented token=0x06000F32; native variants in evidence/renderstack-volume-base-native.json.
        // Evidence: evidence/renderstack-volume-base-recovery.json.
        if (!IsLocal && !IsGlobal)
        {
            return;
        }
        if (!isActiveAndEnabled)
        {
            Unregister();
            return;
        }
        if (_registeredSystem != volumeSystem)
        {
            Unregister();
            if (volumeSystem != null)
            {
                volumeSystem.Add(this);
                _registeredSystem = volumeSystem;
            }
        }
    }

    [Token(Token = "0x6000F33")]
    [Address(RVA = "0x4B45660", Offset = "0x4B44060", VA = "0x184B45660")]
    public void Unregister()
    {
        // Reimplemented token=0x06000F33; native variants in evidence/renderstack-volume-base-native.json.
        // Evidence: evidence/renderstack-volume-base-recovery.json.
        if (_registeredSystem != null)
        {
            _registeredSystem.Remove(this);
            _registeredSystem = null;
        }
    }

    [Token(Token = "0x6000F34")]
    [Address(RVA = "0x4B456E0", Offset = "0x4B440E0", VA = "0x184B456E0")]
    public static RenderStackVolume[] FindActive()
    {
        // Reimplemented token=0x06000F34; native variants in evidence/renderstack-volume-base-native.json.
        // Evidence: evidence/renderstack-volume-base-recovery.json.
        return FindObjectsByType<RenderStackVolume>(FindObjectsInactive.Exclude, FindObjectsSortMode.InstanceID);
    }

    [Token(Token = "0x6000F35")]
    [Address(RVA = "0x4B45750", Offset = "0x4B44150", VA = "0x184B45750")]
    private void OnEnable()
    {
        // Reimplemented token=0x06000F35; native variants in evidence/renderstack-volume-base-native.json.
        // Evidence: evidence/renderstack-volume-base-recovery.json.
        if (IsLocal || IsGlobal)
        {
            BindZones(null);
            Register();
            m_EnabledChanged?.Invoke();
        }
    }

    [Token(Token = "0x6000F36")]
    [Address(RVA = "0x4B45840", Offset = "0x4B44240", VA = "0x184B45840")]
    private void OnDisable()
    {
        // Reimplemented token=0x06000F36; native variants in evidence/renderstack-volume-base-native.json.
        // Evidence: evidence/renderstack-volume-base-recovery.json.
        if (IsLocal || IsGlobal)
        {
            Unregister();
            m_EnabledChanged?.Invoke();
        }
    }

    [Token(Token = "0x6000F37")]
    [Address(RVA = "0x1036810", Offset = "0x1035210", VA = "0x181036810")]
    private void OnDidApplyAnimationProperties()
    {
        // Reimplemented token=0x06000F37; native variants in evidence/renderstack-volume-base-native.json.
        // Evidence: evidence/renderstack-volume-base-recovery.json.
        m_ValuesChanged?.Invoke();
    }

    [Token(Token = "0x6000F38")]
    [Address(RVA = "0x4B458E0", Offset = "0x4B442E0", VA = "0x184B458E0")]
    private void OnDestroy()
    {
        // Reimplemented token=0x06000F38; native variants in evidence/renderstack-volume-base-native.json.
        // Evidence: evidence/renderstack-volume-base-recovery.json.
        BindZones(this);
        _zones.Clear();
    }

    [Token(Token = "0x6000F39")]
    [Address(RVA = "0x4B45960", Offset = "0x4B44360", VA = "0x184B45960")]
    private void BindZones([Optional] RenderStackVolume excluded)
    {
        // Reimplemented token=0x06000F39; native variants in evidence/renderstack-volume-base-native.json.
        // Evidence: evidence/renderstack-volume-base-recovery.json.
        foreach (RenderStackVolumeZone zone in GetComponentsInChildren<RenderStackVolumeZone>())
        {
            zone.Bind(excluded);
        }
    }

    [Token(Token = "0x6000F3A")]
    [Address(RVA = "0x4B45A20", Offset = "0x4B44420", VA = "0x184B45A20")]
    private RenderStackVolumeProperty Get(Type type)
    {
        // Reimplemented token=0x06000F3A; native variants in evidence/renderstack-volume-base-native.json.
        // Evidence: evidence/renderstack-volume-base-recovery.json.
        if (_lookup == null)
        {
            _lookup = CreateLookup();
        }
        return _lookup.GetValueOrDefault(type);
    }

    [Token(Token = "0x6000F3B")]
    [Address(RVA = "0x4B45AF0", Offset = "0x4B444F0", VA = "0x184B45AF0")]
    private Dictionary<Type, RenderStackVolumeProperty> CreateLookup()
    {
        // Reimplemented token=0x06000F3B; native variants in evidence/renderstack-volume-base-native.json.
        // Evidence: evidence/renderstack-volume-base-recovery.json.
        Dictionary<Type, RenderStackVolumeProperty> lookup = new Dictionary<Type, RenderStackVolumeProperty>(_properties.Count);
        foreach (RenderStackVolumeProperty property in _properties)
        {
            if (property != null)
            {
                lookup.TryAdd(property.GetType(), property);
            }
        }
        return lookup;
    }

    [Token(Token = "0x6000F3C")]
    [Address(RVA = "0x4B45D40", Offset = "0x4B44740", VA = "0x184B45D40")]
    private void RequirePropertiesOf(RenderStackVolume source)
    {
        // Reimplemented token=0x06000F3C; native variants in evidence/renderstack-volume-base-native.json.
        // Evidence: evidence/renderstack-volume-base-recovery.json.
        foreach (RenderStackVolumeProperty property in source._properties)
        {
            if (property != null && Get(property.GetType()) == null)
            {
                throw new InvalidOperationException(
                    "[rs] Volume '" + name + "' has no " + property.GetType().Name + " required by '" + source.name + "'"
                );
            }
        }
    }

    [Token(Token = "0x6000F3D")]
    [Address(RVA = "0x4B46070", Offset = "0x4B44A70", VA = "0x184B46070")]
    public RenderStackVolume()
    {
        // Reimplemented token=0x06000F3D; native variants in evidence/renderstack-volume-base-native.json.
        // Evidence: evidence/renderstack-volume-base-recovery.json.
    }
}
