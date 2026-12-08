// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x2002683")]
public class FreeSpaceCameraMoveSettings
{
    [Token(Token = "0x400D7A8")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private float _moveSpeed;

    [Token(Token = "0x400D7A9")]
    [FieldOffset(Offset = "0x14")]
    [SerializeField]
    private float _mouseRotationSpeed;

    [Token(Token = "0x400D7AA")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private float _autoRotationSpeed;

    [Token(Token = "0x400D7AB")]
    [FieldOffset(Offset = "0x1C")]
    [SerializeField]
    private float _screenEdgeDelta;

    [Token(Token = "0x400D7AC")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Transform _bounds;

    [Token(Token = "0x400D7AD")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Vector3 _defaultVirtualCameraLocalPosition;

    [Token(Token = "0x400D7AE")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private Vector3 _defaultVirtualCameraLocalRotation;

    [Token(Token = "0x400D7AF")]
    [FieldOffset(Offset = "0x40")]
    private Transform _cachedBounds;

    [Token(Token = "0x400D7B0")]
    [FieldOffset(Offset = "0x48")]
    private (float, float)? _xCameraBorder;

    [Token(Token = "0x400D7B1")]
    [FieldOffset(Offset = "0x54")]
    private (float, float)? _zCameraBorder;

    [Token(Token = "0x1700230B")]
    public float MoveSpeed
    {
        [Token(Token = "0x600F15D")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        get
        {
            // Reimplemented token=0x0600F15D nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._moveSpeed;
        }
    }

    [Token(Token = "0x1700230C")]
    public float MouseRotationSpeed
    {
        [Token(Token = "0x600F15E")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        get
        {
            // Reimplemented token=0x0600F15E nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._mouseRotationSpeed;
        }
    }

    [Token(Token = "0x1700230D")]
    public float AutoRotationSpeed
    {
        [Token(Token = "0x600F15F")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        get
        {
            // Reimplemented token=0x0600F15F nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._autoRotationSpeed;
        }
    }

    [Token(Token = "0x1700230E")]
    public float ScreenEdgeDelta
    {
        [Token(Token = "0x600F160")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10")]
        get
        {
            // Reimplemented token=0x0600F160 nativeRVA=0x8ADD10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._screenEdgeDelta;
        }
    }

    [Token(Token = "0x1700230F")]
    public Vector3 DefaultVirtualCameraLocalPosition
    {
        [Token(Token = "0x600F161")]
        [Address(RVA = "0xDC7230", Offset = "0xDC5C30", VA = "0x180DC7230")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F161 token=0x600F161 RVA=0xDC7230"); }
    }

    [Token(Token = "0x17002310")]
    public Vector3 DefaultVirtualCameraLocalRotation
    {
        [Token(Token = "0x600F162")]
        [Address(RVA = "0xDC7250", Offset = "0xDC5C50", VA = "0x180DC7250")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F162 token=0x600F162 RVA=0xDC7250"); }
    }

    [Token(Token = "0x600F163")]
    [Address(RVA = "0xDC7270", Offset = "0xDC5C70", VA = "0x180DC7270")]
    private void UpdateBounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F163 token=0x600F163 RVA=0xDC7270");
    }

    [Token(Token = "0x600F164")]
    [Address(RVA = "0xDC72E0", Offset = "0xDC5CE0", VA = "0x180DC72E0")]
    public (float, float) GetXCameraBorder()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F164 token=0x600F164 RVA=0xDC72E0");
    }

    [Token(Token = "0x600F165")]
    [Address(RVA = "0xDC7460", Offset = "0xDC5E60", VA = "0x180DC7460")]
    public (float, float) GetZCameraBorder()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F165 token=0x600F165 RVA=0xDC7460");
    }

    [Token(Token = "0x600F166")]
    [Address(RVA = "0xDC75E0", Offset = "0xDC5FE0", VA = "0x180DC75E0")]
    private (float, float) GetBounds(ref (float, float)? boundValue, float localPosition, float localScale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F166 token=0x600F166 RVA=0xDC75E0");
    }

    [Token(Token = "0x600F167")]
    [Address(RVA = "0xDC7840", Offset = "0xDC6240", VA = "0x180DC7840")]
    public FreeSpaceCameraMoveSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F167 token=0x600F167 RVA=0xDC7840");
    }
}
