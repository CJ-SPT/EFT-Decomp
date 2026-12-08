// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001CB6")]
public abstract class BaseSkill
{
    [Token(Token = "0x400A79E")]
    protected const float EXP_PER_LEVEL = 100f;

    [Token(Token = "0x400A79F")]
    public const int MAX_LEVEL_W_BUFF = 60;

    [Token(Token = "0x400A7A0")]
    [FieldOffset(Offset = "0x10")]
    public ESkillId Id;

    [NonSerialized]
    [Token(Token = "0x400A7A1")]
    [FieldOffset(Offset = "0x18")]
    public readonly BindableEvent SkillLevelChanged;

    [NonSerialized]
    [Token(Token = "0x400A7A2")]
    [FieldOffset(Offset = "0x20")]
    public readonly BindableEvent SkillExperienceChanged;

    [Token(Token = "0x400A7A3")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private float Current__BackingField;

    [Token(Token = "0x400A7A4")]
    [FieldOffset(Offset = "0x30")]
    public DateTime LastCall;

    [Token(Token = "0x400A7A5")]
    [FieldOffset(Offset = "0x38")]
    protected int _buff;

    [Token(Token = "0x400A7A6")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly SkillManager.SkillAction[] Actions__BackingField;

    [Token(Token = "0x17001C6E")]
    public float Current
    {
        [Token(Token = "0x600BDAD")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600BDAD nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Current__BackingField;
        }
        [Token(Token = "0x600BDAE")]
        [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600BDAE nativeRVA=0x8BCB60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Current__BackingField = value;
        }
    }

    [Token(Token = "0x17001C6F")]
    public SkillManager.SkillAction[] Actions
    {
        [Token(Token = "0x600BDAF")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600BDAF nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Actions__BackingField;
        }
    }

    [Token(Token = "0x17001C70")]
    public int Level
    {
        [Token(Token = "0x600BDB0")]
        [Address(RVA = "0x912DB0", Offset = "0x9117B0", VA = "0x180912DB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BDB0 token=0x600BDB0 RVA=0x912DB0"); }
    }

    [Token(Token = "0x17001C71")]
    public int SummaryLevel
    {
        [Token(Token = "0x600BDB1")]
        [Address(RVA = "0x912DF0", Offset = "0x9117F0", VA = "0x180912DF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BDB1 token=0x600BDB1 RVA=0x912DF0"); }
    }

    [Token(Token = "0x17001C72")]
    public virtual int Buff
    {
        [Token(Token = "0x600BDB2")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600BDB2 nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._buff;
        }
        [Token(Token = "0x600BDB3")]
        [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0", Slot = "5")]
        set
        {
            // Reimplemented token=0x0600BDB3 nativeRVA=0x7C4DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._buff = value;
        }
    }

    [Token(Token = "0x17001C73")]
    public virtual float PointsEarned
    {
        [Token(Token = "0x600BDB5")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BDB5 token=0x600BDB5 RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x17001C74")]
    public virtual float Effectiveness
    {
        [Token(Token = "0x600BDB6")]
        [Address(RVA = "0x6C37D0", Offset = "0x6C21D0", VA = "0x1806C37D0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BDB6 token=0x600BDB6 RVA=0x6C37D0"); }
    }

    [Token(Token = "0x17001C75")]
    public virtual float LevelProgress
    {
        [Token(Token = "0x600BDB7")]
        [Address(RVA = "0x912E90", Offset = "0x911890", VA = "0x180912E90", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BDB7 token=0x600BDB7 RVA=0x912E90"); }
    }

    [Token(Token = "0x600BDB4")]
    [Address(RVA = "0x912E80", Offset = "0x911880", VA = "0x180912E80", Slot = "6")]
    protected virtual int GetLevelForValue(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BDB4 token=0x600BDB4 RVA=0x912E80");
    }

    [Token(Token = "0x600BDB8")]
    [Address(RVA = "0x912EF0", Offset = "0x9118F0", VA = "0x180912EF0")]
    protected BaseSkill(SkillManager.SkillAction[] actions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BDB8 token=0x600BDB8 RVA=0x912EF0");
    }

    [Token(Token = "0x600BDB9")]
    [Address(RVA = "0x9130F0", Offset = "0x911AF0", VA = "0x1809130F0")]
    protected float GetLevelProgress(float progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BDB9 token=0x600BDB9 RVA=0x9130F0");
    }

    [Token(Token = "0x600BDBA")]
    [Address(RVA = "0x913150", Offset = "0x911B50", VA = "0x180913150", Slot = "10")]
    protected virtual void OnTrigger(SkillManager.SkillAction skillAction, float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BDBA token=0x600BDBA RVA=0x913150");
    }

    [Token(Token = "0x600BDBB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    public virtual void SetPointsEarnedInSession(float fatigue, bool updateEffectiveness = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BDBB token=0x600BDBB RVA=0x6C2000");
    }

    [Token(Token = "0x600BDBC")]
    [Address(RVA = "0x9131D0", Offset = "0x911BD0", VA = "0x1809131D0")]
    protected float ClampCurrent(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BDBC token=0x600BDBC RVA=0x9131D0");
    }

    [Token(Token = "0x600BDBD")]
    [Address(RVA = "0x913290", Offset = "0x911C90", VA = "0x180913290", Slot = "12")]
    public virtual void SetCurrent(float value, bool silent = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BDBD token=0x600BDBD RVA=0x913290");
    }

    [Token(Token = "0x600BDBE")]
    [Address(RVA = "0x913390", Offset = "0x911D90", VA = "0x180913390", Slot = "13")]
    public virtual void RefreshPerkDependentState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BDBE token=0x600BDBE RVA=0x913390");
    }

    [Token(Token = "0x600BDBF")]
    [Address(RVA = "0x9133C0", Offset = "0x911DC0", VA = "0x1809133C0", Slot = "14")]
    protected virtual void LevelChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BDBF token=0x600BDBF RVA=0x9133C0");
    }

    [Token(Token = "0x600BDC0")]
    [Address(RVA = "0x9133F0", Offset = "0x911DF0", VA = "0x1809133F0", Slot = "15")]
    public virtual void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BDC0 token=0x600BDC0 RVA=0x9133F0");
    }

    [Token(Token = "0x600BDC1")]
    [Address(RVA = "0x9135C0", Offset = "0x911FC0", VA = "0x1809135C0")]
    public void UpdateFromAnother(BaseSkill baseSkill)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BDC1 token=0x600BDC1 RVA=0x9135C0");
    }
}
