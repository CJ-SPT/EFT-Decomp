// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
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
    private List<RenderStackVolumeProperty> _properties;

    [Token(Token = "0x4000F46")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    [NotKeyable]
    private int _priority;

    [Token(Token = "0x4000F47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly List<RenderStackVolumeZone> _zones;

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
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F1E token=0x6000F1E RVA=0x710A10"); }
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
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F20 token=0x6000F20 RVA=0x4B44960"); }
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
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F22 token=0x6000F22 RVA=0x4B44990"); }
    }

    [Token(Token = "0x17000650")]
    public IReadOnlyList<RenderStackVolumeZone> Zones
    {
        [Token(Token = "0x6000F23")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F23 token=0x6000F23 RVA=0x78C440"); }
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
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F25 token=0x6000F25 RVA=0x4B449C0"); }
        [Token(Token = "0x6000F26")]
        [Address(RVA = "0x4B44AD0", Offset = "0x4B434D0", VA = "0x184B44AD0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F26 token=0x6000F26 RVA=0x4B44AD0"); }
    }

    [Token(Token = "0x14000013")]
    internal event Action ConfigurationChanged
    {
        [Token(Token = "0x6000F27")]
        [Address(RVA = "0x4B44BE0", Offset = "0x4B435E0", VA = "0x184B44BE0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F27 token=0x6000F27 RVA=0x4B44BE0"); }
        [Token(Token = "0x6000F28")]
        [Address(RVA = "0x4B44CD0", Offset = "0x4B436D0", VA = "0x184B44CD0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F28 token=0x6000F28 RVA=0x4B44CD0"); }
    }

    [Token(Token = "0x14000014")]
    internal event Action ValuesChanged
    {
        [Token(Token = "0x6000F29")]
        [Address(RVA = "0x4B44DC0", Offset = "0x4B437C0", VA = "0x184B44DC0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F29 token=0x6000F29 RVA=0x4B44DC0"); }
        [Token(Token = "0x6000F2A")]
        [Address(RVA = "0x4B44EB0", Offset = "0x4B438B0", VA = "0x184B44EB0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F2A token=0x6000F2A RVA=0x4B44EB0"); }
    }

    [Token(Token = "0x6000F2B")]
    public bool TryGet<T>(out T property)
        where T : RenderStackVolumeProperty
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F2B token=0x6000F2B RVA=unavailable");
    }

    [Token(Token = "0x6000F2C")]
    [Address(RVA = "0x4B44FA0", Offset = "0x4B439A0", VA = "0x184B44FA0")]
    public void Lerp(RenderStackVolume start, RenderStackVolume end, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F2C token=0x6000F2C RVA=0x4B44FA0");
    }

    [Token(Token = "0x6000F2D")]
    [Address(RVA = "0x1036810", Offset = "0x1035210", VA = "0x181036810")]
    public void NotifyValuesChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F2D token=0x6000F2D RVA=0x1036810");
    }

    [Token(Token = "0x6000F2E")]
    [Address(RVA = "0x1D5E410", Offset = "0x1D5CE10", VA = "0x181D5E410")]
    public void NotifyPropertiesChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F2E token=0x6000F2E RVA=0x1D5E410");
    }

    [Token(Token = "0x6000F2F")]
    [Address(RVA = "0x4B453E0", Offset = "0x4B43DE0", VA = "0x184B453E0")]
    internal void Add(RenderStackVolumeZone zone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F2F token=0x6000F2F RVA=0x4B453E0");
    }

    [Token(Token = "0x6000F30")]
    [Address(RVA = "0x4B45450", Offset = "0x4B43E50", VA = "0x184B45450")]
    internal void Remove(RenderStackVolumeZone zone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F30 token=0x6000F30 RVA=0x4B45450");
    }

    [Token(Token = "0x6000F31")]
    [Address(RVA = "0x4B454D0", Offset = "0x4B43ED0", VA = "0x184B454D0")]
    public void Register()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F31 token=0x6000F31 RVA=0x4B454D0");
    }

    [Token(Token = "0x6000F32")]
    [Address(RVA = "0x4B45540", Offset = "0x4B43F40", VA = "0x184B45540")]
    public void Register(RenderStackVolumeSystem volumeSystem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F32 token=0x6000F32 RVA=0x4B45540");
    }

    [Token(Token = "0x6000F33")]
    [Address(RVA = "0x4B45660", Offset = "0x4B44060", VA = "0x184B45660")]
    public void Unregister()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F33 token=0x6000F33 RVA=0x4B45660");
    }

    [Token(Token = "0x6000F34")]
    [Address(RVA = "0x4B456E0", Offset = "0x4B440E0", VA = "0x184B456E0")]
    public static RenderStackVolume[] FindActive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F34 token=0x6000F34 RVA=0x4B456E0");
    }

    [Token(Token = "0x6000F35")]
    [Address(RVA = "0x4B45750", Offset = "0x4B44150", VA = "0x184B45750")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F35 token=0x6000F35 RVA=0x4B45750");
    }

    [Token(Token = "0x6000F36")]
    [Address(RVA = "0x4B45840", Offset = "0x4B44240", VA = "0x184B45840")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F36 token=0x6000F36 RVA=0x4B45840");
    }

    [Token(Token = "0x6000F37")]
    [Address(RVA = "0x1036810", Offset = "0x1035210", VA = "0x181036810")]
    private void OnDidApplyAnimationProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F37 token=0x6000F37 RVA=0x1036810");
    }

    [Token(Token = "0x6000F38")]
    [Address(RVA = "0x4B458E0", Offset = "0x4B442E0", VA = "0x184B458E0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F38 token=0x6000F38 RVA=0x4B458E0");
    }

    [Token(Token = "0x6000F39")]
    [Address(RVA = "0x4B45960", Offset = "0x4B44360", VA = "0x184B45960")]
    private void BindZones([Optional] RenderStackVolume excluded)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F39 token=0x6000F39 RVA=0x4B45960");
    }

    [Token(Token = "0x6000F3A")]
    [Address(RVA = "0x4B45A20", Offset = "0x4B44420", VA = "0x184B45A20")]
    private RenderStackVolumeProperty Get(Type type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F3A token=0x6000F3A RVA=0x4B45A20");
    }

    [Token(Token = "0x6000F3B")]
    [Address(RVA = "0x4B45AF0", Offset = "0x4B444F0", VA = "0x184B45AF0")]
    private Dictionary<Type, RenderStackVolumeProperty> CreateLookup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F3B token=0x6000F3B RVA=0x4B45AF0");
    }

    [Token(Token = "0x6000F3C")]
    [Address(RVA = "0x4B45D40", Offset = "0x4B44740", VA = "0x184B45D40")]
    private void RequirePropertiesOf(RenderStackVolume source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F3C token=0x6000F3C RVA=0x4B45D40");
    }

    [Token(Token = "0x6000F3D")]
    [Address(RVA = "0x4B46070", Offset = "0x4B44A70", VA = "0x184B46070")]
    public RenderStackVolume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F3D token=0x6000F3D RVA=0x4B46070");
    }
}
