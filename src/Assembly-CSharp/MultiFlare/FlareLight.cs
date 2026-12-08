// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

namespace MultiFlare;

[Token(Token = "0x2000F5A")]
[ExecuteInEditMode]
[HelpURL("https://eodproject.atlassian.net/wiki/spaces/FRONT/pages/1254981646/Unity.#Flare")]
public class FlareLight : MonoBehaviour
{
    [Token(Token = "0x4005F7E")]
    [FieldOffset(Offset = "0x20")]
    private bool _destroyed;

    [Token(Token = "0x4005F7F")]
    [FieldOffset(Offset = "0x24")]
    [Tooltip("Общий множитель размера всех флар для этого FlareLight")]
    [FormerlySerializedAs("_scale")]
    [FormerlySerializedAs("Scale")]
    [SerializeField]
    [Min(0.01f)]
    private float _totalScale;

    [Token(Token = "0x4005F80")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Общий множитель прозрачности всех флар для этого FlareLight")]
    [FormerlySerializedAs("_alpha")]
    [FormerlySerializedAs("Alpha")]
    [SerializeField]
    [Range(0.01f, 1f)]
    private float _totalAlpha;

    [Token(Token = "0x4005F81")]
    [FieldOffset(Offset = "0x2C")]
    [Tooltip("Если дистанция до камеры превышает это значение все флары внутри этого источника будут откулены")]
    [SerializeField]
    [Min(0.01f)]
    private float _cullDistance;

    [Token(Token = "0x4005F82")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [FormerlySerializedAs("Flares")]
    private Flare[] _flares;

    [Token(Token = "0x17001010")]
    public static string ScalePropertyName
    {
        [Token(Token = "0x60067BF")]
        [Address(RVA = "0x20DD410", Offset = "0x20DBE10", VA = "0x1820DD410")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067BF token=0x60067BF RVA=0x20DD410"); }
    }

    [Token(Token = "0x17001011")]
    public static string AlphaPropertyName
    {
        [Token(Token = "0x60067C0")]
        [Address(RVA = "0x20DD450", Offset = "0x20DBE50", VA = "0x1820DD450")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067C0 token=0x60067C0 RVA=0x20DD450"); }
    }

    [Token(Token = "0x17001012")]
    public static string CullDistancePropertyName
    {
        [Token(Token = "0x60067C1")]
        [Address(RVA = "0x20DD490", Offset = "0x20DBE90", VA = "0x1820DD490")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067C1 token=0x60067C1 RVA=0x20DD490"); }
    }

    [Token(Token = "0x17001013")]
    public static string FlaresPropertyName
    {
        [Token(Token = "0x60067C2")]
        [Address(RVA = "0x20DD4D0", Offset = "0x20DBED0", VA = "0x1820DD4D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067C2 token=0x60067C2 RVA=0x20DD4D0"); }
    }

    [Token(Token = "0x17001014")]
    public IReadOnlyList<Flare> Flares
    {
        [Token(Token = "0x60067C3")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067C3 token=0x60067C3 RVA=0x78C440"); }
    }

    [Token(Token = "0x17001015")]
    public float CullDistance
    {
        [Token(Token = "0x60067C4")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        get
        {
            // Reimplemented token=0x060067C4 nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._cullDistance;
        }
    }

    [Token(Token = "0x17001016")]
    public float Alpha
    {
        [Token(Token = "0x60067C5")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get
        {
            // Reimplemented token=0x060067C5 nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._totalAlpha;
        }
    }

    [Token(Token = "0x17001017")]
    public float Scale
    {
        [Token(Token = "0x60067C6")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        get
        {
            // Reimplemented token=0x060067C6 nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._totalScale;
        }
    }

    [Token(Token = "0x17001018")]
    public bool Enabled
    {
        [Token(Token = "0x60067C7")]
        [Address(RVA = "0x819770", Offset = "0x818170", VA = "0x180819770")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067C7 token=0x60067C7 RVA=0x819770"); }
    }

    [Token(Token = "0x60067C8")]
    [Address(RVA = "0x20DD510", Offset = "0x20DBF10", VA = "0x1820DD510")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067C8 token=0x60067C8 RVA=0x20DD510");
    }

    [Token(Token = "0x60067C9")]
    [Address(RVA = "0x20DD6D0", Offset = "0x20DC0D0", VA = "0x1820DD6D0")]
    public void SetAlpha(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067C9 token=0x60067C9 RVA=0x20DD6D0");
    }

    [Token(Token = "0x60067CA")]
    [Address(RVA = "0x20DD730", Offset = "0x20DC130", VA = "0x1820DD730")]
    public void SetScale(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067CA token=0x60067CA RVA=0x20DD730");
    }

    [Token(Token = "0x60067CB")]
    [Address(RVA = "0x20DD790", Offset = "0x20DC190", VA = "0x1820DD790")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067CB token=0x60067CB RVA=0x20DD790");
    }

    [Token(Token = "0x60067CC")]
    [Address(RVA = "0x20DD800", Offset = "0x20DC200", VA = "0x1820DD800")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067CC token=0x60067CC RVA=0x20DD800");
    }

    [Token(Token = "0x60067CD")]
    [Address(RVA = "0x20DD860", Offset = "0x20DC260", VA = "0x1820DD860")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067CD token=0x60067CD RVA=0x20DD860");
    }

    [Token(Token = "0x60067CE")]
    [Address(RVA = "0x20DD990", Offset = "0x20DC390", VA = "0x1820DD990")]
    public FlareLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067CE token=0x60067CE RVA=0x20DD990");
    }
}
