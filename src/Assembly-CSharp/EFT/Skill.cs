// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001CDD")]
public class Skill : BaseSkill
{
    [Token(Token = "0x400A977")]
    public const int MAX_LEVEL = 50;

    [Token(Token = "0x400A978")]
    public const int DEFAULT_EXP_LEVEL = 9;

    [Token(Token = "0x400A979")]
    public const int ADDITIONAL_EXP_PER_LEVEL = 10;

    [Token(Token = "0x400A97A")]
    [FieldOffset(Offset = "0x48")]
    public readonly SkillManager.Buff[] Buffs;

    [Token(Token = "0x400A97B")]
    [FieldOffset(Offset = "0x50")]
    public readonly ESkillClass Class;

    [Token(Token = "0x400A97C")]
    [FieldOffset(Offset = "0x54")]
    private float _pointsEarned;

    [Token(Token = "0x400A97D")]
    [FieldOffset(Offset = "0x58")]
    private float _effectiveness;

    [Token(Token = "0x400A97E")]
    [FieldOffset(Offset = "0x5C")]
    private float _fatigueTimer;

    [Token(Token = "0x400A97F")]
    [FieldOffset(Offset = "0x60")]
    public readonly BindableEvent OnLevelUp;

    [Token(Token = "0x400A980")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private readonly SkillManager SkillManager__BackingField;

    [Token(Token = "0x400A981")]
    [FieldOffset(Offset = "0x70")]
    public readonly bool Locked;

    [Token(Token = "0x17001C8B")]
    public SkillManager SkillManager
    {
        [Token(Token = "0x600BE80")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600BE80 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SkillManager__BackingField;
        }
    }

    [Token(Token = "0x17001C8C")]
    public int LevelExp
    {
        [Token(Token = "0x600BE81")]
        [Address(RVA = "0x9276C0", Offset = "0x9260C0", VA = "0x1809276C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE81 token=0x600BE81 RVA=0x9276C0"); }
    }

    [Token(Token = "0x17001C8D")]
    public bool IsEliteLevel
    {
        [Token(Token = "0x600BE82")]
        [Address(RVA = "0x927710", Offset = "0x926110", VA = "0x180927710")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE82 token=0x600BE82 RVA=0x927710"); }
    }

    [Token(Token = "0x17001C8E")]
    private bool IsInRaid
    {
        [Token(Token = "0x600BE83")]
        [Address(RVA = "0x927750", Offset = "0x926150", VA = "0x180927750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE83 token=0x600BE83 RVA=0x927750"); }
    }

    [Token(Token = "0x17001C8F")]
    public float BaseProgress
    {
        [Token(Token = "0x600BE84")]
        [Address(RVA = "0x927880", Offset = "0x926280", VA = "0x180927880")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE84 token=0x600BE84 RVA=0x927880"); }
    }

    [Token(Token = "0x17001C90")]
    public float ProgressValue
    {
        [Token(Token = "0x600BE85")]
        [Address(RVA = "0x9279D0", Offset = "0x9263D0", VA = "0x1809279D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE85 token=0x600BE85 RVA=0x9279D0"); }
    }

    [Token(Token = "0x17001C91")]
    public float ProgressEarned
    {
        [Token(Token = "0x600BE86")]
        [Address(RVA = "0x927AA0", Offset = "0x9264A0", VA = "0x180927AA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE86 token=0x600BE86 RVA=0x927AA0"); }
    }

    [Token(Token = "0x17001C92")]
    public override float PointsEarned
    {
        [Token(Token = "0x600BE87")]
        [Address(RVA = "0x927B30", Offset = "0x926530", VA = "0x180927B30", Slot = "7")]
        get
        {
            // Reimplemented token=0x0600BE87 nativeRVA=0x927B30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._pointsEarned;
        }
    }

    [Token(Token = "0x17001C93")]
    public override float Effectiveness
    {
        [Token(Token = "0x600BE88")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40", Slot = "8")]
        get
        {
            // Reimplemented token=0x0600BE88 nativeRVA=0x927B40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._effectiveness;
        }
    }

    [Token(Token = "0x17001C94")]
    public override int Buff
    {
        [Token(Token = "0x600BE96")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE96 token=0x600BE96 RVA=0x871A70"); }
        [Token(Token = "0x600BE97")]
        [Address(RVA = "0x9289B0", Offset = "0x9273B0", VA = "0x1809289B0", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE97 token=0x600BE97 RVA=0x9289B0"); }
    }

    [Token(Token = "0x600BE89")]
    [Address(RVA = "0x927B50", Offset = "0x926550", VA = "0x180927B50")]
    public Skill(
        SkillManager skillManager,
        ESkillId id,
        ESkillClass skillClass,
        SkillManager.SkillAction[] actions,
        SkillManager.Buff[] buffs
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE89 token=0x600BE89 RVA=0x927B50");
    }

    [Token(Token = "0x600BE8A")]
    [Address(RVA = "0x927D20", Offset = "0x926720", VA = "0x180927D20")]
    public void UpdateFromServer(ChangeSkillExperiencePacket skillPacket, bool silent = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE8A token=0x600BE8A RVA=0x927D20");
    }

    [Token(Token = "0x600BE8B")]
    [Address(RVA = "0x927E00", Offset = "0x926800", VA = "0x180927E00")]
    public void UpdateFromInfo(SkillsDescriptor.SkillInfoDescriptor skillInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE8B token=0x600BE8B RVA=0x927E00");
    }

    [Token(Token = "0x600BE8C")]
    [Address(RVA = "0x927EC0", Offset = "0x9268C0", VA = "0x180927EC0", Slot = "11")]
    public override void SetPointsEarnedInSession(float fatigue, bool updateEffectiveness = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE8C token=0x600BE8C RVA=0x927EC0");
    }

    [Token(Token = "0x600BE8D")]
    [Address(RVA = "0x927F00", Offset = "0x926900", VA = "0x180927F00")]
    public float CalculateExpOnFirstLevels(float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE8D token=0x600BE8D RVA=0x927F00");
    }

    [Token(Token = "0x600BE8E")]
    [Address(RVA = "0x928010", Offset = "0x926A10", VA = "0x180928010")]
    private int CalculateLevelExp(int level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE8E token=0x600BE8E RVA=0x928010");
    }

    [Token(Token = "0x600BE8F")]
    [Address(RVA = "0x928030", Offset = "0x926A30", VA = "0x180928030")]
    public void AddPointsEarnedForWorkout(float pointsEarnedDelta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE8F token=0x600BE8F RVA=0x928030");
    }

    [Token(Token = "0x600BE90")]
    [Address(RVA = "0x928040", Offset = "0x926A40", VA = "0x180928040")]
    public float UseEffectiveness(float input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE90 token=0x600BE90 RVA=0x928040");
    }

    [Token(Token = "0x600BE91")]
    [Address(RVA = "0x928260", Offset = "0x926C60", VA = "0x180928260", Slot = "14")]
    protected override void LevelChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE91 token=0x600BE91 RVA=0x928260");
    }

    [Token(Token = "0x600BE92")]
    [Address(RVA = "0x928350", Offset = "0x926D50", VA = "0x180928350", Slot = "13")]
    public override void RefreshPerkDependentState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE92 token=0x600BE92 RVA=0x928350");
    }

    [Token(Token = "0x600BE93")]
    [Address(RVA = "0x928380", Offset = "0x926D80", VA = "0x180928380")]
    private void UpdateRules()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE93 token=0x600BE93 RVA=0x928380");
    }

    [Token(Token = "0x600BE94")]
    [Address(RVA = "0x928580", Offset = "0x926F80", VA = "0x180928580")]
    private float CalculateRealEarnedExpForLobby()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE94 token=0x600BE94 RVA=0x928580");
    }

    [Token(Token = "0x600BE95")]
    [Address(RVA = "0x9287B0", Offset = "0x9271B0", VA = "0x1809287B0", Slot = "10")]
    protected override void OnTrigger(SkillManager.SkillAction skillAction, float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE95 token=0x600BE95 RVA=0x9287B0");
    }

    [Token(Token = "0x600BE98")]
    [Address(RVA = "0x9289F0", Offset = "0x9273F0", VA = "0x1809289F0")]
    public void SetLevel(int level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BE98 token=0x600BE98 RVA=0x9289F0");
    }
}
