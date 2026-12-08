// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002E4")]
public class BossKolontay : ABossLogic
{
    [Serializable]
    [Token(Token = "0x20002E5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000F21")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000F22")]
        [FieldOffset(Offset = "0x8")]
        public static Func<AIPlaceInfo, bool> _003C_003E9__26_0;

        [Token(Token = "0x60011DD")]
        [Address(RVA = "0x73E8E0", Offset = "0x73D2E0", VA = "0x18073E8E0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011DD token=0x60011DD RVA=0x73E8E0");
        }

        [Token(Token = "0x60011DE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011DE token=0x60011DE RVA=0x6C2000");
        }

        [Token(Token = "0x60011DF")]
        [Address(RVA = "0x73E980", Offset = "0x73D380", VA = "0x18073E980")]
        internal bool _003C_002Ector_003Eb__26_0(AIPlaceInfo x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011DF token=0x60011DF RVA=0x73E980");
        }
    }

    [Token(Token = "0x20002E6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass26_0
    {
        [Token(Token = "0x4000F23")]
        [FieldOffset(Offset = "0x10")]
        public BossKolontay _003C_003E4__this;

        [Token(Token = "0x4000F24")]
        [FieldOffset(Offset = "0x18")]
        public List<AIPlaceInfo> possibleAreas;

        [Token(Token = "0x60011E0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass26_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011E0 token=0x60011E0 RVA=0x6C2000");
        }

        [Token(Token = "0x60011E1")]
        [Address(RVA = "0x73EA10", Offset = "0x73D410", VA = "0x18073EA10")]
        internal Vector3 _003C_002Ector_003Eb__1(int i)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011E1 token=0x60011E1 RVA=0x73EA10");
        }
    }

    [Token(Token = "0x20002E7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass27_0
    {
        [Token(Token = "0x4000F25")]
        [FieldOffset(Offset = "0x10")]
        public BotOwner bot;

        [Token(Token = "0x4000F26")]
        [FieldOffset(Offset = "0x18")]
        public BossKolontay _003C_003E4__this;

        [Token(Token = "0x60011E2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011E2 token=0x60011E2 RVA=0x6C2000");
        }

        [Token(Token = "0x60011E3")]
        [Address(RVA = "0x73EBE0", Offset = "0x73D5E0", VA = "0x18073EBE0")]
        internal void _003COnGoalEnemyChanged_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011E3 token=0x60011E3 RVA=0x73EBE0");
        }
    }

    [Token(Token = "0x4000F17")]
    [FieldOffset(Offset = "0x20")]
    public bool _secutiryMovingClose;

    [Token(Token = "0x4000F18")]
    [FieldOffset(Offset = "0x24")]
    private Vector3 _offset;

    [Token(Token = "0x4000F19")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action<PatrolPointContainer> m_OnPatrolChanged;

    [Token(Token = "0x4000F1A")]
    private const float SDIST_TO_CALL = 10000f;

    [Token(Token = "0x4000F1B")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private bool AssaultCanKill__BackingField;

    [Token(Token = "0x4000F1C")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private PatrolPointContainer LastPatrol__BackingField;

    [Token(Token = "0x4000F1D")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private int? AreaId__BackingField;

    [Token(Token = "0x4000F1E")]
    [FieldOffset(Offset = "0x50")]
    private float _nextPossibleChangeTactics;

    [Token(Token = "0x4000F1F")]
    [FieldOffset(Offset = "0x54")]
    private float _nextCallTime;

    [Token(Token = "0x4000F20")]
    [FieldOffset(Offset = "0x58")]
    private bool _assaultDoProtect;

    [Token(Token = "0x17000446")]
    public bool AssaultCanKill
    {
        [Token(Token = "0x60011C9")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060011C9 nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AssaultCanKill__BackingField;
        }
        [Token(Token = "0x60011CA")]
        [Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060011CA nativeRVA=0x73CB80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AssaultCanKill__BackingField = value;
        }
    }

    [Token(Token = "0x17000447")]
    public bool SecutiryMovingClose
    {
        [Token(Token = "0x60011CB")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        get
        {
            // Reimplemented token=0x060011CB nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._secutiryMovingClose;
        }
        [Token(Token = "0x60011CC")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
        set
        {
            // Reimplemented token=0x060011CC nativeRVA=0x6C3760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._secutiryMovingClose = value;
        }
    }

    [Token(Token = "0x17000448")]
    public float DistanceToEnemy
    {
        [Token(Token = "0x60011CD")]
        [Address(RVA = "0x73CB90", Offset = "0x73B590", VA = "0x18073CB90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011CD token=0x60011CD RVA=0x73CB90"); }
    }

    [Token(Token = "0x17000449")]
    public PatrolPointContainer LastPatrol
    {
        [Token(Token = "0x60011CE")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060011CE nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastPatrol__BackingField;
        }
        [Token(Token = "0x60011CF")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011CF token=0x60011CF RVA=0x7397B0"); }
    }

    [Token(Token = "0x1700044A")]
    public int? AreaId
    {
        [Token(Token = "0x60011D0")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011D0 token=0x60011D0 RVA=0x718780"); }
        [Token(Token = "0x60011D1")]
        [Address(RVA = "0x73CBE0", Offset = "0x73B5E0", VA = "0x18073CBE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011D1 token=0x60011D1 RVA=0x73CBE0"); }
    }

    [Token(Token = "0x14000021")]
    public event Action<PatrolPointContainer> OnPatrolChanged
    {
        [Token(Token = "0x60011C7")]
        [Address(RVA = "0x73C950", Offset = "0x73B350", VA = "0x18073C950")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011C7 token=0x60011C7 RVA=0x73C950"); }
        [Token(Token = "0x60011C8")]
        [Address(RVA = "0x73CA60", Offset = "0x73B460", VA = "0x18073CA60")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011C8 token=0x60011C8 RVA=0x73CA60"); }
    }

    [Token(Token = "0x60011D2")]
    [Address(RVA = "0x73CBF0", Offset = "0x73B5F0", VA = "0x18073CBF0")]
    public BossKolontay(BotOwner owner, BotBoss bossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011D2 token=0x60011D2 RVA=0x73CBF0");
    }

    [Token(Token = "0x60011D3")]
    [Address(RVA = "0x73D4D0", Offset = "0x73BED0", VA = "0x18073D4D0")]
    private void OnGoalEnemyChanged(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011D3 token=0x60011D3 RVA=0x73D4D0");
    }

    [Token(Token = "0x60011D4")]
    [Address(RVA = "0x73DAA0", Offset = "0x73C4A0", VA = "0x18073DAA0")]
    private void OnEnemyHitted(BotOwner arg1, Player person)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011D4 token=0x60011D4 RVA=0x73DAA0");
    }

    [Token(Token = "0x60011D5")]
    [Address(RVA = "0x73DB80", Offset = "0x73C580", VA = "0x18073DB80")]
    private void OnGetHit(DamageInfo info, EBodyPart arg2, float arg3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011D5 token=0x60011D5 RVA=0x73DB80");
    }

    [Token(Token = "0x60011D6")]
    [Address(RVA = "0x73DD90", Offset = "0x73C790", VA = "0x18073DD90", Slot = "4")]
    public override void SetPatrolMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011D6 token=0x60011D6 RVA=0x73DD90");
    }

    [Token(Token = "0x60011D7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011D7 token=0x60011D7 RVA=0x6C2000");
    }

    [Token(Token = "0x60011D8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public override void BossLogicUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011D8 token=0x60011D8 RVA=0x6C2000");
    }

    [Token(Token = "0x60011D9")]
    [Address(RVA = "0x73DF20", Offset = "0x73C920", VA = "0x18073DF20")]
    public Vector3 GetOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011D9 token=0x60011D9 RVA=0x73DF20");
    }

    [Token(Token = "0x60011DA")]
    [Address(RVA = "0x73DFC0", Offset = "0x73C9C0", VA = "0x18073DFC0")]
    private void OnTargetPatrolPointSetted(PatrolPointContainer point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011DA token=0x60011DA RVA=0x73DFC0");
    }

    [Token(Token = "0x60011DB")]
    [Address(RVA = "0x73E030", Offset = "0x73CA30", VA = "0x18073E030", Slot = "8")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011DB token=0x60011DB RVA=0x73E030");
    }

    [Token(Token = "0x60011DC")]
    [Address(RVA = "0x73E470", Offset = "0x73CE70", VA = "0x18073E470")]
    public void MyAssaultCheckProtect(bool protectBoss)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011DC token=0x60011DC RVA=0x73E470");
    }
}
