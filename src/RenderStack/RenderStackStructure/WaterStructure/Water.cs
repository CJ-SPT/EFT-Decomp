// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.SnowStructure;
using RenderStackStructure.WaterStructure.Logic;
using UnityEngine;

namespace RenderStackStructure.WaterStructure;

[Token(Token = "0x2000105")]
public class Water : IWater, IRenderStackObjectHost<WaterObject>, IRenderStackObjectHost, IFeature
{
    [Serializable]
    [Token(Token = "0x2000106")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000836")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000837")]
        [FieldOffset(Offset = "0x8")]
        public static Predicate<WaterObject> _003C_003E9__38_0;

        [Token(Token = "0x600072A")]
        [Address(RVA = "0x4AC7DF0", Offset = "0x4AC67F0", VA = "0x184AC7DF0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600072A token=0x600072A RVA=0x4AC7DF0");
        }

        [Token(Token = "0x600072B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600072B token=0x600072B RVA=0x6C2000");
        }

        [Token(Token = "0x600072C")]
        [Address(RVA = "0x4AC7E90", Offset = "0x4AC6890", VA = "0x184AC7E90")]
        internal bool _003CFlush_003Eb__38_0(WaterObject waterObject)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600072C token=0x600072C RVA=0x4AC7E90");
        }
    }

    [Token(Token = "0x400082A")]
    private const float DYNAMIC_UPDATE_AFTER_RAID_START = 7f;

    [Token(Token = "0x400082B")]
    private const float TIMER_DISABLED = -1f;

    [Token(Token = "0x400082C")]
    [FieldOffset(Offset = "0x10")]
    private readonly WaterProfile _profile;

    [Token(Token = "0x400082D")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<WaterObject> _objects;

    [Token(Token = "0x400082E")]
    [FieldOffset(Offset = "0x20")]
    private readonly HashTracker _hashTracker;

    [Token(Token = "0x400082F")]
    [FieldOffset(Offset = "0x28")]
    private Snow _snow;

    [Token(Token = "0x4000830")]
    [FieldOffset(Offset = "0x30")]
    private bool _skipFrame;

    [Token(Token = "0x4000831")]
    [FieldOffset(Offset = "0x31")]
    private bool _dynamicUpdate;

    [Token(Token = "0x4000832")]
    [FieldOffset(Offset = "0x34")]
    private float _timer;

    [Token(Token = "0x4000833")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private WaterEffectsSettings WaterEffectsSettings__BackingField;

    [Token(Token = "0x4000834")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private WaterSettings WaterSettings__BackingField;

    [Token(Token = "0x4000835")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private UnderwaterSettings UnderwaterSettings__BackingField;

    [Token(Token = "0x17000306")]
    public List<WaterObject> Objects
    {
        [Token(Token = "0x600070F")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600070F nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._objects;
        }
    }

    [Token(Token = "0x17000307")]
    public WaterEffectsSettings WaterEffectsSettings
    {
        [Token(Token = "0x6000710")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000710 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.WaterEffectsSettings__BackingField;
        }
        [Token(Token = "0x6000711")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000711 token=0x6000711 RVA=0x72C160"); }
    }

    [Token(Token = "0x17000308")]
    public WaterSettings WaterSettings
    {
        [Token(Token = "0x6000712")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000712 nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.WaterSettings__BackingField;
        }
        [Token(Token = "0x6000713")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000713 token=0x6000713 RVA=0x7397B0"); }
    }

    [Token(Token = "0x17000309")]
    public UnderwaterSettings UnderwaterSettings
    {
        [Token(Token = "0x6000714")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000714 nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.UnderwaterSettings__BackingField;
        }
        [Token(Token = "0x6000715")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000715 token=0x6000715 RVA=0x718790"); }
    }

    [Token(Token = "0x1700030A")]
    public InjectionPoint WaterEffectsInjectionPoint
    {
        [Token(Token = "0x6000716")]
        [Address(RVA = "0xB5A6B0", Offset = "0xB590B0", VA = "0x180B5A6B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000716 token=0x6000716 RVA=0xB5A6B0"); }
    }

    [Token(Token = "0x1700030B")]
    public InjectionPoint WaterInjectionPoint
    {
        [Token(Token = "0x6000717")]
        [Address(RVA = "0x277D120", Offset = "0x277BB20", VA = "0x18277D120")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000717 token=0x6000717 RVA=0x277D120"); }
    }

    [Token(Token = "0x1700030C")]
    public InjectionPoint UnderwaterInjectionPoint
    {
        [Token(Token = "0x6000718")]
        [Address(RVA = "0xD5D320", Offset = "0xD5BD20", VA = "0x180D5D320")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000718 token=0x6000718 RVA=0xD5D320"); }
    }

    [Token(Token = "0x6000719")]
    [Address(RVA = "0x4AC6F10", Offset = "0x4AC5910", VA = "0x184AC6F10")]
    public Water(WaterProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000719 token=0x6000719 RVA=0x4AC6F10");
    }

    [Token(Token = "0x600071A")]
    [Address(RVA = "0x4AC7310", Offset = "0x4AC5D10", VA = "0x184AC7310", Slot = "13")]
    public void Initialize(IFeatureSet featureSet, ICameraRegistry cameraRegistry)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600071A token=0x600071A RVA=0x4AC7310");
    }

    [Token(Token = "0x600071B")]
    [Address(RVA = "0x4AC7480", Offset = "0x4AC5E80", VA = "0x184AC7480", Slot = "12")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600071B token=0x600071B RVA=0x4AC7480");
    }

    [Token(Token = "0x600071C")]
    [Address(RVA = "0x4AC7500", Offset = "0x4AC5F00", VA = "0x184AC7500", Slot = "16")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600071C token=0x600071C RVA=0x4AC7500");
    }

    [Token(Token = "0x600071D")]
    [Address(RVA = "0x4AC75C0", Offset = "0x4AC5FC0", VA = "0x184AC75C0", Slot = "14")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600071D token=0x600071D RVA=0x4AC75C0");
    }

    [Token(Token = "0x600071E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "15")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600071E token=0x600071E RVA=0x6C2000");
    }

    [Token(Token = "0x600071F")]
    [Address(RVA = "0x4AC7650", Offset = "0x4AC6050", VA = "0x184AC7650", Slot = "6")]
    public void Register(WaterObject waterObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600071F token=0x600071F RVA=0x4AC7650");
    }

    [Token(Token = "0x6000720")]
    [Address(RVA = "0x4AC7750", Offset = "0x4AC6150", VA = "0x184AC7750", Slot = "7")]
    public void Unregister(WaterObject waterObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000720 token=0x6000720 RVA=0x4AC7750");
    }

    [Token(Token = "0x6000721")]
    [Address(RVA = "0x4AC77F0", Offset = "0x4AC61F0", VA = "0x184AC77F0", Slot = "8")]
    public void Changed(WaterObject waterObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000721 token=0x6000721 RVA=0x4AC77F0");
    }

    [Token(Token = "0x6000722")]
    [Address(RVA = "0x4AC79E0", Offset = "0x4AC63E0", VA = "0x184AC79E0", Slot = "11")]
    public void Flush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000722 token=0x6000722 RVA=0x4AC79E0");
    }

    [Token(Token = "0x6000723")]
    [Address(RVA = "0x4AC7BB0", Offset = "0x4AC65B0", VA = "0x184AC7BB0")]
    public bool CanBeRender(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000723 token=0x6000723 RVA=0x4AC7BB0");
    }

    [Token(Token = "0x6000724")]
    [Address(RVA = "0x4AC7C70", Offset = "0x4AC6670", VA = "0x184AC7C70", Slot = "4")]
    public void Synchronize(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000724 token=0x6000724 RVA=0x4AC7C70");
    }

    [Token(Token = "0x6000725")]
    [Address(RVA = "0x4AC7C80", Offset = "0x4AC6680", VA = "0x184AC7C80", Slot = "5")]
    public void OnGraphicsSettingsChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000725 token=0x6000725 RVA=0x4AC7C80");
    }

    [Token(Token = "0x6000726")]
    [Address(RVA = "0x4AC7CF0", Offset = "0x4AC66F0", VA = "0x184AC7CF0")]
    private bool TrackPropertyChanges(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000726 token=0x6000726 RVA=0x4AC7CF0");
    }

    [Token(Token = "0x6000727")]
    [Address(RVA = "0x4AC7D80", Offset = "0x4AC6780", VA = "0x184AC7D80")]
    private void MarkObjectDirty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000727 token=0x6000727 RVA=0x4AC7D80");
    }

    [Token(Token = "0x6000728")]
    [Address(RVA = "0x4AC75C0", Offset = "0x4AC5FC0", VA = "0x184AC75C0")]
    private void TickDynamicUpdateTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000728 token=0x6000728 RVA=0x4AC75C0");
    }

    [Token(Token = "0x6000729")]
    [Address(RVA = "0x4AC7DE0", Offset = "0x4AC67E0", VA = "0x184AC7DE0")]
    private void StopDynamicUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000729 token=0x6000729 RVA=0x4AC7DE0");
    }
}
