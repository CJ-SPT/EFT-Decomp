// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Vehicle;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D2F")]
public class BTRExhaustSmokeController : MonoBehaviour
{
    [Token(Token = "0x4004DD8")]
    private const float RATE_IN_MOVE = 100f;

    [Token(Token = "0x4004DD9")]
    [FieldOffset(Offset = "0x20")]
    private readonly Vector2 _lifetimeHardInMove;

    [Token(Token = "0x4004DDA")]
    [FieldOffset(Offset = "0x28")]
    private readonly Vector2 _lifetimeSoftInMove;

    [Token(Token = "0x4004DDB")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private BTRExhaustSmokeVisual[] _exhaustEffects;

    [Token(Token = "0x4004DDC")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private BTRExhaustSmokeProperties _movingProperties;

    [Token(Token = "0x4004DDD")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private BTRExhaustSmokeProperties _idleProperties;

    [Token(Token = "0x4004DDE")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private float _lightModeTimeChange;

    [Token(Token = "0x4004DDF")]
    [FieldOffset(Offset = "0x90")]
    private BTRView _btrView;

    [Token(Token = "0x4004DE0")]
    [FieldOffset(Offset = "0x98")]
    private bool _inSoftState;

    [Token(Token = "0x4004DE1")]
    [FieldOffset(Offset = "0x99")]
    private bool _stateRouteChanged;

    [Token(Token = "0x4004DE2")]
    [FieldOffset(Offset = "0x9C")]
    private float _currentTime;

    [Token(Token = "0x6005A1B")]
    [Address(RVA = "0x1F50350", Offset = "0x1F4ED50", VA = "0x181F50350")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A1B token=0x6005A1B RVA=0x1F50350");
    }

    [Token(Token = "0x6005A1C")]
    [Address(RVA = "0x1F50480", Offset = "0x1F4EE80", VA = "0x181F50480")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A1C token=0x6005A1C RVA=0x1F50480");
    }

    [Token(Token = "0x6005A1D")]
    [Address(RVA = "0x1F505C0", Offset = "0x1F4EFC0", VA = "0x181F505C0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A1D token=0x6005A1D RVA=0x1F505C0");
    }

    [Token(Token = "0x6005A1E")]
    [Address(RVA = "0x1F507D0", Offset = "0x1F4F1D0", VA = "0x181F507D0")]
    private void OnRouteStateChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A1E token=0x6005A1E RVA=0x1F507D0");
    }

    [Token(Token = "0x6005A1F")]
    [Address(RVA = "0x1F50850", Offset = "0x1F4F250", VA = "0x181F50850")]
    private void OnMoveUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A1F token=0x6005A1F RVA=0x1F50850");
    }

    [Token(Token = "0x6005A20")]
    [Address(RVA = "0x1F50930", Offset = "0x1F4F330", VA = "0x181F50930")]
    private void OnStateChanged(EBtrState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A20 token=0x6005A20 RVA=0x1F50930");
    }

    [Token(Token = "0x6005A21")]
    [Address(RVA = "0x1F50980", Offset = "0x1F4F380", VA = "0x181F50980")]
    private void SetHardProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A21 token=0x6005A21 RVA=0x1F50980");
    }

    [Token(Token = "0x6005A22")]
    [Address(RVA = "0x1F50A50", Offset = "0x1F4F450", VA = "0x181F50A50")]
    private void SetSoftProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A22 token=0x6005A22 RVA=0x1F50A50");
    }

    [Token(Token = "0x6005A23")]
    [Address(RVA = "0x1F50B30", Offset = "0x1F4F530", VA = "0x181F50B30")]
    private void SetHardIntermediateProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A23 token=0x6005A23 RVA=0x1F50B30");
    }

    [Token(Token = "0x6005A24")]
    [Address(RVA = "0x1F50D30", Offset = "0x1F4F730", VA = "0x181F50D30")]
    private void SetSoftIntermediateProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A24 token=0x6005A24 RVA=0x1F50D30");
    }

    [Token(Token = "0x6005A25")]
    [Address(RVA = "0x1F50F30", Offset = "0x1F4F930", VA = "0x181F50F30")]
    public BTRExhaustSmokeController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A25 token=0x6005A25 RVA=0x1F50F30");
    }
}
