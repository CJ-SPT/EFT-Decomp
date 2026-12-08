// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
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
    private Vector4 _bottomOpacity;

    [Token(Token = "0x4000F82")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Vector4 _topOpacity;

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
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F8D token=0x6000F8D RVA=0x4B4A110"); }
    }

    [Token(Token = "0x17000664")]
    public Vector4 BottomOpacity
    {
        [Token(Token = "0x6000F8E")]
        [Address(RVA = "0x1167500", Offset = "0x1165F00", VA = "0x181167500")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F8E token=0x6000F8E RVA=0x1167500"); }
    }

    [Token(Token = "0x17000665")]
    public Vector4 TopOpacity
    {
        [Token(Token = "0x6000F8F")]
        [Address(RVA = "0xCD24C0", Offset = "0xCD0EC0", VA = "0x180CD24C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F8F token=0x6000F8F RVA=0xCD24C0"); }
    }

    [Token(Token = "0x17000666")]
    public byte AllOpaque
    {
        [Token(Token = "0x6000F90")]
        [Address(RVA = "0x4B4A220", Offset = "0x4B48C20", VA = "0x184B4A220")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F90 token=0x6000F90 RVA=0x4B4A220"); }
    }

    [Token(Token = "0x14000019")]
    internal event Action<RenderStackVolumeZone> BlendChanged
    {
        [Token(Token = "0x6000F91")]
        [Address(RVA = "0x4B4A340", Offset = "0x4B48D40", VA = "0x184B4A340")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F91 token=0x6000F91 RVA=0x4B4A340"); }
        [Token(Token = "0x6000F92")]
        [Address(RVA = "0x4B4A450", Offset = "0x4B48E50", VA = "0x184B4A450")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F92 token=0x6000F92 RVA=0x4B4A450"); }
    }

    [Token(Token = "0x1400001A")]
    internal event Action<RenderStackVolumeZone, VolumeZoneGeometry.Data> GeometryChanged
    {
        [Token(Token = "0x6000F93")]
        [Address(RVA = "0x4B4A560", Offset = "0x4B48F60", VA = "0x184B4A560")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F93 token=0x6000F93 RVA=0x4B4A560"); }
        [Token(Token = "0x6000F94")]
        [Address(RVA = "0x4B4A670", Offset = "0x4B49070", VA = "0x184B4A670")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F94 token=0x6000F94 RVA=0x4B4A670"); }
    }

    [Token(Token = "0x6000F95")]
    [Address(RVA = "0x4B4A780", Offset = "0x4B49180", VA = "0x184B4A780")]
    public void Bind([Optional] RenderStackVolume excluded)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F95 token=0x6000F95 RVA=0x4B4A780");
    }

    [Token(Token = "0x6000F96")]
    [Address(RVA = "0x4B4A7B0", Offset = "0x4B491B0", VA = "0x184B4A7B0")]
    public void SetOpacity(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F96 token=0x6000F96 RVA=0x4B4A7B0");
    }

    [Token(Token = "0x6000F97")]
    [Address(RVA = "0x4B4A870", Offset = "0x4B49270", VA = "0x184B4A870")]
    public void SetOpacity(float bottom, float top)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F97 token=0x6000F97 RVA=0x4B4A870");
    }

    [Token(Token = "0x6000F98")]
    [Address(RVA = "0x4B4A950", Offset = "0x4B49350", VA = "0x184B4A950")]
    public void SetOpacity(Corner corner, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F98 token=0x6000F98 RVA=0x4B4A950");
    }

    [Token(Token = "0x6000F99")]
    [Address(RVA = "0x4B4A9E0", Offset = "0x4B493E0", VA = "0x184B4A9E0")]
    public void NotifyTransformChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F99 token=0x6000F99 RVA=0x4B4A9E0");
    }

    [Token(Token = "0x6000F9A")]
    [Address(RVA = "0x4B4AA90", Offset = "0x4B49490", VA = "0x184B4AA90")]
    public float GetOpacity(Corner corner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F9A token=0x6000F9A RVA=0x4B4AA90");
    }

    [Token(Token = "0x6000F9B")]
    [Address(RVA = "0x4B4AAB0", Offset = "0x4B494B0", VA = "0x184B4AAB0")]
    private void SetOpacity(Vector4 bottom, Vector4 top)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F9B token=0x6000F9B RVA=0x4B4AAB0");
    }

    [Token(Token = "0x6000F9C")]
    [Address(RVA = "0x4B4AB70", Offset = "0x4B49570", VA = "0x184B4AB70")]
    private void BindTo(RenderStackVolume volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F9C token=0x6000F9C RVA=0x4B4AB70");
    }

    [Token(Token = "0x6000F9D")]
    [Address(RVA = "0x4B4AA90", Offset = "0x4B49490", VA = "0x184B4AA90")]
    private float GetOpacity(int corner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F9D token=0x6000F9D RVA=0x4B4AA90");
    }

    [Token(Token = "0x6000F9E")]
    [Address(RVA = "0x4B4AE60", Offset = "0x4B49860", VA = "0x184B4AE60")]
    private VolumeZoneGeometry.Data Prepare()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F9E token=0x6000F9E RVA=0x4B4AE60");
    }

    [Token(Token = "0x6000F9F")]
    [Address(RVA = "0x4B4AEE0", Offset = "0x4B498E0", VA = "0x184B4AEE0")]
    private VolumeZoneGeometry.Data Prepare(float blendDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F9F token=0x6000F9F RVA=0x4B4AEE0");
    }

    [Token(Token = "0x6000FA0")]
    [Address(RVA = "0x4B4B2B0", Offset = "0x4B49CB0", VA = "0x184B4B2B0")]
    private RenderStackVolume FindVolume([Optional] RenderStackVolume excluded)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FA0 token=0x6000FA0 RVA=0x4B4B2B0");
    }

    [Token(Token = "0x6000FA1")]
    [Address(RVA = "0x4B4B4A0", Offset = "0x4B49EA0", VA = "0x184B4B4A0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FA1 token=0x6000FA1 RVA=0x4B4B4A0");
    }

    [Token(Token = "0x6000FA2")]
    [Address(RVA = "0x4B4B4D0", Offset = "0x4B49ED0", VA = "0x184B4B4D0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FA2 token=0x6000FA2 RVA=0x4B4B4D0");
    }

    [Token(Token = "0x6000FA3")]
    [Address(RVA = "0x4B4B4E0", Offset = "0x4B49EE0", VA = "0x184B4B4E0")]
    private void OnTransformParentChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FA3 token=0x6000FA3 RVA=0x4B4B4E0");
    }

    [Token(Token = "0x6000FA4")]
    [Address(RVA = "0x4B4B6E0", Offset = "0x4B4A0E0", VA = "0x184B4B6E0")]
    public RenderStackVolumeZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FA4 token=0x6000FA4 RVA=0x4B4B6E0");
    }
}
