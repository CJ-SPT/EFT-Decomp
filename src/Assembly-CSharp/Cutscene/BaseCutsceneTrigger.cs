// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFTools;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Timeline;

namespace Cutscene;

[Token(Token = "0x200104B")]
public class BaseCutsceneTrigger : MonoBehaviour
{
    [Token(Token = "0x400652E")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<BaseCutsceneTrigger, Player> m_OnPlayerCausesCutscene;

    [Token(Token = "0x400652F")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<Player> m_OnCutsceneEnded;

    [Token(Token = "0x4006530")]
    [FieldOffset(Offset = "0x30")]
    [ReadOnlyInInspector]
    [SerializeField]
    private int _cutsceneID;

    [Token(Token = "0x4006531")]
    [FieldOffset(Offset = "0x34")]
    [ReadOnlyInInspector]
    [SerializeField]
    private Vector3 _startPosition;

    [Token(Token = "0x4006532")]
    [FieldOffset(Offset = "0x40")]
    [ReadOnlyInInspector]
    [SerializeField]
    private Vector3 _startViewDirection;

    [Token(Token = "0x4006533")]
    [FieldOffset(Offset = "0x4C")]
    [ReadOnlyInInspector]
    [SerializeField]
    private float _startPlayerPosLevel;

    [Token(Token = "0x4006534")]
    [FieldOffset(Offset = "0x50")]
    [ReadOnlyInInspector]
    [SerializeField]
    private bool _needToProneAtStart;

    [Token(Token = "0x4006535")]
    [FieldOffset(Offset = "0x54")]
    [ReadOnlyInInspector]
    [SerializeField]
    private Vector3 _cutsceneEndPlayerPosition;

    [Token(Token = "0x4006536")]
    [FieldOffset(Offset = "0x60")]
    public CutsceneFakePlayerSteps fakePlayerSteps;

    [Token(Token = "0x4006537")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private TimelineAsset _timelineAsset;

    [Token(Token = "0x4006538")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private bool _callServerTeleportOnEnd;

    [Token(Token = "0x4006539")]
    [FieldOffset(Offset = "0x78")]
    private Player _playerCausedCutscene;

    [Token(Token = "0x1700108D")]
    public int CutsceneID
    {
        [Token(Token = "0x6006CB8")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        get
        {
            // Reimplemented token=0x06006CB8 nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._cutsceneID;
        }
    }

    [Token(Token = "0x1700108E")]
    public Vector3 StartPosition
    {
        [Token(Token = "0x6006CB9")]
        [Address(RVA = "0xDC7250", Offset = "0xDC5C50", VA = "0x180DC7250")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CB9 token=0x6006CB9 RVA=0xDC7250"); }
    }

    [Token(Token = "0x1700108F")]
    public Vector3 StartViewDirection
    {
        [Token(Token = "0x6006CBA")]
        [Address(RVA = "0x1B05210", Offset = "0x1B03C10", VA = "0x181B05210")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CBA token=0x6006CBA RVA=0x1B05210"); }
    }

    [Token(Token = "0x17001090")]
    public float StartPlayerPosLevel
    {
        [Token(Token = "0x6006CBB")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        get
        {
            // Reimplemented token=0x06006CBB nativeRVA=0xE486D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._startPlayerPosLevel;
        }
    }

    [Token(Token = "0x17001091")]
    public bool NeedToProneAtStart
    {
        [Token(Token = "0x6006CBC")]
        [Address(RVA = "0x7187F0", Offset = "0x7171F0", VA = "0x1807187F0")]
        get
        {
            // Reimplemented token=0x06006CBC nativeRVA=0x7187F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._needToProneAtStart;
        }
    }

    [Token(Token = "0x17001092")]
    public Vector3 CutsceneEndPlayerPosition
    {
        [Token(Token = "0x6006CBD")]
        [Address(RVA = "0x1B4C070", Offset = "0x1B4AA70", VA = "0x181B4C070")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CBD token=0x6006CBD RVA=0x1B4C070"); }
    }

    [Token(Token = "0x17001093")]
    public TimelineAsset TimeLineAsset
    {
        [Token(Token = "0x6006CBE")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x06006CBE nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._timelineAsset;
        }
    }

    [Token(Token = "0x1400012B")]
    public event Action<BaseCutsceneTrigger, Player> OnPlayerCausesCutscene
    {
        [Token(Token = "0x6006CB4")]
        [Address(RVA = "0x2189300", Offset = "0x2187D00", VA = "0x182189300")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CB4 token=0x6006CB4 RVA=0x2189300"); }
        [Token(Token = "0x6006CB5")]
        [Address(RVA = "0x2189410", Offset = "0x2187E10", VA = "0x182189410")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CB5 token=0x6006CB5 RVA=0x2189410"); }
    }

    [Token(Token = "0x1400012C")]
    public event Action<Player> OnCutsceneEnded
    {
        [Token(Token = "0x6006CB6")]
        [Address(RVA = "0x2189520", Offset = "0x2187F20", VA = "0x182189520")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CB6 token=0x6006CB6 RVA=0x2189520"); }
        [Token(Token = "0x6006CB7")]
        [Address(RVA = "0x2189630", Offset = "0x2188030", VA = "0x182189630")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CB7 token=0x6006CB7 RVA=0x2189630"); }
    }

    [Token(Token = "0x6006CBF")]
    [Address(RVA = "0x2189740", Offset = "0x2188140", VA = "0x182189740", Slot = "4")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CBF token=0x6006CBF RVA=0x2189740");
    }

    [Token(Token = "0x6006CC0")]
    [Address(RVA = "0x2189B20", Offset = "0x2188520", VA = "0x182189B20")]
    public void CallStartCutscene(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CC0 token=0x6006CC0 RVA=0x2189B20");
    }

    [Token(Token = "0x6006CC1")]
    [Address(RVA = "0x2189C60", Offset = "0x2188660", VA = "0x182189C60")]
    public void CallEndCutscene()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CC1 token=0x6006CC1 RVA=0x2189C60");
    }

    [Token(Token = "0x6006CC2")]
    [Address(RVA = "0x1F7DF90", Offset = "0x1F7C990", VA = "0x181F7DF90")]
    public BaseCutsceneTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CC2 token=0x6006CC2 RVA=0x1F7DF90");
    }
}
