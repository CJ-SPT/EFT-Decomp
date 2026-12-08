// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D81")]
public class GrassTrampler : MonoBehaviour
{
    [Token(Token = "0x40051D0")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AnimationCurve _angleCurve;

    [Token(Token = "0x40051D1")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    public float TransitionTimeBetweenStates;

    [Token(Token = "0x40051D2")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    public GrassValues StandGrassValues;

    [Token(Token = "0x40051D3")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    public GrassValues DuckGrassValues;

    [Token(Token = "0x40051D4")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    public GrassValues ProneGrassValues;

    [Token(Token = "0x40051D5")]
    private const string GRASSPOSITION = "_GrassPlayerPosition";

    [Token(Token = "0x40051D6")]
    private const string GRASSDIRECTION = "_GrassPlayerDirection";

    [Token(Token = "0x40051D7")]
    private const string GRASSVALUES = "_GrassValues";

    [Token(Token = "0x40051D8")]
    [FieldOffset(Offset = "0x48")]
    private AnimationCurve _curve;

    [Token(Token = "0x40051D9")]
    [FieldOffset(Offset = "0x50")]
    private GrassValues _currenGrassValues;

    [Token(Token = "0x40051DA")]
    [FieldOffset(Offset = "0x58")]
    private Vector3 _playerPosition;

    [Token(Token = "0x40051DB")]
    [FieldOffset(Offset = "0x64")]
    private Vector3 _playerDirection;

    [Token(Token = "0x40051DC")]
    [FieldOffset(Offset = "0x70")]
    private Vector3 _lastPlayerDirection;

    [Token(Token = "0x40051DD")]
    [FieldOffset(Offset = "0x7C")]
    private EPlayerPose _lastPlayerPose;

    [Token(Token = "0x40051DE")]
    [FieldOffset(Offset = "0x80")]
    private bool _isTransitionToProne;

    [Token(Token = "0x40051DF")]
    [FieldOffset(Offset = "0x84")]
    private float _firstDeviationTime;

    [Token(Token = "0x40051E0")]
    [FieldOffset(Offset = "0x88")]
    private float _onePhaseTime;

    [Token(Token = "0x40051E1")]
    [FieldOffset(Offset = "0x8C")]
    private float _switchPoseTime;

    [Token(Token = "0x40051E2")]
    [FieldOffset(Offset = "0x90")]
    private float _startTimeOfMove;

    [Token(Token = "0x40051E3")]
    [FieldOffset(Offset = "0x94")]
    private float _lastMovingInSameDirectionTime;

    [Token(Token = "0x40051E4")]
    [FieldOffset(Offset = "0x98")]
    private float _animationDeltaTime;

    [Token(Token = "0x40051E5")]
    [FieldOffset(Offset = "0xA0")]
    private GrassValues _startGrassValues;

    [Token(Token = "0x40051E6")]
    [FieldOffset(Offset = "0xA8")]
    private float _lastAngleInRads;

    [Token(Token = "0x17000DF8")]
    private Player Player
    {
        [Token(Token = "0x6005CC3")]
        [Address(RVA = "0x829840", Offset = "0x828240", VA = "0x180829840")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CC3 token=0x6005CC3 RVA=0x829840"); }
    }

    [Token(Token = "0x17000DF9")]
    private EPlayerPose PlayerPose
    {
        [Token(Token = "0x6005CC4")]
        [Address(RVA = "0x1FA0C20", Offset = "0x1F9F620", VA = "0x181FA0C20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CC4 token=0x6005CC4 RVA=0x1FA0C20"); }
    }

    [Token(Token = "0x6005CC5")]
    [Address(RVA = "0x1FA0CC0", Offset = "0x1F9F6C0", VA = "0x181FA0CC0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CC5 token=0x6005CC5 RVA=0x1FA0CC0");
    }

    [Token(Token = "0x6005CC6")]
    [Address(RVA = "0x1FA0E90", Offset = "0x1F9F890", VA = "0x181FA0E90")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CC6 token=0x6005CC6 RVA=0x1FA0E90");
    }

    [Token(Token = "0x6005CC7")]
    [Address(RVA = "0x1FA1070", Offset = "0x1F9FA70", VA = "0x181FA1070")]
    private void CalculateValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CC7 token=0x6005CC7 RVA=0x1FA1070");
    }

    [Token(Token = "0x6005CC8")]
    [Address(RVA = "0x1FA17D0", Offset = "0x1FA01D0", VA = "0x181FA17D0")]
    private GrassValues GetGrassValuesByPose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CC8 token=0x6005CC8 RVA=0x1FA17D0");
    }

    [Token(Token = "0x6005CC9")]
    [Address(RVA = "0x1FA1850", Offset = "0x1FA0250", VA = "0x181FA1850")]
    private void SetShaderValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CC9 token=0x6005CC9 RVA=0x1FA1850");
    }

    [Token(Token = "0x6005CCA")]
    [Address(RVA = "0x1FA1CA0", Offset = "0x1FA06A0", VA = "0x181FA1CA0")]
    private float GetStandingDeviationAngle(float startTimeOfMove, float delta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CCA token=0x6005CCA RVA=0x1FA1CA0");
    }

    [Token(Token = "0x6005CCB")]
    [Address(RVA = "0x1FA1DA0", Offset = "0x1FA07A0", VA = "0x181FA1DA0")]
    private float GetLyingDeviationAngle(float startTimeOfMove, float delta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CCB token=0x6005CCB RVA=0x1FA1DA0");
    }

    [Token(Token = "0x6005CCC")]
    [Address(RVA = "0x1FA1E00", Offset = "0x1FA0800", VA = "0x181FA1E00")]
    public GrassTrampler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CCC token=0x6005CCC RVA=0x1FA1E00");
    }
}
