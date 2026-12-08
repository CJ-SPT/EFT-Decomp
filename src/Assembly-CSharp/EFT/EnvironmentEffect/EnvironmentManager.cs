// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.EnvironmentEffect;

[Token(Token = "0x20033B0")]
public class EnvironmentManager : EnvironmentManagerBase
{
    [Token(Token = "0x401090F")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _isPlayerInEnvironment;

    [Token(Token = "0x4010910")]
    [FieldOffset(Offset = "0x48")]
    [Header("Outdoor")]
    [SerializeField]
    private float OutdoorFadeTime;

    [Token(Token = "0x4010911")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private float OutdoorExposureSpeed;

    [Token(Token = "0x4010912")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private float OutdoorExposureOffset;

    [Token(Token = "0x4010913")]
    [FieldOffset(Offset = "0x54")]
    [Header("Long Shadow Reduising")]
    public bool EnableLongShadowsCorrection;

    [Token(Token = "0x4010914")]
    [FieldOffset(Offset = "0x58")]
    [MinMaxVec2(0f, 24f, -1f)]
    [SerializeField]
    private Vector2 ShadowInterval1;

    [Token(Token = "0x4010915")]
    [FieldOffset(Offset = "0x60")]
    [MinMaxVec2(0f, 24f, -1f)]
    [SerializeField]
    private Vector2 ShadowInterval2;

    [Token(Token = "0x4010916")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private float ShadowDecreaseFactor;

    [Token(Token = "0x4010917")]
    [FieldOffset(Offset = "0x6C")]
    [SerializeField]
    private float ShadowMinDistance;

    [Token(Token = "0x4010918")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private EnvironmentType Environment__BackingField;

    [Token(Token = "0x4010919")]
    [FieldOffset(Offset = "0x74")]
    [CompilerGenerated]
    private bool InBunker__BackingField;

    [Token(Token = "0x401091A")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private float ExposureSpeed__BackingField;

    [Token(Token = "0x401091B")]
    [FieldOffset(Offset = "0x7C")]
    [CompilerGenerated]
    private float ExposureMiddleGrey__BackingField;

    [Token(Token = "0x401091C")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action<int, EnvironmentType> m_OnPlayerEnvironmentChanged;

    [Token(Token = "0x401091D")]
    [FieldOffset(Offset = "0x88")]
    private float _targetExposureSpeed;

    [Token(Token = "0x401091E")]
    [FieldOffset(Offset = "0x8C")]
    private float _targetExposureOffset;

    [Token(Token = "0x401091F")]
    [FieldOffset(Offset = "0x90")]
    private Dictionary<int, EnvironmentType> _playersCurrentEnvironmentTypes;

    [Token(Token = "0x4010920")]
    [FieldOffset(Offset = "0x98")]
    private float _fadeTime;

    [Token(Token = "0x4010921")]
    [FieldOffset(Offset = "0x9C")]
    private float _exposureMiddleGreyVelocity;

    [Token(Token = "0x4010922")]
    [FieldOffset(Offset = "0xA0")]
    private float _exposureSpeedVelocity;

    [Token(Token = "0x4010923")]
    [FieldOffset(Offset = "0xA8")]
    private IThermalVision _thermalVision;

    [Token(Token = "0x4010924")]
    [FieldOffset(Offset = "0xB0")]
    private int _frameCount;

    [Token(Token = "0x170032EB")]
    public EnvironmentType Environment
    {
        [Token(Token = "0x601399E")]
        [Address(RVA = "0xFCDD40", Offset = "0xFCC740", VA = "0x180FCDD40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601399E nativeRVA=0xFCDD40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Environment__BackingField;
        }
        [Token(Token = "0x601399F")]
        [Address(RVA = "0xFCDD50", Offset = "0xFCC750", VA = "0x180FCDD50")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601399F nativeRVA=0xFCDD50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Environment__BackingField = value;
        }
    }

    [Token(Token = "0x170032EC")]
    public bool InBunker
    {
        [Token(Token = "0x60139A0")]
        [Address(RVA = "0x1271520", Offset = "0x126FF20", VA = "0x181271520")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060139A0 nativeRVA=0x1271520.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InBunker__BackingField;
        }
        [Token(Token = "0x60139A1")]
        [Address(RVA = "0x1271530", Offset = "0x126FF30", VA = "0x181271530")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060139A1 nativeRVA=0x1271530.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.InBunker__BackingField = value;
        }
    }

    [Token(Token = "0x170032ED")]
    public float ExposureSpeed
    {
        [Token(Token = "0x60139A2")]
        [Address(RVA = "0xBE6AE0", Offset = "0xBE54E0", VA = "0x180BE6AE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060139A2 nativeRVA=0xBE6AE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ExposureSpeed__BackingField;
        }
        [Token(Token = "0x60139A3")]
        [Address(RVA = "0x1271540", Offset = "0x126FF40", VA = "0x181271540")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060139A3 nativeRVA=0x1271540.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ExposureSpeed__BackingField = value;
        }
    }

    [Token(Token = "0x170032EE")]
    public float ExposureMiddleGrey
    {
        [Token(Token = "0x60139A4")]
        [Address(RVA = "0xBE6AF0", Offset = "0xBE54F0", VA = "0x180BE6AF0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060139A4 nativeRVA=0xBE6AF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ExposureMiddleGrey__BackingField;
        }
        [Token(Token = "0x60139A5")]
        [Address(RVA = "0xE258A0", Offset = "0xE242A0", VA = "0x180E258A0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060139A5 nativeRVA=0xE258A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ExposureMiddleGrey__BackingField = value;
        }
    }

    [Token(Token = "0x170032EF")]
    public static new EnvironmentManager Instance
    {
        [Token(Token = "0x60139A8")]
        [Address(RVA = "0x1271790", Offset = "0x1270190", VA = "0x181271790")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139A8 token=0x60139A8 RVA=0x1271790"); }
    }

    [Token(Token = "0x170032F0")]
    private float OutdoorShadowDistance
    {
        [Token(Token = "0x60139A9")]
        [Address(RVA = "0x1271820", Offset = "0x1270220", VA = "0x181271820")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139A9 token=0x60139A9 RVA=0x1271820"); }
    }

    [Token(Token = "0x170032F1")]
    private bool IsMainThermalVisionOn
    {
        [Token(Token = "0x60139AA")]
        [Address(RVA = "0x12719D0", Offset = "0x12703D0", VA = "0x1812719D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139AA token=0x60139AA RVA=0x12719D0"); }
    }

    [Token(Token = "0x140003DD")]
    public event Action<int, EnvironmentType> OnPlayerEnvironmentChanged
    {
        [Token(Token = "0x60139A6")]
        [Address(RVA = "0x1271550", Offset = "0x126FF50", VA = "0x181271550")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139A6 token=0x60139A6 RVA=0x1271550"); }
        [Token(Token = "0x60139A7")]
        [Address(RVA = "0x1271670", Offset = "0x1270070", VA = "0x181271670")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139A7 token=0x60139A7 RVA=0x1271670"); }
    }

    [Token(Token = "0x60139AB")]
    [Address(RVA = "0x1271AF0", Offset = "0x12704F0", VA = "0x181271AF0", Slot = "5")]
    protected override void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139AB token=0x60139AB RVA=0x1271AF0");
    }

    [Token(Token = "0x60139AC")]
    [Address(RVA = "0x1271D20", Offset = "0x1270720", VA = "0x181271D20")]
    public EnvironmentType GetPlayerCurrentEnvironmentType(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139AC token=0x60139AC RVA=0x1271D20");
    }

    [Token(Token = "0x60139AD")]
    [Address(RVA = "0x1271DC0", Offset = "0x12707C0", VA = "0x181271DC0")]
    public EnvironmentType GetEnvironmentByPos(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139AD token=0x60139AD RVA=0x1271DC0");
    }

    [Token(Token = "0x60139AE")]
    [Address(RVA = "0x1271EE0", Offset = "0x12708E0", VA = "0x181271EE0")]
    public void UpdateEnvironmentForPlayer(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139AE token=0x60139AE RVA=0x1271EE0");
    }

    [Token(Token = "0x60139AF")]
    [Address(RVA = "0x1271FB0", Offset = "0x12709B0", VA = "0x181271FB0", Slot = "6")]
    protected override void SetTriggerForPlayer(IPlayer player, IndoorTrigger trigger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139AF token=0x60139AF RVA=0x1271FB0");
    }

    [Token(Token = "0x60139B0")]
    [Address(RVA = "0x1272480", Offset = "0x1270E80", VA = "0x181272480")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139B0 token=0x60139B0 RVA=0x1272480");
    }

    [Token(Token = "0x60139B1")]
    [Address(RVA = "0x1272790", Offset = "0x1271190", VA = "0x181272790")]
    private float GetLongShadowCorrectionFactor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139B1 token=0x60139B1 RVA=0x1272790");
    }

    [Token(Token = "0x60139B2")]
    [Address(RVA = "0x12728D0", Offset = "0x12712D0", VA = "0x1812728D0", Slot = "4")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139B2 token=0x60139B2 RVA=0x12728D0");
    }

    [Token(Token = "0x60139B3")]
    [Address(RVA = "0x1272A90", Offset = "0x1271490", VA = "0x181272A90")]
    public EnvironmentManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139B3 token=0x60139B3 RVA=0x1272A90");
    }

    [Token(Token = "0x60139B4")]
    [Address(RVA = "0x1272C90", Offset = "0x1271690", VA = "0x181272C90")]
    static EnvironmentManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139B4 token=0x60139B4 RVA=0x1272C90");
    }
}
