// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Core;

[Serializable]
[Token(Token = "0x20003B2")]
public class InjectionEventData
{
    [Token(Token = "0x400189F")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private CameraEvent _cameraEvent;

    [Token(Token = "0x40018A0")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private InjectionPoint[] _points;

    [Token(Token = "0x17000921")]
    public CameraEvent CameraEvent
    {
        [Token(Token = "0x60018D0")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get
        {
            // Reimplemented token=0x060018D0 nativeRVA=0x804E20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cameraEvent;
        }
    }

    [Token(Token = "0x17000922")]
    public IEnumerable<InjectionPoint> Points
    {
        [Token(Token = "0x60018D1")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018D1 token=0x60018D1 RVA=0x765DD0"); }
    }

    [Token(Token = "0x60018D2")]
    [Address(RVA = "0x4A79AD0", Offset = "0x4A784D0", VA = "0x184A79AD0")]
    public InjectionEventData(CameraEvent cameraEvent, IEnumerable<InjectionPoint> points)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018D2 token=0x60018D2 RVA=0x4A79AD0");
    }

    [Token(Token = "0x60018D3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public InjectionEventData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018D3 token=0x60018D3 RVA=0x6C2000");
    }
}
