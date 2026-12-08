// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace RenderStackStructure.FlaresStructure;

[Token(Token = "0x2000298")]
[HelpURL("https://eodproject.atlassian.net/wiki/spaces/FRONT/pages/1254981646/Unity.#Flare")]
public class FlareLight : RenderStackObject
{
    [Token(Token = "0x400116E")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Общий множитель размера всех флар для этого FlareLight")]
    [FormerlySerializedAs("_scale")]
    [FormerlySerializedAs("Scale")]
    [SerializeField]
    [Min(0.01f)]
    private float _totalScale;

    [Token(Token = "0x400116F")]
    [FieldOffset(Offset = "0x24")]
    [Tooltip("Общий множитель прозрачности всех флар для этого FlareLight")]
    [FormerlySerializedAs("_alpha")]
    [FormerlySerializedAs("Alpha")]
    [SerializeField]
    [Range(0.01f, 1f)]
    private float _totalAlpha;

    [Token(Token = "0x4001170")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Если дистанция до камеры превышает это значение все флары внутри этого источника будут откулены")]
    [SerializeField]
    [Min(0.01f)]
    private float _cullDistance;

    [Token(Token = "0x4001171")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [FormerlySerializedAs("Flares")]
    private Flare[] _flares;

    [Token(Token = "0x170006F2")]
    public static string ScalePropertyName
    {
        [Token(Token = "0x6001184")]
        [Address(RVA = "0x4B65AC0", Offset = "0x4B644C0", VA = "0x184B65AC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001184 token=0x6001184 RVA=0x4B65AC0"); }
    }

    [Token(Token = "0x170006F3")]
    public static string AlphaPropertyName
    {
        [Token(Token = "0x6001185")]
        [Address(RVA = "0x4B65B00", Offset = "0x4B64500", VA = "0x184B65B00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001185 token=0x6001185 RVA=0x4B65B00"); }
    }

    [Token(Token = "0x170006F4")]
    public static string CullDistancePropertyName
    {
        [Token(Token = "0x6001186")]
        [Address(RVA = "0x4B65B40", Offset = "0x4B64540", VA = "0x184B65B40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001186 token=0x6001186 RVA=0x4B65B40"); }
    }

    [Token(Token = "0x170006F5")]
    public static string FlaresPropertyName
    {
        [Token(Token = "0x6001187")]
        [Address(RVA = "0x4B65B80", Offset = "0x4B64580", VA = "0x184B65B80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001187 token=0x6001187 RVA=0x4B65B80"); }
    }

    [Token(Token = "0x170006F6")]
    public IReadOnlyList<Flare> Flares
    {
        [Token(Token = "0x6001188")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001188 token=0x6001188 RVA=0x78C440"); }
    }

    [Token(Token = "0x170006F7")]
    public float CullDistance
    {
        [Token(Token = "0x6001189")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get
        {
            // Reimplemented token=0x06001189 nativeRVA=0x8BCB50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cullDistance;
        }
    }

    [Token(Token = "0x170006F8")]
    public float Alpha
    {
        [Token(Token = "0x600118A")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        get
        {
            // Reimplemented token=0x0600118A nativeRVA=0x8CD1E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._totalAlpha;
        }
    }

    [Token(Token = "0x170006F9")]
    public float Scale
    {
        [Token(Token = "0x600118B")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        get
        {
            // Reimplemented token=0x0600118B nativeRVA=0x7D5CA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._totalScale;
        }
    }

    [Token(Token = "0x170006FA")]
    private static IFlares Host
    {
        [Token(Token = "0x600118C")]
        [Address(RVA = "0x4B65BC0", Offset = "0x4B645C0", VA = "0x184B65BC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600118C token=0x600118C RVA=0x4B65BC0"); }
    }

    [Token(Token = "0x600118D")]
    [Address(RVA = "0x4B65C00", Offset = "0x4B64600", VA = "0x184B65C00")]
    public void SetAlpha(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600118D token=0x600118D RVA=0x4B65C00");
    }

    [Token(Token = "0x600118E")]
    [Address(RVA = "0x4B65D90", Offset = "0x4B64790", VA = "0x184B65D90")]
    public void SetScale(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600118E token=0x600118E RVA=0x4B65D90");
    }

    [Token(Token = "0x600118F")]
    [Address(RVA = "0x4B65F20", Offset = "0x4B64920", VA = "0x184B65F20", Slot = "4")]
    public override void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600118F token=0x600118F RVA=0x4B65F20");
    }

    [Token(Token = "0x6001190")]
    [Address(RVA = "0x4B65FA0", Offset = "0x4B649A0", VA = "0x184B65FA0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001190 token=0x6001190 RVA=0x4B65FA0");
    }

    [Token(Token = "0x6001191")]
    [Address(RVA = "0x4B66020", Offset = "0x4B64A20", VA = "0x184B66020")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001191 token=0x6001191 RVA=0x4B66020");
    }

    [Token(Token = "0x6001192")]
    [Address(RVA = "0x4B660A0", Offset = "0x4B64AA0", VA = "0x184B660A0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001192 token=0x6001192 RVA=0x4B660A0");
    }

    [Token(Token = "0x6001193")]
    [Address(RVA = "0x4B66120", Offset = "0x4B64B20", VA = "0x184B66120")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001193 token=0x6001193 RVA=0x4B66120");
    }

    [Token(Token = "0x6001194")]
    [Address(RVA = "0x4B66130", Offset = "0x4B64B30", VA = "0x184B66130")]
    private void SetEnabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001194 token=0x6001194 RVA=0x4B66130");
    }

    [Token(Token = "0x6001195")]
    [Address(RVA = "0x4B662C0", Offset = "0x4B64CC0", VA = "0x184B662C0")]
    private bool TryGetHost(out IFlares host)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001195 token=0x6001195 RVA=0x4B662C0");
    }

    [Token(Token = "0x6001196")]
    [Address(RVA = "0x4B66400", Offset = "0x4B64E00", VA = "0x184B66400")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001196 token=0x6001196 RVA=0x4B66400");
    }

    [Token(Token = "0x6001197")]
    [Address(RVA = "0x4B66530", Offset = "0x4B64F30", VA = "0x184B66530")]
    public FlareLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001197 token=0x6001197 RVA=0x4B66530");
    }
}
