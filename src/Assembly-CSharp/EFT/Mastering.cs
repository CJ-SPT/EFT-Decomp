// Reviewed managed method bodies. Original declarations are retained for navigation.
// Evidence: evidence/leaf-accessors-recovery.json; evidence/skillmanager-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001CDC")]
public class Mastering : BaseSkill
{
    [Token(Token = "0x400A975")]
    [FieldOffset(Offset = "0x48")]
    public readonly GlobalConfiguration.MasteringGroup MasteringGroup;

    [Token(Token = "0x400A976")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private int KillCount__BackingField;

    [Token(Token = "0x17001C86")]
    public int KillCount
    {
        [Token(Token = "0x600BE77")]
        [Address(RVA = "0x73EC80", Offset = "0x73D680", VA = "0x18073EC80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600BE77 nativeRVA=0x73EC80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.KillCount__BackingField;
        }
        [Token(Token = "0x600BE78")]
        [Address(RVA = "0x8F0E30", Offset = "0x8EF830", VA = "0x1808F0E30")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600BE78 nativeRVA=0x8F0E30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.KillCount__BackingField = value;
        }
    }

    [Token(Token = "0x17001C87")]
    private int Lvl1
    {
        [Token(Token = "0x600BE79")]
        [Address(RVA = "0x8ED620", Offset = "0x8EC020", VA = "0x1808ED620")]
        get
        {
            // Reimplemented token=0x0600BE79 nativeRVA=0x8ED620.
            // Evidence: evidence/skillmanager-recovery.json.
            return this.MasteringGroup.Level2;
        }
    }

    [Token(Token = "0x17001C88")]
    private int Lvl2
    {
        [Token(Token = "0x600BE7A")]
        [Address(RVA = "0x927400", Offset = "0x925E00", VA = "0x180927400")]
        get
        {
            // Reimplemented token=0x0600BE7A nativeRVA=0x927400.
            // Evidence: evidence/skillmanager-recovery.json.
            return this.MasteringGroup.Level3;
        }
    }

    [Token(Token = "0x17001C89")]
    public override float LevelProgress
    {
        [Token(Token = "0x600BE7D")]
        [Address(RVA = "0x927500", Offset = "0x925F00", VA = "0x180927500", Slot = "9")]
        get
        {
            // Reimplemented token=0x0600BE7D nativeRVA=0x927500.
            // Evidence: evidence/skillmanager-recovery.json.
            if (this.Current < this.Lvl1)
            {
                return this.Current / this.Lvl1;
            }
            return Mathf.Clamp01((this.Current - this.Lvl1) / this.Lvl2);
        }
    }

    [Token(Token = "0x17001C8A")]
    public int LevelingThreshold
    {
        [Token(Token = "0x600BE7E")]
        [Address(RVA = "0x927570", Offset = "0x925F70", VA = "0x180927570")]
        get
        {
            // Reimplemented token=0x0600BE7E nativeRVA=0x927570.
            // Evidence: evidence/skillmanager-recovery.json.
            return this.Level == 0 ? this.Lvl1 : this.Lvl2;
        }
    }

    [Token(Token = "0x600BE7B")]
    [Address(RVA = "0x927420", Offset = "0x925E20", VA = "0x180927420")]
    public Mastering(GlobalConfiguration.MasteringGroup masteringGroup, SkillManager.SkillAction[] actions)
        : base(actions)
    {
        // Reimplemented token=0x0600BE7B nativeRVA=0x927420.
        // Evidence: evidence/skillmanager-recovery.json.
        this.MasteringGroup = masteringGroup;
        this.KillCount = 0;
    }

    [Token(Token = "0x600BE7C")]
    [Address(RVA = "0x9274B0", Offset = "0x925EB0", VA = "0x1809274B0", Slot = "6")]
    protected override int GetLevelForValue(float value)
    {
        // Reimplemented token=0x0600BE7C nativeRVA=0x9274B0.
        // Evidence: evidence/skillmanager-recovery.json.
        if (value < this.Lvl1)
        {
            return 0;
        }
        return value < unchecked(this.Lvl1 + this.Lvl2) ? 1 : 2;
    }

    [Token(Token = "0x600BE7F")]
    [Address(RVA = "0x9275D0", Offset = "0x925FD0", VA = "0x1809275D0")]
    public void UpdateFromAnother(Mastering other)
    {
        // Reimplemented token=0x0600BE7F nativeRVA=0x9275D0.
        // Evidence: evidence/skillmanager-recovery.json.
        int previousLevel = this.Level;
        int incomingLevel = other.Level;
        this.Current = other.Current;
        this.KillCount = other.KillCount;
        this.SetPointsEarnedInSession(other.PointsEarned, updateEffectiveness: true);
        if (previousLevel != incomingLevel)
        {
            this.LevelChanged();
        }
    }
}
