// REVIEWED RENDERER SUPPORT. Original identities retained; enclosing partial/abstract contracts stay explicit.
// Evidence: evidence/renderstack-camera-renderer-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Linq;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Data;

[Serializable]
[Token(Token = "0x200039C")]
public class CameraPurpose
{
    [Token(Token = "0x4001875")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private CameraType[] _cameraTypes;

    [Token(Token = "0x600185E")]
    [Address(RVA = "0x4A75FD0", Offset = "0x4A749D0", VA = "0x184A75FD0")]
    public CameraPurpose(IEnumerable<CameraType> cameraTypes)
    {
        // Reimplemented token=0x0600185E nativeRVA=0x4A75FD0.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        _cameraTypes = cameraTypes.ToArray();
    }

    [Token(Token = "0x600185F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CameraPurpose()
    {
        // Reimplemented token=0x0600185F nativeRVA=0x6C2000.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
    }

    [Token(Token = "0x6001860")]
    [Address(RVA = "0x4A760F0", Offset = "0x4A74AF0", VA = "0x184A760F0")]
    public bool IsValid(CameraType cameraType)
    {
        // Reimplemented token=0x06001860 nativeRVA=0x4A760F0.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        return _cameraTypes != null && _cameraTypes.Contains(cameraType);
    }
}
