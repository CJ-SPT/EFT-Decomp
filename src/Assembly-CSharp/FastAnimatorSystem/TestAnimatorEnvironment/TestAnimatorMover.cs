// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace FastAnimatorSystem.TestAnimatorEnvironment;

[Token(Token = "0x20013FF")]
public class TestAnimatorMover : MonoBehaviour
{
    [Token(Token = "0x40079A1")]
    [FieldOffset(Offset = "0x20")]
    public TestAnimatorSkeleton[] skeletons;

    [Token(Token = "0x40079A2")]
    [FieldOffset(Offset = "0x28")]
    public Slider aimAngleSlider;

    [Token(Token = "0x40079A3")]
    [FieldOffset(Offset = "0x30")]
    public Slider speedSlider;

    [Token(Token = "0x40079A4")]
    [FieldOffset(Offset = "0x38")]
    public Slider levelSlider;

    [Token(Token = "0x40079A5")]
    [FieldOffset(Offset = "0x40")]
    public Slider tiltSlider;

    [Token(Token = "0x40079A6")]
    [FieldOffset(Offset = "0x48")]
    public Slider deltaRotationSlider;

    [Token(Token = "0x40079A7")]
    [FieldOffset(Offset = "0x50")]
    public Slider firstActionSlider;

    [Token(Token = "0x40079A8")]
    [FieldOffset(Offset = "0x58")]
    public Text frameLabel;

    [Token(Token = "0x40079A9")]
    [FieldOffset(Offset = "0x60")]
    public bool showDeltaLog;

    [Token(Token = "0x40079AA")]
    [FieldOffset(Offset = "0x61")]
    public bool thirdPersonParam;

    [Token(Token = "0x40079AB")]
    [FieldOffset(Offset = "0x62")]
    public bool replayRecord;

    [Token(Token = "0x40079AC")]
    [FieldOffset(Offset = "0x63")]
    public bool applyDeltaPositionOnRecord;

    [Token(Token = "0x40079AD")]
    [FieldOffset(Offset = "0x68")]
    public string recordFilePath;

    [Token(Token = "0x40079AE")]
    [FieldOffset(Offset = "0x70")]
    public bool autoMove;

    [Token(Token = "0x40079AF")]
    [FieldOffset(Offset = "0x71")]
    public bool autoProne;

    [Token(Token = "0x40079B0")]
    [FieldOffset(Offset = "0x72")]
    public bool autoDeltaRotation;

    [Token(Token = "0x40079B1")]
    [FieldOffset(Offset = "0x73")]
    public bool autoJump;

    [Token(Token = "0x40079B2")]
    [FieldOffset(Offset = "0x74")]
    public int targetFrameRate;

    [Token(Token = "0x40079B3")]
    [FieldOffset(Offset = "0x78")]
    private readonly int _directX;

    [Token(Token = "0x40079B4")]
    [FieldOffset(Offset = "0x7C")]
    private readonly int _directY;

    [Token(Token = "0x40079B5")]
    [FieldOffset(Offset = "0x80")]
    private readonly int _inert;

    [Token(Token = "0x40079B6")]
    [FieldOffset(Offset = "0x84")]
    private readonly int _isJumping;

    [Token(Token = "0x40079B7")]
    [FieldOffset(Offset = "0x88")]
    private readonly int _isLanding;

    [Token(Token = "0x40079B8")]
    [FieldOffset(Offset = "0x8C")]
    private readonly int _tilt;

    [Token(Token = "0x40079B9")]
    [FieldOffset(Offset = "0x90")]
    private readonly int _level;

    [Token(Token = "0x40079BA")]
    [FieldOffset(Offset = "0x94")]
    private readonly int _aimAngle;

    [Token(Token = "0x40079BB")]
    [FieldOffset(Offset = "0x98")]
    private readonly int _speed;

    [Token(Token = "0x40079BC")]
    [FieldOffset(Offset = "0x9C")]
    private readonly int _direct;

    [Token(Token = "0x40079BD")]
    [FieldOffset(Offset = "0xA0")]
    private readonly int _thirdPerson;

    [Token(Token = "0x40079BE")]
    [FieldOffset(Offset = "0xA4")]
    private readonly int _prone;

    [Token(Token = "0x40079BF")]
    [FieldOffset(Offset = "0xA8")]
    private readonly int _proneReload;

    [Token(Token = "0x40079C0")]
    [FieldOffset(Offset = "0xAC")]
    private readonly int _deltaRotation;

    [Token(Token = "0x40079C1")]
    [FieldOffset(Offset = "0xB0")]
    private readonly int _sprint;

    [Token(Token = "0x40079C2")]
    [FieldOffset(Offset = "0xB4")]
    private readonly int _firstAction;

    [Token(Token = "0x40079C3")]
    [FieldOffset(Offset = "0xB8")]
    private readonly int _footStep;

    [Token(Token = "0x40079C4")]
    [FieldOffset(Offset = "0xBC")]
    private readonly int _fallingDown;

    [Token(Token = "0x40079C5")]
    [FieldOffset(Offset = "0xC0")]
    private List<IAnimator> _animators;

    [Token(Token = "0x40079C6")]
    [FieldOffset(Offset = "0xC8")]
    private float _prevDirX;

    [Token(Token = "0x40079C7")]
    [FieldOffset(Offset = "0xCC")]
    private float _prevDirY;

    [Token(Token = "0x40079C8")]
    [FieldOffset(Offset = "0xD0")]
    private bool _proneVal;

    [Token(Token = "0x40079C9")]
    [FieldOffset(Offset = "0xD1")]
    private bool _sprintVal;

    [Token(Token = "0x40079CA")]
    [FieldOffset(Offset = "0xD2")]
    private bool _proneReloadVal;

    [Token(Token = "0x40079CB")]
    [FieldOffset(Offset = "0xD3")]
    private bool _prevAutoMove;

    [Token(Token = "0x40079CC")]
    [FieldOffset(Offset = "0xD4")]
    private int recordCounter;

    [Token(Token = "0x60081FA")]
    [Address(RVA = "0x23420C0", Offset = "0x2340AC0", VA = "0x1823420C0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081FA token=0x60081FA RVA=0x23420C0");
    }

    [Token(Token = "0x60081FB")]
    [Address(RVA = "0x23422D0", Offset = "0x2340CD0", VA = "0x1823422D0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081FB token=0x60081FB RVA=0x23422D0");
    }

    [Token(Token = "0x60081FC")]
    [Address(RVA = "0x23430D0", Offset = "0x2341AD0", VA = "0x1823430D0")]
    private void ShowLog()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081FC token=0x60081FC RVA=0x23430D0");
    }

    [Token(Token = "0x60081FD")]
    [Address(RVA = "0x2343800", Offset = "0x2342200", VA = "0x182343800")]
    private string VecToStr(Vector3 vec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081FD token=0x60081FD RVA=0x2343800");
    }

    [Token(Token = "0x60081FE")]
    [Address(RVA = "0x2343940", Offset = "0x2342340", VA = "0x182343940")]
    private string QuatToStr(Quaternion vec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081FE token=0x60081FE RVA=0x2343940");
    }

    [Token(Token = "0x60081FF")]
    [Address(RVA = "0x2343AB0", Offset = "0x23424B0", VA = "0x182343AB0")]
    public TestAnimatorMover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081FF token=0x60081FF RVA=0x2343AB0");
    }
}
