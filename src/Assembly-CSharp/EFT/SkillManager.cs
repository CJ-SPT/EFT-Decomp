// Reviewed managed method bodies. Original declarations are retained for navigation.
// Evidence: evidence/leaf-accessors-recovery.json; evidence/skillmanager-recovery.json; evidence/skillmanager-completion.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Comfort.Common;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001CB7")]
public sealed class SkillManager : IInventoryProfileSkillInfo
{
    [Token(Token = "0x2001CB8")]
    public class GrenadeBuffsInfo
    {
        [Token(Token = "0x400A897")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float GrenadeAnimatorSpeed;

        [Token(Token = "0x600BDFD")]
        [Address(RVA = "0x9252D0", Offset = "0x923CD0", VA = "0x1809252D0")]
        public GrenadeBuffsInfo()
        {
            // Reimplemented token=0x0600BDFD nativeRVA=0x9252D0.
            // Evidence: evidence/skillmanager-recovery.json.
            this.GrenadeAnimatorSpeed = 1f;
        }
    }

    [Token(Token = "0x2001CB9")]
    public class WeaponBuffsInfo
    {
        [Token(Token = "0x400A898")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float DeltaErgonomics;

        [Token(Token = "0x400A899")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float ReloadSpeed;

        [Token(Token = "0x400A89A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Vector2 RecoilSupression;

        [Token(Token = "0x400A89B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float FixSpeed;

        [Token(Token = "0x400A89C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public float SwapSpeed;

        [Token(Token = "0x400A89D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float AimSpeed;

        [Token(Token = "0x400A89E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public bool StiffDraw;

        [Token(Token = "0x400A89F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float AimMovementSpeed;

        [Token(Token = "0x400A8A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public bool Maxed;

        [Token(Token = "0x400A8A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public float DoubleActionRecoilReduce;

        [Token(Token = "0x400A8A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public float MountingBonusErgo;

        [Token(Token = "0x400A8A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public float BipodBonusErgo;

        [Token(Token = "0x600BDFE")]
        [Address(RVA = "0x9252E0", Offset = "0x923CE0", VA = "0x1809252E0")]
        public WeaponBuffsInfo()
        {
            // Reimplemented token=0x0600BDFE nativeRVA=0x9252E0.
            // Evidence: evidence/skillmanager-recovery.json.
            this.ReloadSpeed = 1f;
            this.FixSpeed = 1f;
            this.SwapSpeed = 1f;
        }
    }

    [Token(Token = "0x2001CBA")]
    public enum EBuffType
    {
        [Token(Token = "0x400A8A5")]
        Simple,

        [Token(Token = "0x400A8A6")]
        Elite,

        [Token(Token = "0x400A8A7")]
        Switching,

        [Token(Token = "0x400A8A8")]
        Plebian,
    }

    [Token(Token = "0x2001CBB")]
    public struct MovementParams
    {
        [Token(Token = "0x400A8A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float Noise;

        [Token(Token = "0x400A8AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public float Overweight;

        [Token(Token = "0x400A8AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public float Fatigue;
    }

    [Token(Token = "0x2001CBC")]
    public class ShotParams
    {
        [Token(Token = "0x400A8AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float Distance;

        [Token(Token = "0x400A8AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public EBodyPart BodyPart;

        [Token(Token = "0x400A8AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool HoldBreath;

        [Token(Token = "0x600BDFF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ShotParams()
        {
            // Reimplemented token=0x0600BDFF nativeRVA=0x6C2000.
            // Evidence: evidence/skillmanager-recovery.json.
        }
    }

    [Token(Token = "0x2001CBD")]
    public abstract class Buff
    {
        [Token(Token = "0x400A8AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EBuffId Id;

        [Token(Token = "0x400A8B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public EBuffType BuffType;

        [Token(Token = "0x400A8B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool HidenForPlayers;

        [Token(Token = "0x400A8B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action<int> BaseRuleFunc;

        [Token(Token = "0x400A8B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action EliteRuleFunc;

        [Token(Token = "0x17001C82")]
        public virtual object ValueObj
        {
            [Token(Token = "0x600BE00")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
            get
            {
                // Reimplemented token=0x0600BE00 nativeRVA=0x6C36F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return null;
            }
        }

        [Token(Token = "0x600BE01")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        protected Buff()
        {
            // Reimplemented token=0x0600BE01 nativeRVA=0x6C2000.
            // Evidence: evidence/skillmanager-recovery.json.
        }
    }

    [Token(Token = "0x2001CBE")]
    public class FloatBuff : Buff
    {
        [Token(Token = "0x2001CBF")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass5_0
        {
            [Token(Token = "0x400A8B5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public FloatBuff _003C_003E4__this;

            [Token(Token = "0x400A8B6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public float factor;

            [Token(Token = "0x600BE0C")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass5_0()
            {
                // Reimplemented token=0x0600BE0C nativeRVA=0x6C2000.
                // Evidence: evidence/skillmanager-recovery.json.
            }

            [Token(Token = "0x600BE0D")]
            [Address(RVA = "0x925A30", Offset = "0x924430", VA = "0x180925A30")]
            internal void _003CPerLevel_003Eb__0(int level)
            {
                // Reimplemented token=0x0600BE0D nativeRVA=0x925A30.
                // Evidence: evidence/skillmanager-recovery.json.
                this._003C_003E4__this.Value = level * this.factor;
            }
        }

        [Token(Token = "0x2001CC0")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass6_0
        {
            [Token(Token = "0x400A8B7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public FloatBuff _003C_003E4__this;

            [Token(Token = "0x400A8B8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public float factor;

            [Token(Token = "0x600BE0E")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass6_0()
            {
                // Reimplemented token=0x0600BE0E nativeRVA=0x6C2000.
                // Evidence: evidence/skillmanager-recovery.json.
            }

            [Token(Token = "0x600BE0F")]
            [Address(RVA = "0x925A30", Offset = "0x924430", VA = "0x180925A30")]
            internal void _003CMax_003Eb__0(int level)
            {
                // Reimplemented token=0x0600BE0F nativeRVA=0x925A30.
                // Evidence: evidence/skillmanager-recovery.json.
                this._003C_003E4__this.Value = level * this.factor;
            }
        }

        [Token(Token = "0x2001CC1")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass7_0
        {
            [Token(Token = "0x400A8B9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public FloatBuff _003C_003E4__this;

            [Token(Token = "0x400A8BA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public Func<int, float> rule;

            [Token(Token = "0x600BE10")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass7_0()
            {
                // Reimplemented token=0x0600BE10 nativeRVA=0x6C2000.
                // Evidence: evidence/skillmanager-recovery.json.
            }

            [Token(Token = "0x600BE11")]
            [Address(RVA = "0x925A60", Offset = "0x924460", VA = "0x180925A60")]
            internal void _003CCustom_003Eb__0(int level)
            {
                // Reimplemented token=0x0600BE11 nativeRVA=0x925A60.
                // Evidence: evidence/skillmanager-recovery.json.
                this._003C_003E4__this.Value = this.rule(level);
            }
        }

        [Token(Token = "0x2001CC2")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass8_0
        {
            [Token(Token = "0x400A8BB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public FloatBuff _003C_003E4__this;

            [Token(Token = "0x400A8BC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public float absolute;

            [Token(Token = "0x600BE12")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass8_0()
            {
                // Reimplemented token=0x0600BE12 nativeRVA=0x6C2000.
                // Evidence: evidence/skillmanager-recovery.json.
            }

            [Token(Token = "0x600BE13")]
            [Address(RVA = "0x925AA0", Offset = "0x9244A0", VA = "0x180925AA0")]
            internal void _003CElite_003Eb__0()
            {
                // Reimplemented token=0x0600BE13 nativeRVA=0x925AA0.
                // Evidence: evidence/skillmanager-recovery.json.
                this._003C_003E4__this.Value = this.absolute;
            }
        }

        [Token(Token = "0x400A8B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float Value;

        [Token(Token = "0x17001C83")]
        public override object ValueObj
        {
            [Token(Token = "0x600BE02")]
            [Address(RVA = "0x925300", Offset = "0x923D00", VA = "0x180925300", Slot = "4")]
            get
            { // Reimplemented token=0x0600BE02 nativeRVA=0x925300.
                // Evidence: evidence/skillmanager-recovery.json.
                return this.Value;
            }
        }

        [Token(Token = "0x600BE03")]
        [Address(RVA = "0x925330", Offset = "0x923D30", VA = "0x180925330")]
        public static implicit operator float(FloatBuff buff)
        {
            // Reimplemented token=0x0600BE03 nativeRVA=0x925330.
            // Evidence: evidence/skillmanager-recovery.json.
            return buff.Value;
        }

        [Token(Token = "0x600BE04")]
        [Address(RVA = "0x925350", Offset = "0x923D50", VA = "0x180925350", Slot = "5")]
        public virtual FloatBuff Default(float val)
        {
            // Reimplemented token=0x0600BE04 nativeRVA=0x925350.
            // Evidence: evidence/skillmanager-recovery.json.
            this.Value = val;
            return this;
        }

        [Token(Token = "0x600BE05")]
        [Address(RVA = "0x925360", Offset = "0x923D60", VA = "0x180925360")]
        public FloatBuff PerLevel(float factor)
        {
            // Reimplemented token=0x0600BE05 nativeRVA=0x925360.
            // Evidence: evidence/skillmanager-recovery.json.
            var display = new _003C_003Ec__DisplayClass5_0 { _003C_003E4__this = this, factor = factor };
            this.BaseRuleFunc = display._003CPerLevel_003Eb__0;
            return this;
        }

        [Token(Token = "0x600BE06")]
        [Address(RVA = "0x9254D0", Offset = "0x923ED0", VA = "0x1809254D0")]
        public FloatBuff Max(float factor)
        {
            // Reimplemented token=0x0600BE06 nativeRVA=0x9254D0.
            // Evidence: evidence/skillmanager-recovery.json.
            var display = new _003C_003Ec__DisplayClass6_0 { _003C_003E4__this = this, factor = factor / 50f };
            this.BaseRuleFunc = display._003CMax_003Eb__0;
            return this;
        }

        [Token(Token = "0x600BE07")]
        [Address(RVA = "0x925640", Offset = "0x924040", VA = "0x180925640")]
        public FloatBuff Custom(Func<int, float> rule)
        {
            // Reimplemented token=0x0600BE07 nativeRVA=0x925640.
            // Evidence: evidence/skillmanager-recovery.json.
            var display = new _003C_003Ec__DisplayClass7_0 { _003C_003E4__this = this, rule = rule };
            this.BaseRuleFunc = display._003CCustom_003Eb__0;
            return this;
        }

        [Token(Token = "0x600BE08")]
        [Address(RVA = "0x925820", Offset = "0x924220", VA = "0x180925820")]
        public FloatBuff Elite(float absolute)
        {
            // Reimplemented token=0x0600BE08 nativeRVA=0x925820.
            // Evidence: evidence/skillmanager-recovery.json.
            var display = new _003C_003Ec__DisplayClass8_0 { _003C_003E4__this = this, absolute = absolute };
            this.EliteRuleFunc = display._003CElite_003Eb__0;
            return this;
        }

        [Token(Token = "0x600BE09")]
        [Address(RVA = "0x925990", Offset = "0x924390", VA = "0x180925990", Slot = "6")]
        public virtual void Apply(ref float val)
        {
            // Reimplemented token=0x0600BE09 nativeRVA=0x925990.
            // Evidence: evidence/skillmanager-recovery.json.
            throw new NotImplementedException("FloatBuff shall be applied manually");
        }

        [Token(Token = "0x600BE0A")]
        [Address(RVA = "0x9259E0", Offset = "0x9243E0", VA = "0x1809259E0", Slot = "7")]
        public virtual float Apply(float val)
        {
            // Reimplemented token=0x0600BE0A nativeRVA=0x9259E0.
            // Evidence: evidence/skillmanager-recovery.json.
            throw new NotImplementedException("FloatBuff shall be applied manually");
        }

        [Token(Token = "0x600BE0B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public FloatBuff()
        {
            // Reimplemented token=0x0600BE0B nativeRVA=0x6C2000.
            // Evidence: evidence/skillmanager-recovery.json.
        }
    }

    [Token(Token = "0x2001CC3")]
    public sealed class ProbabilityBuff : FloatBuff
    {
        [Token(Token = "0x400A8BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [CompilerGenerated]
        private Action<bool> m_OnResult;

        [Token(Token = "0x14000237")]
        public event Action<bool> OnResult
        {
            [Token(Token = "0x600BE14")]
            [Address(RVA = "0x925AC0", Offset = "0x9244C0", VA = "0x180925AC0")]
            [CompilerGenerated]
            add
            { // Reimplemented token=0x0600BE14 nativeRVA=0x925AC0.
                // Evidence: evidence/skillmanager-recovery.json.
                Action<bool> current = this.m_OnResult;
                Action<bool> snapshot;
                do
                {
                    snapshot = current;
                    Action<bool> updated = (Action<bool>)Delegate.Combine(snapshot, value);
                    current = Interlocked.CompareExchange(ref this.m_OnResult, updated, snapshot);
                } while (!ReferenceEquals(current, snapshot));
            }
            [Token(Token = "0x600BE15")]
            [Address(RVA = "0x925BD0", Offset = "0x9245D0", VA = "0x180925BD0")]
            [CompilerGenerated]
            remove
            { // Reimplemented token=0x0600BE15 nativeRVA=0x925BD0.
                // Evidence: evidence/skillmanager-recovery.json.
                Action<bool> current = this.m_OnResult;
                Action<bool> snapshot;
                do
                {
                    snapshot = current;
                    Action<bool> updated = (Action<bool>)Delegate.Remove(snapshot, value);
                    current = Interlocked.CompareExchange(ref this.m_OnResult, updated, snapshot);
                } while (!ReferenceEquals(current, snapshot));
            }
        }

        [Token(Token = "0x600BE16")]
        [Address(RVA = "0x925CE0", Offset = "0x9246E0", VA = "0x180925CE0")]
        public bool Roll()
        {
            // Reimplemented token=0x0600BE16 nativeRVA=0x925CE0.
            // Evidence: evidence/skillmanager-recovery.json.
            if (!(this.Value > 0f))
            {
                return false;
            }
            bool result = this.Value >= UnityEngine.Random.Range(0f, 1f);
            this.m_OnResult?.Invoke(result);
            return result;
        }

        [Token(Token = "0x600BE17")]
        [Address(RVA = "0x925D90", Offset = "0x924790", VA = "0x180925D90")]
        public bool Roll(float precomputed)
        {
            // Reimplemented token=0x0600BE17 nativeRVA=0x925D90.
            // Evidence: evidence/skillmanager-recovery.json.
            if (!(this.Value > 0f))
            {
                return false;
            }
            bool result = this.Value >= precomputed;
            this.m_OnResult?.Invoke(result);
            return result;
        }

        [Token(Token = "0x600BE18")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ProbabilityBuff()
        {
            // Reimplemented token=0x0600BE18 nativeRVA=0x6C2000.
            // Evidence: evidence/skillmanager-recovery.json.
        }
    }

    [Token(Token = "0x2001CC4")]
    public sealed class GainBuff : FloatBuff
    {
        [Token(Token = "0x600BE19")]
        [Address(RVA = "0x925DE0", Offset = "0x9247E0", VA = "0x180925DE0", Slot = "6")]
        public override void Apply(ref float val)
        {
            // Reimplemented token=0x0600BE19 nativeRVA=0x925DE0.
            // Evidence: evidence/skillmanager-recovery.json.
            val = (1f + this.Value) * val;
        }

        [Token(Token = "0x600BE1A")]
        [Address(RVA = "0x925E00", Offset = "0x924800", VA = "0x180925E00", Slot = "7")]
        public override float Apply(float val)
        {
            // Reimplemented token=0x0600BE1A nativeRVA=0x925E00.
            // Evidence: evidence/skillmanager-recovery.json.
            return (1f + this.Value) * val;
        }

        [Token(Token = "0x600BE1B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public GainBuff()
        {
            // Reimplemented token=0x0600BE1B nativeRVA=0x6C2000.
            // Evidence: evidence/skillmanager-recovery.json.
        }
    }

    [Token(Token = "0x2001CC5")]
    public sealed class LossBuff : FloatBuff
    {
        [Token(Token = "0x600BE1C")]
        [Address(RVA = "0x925E20", Offset = "0x924820", VA = "0x180925E20", Slot = "6")]
        public override void Apply(ref float val)
        {
            // Reimplemented token=0x0600BE1C nativeRVA=0x925E20.
            // Evidence: evidence/skillmanager-recovery.json.
            val = (1f - this.Value) * val;
        }

        [Token(Token = "0x600BE1D")]
        [Address(RVA = "0x925E40", Offset = "0x924840", VA = "0x180925E40", Slot = "7")]
        public override float Apply(float val)
        {
            // Reimplemented token=0x0600BE1D nativeRVA=0x925E40.
            // Evidence: evidence/skillmanager-recovery.json.
            return (1f - this.Value) * val;
        }

        [Token(Token = "0x600BE1E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public LossBuff()
        {
            // Reimplemented token=0x0600BE1E nativeRVA=0x6C2000.
            // Evidence: evidence/skillmanager-recovery.json.
        }
    }

    [Token(Token = "0x2001CC6")]
    public sealed class BooleanBuff : Buff
    {
        [Token(Token = "0x400A8BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool Value;

        [Token(Token = "0x17001C84")]
        public override object ValueObj
        {
            [Token(Token = "0x600BE1F")]
            [Address(RVA = "0x925E60", Offset = "0x924860", VA = "0x180925E60", Slot = "4")]
            get
            { // Reimplemented token=0x0600BE1F nativeRVA=0x925E60.
                // Evidence: evidence/skillmanager-recovery.json.
                return this.Value;
            }
        }

        [Token(Token = "0x600BE20")]
        [Address(RVA = "0x925E90", Offset = "0x924890", VA = "0x180925E90")]
        public BooleanBuff()
        {
            // Reimplemented token=0x0600BE20 nativeRVA=0x925E90.
            // Evidence: evidence/skillmanager-recovery.json.
            this.BaseRuleFunc = this._003C_002Ector_003Eb__3_0;
            this.EliteRuleFunc = this._003C_002Ector_003Eb__3_1;
        }

        [Token(Token = "0x600BE21")]
        [Address(RVA = "0x925FF0", Offset = "0x9249F0", VA = "0x180925FF0")]
        public static implicit operator bool(BooleanBuff buff)
        {
            // Reimplemented token=0x0600BE21 nativeRVA=0x925FF0.
            // Evidence: evidence/skillmanager-recovery.json.
            return buff.Value;
        }

        [Token(Token = "0x600BE22")]
        [Address(RVA = "0x926010", Offset = "0x924A10", VA = "0x180926010")]
        [CompilerGenerated]
        private void _003C_002Ector_003Eb__3_0(int level)
        {
            // Reimplemented token=0x0600BE22 nativeRVA=0x926010.
            // Evidence: evidence/skillmanager-recovery.json.
            this.Value = false;
        }

        [Token(Token = "0x600BE23")]
        [Address(RVA = "0x7C5DA0", Offset = "0x7C47A0", VA = "0x1807C5DA0")]
        [CompilerGenerated]
        private void _003C_002Ector_003Eb__3_1()
        {
            // Reimplemented token=0x0600BE23 nativeRVA=0x7C5DA0.
            // Evidence: evidence/skillmanager-recovery.json.
            this.Value = true;
        }
    }

    [Token(Token = "0x2001CC7")]
    [Obsolete]
    public class Buff<T> : Buff
    {
        [Token(Token = "0x2001CC8")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass6_0
        {
            [Token(Token = "0x400A8C2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public Buff<T> _003C_003E4__this;

            [Token(Token = "0x400A8C3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public Func<int, T> rule;

            [Token(Token = "0x600BE29")]
            public _003C_003Ec__DisplayClass6_0()
            {
                // Reimplemented token=0x0600BE29 nativeRVA=0x6C2000.
                // Evidence: evidence/skillmanager-recovery.json.
            }

            [Token(Token = "0x600BE2A")]
            internal T _003CBaseRule_003Eb__0(int level)
            {
                // Reimplemented token=0x0600BE2A nativeRVA=0x358BA60.
                // Evidence: evidence/skillmanager-recovery.json.
                this._003C_003E4__this.Value = this.rule(level);
                return this._003C_003E4__this.Value;
            }
        }

        [Token(Token = "0x2001CC9")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass7_0
        {
            [Token(Token = "0x400A8C4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public Buff<T> _003C_003E4__this;

            [Token(Token = "0x400A8C5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public Func<T> rule;

            [Token(Token = "0x600BE2B")]
            public _003C_003Ec__DisplayClass7_0()
            {
                // Reimplemented token=0x0600BE2B nativeRVA=0x6C2000.
                // Evidence: evidence/skillmanager-recovery.json.
            }

            [Token(Token = "0x600BE2C")]
            internal T _003CEliteRule_003Eb__0()
            {
                // Reimplemented token=0x0600BE2C nativeRVA=0x358F300.
                // Evidence: evidence/skillmanager-recovery.json.
                this._003C_003E4__this.Value = this.rule();
                return this._003C_003E4__this.Value;
            }
        }

        [Token(Token = "0x400A8BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public T Value;

        [Token(Token = "0x400A8C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public new Func<int, T> BaseRuleFunc;

        [Token(Token = "0x400A8C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public new Func<T> EliteRuleFunc;

        [Token(Token = "0x17001C85")]
        public override object ValueObj
        {
            [Token(Token = "0x600BE24")]
            get
            { // Reimplemented token=0x0600BE24 nativeRVA=0x38F9F60.
                // Evidence: evidence/skillmanager-recovery.json.
                return this.Value;
            }
        }

        [Token(Token = "0x600BE25")]
        public static implicit operator T(Buff<T> buff)
        {
            // Reimplemented token=0x0600BE25 nativeRVA=0x373DDD0.
            // Evidence: evidence/skillmanager-recovery.json.
            return buff.Value;
        }

        [Token(Token = "0x600BE26")]
        public Buff<T> BaseRule(Func<int, T> rule)
        {
            // Reimplemented token=0x0600BE26 nativeRVA=0x3ECBDE0.
            // Evidence: evidence/skillmanager-recovery.json.
            var display = new _003C_003Ec__DisplayClass6_0 { _003C_003E4__this = this, rule = rule };
            this.BaseRuleFunc = display._003CBaseRule_003Eb__0;
            return this;
        }

        [Token(Token = "0x600BE27")]
        public Buff<T> EliteRule(Func<T> rule)
        {
            // Reimplemented token=0x0600BE27 nativeRVA=0x3ECBFC0.
            // Evidence: evidence/skillmanager-recovery.json.
            var display = new _003C_003Ec__DisplayClass7_0 { _003C_003E4__this = this, rule = rule };
            this.EliteRuleFunc = display._003CEliteRule_003Eb__0;
            return this;
        }

        [Token(Token = "0x600BE28")]
        public Buff()
        {
            // Reimplemented token=0x0600BE28 nativeRVA=0x6C2000.
            // Evidence: evidence/skillmanager-recovery.json.
        }
    }

    [Token(Token = "0x2001CCA")]
    public class SkillAction
    {
        [Token(Token = "0x2001CCB")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass7_0
        {
            [Token(Token = "0x400A8CA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public string log;

            [Token(Token = "0x600BE35")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass7_0()
            {
                // Reimplemented token=0x0600BE35 nativeRVA=0x6C2000.
                // Evidence: evidence/skillmanager-recovery.json.
            }

            [Token(Token = "0x600BE36")]
            [Address(RVA = "0x926590", Offset = "0x924F90", VA = "0x180926590")]
            internal void _003CLog_003Eb__0(SkillAction _, float f)
            {
                // Reimplemented token=0x0600BE36 nativeRVA=0x926590.
                // Evidence: evidence/skillmanager-recovery.json.
                Debug.Log(string.Format(this.log, f));
            }
        }

        [Token(Token = "0x400A8C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Action<SkillAction, float> m_ExternalEvent;

        [Token(Token = "0x400A8C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float FactorValue;

        [Token(Token = "0x400A8C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public bool SimpleCalculation;

        [Token(Token = "0x400A8C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        protected float StartTime;

        [Token(Token = "0x14000238")]
        public event Action<SkillAction, float> ExternalEvent
        {
            [Token(Token = "0x600BE2D")]
            [Address(RVA = "0x926020", Offset = "0x924A20", VA = "0x180926020")]
            [CompilerGenerated]
            add
            { // Reimplemented token=0x0600BE2D nativeRVA=0x926020.
                // Evidence: evidence/skillmanager-recovery.json.
                Action<SkillAction, float> current = this.m_ExternalEvent;
                Action<SkillAction, float> snapshot;
                do
                {
                    snapshot = current;
                    Action<SkillAction, float> updated = (Action<SkillAction, float>)Delegate.Combine(snapshot, value);
                    current = Interlocked.CompareExchange(ref this.m_ExternalEvent, updated, snapshot);
                } while (!ReferenceEquals(current, snapshot));
            }
            [Token(Token = "0x600BE2E")]
            [Address(RVA = "0x926130", Offset = "0x924B30", VA = "0x180926130")]
            [CompilerGenerated]
            remove
            { // Reimplemented token=0x0600BE2E nativeRVA=0x926130.
                // Evidence: evidence/skillmanager-recovery.json.
                Action<SkillAction, float> current = this.m_ExternalEvent;
                Action<SkillAction, float> snapshot;
                do
                {
                    snapshot = current;
                    Action<SkillAction, float> updated = (Action<SkillAction, float>)Delegate.Remove(snapshot, value);
                    current = Interlocked.CompareExchange(ref this.m_ExternalEvent, updated, snapshot);
                } while (!ReferenceEquals(current, snapshot));
            }
        }

        [Token(Token = "0x600BE2F")]
        [Address(RVA = "0x926240", Offset = "0x924C40", VA = "0x180926240", Slot = "4")]
        public virtual void Complete(float val = 1f)
        {
            // Reimplemented token=0x0600BE2F nativeRVA=0x926240.
            // Evidence: evidence/skillmanager-recovery.json.
            if (this.StartTime > 0f)
            {
                float time = Time.time;
                if (this.m_ExternalEvent != null)
                {
                    this.m_ExternalEvent.Invoke(this, (time - this.StartTime) * this.FactorValue);
                }
                this.StartTime = 0f;
            }
            else
            {
                this.m_ExternalEvent?.Invoke(this, val * this.FactorValue);
            }
        }

        [Token(Token = "0x600BE30")]
        [Address(RVA = "0x9262F0", Offset = "0x924CF0", VA = "0x1809262F0")]
        public SkillAction Log(string log)
        {
            // Reimplemented token=0x0600BE30 nativeRVA=0x9262F0.
            // Evidence: evidence/skillmanager-recovery.json.
            var display = new _003C_003Ec__DisplayClass7_0 { log = log };
            this.ExternalEvent += display._003CLog_003Eb__0;
            return this;
        }

        [Token(Token = "0x600BE31")]
        [Address(RVA = "0x926400", Offset = "0x924E00", VA = "0x180926400", Slot = "5")]
        public virtual void Begin()
        {
            // Reimplemented token=0x0600BE31 nativeRVA=0x926400.
            // Evidence: evidence/skillmanager-recovery.json.
            this.StartTime = Time.time;
        }

        [Token(Token = "0x600BE32")]
        [Address(RVA = "0x926460", Offset = "0x924E60", VA = "0x180926460")]
        protected void InvokeExternal(float val)
        {
            // Reimplemented token=0x0600BE32 nativeRVA=0x926460.
            // Evidence: evidence/skillmanager-recovery.json.
            this.m_ExternalEvent?.Invoke(this, val * this.FactorValue);
        }

        [Token(Token = "0x600BE33")]
        [Address(RVA = "0x926490", Offset = "0x924E90", VA = "0x180926490")]
        public SkillAction Factor(float fac, bool nonWeaponSkill = true)
        {
            // Reimplemented token=0x0600BE33 nativeRVA=0x926490.
            // Evidence: evidence/skillmanager-recovery.json.
            GlobalConfiguration.GlobalSkillsSettings settings = Singleton<GlobalConfiguration>.Instance.SkillsSettings;
            this.FactorValue = (nonWeaponSkill ? settings.SkillProgressRate : settings.WeaponSkillProgressRate) * fac;
            return this;
        }

        [Token(Token = "0x600BE34")]
        [Address(RVA = "0x926580", Offset = "0x924F80", VA = "0x180926580")]
        public SkillAction()
        {
            // Reimplemented token=0x0600BE34 nativeRVA=0x926580.
            // Evidence: evidence/skillmanager-recovery.json.
            this.FactorValue = 1f;
        }
    }

    [Token(Token = "0x2001CCC")]
    public sealed class SkillAction<TFilter> : SkillAction
    {
        [Token(Token = "0x2001CCD")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass4_0
        {
            [Token(Token = "0x400A8CC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public Func<TFilter, bool> condition;

            [Token(Token = "0x400A8CD")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public SkillAction<TFilter> _003C_003E4__this;

            [Token(Token = "0x600BE3D")]
            public _003C_003Ec__DisplayClass4_0()
            {
                // Reimplemented token=0x0600BE3D nativeRVA=0x6C2000.
                // Evidence: evidence/skillmanager-recovery.json.
            }

            [Token(Token = "0x600BE3E")]
            internal void _003C_002Ector_003Eb__0(float val, TFilter filter1)
            {
                // Reimplemented token=0x0600BE3E nativeRVA=0x3586100.
                // Evidence: evidence/skillmanager-recovery.json.
                if (this.condition(filter1))
                {
                    this._003C_003E4__this.InvokeExternal(val);
                }
            }
        }

        [Token(Token = "0x400A8CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Action<float, TFilter> m_InnerEvent;

        [Token(Token = "0x14000239")]
        public event Action<float, TFilter> InnerEvent
        {
            [Token(Token = "0x600BE37")]
            [CompilerGenerated]
            add
            { // Reimplemented token=0x0600BE37 nativeRVA=0x3741FB0.
                // Evidence: evidence/skillmanager-recovery.json.
                Action<float, TFilter> current = this.m_InnerEvent;
                Action<float, TFilter> snapshot;
                do
                {
                    snapshot = current;
                    Action<float, TFilter> updated = (Action<float, TFilter>)Delegate.Combine(snapshot, value);
                    current = Interlocked.CompareExchange(ref this.m_InnerEvent, updated, snapshot);
                } while (!ReferenceEquals(current, snapshot));
            }
            [Token(Token = "0x600BE38")]
            [CompilerGenerated]
            remove
            { // Reimplemented token=0x0600BE38 nativeRVA=0x37420C0.
                // Evidence: evidence/skillmanager-recovery.json.
                Action<float, TFilter> current = this.m_InnerEvent;
                Action<float, TFilter> snapshot;
                do
                {
                    snapshot = current;
                    Action<float, TFilter> updated = (Action<float, TFilter>)Delegate.Remove(snapshot, value);
                    current = Interlocked.CompareExchange(ref this.m_InnerEvent, updated, snapshot);
                } while (!ReferenceEquals(current, snapshot));
            }
        }

        [Token(Token = "0x600BE39")]
        public SkillAction()
        {
            // Reimplemented token=0x0600BE39 nativeRVA=0x926580.
            // Evidence: evidence/skillmanager-recovery.json.
        }

        [Token(Token = "0x600BE3A")]
        private SkillAction(SkillAction<TFilter> action, Func<TFilter, bool> condition)
        {
            // Reimplemented token=0x0600BE3A nativeRVA=0x390D050.
            // Evidence: evidence/skillmanager-recovery.json.
            var display = new _003C_003Ec__DisplayClass4_0 { condition = condition, _003C_003E4__this = this };
            action.InnerEvent += display._003C_002Ector_003Eb__0;
        }

        [Token(Token = "0x600BE3B")]
        public void Complete(TFilter filter, float val = 1f)
        {
            // Reimplemented token=0x0600BE3B nativeRVA=0x390D1F0.
            // Evidence: evidence/skillmanager-recovery.json.
            float value;
            if (this.StartTime != 0f)
            {
                value = Time.time - this.StartTime;
            }
            else
            {
                value = val * this.FactorValue;
            }
            this.m_InnerEvent?.Invoke(value, filter);
        }

        [Token(Token = "0x600BE3C")]
        public SkillAction Where(Func<TFilter, bool> condition)
        {
            // Reimplemented token=0x0600BE3C nativeRVA=0x390D3E0.
            // Evidence: evidence/skillmanager-recovery.json.
            return new SkillAction<TFilter>(this, condition);
        }
    }

    [Token(Token = "0x2001CCE")]
    public sealed class SkillDependency<TFilter> : SkillAction
    {
        [Token(Token = "0x2001CCF")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass4_0
        {
            [Token(Token = "0x400A8CF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public Func<TFilter, float> condition;

            [Token(Token = "0x400A8D0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public SkillDependency<TFilter> _003C_003E4__this;

            [Token(Token = "0x600BE45")]
            public _003C_003Ec__DisplayClass4_0()
            {
                // Reimplemented token=0x0600BE45 nativeRVA=0x6C2000.
                // Evidence: evidence/skillmanager-recovery.json.
            }

            [Token(Token = "0x600BE46")]
            internal void _003C_002Ector_003Eb__0(float val, TFilter filter1)
            {
                // Reimplemented token=0x0600BE46 nativeRVA=0x3586230.
                // Evidence: evidence/skillmanager-recovery.json.
                float factor = this.condition(filter1);
                this._003C_003E4__this.FactorValue = Singleton<GlobalConfiguration>.Instance.SkillsSettings.SkillProgressRate;
                if (factor > 0f)
                {
                    this._003C_003E4__this.InvokeExternal(factor * val);
                }
            }
        }

        [Token(Token = "0x400A8CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Action<float, TFilter> m_InnerEvent;

        [Token(Token = "0x1400023A")]
        public event Action<float, TFilter> InnerEvent
        {
            [Token(Token = "0x600BE40")]
            [CompilerGenerated]
            add
            { // Reimplemented token=0x0600BE40 nativeRVA=0x3741FB0.
                // Evidence: evidence/skillmanager-recovery.json.
                Action<float, TFilter> current = this.m_InnerEvent;
                Action<float, TFilter> snapshot;
                do
                {
                    snapshot = current;
                    Action<float, TFilter> updated = (Action<float, TFilter>)Delegate.Combine(snapshot, value);
                    current = Interlocked.CompareExchange(ref this.m_InnerEvent, updated, snapshot);
                } while (!ReferenceEquals(current, snapshot));
            }
            [Token(Token = "0x600BE41")]
            [CompilerGenerated]
            remove
            { // Reimplemented token=0x0600BE41 nativeRVA=0x37420C0.
                // Evidence: evidence/skillmanager-recovery.json.
                Action<float, TFilter> current = this.m_InnerEvent;
                Action<float, TFilter> snapshot;
                do
                {
                    snapshot = current;
                    Action<float, TFilter> updated = (Action<float, TFilter>)Delegate.Remove(snapshot, value);
                    current = Interlocked.CompareExchange(ref this.m_InnerEvent, updated, snapshot);
                } while (!ReferenceEquals(current, snapshot));
            }
        }

        [Token(Token = "0x600BE3F")]
        public SkillDependency()
        {
            // Reimplemented token=0x0600BE3F nativeRVA=0x390D9F0.
            // Evidence: evidence/skillmanager-recovery.json.
            this.FactorValue = Singleton<GlobalConfiguration>.Instance.SkillsSettings.SkillProgressRate;
        }

        [Token(Token = "0x600BE42")]
        private SkillDependency(SkillDependency<TFilter> action, Func<TFilter, float> condition)
        {
            // Reimplemented token=0x0600BE42 nativeRVA=0x390D050.
            // Evidence: evidence/skillmanager-recovery.json.
            var display = new _003C_003Ec__DisplayClass4_0 { condition = condition, _003C_003E4__this = this };
            action.InnerEvent += display._003C_002Ector_003Eb__0;
        }

        [Token(Token = "0x600BE43")]
        public void Complete(TFilter filter, float val = 1f)
        {
            // Reimplemented token=0x0600BE43 nativeRVA=0x390DF00.
            // Evidence: evidence/skillmanager-recovery.json.
            if (this.m_InnerEvent != null)
            {
                float value = val;
                if (this.StartTime > 0f)
                {
                    value = Time.time - this.StartTime;
                }
                this.m_InnerEvent.Invoke(value, filter);
            }
        }

        [Token(Token = "0x600BE44")]
        public SkillAction Factor(Func<TFilter, float> condition)
        {
            // Reimplemented token=0x0600BE44 nativeRVA=0x390D3E0.
            // Evidence: evidence/skillmanager-recovery.json.
            return new SkillDependency<TFilter>(this, condition);
        }
    }

    [Serializable]
    [Token(Token = "0x2001CD0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400A8D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400A8D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<int, float> _003C_003E9__73_0;

        [Token(Token = "0x400A8D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Skill, bool> _003C_003E9__133_5;

        [Token(Token = "0x400A8D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<Skill, bool> _003C_003E9__133_6;

        [Token(Token = "0x400A8D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<bool, bool> _003C_003E9__133_0;

        [Token(Token = "0x400A8D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<bool, bool> _003C_003E9__133_1;

        [Token(Token = "0x400A8D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<Skill, bool> _003C_003E9__133_2;

        [Token(Token = "0x400A8D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<Skill, bool> _003C_003E9__133_3;

        [Token(Token = "0x400A8D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public static Func<Skill, bool> _003C_003E9__133_4;

        [Token(Token = "0x400A8DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public static Func<IHealthEffect, bool> _003C_003E9__140_5;

        [Token(Token = "0x400A8DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public static Func<float, bool> _003C_003E9__140_7;

        [Token(Token = "0x400A8DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public static Func<float, bool> _003C_003E9__140_8;

        [Token(Token = "0x400A8DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public static Func<IHealthEffect, bool> _003C_003E9__140_9;

        [Token(Token = "0x400A8DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public static Func<IHealthEffect, bool> _003C_003E9__140_10;

        [Token(Token = "0x400A8DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public static Func<int, float> _003C_003E9__188_2;

        [Token(Token = "0x400A8E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public static Func<Skill, bool> _003C_003E9__188_3;

        [Token(Token = "0x400A8E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public static Func<bool, bool> _003C_003E9__188_4;

        [Token(Token = "0x400A8E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public static Func<ShotParams, bool> _003C_003E9__188_5;

        [Token(Token = "0x400A8E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public static Func<int, float> _003C_003E9__188_6;

        [Token(Token = "0x600BE47")]
        [Address(RVA = "0x926660", Offset = "0x925060", VA = "0x180926660")]
        static _003C_003Ec()
        {
            // Reimplemented token=0x0600BE47 nativeRVA=0x926660.
            // Evidence: evidence/skillmanager-recovery.json.
            _003C_003E9 = new _003C_003Ec();
        }

        [Token(Token = "0x600BE48")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            // Reimplemented token=0x0600BE48 nativeRVA=0x6C2000.
            // Evidence: evidence/skillmanager-recovery.json.
        }

        [Token(Token = "0x600BE49")]
        [Address(RVA = "0x6C37D0", Offset = "0x6C21D0", VA = "0x1806C37D0")]
        internal float _003CGetWeaponBuffs_003Eb__73_0(int _)
        {
            // Reimplemented token=0x0600BE49 nativeRVA=0x6C37D0.
            // Evidence: evidence/skillmanager-recovery.json.
            return 1f;
        }

        [Token(Token = "0x600BE4A")]
        [Address(RVA = "0x926700", Offset = "0x925100", VA = "0x180926700")]
        internal bool _003CCreateMental_003Eb__133_5(Skill skill)
        {
            // Reimplemented token=0x0600BE4A nativeRVA=0x926700.
            // Evidence: evidence/skillmanager-recovery.json.
            return skill.Id == ESkillId.Lockpicking;
        }

        [Token(Token = "0x600BE4B")]
        [Address(RVA = "0x926720", Offset = "0x925120", VA = "0x180926720")]
        internal bool _003CCreateMental_003Eb__133_6(Skill skill)
        {
            // Reimplemented token=0x0600BE4B nativeRVA=0x926720.
            // Evidence: evidence/skillmanager-recovery.json.
            return skill.Id == ESkillId.Crafting;
        }

        [Token(Token = "0x600BE4C")]
        [Address(RVA = "0x7E4820", Offset = "0x7E3220", VA = "0x1807E4820")]
        internal bool _003CCreateMental_003Eb__133_0(bool x)
        {
            // Reimplemented token=0x0600BE4C nativeRVA=0x7E4820.
            // Evidence: evidence/skillmanager-recovery.json.
            return x;
        }

        [Token(Token = "0x600BE4D")]
        [Address(RVA = "0x926740", Offset = "0x925140", VA = "0x180926740")]
        internal bool _003CCreateMental_003Eb__133_1(bool x)
        {
            // Reimplemented token=0x0600BE4D nativeRVA=0x926740.
            // Evidence: evidence/skillmanager-recovery.json.
            return !x;
        }

        [Token(Token = "0x600BE4E")]
        [Address(RVA = "0x926750", Offset = "0x925150", VA = "0x180926750")]
        internal bool _003CCreateMental_003Eb__133_2(Skill skill)
        {
            // Reimplemented token=0x0600BE4E nativeRVA=0x926750.
            // Evidence: evidence/skillmanager-recovery.json.
            return skill.Id == ESkillId.Intellect;
        }

        [Token(Token = "0x600BE4F")]
        [Address(RVA = "0x926770", Offset = "0x925170", VA = "0x180926770")]
        internal bool _003CCreateMental_003Eb__133_3(Skill skill)
        {
            // Reimplemented token=0x0600BE4F nativeRVA=0x926770.
            // Evidence: evidence/skillmanager-recovery.json.
            return skill.Id == ESkillId.Attention;
        }

        [Token(Token = "0x600BE50")]
        [Address(RVA = "0x926790", Offset = "0x925190", VA = "0x180926790")]
        internal bool _003CCreateMental_003Eb__133_4(Skill skill)
        {
            // Reimplemented token=0x0600BE50 nativeRVA=0x926790.
            // Evidence: evidence/skillmanager-recovery.json.
            return skill.Id == ESkillId.Perception;
        }

        [Token(Token = "0x600BE51")]
        [Address(RVA = "0x9267B0", Offset = "0x9251B0", VA = "0x1809267B0")]
        internal bool _003CCreatePhysical_003Eb__140_5(IHealthEffect effect)
        {
            // Reimplemented token=0x0600BE51 nativeRVA=0x9267B0.
            // Evidence: evidence/skillmanager-recovery.json.
            return effect is IBleeding;
        }

        [Token(Token = "0x600BE52")]
        [Address(RVA = "0x926800", Offset = "0x925200", VA = "0x180926800")]
        internal bool _003CCreatePhysical_003Eb__140_7(float x)
        {
            // Reimplemented token=0x0600BE52 nativeRVA=0x926800.
            // Evidence: evidence/skillmanager-recovery.json.
            return x > 0f;
        }

        [Token(Token = "0x600BE53")]
        [Address(RVA = "0x926800", Offset = "0x925200", VA = "0x180926800")]
        internal bool _003CCreatePhysical_003Eb__140_8(float x)
        {
            // Reimplemented token=0x0600BE53 nativeRVA=0x926800.
            // Evidence: evidence/skillmanager-recovery.json.
            return x > 0f;
        }

        [Token(Token = "0x600BE54")]
        [Address(RVA = "0x926810", Offset = "0x925210", VA = "0x180926810")]
        internal bool _003CCreatePhysical_003Eb__140_9(IHealthEffect effect)
        {
            // Reimplemented token=0x0600BE54 nativeRVA=0x926810.
            // Evidence: evidence/skillmanager-recovery.json.
            return effect is IPain;
        }

        [Token(Token = "0x600BE55")]
        [Address(RVA = "0x926860", Offset = "0x925260", VA = "0x180926860")]
        internal bool _003CCreatePhysical_003Eb__140_10(IHealthEffect effect)
        {
            // Reimplemented token=0x0600BE55 nativeRVA=0x926860.
            // Evidence: evidence/skillmanager-recovery.json.
            return effect is IIntoxication;
        }

        [Token(Token = "0x600BE56")]
        [Address(RVA = "0x9268B0", Offset = "0x9252B0", VA = "0x1809268B0")]
        internal float _003CCreatePractical_003Eb__188_2(int i)
        {
            // Reimplemented token=0x0600BE56 nativeRVA=0x9268B0.
            // Evidence: evidence/skillmanager-recovery.json.
            return i * 0.01f + 1f;
        }

        [Token(Token = "0x600BE57")]
        [Address(RVA = "0x9268D0", Offset = "0x9252D0", VA = "0x1809268D0")]
        internal bool _003CCreatePractical_003Eb__188_3(Skill x)
        {
            // Reimplemented token=0x0600BE57 nativeRVA=0x9268D0.
            // Evidence: evidence/skillmanager-recovery.json.
            return x.Id == ESkillId.FieldMedicine || x.Id == ESkillId.FirstAid;
        }

        [Token(Token = "0x600BE58")]
        [Address(RVA = "0x7E4820", Offset = "0x7E3220", VA = "0x1807E4820")]
        internal bool _003CCreatePractical_003Eb__188_4(bool x)
        {
            // Reimplemented token=0x0600BE58 nativeRVA=0x7E4820.
            // Evidence: evidence/skillmanager-recovery.json.
            return x;
        }

        [Token(Token = "0x600BE59")]
        [Address(RVA = "0x926900", Offset = "0x925300", VA = "0x180926900")]
        internal bool _003CCreatePractical_003Eb__188_5(ShotParams p)
        {
            // Reimplemented token=0x0600BE59 nativeRVA=0x926900.
            // Evidence: evidence/skillmanager-recovery.json.
            return p.Distance >= 70f && p.HoldBreath && p.BodyPart == EBodyPart.Head;
        }

        [Token(Token = "0x600BE5A")]
        [Address(RVA = "0x926940", Offset = "0x925340", VA = "0x180926940")]
        internal float _003CCreatePractical_003Eb__188_6(int i)
        {
            // Reimplemented token=0x0600BE5A nativeRVA=0x926940.
            // Evidence: evidence/skillmanager-recovery.json.
            float value = i / 10f;
            if (value <= 0f)
            {
                return 0f;
            }
            return Mathf.Min(2f, value);
        }
    }

    [Token(Token = "0x2001CD1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass140_0
    {
        [Token(Token = "0x400A8E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SkillManager _003C_003E4__this;

        [Token(Token = "0x400A8E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ESkillId[] skillsRelatedToHealth;

        [Token(Token = "0x600BE5B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass140_0()
        {
            // Reimplemented token=0x0600BE5B nativeRVA=0x6C2000.
            // Evidence: evidence/skillmanager-recovery.json.
        }

        [Token(Token = "0x600BE5C")]
        [Address(RVA = "0x926970", Offset = "0x925370", VA = "0x180926970")]
        internal float _003CCreatePhysical_003Eb__0(MovementParams movement)
        {
            // Reimplemented token=0x0600BE5C nativeRVA=0x926970.
            // Evidence: evidence/skillmanager-recovery.json.
            if (movement.Overweight > 0f)
            {
                return 0f;
            }
            GlobalConfiguration.GlobalSkillsSettings settings = this._003C_003E4__this.Settings;
            return (1f + settings.Endurance.GainPerFatigueStack * movement.Fatigue) * settings.Endurance.SprintAction;
        }

        [Token(Token = "0x600BE5D")]
        [Address(RVA = "0x926A00", Offset = "0x925400", VA = "0x180926A00")]
        internal float _003CCreatePhysical_003Eb__1(MovementParams movement)
        {
            // Reimplemented token=0x0600BE5D nativeRVA=0x926A00.
            // Evidence: evidence/skillmanager-recovery.json.
            if (movement.Overweight > 0f)
            {
                return 0f;
            }
            GlobalConfiguration.GlobalSkillsSettings settings = this._003C_003E4__this.Settings;
            return (1f + settings.Endurance.GainPerFatigueStack * movement.Fatigue) * settings.Endurance.MovementAction;
        }

        [Token(Token = "0x600BE5E")]
        [Address(RVA = "0x926A90", Offset = "0x925490", VA = "0x180926A90")]
        internal float _003CCreatePhysical_003Eb__2(MovementParams movement)
        {
            // Reimplemented token=0x0600BE5E nativeRVA=0x926A90.
            // Evidence: evidence/skillmanager-recovery.json.
            if (!(movement.Overweight > 0f))
            {
                return 0f;
            }
            GlobalConfiguration.GlobalSkillsSettings settings = this._003C_003E4__this.Settings;
            return (settings.Strength.SprintActionMax - settings.Strength.SprintActionMin) * Mathf.Clamp01(movement.Overweight)
                + settings.Strength.SprintActionMin;
        }

        [Token(Token = "0x600BE5F")]
        [Address(RVA = "0x926B60", Offset = "0x925560", VA = "0x180926B60")]
        internal float _003CCreatePhysical_003Eb__3(MovementParams movement)
        {
            // Reimplemented token=0x0600BE5F nativeRVA=0x926B60.
            // Evidence: evidence/skillmanager-recovery.json.
            if (!(movement.Overweight > 0f))
            {
                return 0f;
            }
            GlobalConfiguration.GlobalSkillsSettings settings = this._003C_003E4__this.Settings;
            return (settings.Strength.MovementActionMax - settings.Strength.MovementActionMin) * Mathf.Clamp01(movement.Overweight)
                + settings.Strength.MovementActionMin;
        }

        [Token(Token = "0x600BE60")]
        [Address(RVA = "0x926C30", Offset = "0x925630", VA = "0x180926C30")]
        internal float _003CCreatePhysical_003Eb__4(MovementParams movement)
        {
            // Reimplemented token=0x0600BE60 nativeRVA=0x926C30.
            // Evidence: evidence/skillmanager-recovery.json.
            if (!(movement.Overweight > 0f))
            {
                return 0f;
            }
            GlobalConfiguration.GlobalSkillsSettings settings = this._003C_003E4__this.Settings;
            return (settings.Strength.PushUpMax - settings.Strength.PushUpMin) * Mathf.Clamp01(movement.Overweight)
                + settings.Strength.PushUpMin;
        }

        [Token(Token = "0x600BE61")]
        [Address(RVA = "0x926D00", Offset = "0x925700", VA = "0x180926D00")]
        internal bool _003CCreatePhysical_003Eb__6(Skill skill)
        {
            // Reimplemented token=0x0600BE61 nativeRVA=0x926D00.
            // Evidence: evidence/skillmanager-recovery.json.
            return Array.IndexOf(this.skillsRelatedToHealth, skill.Id) >= 0;
        }
    }

    [Token(Token = "0x2001CD2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass188_0
    {
        [Token(Token = "0x400A8E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public GlobalConfiguration.HideoutManagement.PointsRate pointsRate;

        [Token(Token = "0x400A8E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SkillManager _003C_003E4__this;

        [Token(Token = "0x600BE62")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass188_0()
        {
            // Reimplemented token=0x0600BE62 nativeRVA=0x6C2000.
            // Evidence: evidence/skillmanager-recovery.json.
        }

        [Token(Token = "0x600BE63")]
        [Address(RVA = "0x926DE0", Offset = "0x9257E0", VA = "0x180926DE0")]
        internal float _003CCreatePractical_003Eb__7((float, bool) tuple)
        {
            // Reimplemented token=0x0600BE63 nativeRVA=0x926DE0.
            // Evidence: evidence/skillmanager-recovery.json.
            float result = this.pointsRate.PointsGained / this.pointsRate.ResourceSpent;
            if (tuple.Item2)
            {
                GlobalConfiguration.HideoutManagement.PointsRate rate = this._003C_003E4__this.Settings.HideoutManagement.SkillPointsRate[
                    EAreaType.SolarPower
                ];
                result += rate.PointsGained / rate.ResourceSpent;
            }
            return result;
        }
    }

    [Token(Token = "0x2001CD3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass245_0
    {
        [Token(Token = "0x400A8E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SkillsDescriptor.MasteringInfoDescriptor mastering;

        [Token(Token = "0x600BE64")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass245_0()
        {
            // Reimplemented token=0x0600BE64 nativeRVA=0x6C2000.
            // Evidence: evidence/skillmanager-recovery.json.
        }

        [Token(Token = "0x600BE65")]
        [Address(RVA = "0x926EB0", Offset = "0x9258B0", VA = "0x180926EB0")]
        internal bool _003C_002Ector_003Eb__0(GlobalConfiguration.MasteringGroup x)
        {
            // Reimplemented token=0x0600BE65 nativeRVA=0x926EB0.
            // Evidence: evidence/skillmanager-recovery.json.
            return x.Id == this.mastering.Id;
        }
    }

    [Token(Token = "0x2001CD4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass246_0
    {
        [Token(Token = "0x400A8E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Skill skill;

        [Token(Token = "0x400A8EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SkillManager _003C_003E4__this;

        [Token(Token = "0x600BE66")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass246_0()
        {
            // Reimplemented token=0x0600BE66 nativeRVA=0x6C2000.
            // Evidence: evidence/skillmanager-recovery.json.
        }

        [Token(Token = "0x600BE67")]
        [Address(RVA = "0x926F20", Offset = "0x925920", VA = "0x180926F20")]
        internal void _003C_002Ector_003Eb__0()
        {
            // Reimplemented token=0x0600BE67 nativeRVA=0x926F20.
            // Evidence: evidence/skillmanager-recovery.json.
            this._003C_003E4__this.m_OnSkillLevelChanged?.Invoke(this.skill);
        }

        [Token(Token = "0x600BE68")]
        [Address(RVA = "0x926F60", Offset = "0x925960", VA = "0x180926F60")]
        internal void _003C_002Ector_003Eb__1()
        {
            // Reimplemented token=0x0600BE68 nativeRVA=0x926F60.
            // Evidence: evidence/skillmanager-recovery.json.
            this._003C_003E4__this.m_OnSkillExperienceChanged?.Invoke(this.skill);
        }
    }

    [Token(Token = "0x2001CD5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass311_0
    {
        [Token(Token = "0x400A8EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string weaponTemplateId;

        [Token(Token = "0x600BE69")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass311_0()
        {
            // Reimplemented token=0x0600BE69 nativeRVA=0x6C2000.
            // Evidence: evidence/skillmanager-recovery.json.
        }

        [Token(Token = "0x600BE6A")]
        [Address(RVA = "0x926FA0", Offset = "0x9259A0", VA = "0x180926FA0")]
        internal bool _003CChangeMasteringLevel_003Eb__0(GlobalConfiguration.MasteringGroup x)
        {
            // Reimplemented token=0x0600BE6A nativeRVA=0x926FA0.
            // Evidence: evidence/skillmanager-recovery.json.
            return x.Id == this.weaponTemplateId;
        }
    }

    [Token(Token = "0x2001CD6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass312_0
    {
        [Token(Token = "0x400A8EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public GlobalConfiguration.MasteringGroup group;

        [Token(Token = "0x400A8ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SkillManager _003C_003E4__this;

        [Token(Token = "0x400A8EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Mastering newMastering;

        [Token(Token = "0x600BE6B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass312_0()
        {
            // Reimplemented token=0x0600BE6B nativeRVA=0x6C2000.
            // Evidence: evidence/skillmanager-recovery.json.
        }

        [Token(Token = "0x600BE6C")]
        [Address(RVA = "0x927000", Offset = "0x925A00", VA = "0x180927000")]
        internal bool _003CMasterNewWeapon_003Eb__2(Item x)
        {
            // Reimplemented token=0x0600BE6C nativeRVA=0x927000.
            // Evidence: evidence/skillmanager-recovery.json.
            if (x == null)
            {
                return false;
            }
            return MasteringGroup(x.Template.StringId) == this.group;
        }

        [Token(Token = "0x600BE6D")]
        [Address(RVA = "0x927100", Offset = "0x925B00", VA = "0x180927100")]
        internal void _003CMasterNewWeapon_003Eb__0()
        {
            // Reimplemented token=0x0600BE6D nativeRVA=0x927100.
            // Evidence: evidence/skillmanager-recovery.json.
            this._003C_003E4__this.m_WeaponMastered?.Invoke(this.newMastering);
        }

        [Token(Token = "0x600BE6E")]
        [Address(RVA = "0x927140", Offset = "0x925B40", VA = "0x180927140")]
        internal void _003CMasterNewWeapon_003Eb__1()
        {
            // Reimplemented token=0x0600BE6E nativeRVA=0x927140.
            // Evidence: evidence/skillmanager-recovery.json.
            this._003C_003E4__this.m_OnMasteringExperienceChanged?.Invoke(this.newMastering);
        }
    }

    [Token(Token = "0x2001CD7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass317_0
    {
        [Token(Token = "0x400A8EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string templateId;

        [Token(Token = "0x600BE6F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass317_0()
        {
            // Reimplemented token=0x0600BE6F nativeRVA=0x6C2000.
            // Evidence: evidence/skillmanager-recovery.json.
        }

        [Token(Token = "0x600BE70")]
        [Address(RVA = "0x927180", Offset = "0x925B80", VA = "0x180927180")]
        internal bool _003CGetMastering_003Eb__0(KeyValuePair<string, Mastering> x)
        {
            // Reimplemented token=0x0600BE70 nativeRVA=0x927180.
            // Evidence: evidence/skillmanager-recovery.json.
            return x.Value.MasteringGroup.Templates.Contains(this.templateId);
        }
    }

    [Token(Token = "0x2001CD8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass320_0
    {
        [Token(Token = "0x400A8F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Skill newSkillInfo;

        [Token(Token = "0x600BE71")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass320_0()
        {
            // Reimplemented token=0x0600BE71 nativeRVA=0x6C2000.
            // Evidence: evidence/skillmanager-recovery.json.
        }

        [Token(Token = "0x600BE72")]
        [Address(RVA = "0x927200", Offset = "0x925C00", VA = "0x180927200")]
        internal bool _003CApplyChanges_003Eb__0(Skill x)
        {
            // Reimplemented token=0x0600BE72 nativeRVA=0x927200.
            // Evidence: evidence/skillmanager-recovery.json.
            return x.Id == this.newSkillInfo.Id;
        }
    }

    [Token(Token = "0x400A7A7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public readonly Dictionary<Type, Dictionary<EBuffId, FloatBuff>> WeaponBuffs;

    [Token(Token = "0x400A7A8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public readonly Dictionary<Type, Dictionary<EBuffId, BooleanBuff>> WeaponBoolenBuffs;

    [Token(Token = "0x400A7A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public readonly FloatBuff EnduranceBuffEnduranceInc;

    [Token(Token = "0x400A7AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public readonly FloatBuff EnduranceHands;

    [Token(Token = "0x400A7AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public readonly FloatBuff EnduranceBuffJumpCostRed;

    [Token(Token = "0x400A7AC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public readonly FloatBuff EnduranceBuffBreathTimeInc;

    [Token(Token = "0x400A7AD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public readonly FloatBuff EnduranceBuffRestoration;

    [Token(Token = "0x400A7AE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public readonly FloatBuff EnduranceBreathElite;

    [Token(Token = "0x400A7AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public readonly FloatBuff StrengthBuffLiftWeightInc;

    [Token(Token = "0x400A7B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public readonly FloatBuff StrengthBuffSprintSpeedInc;

    [Token(Token = "0x400A7B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public readonly FloatBuff StrengthBuffJumpHeightInc;

    [Token(Token = "0x400A7B2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public readonly FloatBuff StrengthBuffAimFatigue;

    [Token(Token = "0x400A7B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public readonly FloatBuff StrengthBuffThrowDistanceInc;

    [Token(Token = "0x400A7B4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public readonly FloatBuff StrengthBuffMeleePowerInc;

    [Token(Token = "0x400A7B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public readonly BooleanBuff StrengthBuffElite;

    [Token(Token = "0x400A7B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public readonly FloatBuff StrengthBuffMeleeCrits;

    [Token(Token = "0x400A7B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public readonly FloatBuff VitalityBuffBleedChanceRed;

    [Token(Token = "0x400A7B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    public readonly FloatBuff VitalityBuffSurviobilityInc;

    [Token(Token = "0x400A7B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    public readonly BooleanBuff VitalityBuffRegeneration;

    [Token(Token = "0x400A7BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    public readonly BooleanBuff VitalityBuffBleedStop;

    [Token(Token = "0x400A7BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    public readonly FloatBuff HealthBreakChanceRed;

    [Token(Token = "0x400A7BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    public readonly FloatBuff HealthOfflineRegenerationInc;

    [Token(Token = "0x400A7BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    public readonly FloatBuff HealthEnergy;

    [Token(Token = "0x400A7BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    public readonly FloatBuff HealthHydration;

    [Token(Token = "0x400A7BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    public readonly BooleanBuff HealthEliteAbsorbDamage;

    [Token(Token = "0x400A7C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    public readonly FloatBuff HealthElitePosion;

    [Token(Token = "0x400A7C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    public readonly FloatBuff StressPain;

    [Token(Token = "0x400A7C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    public readonly FloatBuff StressTremor;

    [Token(Token = "0x400A7C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    public readonly BooleanBuff StressBerserk;

    [Token(Token = "0x400A7C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    public readonly GainBuff MetabolismRatioPlus;

    [Token(Token = "0x400A7C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    public readonly FloatBuff MetabolismPoisonTime;

    [Token(Token = "0x400A7C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    public readonly LossBuff MetabolismMiscDebuffTime;

    [Token(Token = "0x400A7C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    public readonly BooleanBuff MetabolismEliteBuffNoDyhydration;

    [Token(Token = "0x400A7C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    public readonly FloatBuff PerceptionHearing;

    [Token(Token = "0x400A7C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    public readonly FloatBuff PerceptionLootDot;

    [Token(Token = "0x400A7CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    public readonly BooleanBuff PerceptionEliteNoIdea;

    [Token(Token = "0x400A7CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    public readonly FloatBuff IntellectLearningSpeed;

    [Token(Token = "0x400A7CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    public readonly FloatBuff IntellectWeaponMaintance;

    [Token(Token = "0x400A7CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    public readonly BooleanBuff IntellectEliteNaturalLearner;

    [Token(Token = "0x400A7CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    public readonly BooleanBuff IntellectEliteAmmoCounter;

    [Token(Token = "0x400A7CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    public readonly BooleanBuff IntellectEliteContainerScope;

    [Token(Token = "0x400A7D0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    public readonly FloatBuff IntellectRepairPointsCostReduction;

    [Token(Token = "0x400A7D1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    public readonly FloatBuff AttentionLootSpeed;

    [Token(Token = "0x400A7D2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    public readonly FloatBuff AttentionExamine;

    [Token(Token = "0x400A7D3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    public readonly FloatBuff AttentionEliteLuckySearch;

    [Token(Token = "0x400A7D4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    public readonly BooleanBuff AttentionEliteExtraLootExp;

    [Token(Token = "0x400A7D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    public readonly FloatBuff MagDrillsLoadSpeed;

    [Token(Token = "0x400A7D6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    public readonly FloatBuff MagDrillsUnloadSpeed;

    [Token(Token = "0x400A7D7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    public readonly FloatBuff MagDrillsInventoryCheckSpeed;

    [Token(Token = "0x400A7D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    public readonly FloatBuff MagDrillsInventoryCheckAccuracy;

    [Token(Token = "0x400A7D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    public readonly BooleanBuff MagDrillsInstantCheck;

    [Token(Token = "0x400A7DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    public readonly BooleanBuff MagDrillsLoadProgression;

    [Token(Token = "0x400A7DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    public readonly FloatBuff CharismaBuff1;

    [Token(Token = "0x400A7DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    public readonly FloatBuff CharismaBuff2;

    [Token(Token = "0x400A7DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    public readonly FloatBuff CharismaDailyQuestsRerollDiscount;

    [Token(Token = "0x400A7DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    public readonly FloatBuff CharismaHealingDiscount;

    [Token(Token = "0x400A7DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    public readonly FloatBuff CharismaInsuranceDiscount;

    [Token(Token = "0x400A7E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    public readonly FloatBuff CharismaExfiltrationDiscount;

    [Token(Token = "0x400A7E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    public readonly FloatBuff CharismaEliteScavCaseDiscount;

    [Token(Token = "0x400A7E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
    public readonly FloatBuff CharismaEliteFenceRepPenaltyReduction;

    [Token(Token = "0x400A7E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
    public readonly FloatBuff CharismaEliteAdditionalDailyQuests;

    [Token(Token = "0x400A7E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F8")]
    public readonly BooleanBuff CharismaEliteBuff1;

    [Token(Token = "0x400A7E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x200")]
    public readonly FloatBuff CharismaEliteBuff2;

    [Token(Token = "0x400A7E6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x208")]
    public readonly LossBuff ImmunityMiscEffects;

    [Token(Token = "0x400A7E7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x210")]
    public readonly LossBuff ImmunityPoisonBuff;

    [Token(Token = "0x400A7E8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x218")]
    public readonly GainBuff ImmunityPainKiller;

    [Token(Token = "0x400A7E9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x220")]
    public readonly ProbabilityBuff ImmunityAvoidPoisonChance;

    [Token(Token = "0x400A7EA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x228")]
    public readonly ProbabilityBuff ImmunityAvoidMiscEffectsChance;

    [Token(Token = "0x400A7EB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x230")]
    public WeaponSkill Pistol;

    [Token(Token = "0x400A7EC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x238")]
    public WeaponSkill Revolver;

    [Token(Token = "0x400A7ED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x240")]
    public WeaponSkill SMG;

    [Token(Token = "0x400A7EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x248")]
    public WeaponSkill Assault;

    [Token(Token = "0x400A7EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x250")]
    public WeaponSkill Shotgun;

    [Token(Token = "0x400A7F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x258")]
    public WeaponSkill Sniper;

    [Token(Token = "0x400A7F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x260")]
    public WeaponSkill LMG;

    [Token(Token = "0x400A7F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x268")]
    public WeaponSkill HMG;

    [Token(Token = "0x400A7F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x270")]
    public WeaponSkill Launcher;

    [Token(Token = "0x400A7F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x278")]
    public WeaponSkill AttachedLauncher;

    [Token(Token = "0x400A7F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x280")]
    public WeaponSkill Misc;

    [Token(Token = "0x400A7F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x288")]
    public WeaponSkill Melee;

    [Token(Token = "0x400A7F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x290")]
    public WeaponSkill DMR;

    [Token(Token = "0x400A7F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x298")]
    public Skill Throwing;

    [Token(Token = "0x400A7F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2A0")]
    public Skill AimDrills;

    [Token(Token = "0x400A7FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2A8")]
    public Skill RecoilControl;

    [Token(Token = "0x400A7FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B0")]
    public Skill TroubleShooting;

    [Token(Token = "0x400A7FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B8")]
    public FloatBuff AimMasterSpeed;

    [Token(Token = "0x400A7FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C0")]
    public FloatBuff AimMasterWiggle;

    [Token(Token = "0x400A7FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C8")]
    public BooleanBuff AimMasterElite;

    [Token(Token = "0x400A7FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D0")]
    public FloatBuff RecoilControlImprove;

    [Token(Token = "0x400A800")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D8")]
    public FloatBuff RecoilControlElite;

    [Token(Token = "0x400A801")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2E0")]
    public FloatBuff TroubleFixing;

    [Token(Token = "0x400A802")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2E8")]
    public BooleanBuff TroubleFixingDurElite;

    [Token(Token = "0x400A803")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2F0")]
    public BooleanBuff TroubleFixingMagElite;

    [Token(Token = "0x400A804")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2F8")]
    public BooleanBuff TroubleFixingAmmoElite;

    [Token(Token = "0x400A805")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x300")]
    public BooleanBuff TroubleFixingExamineMalfElite;

    [Token(Token = "0x400A806")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x308")]
    public FloatBuff ThrowingStrengthBuff;

    [Token(Token = "0x400A807")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x310")]
    public FloatBuff ThrowingEnergyExpenses;

    [Token(Token = "0x400A808")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x318")]
    public FloatBuff ThrowingSpeedBuff;

    [Token(Token = "0x400A809")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x320")]
    public BooleanBuff ThrowingEliteBuff;

    [Token(Token = "0x400A80A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x328")]
    public FloatBuff DrawSpeed;

    [Token(Token = "0x400A80B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x330")]
    public FloatBuff AimingVolumeReduction;

    [Token(Token = "0x400A80C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x338")]
    public BooleanBuff DrawElite;

    [Token(Token = "0x400A80D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x340")]
    public BooleanBuff DrawTremor;

    [Token(Token = "0x400A80E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x348")]
    public Skill Perception;

    [Token(Token = "0x400A80F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x350")]
    public Skill Intellect;

    [Token(Token = "0x400A810")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x358")]
    public Skill Attention;

    [Token(Token = "0x400A811")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x360")]
    public Skill Immunity;

    [Token(Token = "0x400A812")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x368")]
    public Skill Charisma;

    [Token(Token = "0x400A813")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x370")]
    public Skill Memory;

    [Token(Token = "0x400A814")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x378")]
    public Skill Endurance;

    [Token(Token = "0x400A815")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x380")]
    public Skill Strength;

    [Token(Token = "0x400A816")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x388")]
    public Skill Vitality;

    [Token(Token = "0x400A817")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x390")]
    public Skill Health;

    [Token(Token = "0x400A818")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x398")]
    public Skill Metabolism;

    [Token(Token = "0x400A819")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3A0")]
    public Skill StressResistance;

    [Token(Token = "0x400A81A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3A8")]
    public Skill Sniping;

    [Token(Token = "0x400A81B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3B0")]
    public Skill CovertMovement;

    [Token(Token = "0x400A81C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3B8")]
    public Skill ProneMovement;

    [Token(Token = "0x400A81D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C0")]
    public Skill LightVests;

    [Token(Token = "0x400A81E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C8")]
    public Skill HeavyVests;

    [Token(Token = "0x400A81F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3D0")]
    public Skill WeaponModding;

    [Token(Token = "0x400A820")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3D8")]
    public Skill AdvancedModding;

    [Token(Token = "0x400A821")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3E0")]
    public Skill Lockpicking;

    [Token(Token = "0x400A822")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3E8")]
    public Skill Surgery;

    [Token(Token = "0x400A823")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3F0")]
    public Skill Search;

    [Token(Token = "0x400A824")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3F8")]
    public Skill WeaponTreatment;

    [Token(Token = "0x400A825")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x400")]
    public Skill MagDrills;

    [Token(Token = "0x400A826")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x408")]
    public Skill Freetrading;

    [Token(Token = "0x400A827")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x410")]
    public Skill Barter;

    [Token(Token = "0x400A828")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x418")]
    public Skill Crafting;

    [Token(Token = "0x400A829")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x420")]
    public Skill HideoutManagement;

    [Token(Token = "0x400A82A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x428")]
    public readonly FloatBuff CovertMovementSoftSurfaceReduction;

    [Token(Token = "0x400A82B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x430")]
    public readonly FloatBuff CovertMovementEquipment;

    [Token(Token = "0x400A82C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x438")]
    public readonly FloatBuff CovertMovementSpeed;

    [Token(Token = "0x400A82D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x440")]
    public readonly BooleanBuff CovertMovementElite;

    [Token(Token = "0x400A82E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x448")]
    public readonly FloatBuff CovertMovementHardSurfaceReduction;

    [Token(Token = "0x400A82F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x450")]
    public readonly FloatBuff ProneMovementSpeed;

    [Token(Token = "0x400A830")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x458")]
    public readonly FloatBuff ProneMovementVolume;

    [Token(Token = "0x400A831")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x460")]
    public readonly BooleanBuff ProneMovementEliteSprint;

    [Token(Token = "0x400A832")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x468")]
    public readonly FloatBuff SearchBuffSpeed;

    [Token(Token = "0x400A833")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x470")]
    public readonly BooleanBuff SearchDouble;

    [Token(Token = "0x400A834")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x478")]
    public readonly FloatBuff SurgeryReducePenalty;

    [Token(Token = "0x400A835")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x480")]
    public readonly FloatBuff SurgerySpeed;

    [Token(Token = "0x400A836")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x488")]
    public readonly FloatBuff HideoutResourceConsumption;

    [Token(Token = "0x400A837")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x490")]
    public readonly FloatBuff ZoneBonusBoost;

    [Token(Token = "0x400A838")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x498")]
    public readonly BooleanBuff HideoutExtraSlots;

    [Token(Token = "0x400A839")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4A0")]
    public readonly FloatBuff SingleCraftTimeReduce;

    [Token(Token = "0x400A83A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4A8")]
    public readonly FloatBuff ContinueCraftTimeReduce;

    [Token(Token = "0x400A83B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4B0")]
    public readonly BooleanBuff EliteCrafting;

    [Token(Token = "0x400A83C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4B8")]
    public readonly FloatBuff WeaponDurabilityLosOnShotReduce;

    [Token(Token = "0x400A83D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C0")]
    public readonly FloatBuff WearAmountRepairGunsReducePerLevel;

    [Token(Token = "0x400A83E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C8")]
    public readonly BooleanBuff WearChanceRepairGunsReduceEliteLevel;

    [Token(Token = "0x400A83F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4D0")]
    public readonly FloatBuff LightVestMoveSpeedPenaltyReduction;

    [Token(Token = "0x400A840")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4D8")]
    public readonly FloatBuff LightVestMeleeWeaponDamageReduction;

    [Token(Token = "0x400A841")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4E0")]
    public readonly FloatBuff LightVestRepairDegradationReduction;

    [Token(Token = "0x400A842")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4E8")]
    public readonly BooleanBuff LightVestBleedingProtection;

    [Token(Token = "0x400A843")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4F0")]
    public readonly BooleanBuff LightVestDeteriorationChanceOnRepairReduce;

    [Token(Token = "0x400A844")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4F8")]
    public readonly FloatBuff HeavyVestMoveSpeedPenaltyReduction;

    [Token(Token = "0x400A845")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x500")]
    public readonly FloatBuff HeavyVestBluntThroughputDamageReduction;

    [Token(Token = "0x400A846")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x508")]
    public readonly FloatBuff HeavyVestRepairDegradationReduction;

    [Token(Token = "0x400A847")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x510")]
    public readonly BooleanBuff HeavyVestNoBodyDamageDeflectChance;

    [Token(Token = "0x400A848")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x518")]
    public readonly BooleanBuff HeavyVestDeteriorationChanceOnRepairReduce;

    [Token(Token = "0x400A849")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x520")]
    public Skill BearAssaultoperations;

    [Token(Token = "0x400A84A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x528")]
    public Skill BearAuthority;

    [Token(Token = "0x400A84B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x530")]
    public Skill BearAksystems;

    [Token(Token = "0x400A84C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x538")]
    public Skill BearHeavycaliber;

    [Token(Token = "0x400A84D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x540")]
    public Skill BearRawpower;

    [Token(Token = "0x400A84E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x548")]
    public Skill UsecArsystems;

    [Token(Token = "0x400A84F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x550")]
    public Skill UsecDeepweaponmodding;

    [Token(Token = "0x400A850")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x558")]
    public Skill UsecLongrangeoptics;

    [Token(Token = "0x400A851")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x560")]
    public Skill UsecNegotiations;

    [Token(Token = "0x400A852")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x568")]
    public Skill UsecTactics;

    [Token(Token = "0x400A853")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x570")]
    public Skill BotReload;

    [Token(Token = "0x400A854")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x578")]
    public Skill BotSoundGoef;

    [Token(Token = "0x400A855")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x580")]
    public FloatBuff BotReloadSpeed;

    [Token(Token = "0x400A856")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x588")]
    public FloatBuff BotSoundCoef;

    [Token(Token = "0x400A857")]
    public const float NO_EXPENSE_AIM_TIMING = 5f;

    [Token(Token = "0x400A858")]
    public const float FAST_AIM_TIMING = 2f;

    [Token(Token = "0x400A859")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x590")]
    public readonly Skill[] Skills;

    [Token(Token = "0x400A85A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x598")]
    public readonly Skill[] DisplayList;

    [Token(Token = "0x400A85B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5A0")]
    private readonly List<Action> _unsubscribers;

    [Token(Token = "0x400A85C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5A8")]
    public readonly Dictionary<string, Mastering> Mastering;

    [Token(Token = "0x400A85D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5B0")]
    public readonly Dictionary<Type, WeaponSkill> WeaponSkills;

    [Token(Token = "0x400A85E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5B8")]
    [CompilerGenerated]
    private Action<BaseSkill> m_OnSkillLevelChanged;

    [Token(Token = "0x400A85F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C0")]
    [CompilerGenerated]
    private Action<Mastering> m_WeaponMastered;

    [Token(Token = "0x400A860")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C8")]
    [CompilerGenerated]
    private Action<BaseSkill> m_OnSkillExperienceChanged;

    [Token(Token = "0x400A861")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5D0")]
    [CompilerGenerated]
    private Action<Mastering> m_OnMasteringExperienceChanged;

    [Token(Token = "0x400A862")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5D8")]
    [CompilerGenerated]
    private Action<Mastering> m_NewWeaponMastered;

    [Token(Token = "0x400A863")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5E0")]
    public Player.BetterValueBlender NoExpenseAimSkillTimer;

    [Token(Token = "0x400A864")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5E8")]
    public readonly Player.BetterValueBlender FastAimTimer;

    [Token(Token = "0x400A865")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5F0")]
    public readonly SkillDependency<MovementParams> SprintAction;

    [Token(Token = "0x400A866")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5F8")]
    public readonly SkillDependency<MovementParams> PushUp;

    [Token(Token = "0x400A867")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x600")]
    public readonly SkillAction ProneAction;

    [Token(Token = "0x400A868")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x608")]
    public readonly SkillDependency<MovementParams> MovementAction;

    [Token(Token = "0x400A869")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x610")]
    public readonly SkillAction<float> JumpAction;

    [Token(Token = "0x400A86A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x618")]
    public readonly SkillAction<Item> WeaponReloadAction;

    [Token(Token = "0x400A86B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x620")]
    public readonly SkillAction<Item> WeaponShotAction;

    [Token(Token = "0x400A86C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x628")]
    public readonly SkillAction<Item> WeaponChamberAction;

    [Token(Token = "0x400A86D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x630")]
    public readonly SkillAction WeaponFixAction;

    [Token(Token = "0x400A86E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x638")]
    public readonly SkillAction WeaponDrawAction;

    [Token(Token = "0x400A86F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x640")]
    public readonly SkillAction WeaponAimAction;

    [Token(Token = "0x400A870")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x648")]
    public readonly SkillAction<float> ShotAfterAim;

    [Token(Token = "0x400A871")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x650")]
    public readonly SkillAction RecoilAction;

    [Token(Token = "0x400A872")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x658")]
    public readonly SkillAction FistfightAction;

    [Token(Token = "0x400A873")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x660")]
    public readonly SkillAction ThrowAction;

    [Token(Token = "0x400A874")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x668")]
    public readonly SkillAction HoldBreathAction;

    [Token(Token = "0x400A875")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x670")]
    public readonly SkillAction DamageTakenAction;

    [Token(Token = "0x400A876")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x678")]
    public readonly SkillAction<IHealthEffect> HealthNegativeEffect;

    [Token(Token = "0x400A877")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x680")]
    public readonly SkillAction LowHPDuration;

    [Token(Token = "0x400A878")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x688")]
    public readonly SkillAction OnlineAction;

    [Token(Token = "0x400A879")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x690")]
    public readonly SkillAction UniqueLoot;

    [Token(Token = "0x400A87A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x698")]
    public readonly SkillAction ExamineAction;

    [Token(Token = "0x400A87B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6A0")]
    public readonly SkillAction ExamineWithInstruction;

    [Token(Token = "0x400A87C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6A8")]
    public readonly SkillAction<bool> LockpickAction;

    [Token(Token = "0x400A87D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6B0")]
    public readonly SkillAction RepairAction;

    [Token(Token = "0x400A87E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6B8")]
    public readonly SkillAction<bool> FindAction;

    [Token(Token = "0x400A87F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6C0")]
    public readonly SkillAction<int> TradeAction;

    [Token(Token = "0x400A880")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6C8")]
    public readonly SkillAction SearchAction;

    [Token(Token = "0x400A881")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6D0")]
    public readonly SkillAction RaidLoadedAmmoAction;

    [Token(Token = "0x400A882")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6D8")]
    public readonly SkillAction RaidUnloadedAmmoAction;

    [Token(Token = "0x400A883")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6E0")]
    public readonly SkillAction MagazineCheckAction;

    [Token(Token = "0x400A884")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6E8")]
    public readonly SkillAction<Skill> AnySkillUp;

    [Token(Token = "0x400A885")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6F0")]
    public readonly SkillAction<Skill> SkillProgress;

    [Token(Token = "0x400A886")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6F8")]
    public readonly SkillAction<float> HydrationChanged;

    [Token(Token = "0x400A887")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x700")]
    public readonly SkillAction<float> EnergyChanged;

    [Token(Token = "0x400A888")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x708")]
    public readonly SkillAction<ShotParams> KillAction;

    [Token(Token = "0x400A889")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x710")]
    public readonly SkillAction SurgeryAction;

    [Token(Token = "0x400A88A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x718")]
    public readonly SkillDependency<float> HideoutCraftTimerAction;

    [Token(Token = "0x400A88B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x720")]
    public readonly SkillAction HideoutCompleteCraftAction;

    [Token(Token = "0x400A88C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x728")]
    public readonly SkillAction HideoutZoneUpgradeAction;

    [Token(Token = "0x400A88D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x730")]
    public readonly SkillAction UniqueCrafting;

    [Token(Token = "0x400A88E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x738")]
    public readonly SkillAction StimulatorNegativeBuff;

    [Token(Token = "0x400A88F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x740")]
    public readonly SkillAction Exhaustion;

    [Token(Token = "0x400A890")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x748")]
    public readonly SkillAction Dehydration;

    [Token(Token = "0x400A891")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x750")]
    public readonly SkillAction WeaponRepairedAction;

    [Token(Token = "0x400A892")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x758")]
    public readonly SkillAction LightArmorDamageTakenAction;

    [Token(Token = "0x400A893")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x760")]
    public readonly SkillAction HeavyArmorDamageTakenAction;

    [Token(Token = "0x400A894")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x768")]
    public readonly Dictionary<EAreaType, SkillDependency<(float, bool)>> ConsumptionActions;

    [Token(Token = "0x400A895")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x770")]
    [CompilerGenerated]
    private BonusController BonusController__BackingField;

    [Token(Token = "0x400A896")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x778")]
    [CompilerGenerated]
    private PerkManager Perks__BackingField;

    [Token(Token = "0x17001C76")]
    public bool IsSearchDouble
    {
        [Token(Token = "0x600BDC8")]
        [Address(RVA = "0x916510", Offset = "0x914F10", VA = "0x180916510", Slot = "4")]
        get
        { // Reimplemented token=0x0600BDC8 nativeRVA=0x916510.
            // Evidence: evidence/skillmanager-recovery.json.
            return this.SearchDouble.Value;
        }
    }

    [Token(Token = "0x17001C77")]
    public float AttentionExamineValue
    {
        [Token(Token = "0x600BDC9")]
        [Address(RVA = "0x916530", Offset = "0x914F30", VA = "0x180916530", Slot = "5")]
        get
        { // Reimplemented token=0x0600BDC9 nativeRVA=0x916530.
            // Evidence: evidence/skillmanager-recovery.json.
            return this.AttentionExamine.Value;
        }
    }

    [Token(Token = "0x17001C78")]
    public float AttentionEliteLuckySearchValue
    {
        [Token(Token = "0x600BDCA")]
        [Address(RVA = "0x916550", Offset = "0x914F50", VA = "0x180916550", Slot = "6")]
        get
        { // Reimplemented token=0x0600BDCA nativeRVA=0x916550.
            // Evidence: evidence/skillmanager-recovery.json.
            return this.AttentionEliteLuckySearch.Value;
        }
    }

    [Token(Token = "0x17001C79")]
    public float AttentionLootSpeedValue
    {
        [Token(Token = "0x600BDCB")]
        [Address(RVA = "0x916570", Offset = "0x914F70", VA = "0x180916570", Slot = "7")]
        get
        { // Reimplemented token=0x0600BDCB nativeRVA=0x916570.
            // Evidence: evidence/skillmanager-recovery.json.
            return this.AttentionLootSpeed.Value;
        }
    }

    [Token(Token = "0x17001C7A")]
    public float SearchBuffSpeedValue
    {
        [Token(Token = "0x600BDCC")]
        [Address(RVA = "0x916590", Offset = "0x914F90", VA = "0x180916590", Slot = "8")]
        get
        { // Reimplemented token=0x0600BDCC nativeRVA=0x916590.
            // Evidence: evidence/skillmanager-recovery.json.
            return this.SearchBuffSpeed.Value;
        }
    }

    [Token(Token = "0x17001C7B")]
    public bool IsTroubleFixingExamineMalfElite
    {
        [Token(Token = "0x600BDCD")]
        [Address(RVA = "0x9165B0", Offset = "0x914FB0", VA = "0x1809165B0", Slot = "9")]
        get
        { // Reimplemented token=0x0600BDCD nativeRVA=0x9165B0.
            // Evidence: evidence/skillmanager-recovery.json.
            return this.TroubleFixingExamineMalfElite.Value;
        }
    }

    [Token(Token = "0x17001C7C")]
    public bool IsMagDrillsInstantCheck
    {
        [Token(Token = "0x600BDCE")]
        [Address(RVA = "0x9165D0", Offset = "0x914FD0", VA = "0x1809165D0", Slot = "10")]
        get
        { // Reimplemented token=0x0600BDCE nativeRVA=0x9165D0.
            // Evidence: evidence/skillmanager-recovery.json.
            return this.MagDrillsInstantCheck.Value;
        }
    }

    [Token(Token = "0x17001C7D")]
    public int MagDrillsLevel
    {
        [Token(Token = "0x600BDCF")]
        [Address(RVA = "0x9165F0", Offset = "0x914FF0", VA = "0x1809165F0", Slot = "11")]
        get
        { // Reimplemented token=0x0600BDCF nativeRVA=0x9165F0.
            // Evidence: evidence/skillmanager-recovery.json.
            return this.MagDrills.Level;
        }
    }

    [Token(Token = "0x17001C7E")]
    public float CarryingWeightRelativeModifier
    {
        [Token(Token = "0x600BDD6")]
        [Address(RVA = "0x91E350", Offset = "0x91CD50", VA = "0x18091E350")]
        get
        { // Reimplemented token=0x0600BDD6 nativeRVA=0x91E350.
            // Evidence: evidence/skillmanager-recovery.json.
            return 1f + this.StrengthBuffLiftWeightInc.Value;
        }
    }

    [Token(Token = "0x17001C7F")]
    public BonusController BonusController
    {
        [Token(Token = "0x600BDE6")]
        [Address(RVA = "0x923170", Offset = "0x921B70", VA = "0x180923170")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600BDE6 nativeRVA=0x923170.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BonusController__BackingField;
        }
        [Token(Token = "0x600BDE7")]
        [Address(RVA = "0x923180", Offset = "0x921B80", VA = "0x180923180")]
        [CompilerGenerated]
        private set
        { // Reimplemented token=0x0600BDE7 nativeRVA=0x923180.
            // Evidence: evidence/skillmanager-recovery.json.
            this.BonusController__BackingField = value;
        }
    }

    [Token(Token = "0x17001C80")]
    public PerkManager Perks
    {
        [Token(Token = "0x600BDE8")]
        [Address(RVA = "0x9231E0", Offset = "0x921BE0", VA = "0x1809231E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600BDE8 nativeRVA=0x9231E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Perks__BackingField;
        }
        [Token(Token = "0x600BDE9")]
        [Address(RVA = "0x9231F0", Offset = "0x921BF0", VA = "0x1809231F0")]
        [CompilerGenerated]
        private set
        { // Reimplemented token=0x0600BDE9 nativeRVA=0x9231F0.
            // Evidence: evidence/skillmanager-recovery.json.
            this.Perks__BackingField = value;
        }
    }

    [Token(Token = "0x17001C81")]
    public GlobalConfiguration.GlobalSkillsSettings Settings
    {
        [Token(Token = "0x600BDEA")]
        [Address(RVA = "0x923250", Offset = "0x921C50", VA = "0x180923250")]
        get
        {
            // Reimplemented token=0x0600BDEA nativeRVA=0x923250.
            // Evidence: evidence/skillmanager-recovery.json.
            return Singleton<GlobalConfiguration>.Instance.SkillsSettings;
        }
    }

    [Token(Token = "0x14000232")]
    public event Action<BaseSkill> OnSkillLevelChanged
    {
        [Token(Token = "0x600BDD7")]
        [Address(RVA = "0x91E380", Offset = "0x91CD80", VA = "0x18091E380")]
        [CompilerGenerated]
        add
        { // Reimplemented token=0x0600BDD7 nativeRVA=0x91E380.
            // Evidence: evidence/skillmanager-recovery.json.
            Action<BaseSkill> current = this.m_OnSkillLevelChanged;
            Action<BaseSkill> snapshot;
            do
            {
                snapshot = current;
                Action<BaseSkill> updated = (Action<BaseSkill>)Delegate.Combine(snapshot, value);
                current = Interlocked.CompareExchange(ref this.m_OnSkillLevelChanged, updated, snapshot);
            } while (!ReferenceEquals(current, snapshot));
        }
        [Token(Token = "0x600BDD8")]
        [Address(RVA = "0x91E4A0", Offset = "0x91CEA0", VA = "0x18091E4A0")]
        [CompilerGenerated]
        remove
        { // Reimplemented token=0x0600BDD8 nativeRVA=0x91E4A0.
            // Evidence: evidence/skillmanager-recovery.json.
            Action<BaseSkill> current = this.m_OnSkillLevelChanged;
            Action<BaseSkill> snapshot;
            do
            {
                snapshot = current;
                Action<BaseSkill> updated = (Action<BaseSkill>)Delegate.Remove(snapshot, value);
                current = Interlocked.CompareExchange(ref this.m_OnSkillLevelChanged, updated, snapshot);
            } while (!ReferenceEquals(current, snapshot));
        }
    }

    [Token(Token = "0x14000233")]
    public event Action<Mastering> WeaponMastered
    {
        [Token(Token = "0x600BDD9")]
        [Address(RVA = "0x91E5C0", Offset = "0x91CFC0", VA = "0x18091E5C0")]
        [CompilerGenerated]
        add
        { // Reimplemented token=0x0600BDD9 nativeRVA=0x91E5C0.
            // Evidence: evidence/skillmanager-recovery.json.
            Action<Mastering> current = this.m_WeaponMastered;
            Action<Mastering> snapshot;
            do
            {
                snapshot = current;
                Action<Mastering> updated = (Action<Mastering>)Delegate.Combine(snapshot, value);
                current = Interlocked.CompareExchange(ref this.m_WeaponMastered, updated, snapshot);
            } while (!ReferenceEquals(current, snapshot));
        }
        [Token(Token = "0x600BDDA")]
        [Address(RVA = "0x91E6E0", Offset = "0x91D0E0", VA = "0x18091E6E0")]
        [CompilerGenerated]
        remove
        { // Reimplemented token=0x0600BDDA nativeRVA=0x91E6E0.
            // Evidence: evidence/skillmanager-recovery.json.
            Action<Mastering> current = this.m_WeaponMastered;
            Action<Mastering> snapshot;
            do
            {
                snapshot = current;
                Action<Mastering> updated = (Action<Mastering>)Delegate.Remove(snapshot, value);
                current = Interlocked.CompareExchange(ref this.m_WeaponMastered, updated, snapshot);
            } while (!ReferenceEquals(current, snapshot));
        }
    }

    [Token(Token = "0x14000234")]
    public event Action<BaseSkill> OnSkillExperienceChanged
    {
        [Token(Token = "0x600BDDB")]
        [Address(RVA = "0x91E800", Offset = "0x91D200", VA = "0x18091E800")]
        [CompilerGenerated]
        add
        { // Reimplemented token=0x0600BDDB nativeRVA=0x91E800.
            // Evidence: evidence/skillmanager-recovery.json.
            Action<BaseSkill> current = this.m_OnSkillExperienceChanged;
            Action<BaseSkill> snapshot;
            do
            {
                snapshot = current;
                Action<BaseSkill> updated = (Action<BaseSkill>)Delegate.Combine(snapshot, value);
                current = Interlocked.CompareExchange(ref this.m_OnSkillExperienceChanged, updated, snapshot);
            } while (!ReferenceEquals(current, snapshot));
        }
        [Token(Token = "0x600BDDC")]
        [Address(RVA = "0x91E920", Offset = "0x91D320", VA = "0x18091E920")]
        [CompilerGenerated]
        remove
        { // Reimplemented token=0x0600BDDC nativeRVA=0x91E920.
            // Evidence: evidence/skillmanager-recovery.json.
            Action<BaseSkill> current = this.m_OnSkillExperienceChanged;
            Action<BaseSkill> snapshot;
            do
            {
                snapshot = current;
                Action<BaseSkill> updated = (Action<BaseSkill>)Delegate.Remove(snapshot, value);
                current = Interlocked.CompareExchange(ref this.m_OnSkillExperienceChanged, updated, snapshot);
            } while (!ReferenceEquals(current, snapshot));
        }
    }

    [Token(Token = "0x14000235")]
    public event Action<Mastering> OnMasteringExperienceChanged
    {
        [Token(Token = "0x600BDDD")]
        [Address(RVA = "0x91EA40", Offset = "0x91D440", VA = "0x18091EA40")]
        [CompilerGenerated]
        add
        { // Reimplemented token=0x0600BDDD nativeRVA=0x91EA40.
            // Evidence: evidence/skillmanager-recovery.json.
            Action<Mastering> current = this.m_OnMasteringExperienceChanged;
            Action<Mastering> snapshot;
            do
            {
                snapshot = current;
                Action<Mastering> updated = (Action<Mastering>)Delegate.Combine(snapshot, value);
                current = Interlocked.CompareExchange(ref this.m_OnMasteringExperienceChanged, updated, snapshot);
            } while (!ReferenceEquals(current, snapshot));
        }
        [Token(Token = "0x600BDDE")]
        [Address(RVA = "0x91EB60", Offset = "0x91D560", VA = "0x18091EB60")]
        [CompilerGenerated]
        remove
        { // Reimplemented token=0x0600BDDE nativeRVA=0x91EB60.
            // Evidence: evidence/skillmanager-recovery.json.
            Action<Mastering> current = this.m_OnMasteringExperienceChanged;
            Action<Mastering> snapshot;
            do
            {
                snapshot = current;
                Action<Mastering> updated = (Action<Mastering>)Delegate.Remove(snapshot, value);
                current = Interlocked.CompareExchange(ref this.m_OnMasteringExperienceChanged, updated, snapshot);
            } while (!ReferenceEquals(current, snapshot));
        }
    }

    [Token(Token = "0x14000236")]
    public event Action<Mastering> NewWeaponMastered
    {
        [Token(Token = "0x600BDDF")]
        [Address(RVA = "0x91EC80", Offset = "0x91D680", VA = "0x18091EC80")]
        [CompilerGenerated]
        add
        { // Reimplemented token=0x0600BDDF nativeRVA=0x91EC80.
            // Evidence: evidence/skillmanager-recovery.json.
            Action<Mastering> current = this.m_NewWeaponMastered;
            Action<Mastering> snapshot;
            do
            {
                snapshot = current;
                Action<Mastering> updated = (Action<Mastering>)Delegate.Combine(snapshot, value);
                current = Interlocked.CompareExchange(ref this.m_NewWeaponMastered, updated, snapshot);
            } while (!ReferenceEquals(current, snapshot));
        }
        [Token(Token = "0x600BDE0")]
        [Address(RVA = "0x91EDA0", Offset = "0x91D7A0", VA = "0x18091EDA0")]
        [CompilerGenerated]
        remove
        { // Reimplemented token=0x0600BDE0 nativeRVA=0x91EDA0.
            // Evidence: evidence/skillmanager-recovery.json.
            Action<Mastering> current = this.m_NewWeaponMastered;
            Action<Mastering> snapshot;
            do
            {
                snapshot = current;
                Action<Mastering> updated = (Action<Mastering>)Delegate.Remove(snapshot, value);
                current = Interlocked.CompareExchange(ref this.m_NewWeaponMastered, updated, snapshot);
            } while (!ReferenceEquals(current, snapshot));
        }
    }

    [Token(Token = "0x600BDC2")]
    [Address(RVA = "0x9136B0", Offset = "0x9120B0", VA = "0x1809136B0")]
    public WeaponBuffsInfo GetWeaponInfo(Item weapon)
    {
        // Reimplemented token=0x0600BDC2 nativeRVA=0x9136B0.
        // Evidence: evidence/skillmanager-completion.json.
        Type weaponType = this.GetBuffsWeaponType(weapon.GetType());
        float recoilControl = this.RecoilControlImprove.Value;
        float reload = 0f;
        float swap = 0f;
        float recoil = 0f;
        float ergonomics = 0f;
        bool maxed = false;
        float doubleActionRecoil = 0f;
        float mountingErgonomics = 0f;
        float bipodErgonomics = 0f;

        if (!this.WeaponBuffs.ContainsKey(weaponType))
        {
            Debug.Log(weaponType + "<color=yellow> has no buffs</color>");
        }
        else
        {
            Dictionary<EBuffId, FloatBuff> buffs = this.WeaponBuffs[weaponType];
            reload = buffs[EBuffId.WeaponReloadBuff].Value + this.BotReloadSpeed.Value;
            swap = buffs[EBuffId.WeaponSwapBuff].Value;
            recoil = buffs[EBuffId.WeaponRecoilBuff].Value;
            ergonomics = buffs[EBuffId.WeaponErgonomicsBuff].Value;
            maxed = buffs[EBuffId.WeaponDoubleMastering].Value > 1f;
            doubleActionRecoil = buffs[EBuffId.WeaponDoubleActionRecoilReduceBuff].Value;
            mountingErgonomics = buffs[EBuffId.MountingErgonomicsGainPerLevel].Value;
            bipodErgonomics = buffs[EBuffId.BipodErgonomicsGainPerLevel].Value;
        }

        bool drawElite = this.WeaponBoolenBuffs.ContainsKey(weaponType) && this.WeaponBoolenBuffs[weaponType][EBuffId.DrawElite].Value;
        int masteringLevel = this.GetMastering(weapon.Template.StringId)?.Level ?? 0;
        return new WeaponBuffsInfo
        {
            DeltaErgonomics = ergonomics,
            ReloadSpeed = 1f + reload,
            RecoilSupression = new Vector2(recoil, recoilControl),
            SwapSpeed = 1f + swap,
            FixSpeed = 1f + this.TroubleFixing.Value,
            Maxed = maxed,
            AimMovementSpeed = masteringLevel * 0.05f,
            AimSpeed = this.DrawSpeed.Value,
            StiffDraw = drawElite | this.DrawElite.Value,
            DoubleActionRecoilReduce = doubleActionRecoil,
            MountingBonusErgo = mountingErgonomics,
            BipodBonusErgo = bipodErgonomics,
        };
    }

    [Token(Token = "0x600BDC3")]
    [Address(RVA = "0x913D40", Offset = "0x912740", VA = "0x180913D40")]
    private Type GetBuffsWeaponType(Type weaponType)
    {
        // Reimplemented token=0x0600BDC3 nativeRVA=0x913D40.
        // Evidence: evidence/skillmanager-recovery.json.
        for (Type type = weaponType; type != null; type = type.BaseType)
        {
            if (this.WeaponBuffs.ContainsKey(type))
            {
                return type;
            }
        }
        return weaponType;
    }

    [Token(Token = "0x600BDC4")]
    [Address(RVA = "0x913E10", Offset = "0x912810", VA = "0x180913E10")]
    public GrenadeBuffsInfo GetGrenadeInfo(Item grenade, bool isAI)
    {
        // Reimplemented token=0x0600BDC4 nativeRVA=0x913E10.
        // Evidence: evidence/skillmanager-completion.json.
        // The type lookup runs even though the animator speed only uses the throwing skill.
        Type grenadeType = grenade.GetType();
        if (typeof(Grenade).IsAssignableFrom(grenadeType))
        {
            grenadeType = typeof(Grenade);
        }

        object speedBuff = this.Throwing.Buffs[3].ValueObj;
        float maxSpeed = this.Settings.Throwing.MaxThrowSpeed;
        float bonus = Mathf.Min(Mathf.Min((float)speedBuff, maxSpeed), 2f);
        return new GrenadeBuffsInfo { GrenadeAnimatorSpeed = isAI ? 1f + bonus : 1f };
    }

    [Token(Token = "0x600BDC5")]
    [Address(RVA = "0x914020", Offset = "0x912A20", VA = "0x180914020")]
    public Buff[] GetWeaponBuffs(Type ofType)
    {
        // Reimplemented token=0x0600BDC5 nativeRVA=0x914020.
        // Evidence: evidence/skillmanager-completion.json.
        FloatBuff reload = new FloatBuff { Id = EBuffId.WeaponReloadBuff }.PerLevel(0.004f);
        FloatBuff swap = new FloatBuff { Id = EBuffId.WeaponSwapBuff }.PerLevel(0.008f);
        FloatBuff recoil = new FloatBuff { Id = EBuffId.WeaponRecoilBuff }.PerLevel(this.Settings.WeaponSkillRecoilBonusPerLevel);
        FloatBuff ergonomics = new FloatBuff { Id = EBuffId.WeaponErgonomicsBuff }.PerLevel(0.002f);
        FloatBuff doubleActionRecoil = new FloatBuff { Id = EBuffId.WeaponDoubleActionRecoilReduceBuff, HidenForPlayers = true }.PerLevel(
            0.01f
        );
        FloatBuff doubleMastering = new FloatBuff { Id = EBuffId.WeaponDoubleMastering, BuffType = EBuffType.Elite }
            .Custom(_003C_003Ec._003C_003E9__73_0 ??= _003C_003Ec._003C_003E9._003CGetWeaponBuffs_003Eb__73_0)
            .Elite(2f)
            .Default(1f);
        var drawElite = new BooleanBuff { Id = EBuffId.DrawElite, BuffType = EBuffType.Elite };
        FloatBuff mounting = new FloatBuff { Id = EBuffId.MountingErgonomicsGainPerLevel, HidenForPlayers = true }.PerLevel(
            this.Settings.MountingErgonomicsBonusPerLevel
        );
        FloatBuff bipod = new FloatBuff { Id = EBuffId.BipodErgonomicsGainPerLevel, HidenForPlayers = true }.PerLevel(
            this.Settings.BipodErgonomicsBonusPerLevel
        );

        this.WeaponBoolenBuffs.Add(ofType, new Dictionary<EBuffId, BooleanBuff> { { EBuffId.DrawElite, drawElite } });
        this.WeaponBuffs.Add(
            ofType,
            new Dictionary<EBuffId, FloatBuff>
            {
                { EBuffId.WeaponReloadBuff, reload },
                { EBuffId.WeaponSwapBuff, swap },
                { EBuffId.WeaponRecoilBuff, recoil },
                { EBuffId.WeaponErgonomicsBuff, ergonomics },
                { EBuffId.WeaponDoubleMastering, doubleMastering },
                { EBuffId.WeaponDoubleActionRecoilReduceBuff, doubleActionRecoil },
                { EBuffId.MountingErgonomicsGainPerLevel, mounting },
                { EBuffId.BipodErgonomicsGainPerLevel, bipod },
            }
        );
        return new Buff[] { reload, swap, recoil, doubleMastering, doubleActionRecoil, ergonomics, drawElite, mounting, bipod };
    }

    [Token(Token = "0x600BDC6")]
    [Address(RVA = "0x9149B0", Offset = "0x9133B0", VA = "0x1809149B0")]
    public float GetBuffedGrenadeExpense(float raw)
    {
        // Reimplemented token=0x0600BDC6 nativeRVA=0x9149B0.
        // Evidence: evidence/skillmanager-recovery.json.
        if (this.ThrowingEliteBuff.Value)
        {
            return 0f;
        }
        return raw - raw * this.ThrowingEnergyExpenses.Value;
    }

    [Token(Token = "0x600BDC7")]
    [Address(RVA = "0x914A00", Offset = "0x913400", VA = "0x180914A00")]
    private void CreateCombat()
    {
        // Reimplemented token=0x0600BDC7 nativeRVA=0x914A00.
        // Evidence: evidence/skillmanager-completion.json.
        float[][] factors =
        {
            this.Settings.Pistol.ArrayValues(),
            this.Settings.Shotgun.ArrayValues(),
            this.Settings.Assault.ArrayValues(),
            this.Settings.Sniper.ArrayValues(),
            this.Settings.DMR.ArrayValues(),
            this.Settings.Revolver.ArrayValues(),
        };

        this.Pistol = new WeaponSkill(this, ESkillId.Pistol, typeof(InventoryLogic.Pistol), factors[0]);
        this.Revolver = new WeaponSkill(this, ESkillId.Revolver, typeof(InventoryLogic.Revolver), factors[5]);
        this.SMG = new WeaponSkill(this, ESkillId.SMG, typeof(Smg), factors[2]);
        this.Assault = new WeaponSkill(this, ESkillId.Assault, typeof(BaseAssault), factors[2]);
        this.Shotgun = new WeaponSkill(this, ESkillId.Shotgun, typeof(InventoryLogic.Shotgun), factors[1]);
        this.Sniper = new WeaponSkill(this, ESkillId.Sniper, typeof(SniperRifle), factors[3]);
        this.LMG = new WeaponSkill(this, ESkillId.LMG, typeof(MachineGun), factors[2]);
        // The native type arguments for HMG and AttachedLauncher are System.Int32 and System.Single.
        this.HMG = new WeaponSkill(this, ESkillId.HMG, typeof(int), factors[2]);
        this.Launcher = new WeaponSkill(this, ESkillId.Launcher, typeof(InventoryLogic.Launcher), factors[0]);
        this.AttachedLauncher = new WeaponSkill(this, ESkillId.AttachedLauncher, typeof(float), factors[0]);
        this.Melee = new WeaponSkill(this, ESkillId.Melee, typeof(Knife), factors[0]);
        this.DMR = new WeaponSkill(this, ESkillId.DMR, typeof(MarksmanRifle), factors[4]);

        this.Throwing = new Skill(
            this,
            ESkillId.Throwing,
            ESkillClass.Combat,
            new[] { this.ThrowAction.Factor(this.Settings.Throwing.ThrowAction) },
            new Buff[]
            {
                this.ThrowingStrengthBuff.PerLevel(0.005f),
                this.ThrowingEnergyExpenses.PerLevel(0.01f),
                this.ThrowingEliteBuff,
                this.ThrowingSpeedBuff.PerLevel(this.Settings.Throwing.AdditiveThrowSpeedPerLevel),
            }
        );
        this.RecoilControl = new Skill(
            this,
            ESkillId.RecoilControl,
            ESkillClass.Combat,
            Array.Empty<SkillAction>(),
            new Buff[] { this.RecoilControlImprove.PerLevel(this.Settings.RecoilControl.RecoilBonusPerLevel) }
        );
        this.AimDrills = new Skill(
            this,
            ESkillId.AimDrills,
            ESkillClass.Combat,
            new[] { this.WeaponShotAction.Where(this._003CCreateCombat_003Eb__110_0).Factor(this.Settings.AimDrills.WeaponShotAction) },
            new Buff[] { this.DrawSpeed.Max(0.5f), this.DrawElite, this.DrawTremor, this.AimingVolumeReduction.Max(0.5f) }
        );
        this.TroubleShooting = new Skill(
            this,
            ESkillId.TroubleShooting,
            ESkillClass.Combat,
            new[] { this.WeaponFixAction.Factor(this.Settings.TroubleShooting.SkillPointsPerMalfFix) },
            new Buff[]
            {
                this.TroubleFixing.PerLevel(this.Settings.TroubleShooting.MalfRepairSpeedBonusPerLevel),
                this.TroubleFixingExamineMalfElite,
                this.TroubleFixingDurElite,
                this.TroubleFixingMagElite,
                this.TroubleFixingAmmoElite,
            }
        );
    }

    [Token(Token = "0x600BDD0")]
    [Address(RVA = "0x916640", Offset = "0x915040", VA = "0x180916640")]
    private void CreateMental()
    {
        // Reimplemented token=0x0600BDD0 nativeRVA=0x916640.
        // Evidence: evidence/skillmanager-completion.json.
        this.Perception = new Skill(
            this,
            ESkillId.Perception,
            ESkillClass.Mental,
            new SkillAction[] { this.OnlineAction.Factor(2.5f), this.UniqueLoot.Factor(0.334f) },
            new Buff[] { this.PerceptionLootDot.PerLevel(0.02f), this.PerceptionEliteNoIdea }
        );

        var intellectActions = new List<SkillAction>
        {
            this.ExamineAction.Factor(this.Settings.Intellect.ExamineAction),
            this
                .SkillProgress.Where(_003C_003Ec._003C_003E9__133_5 ??= _003C_003Ec._003C_003E9._003CCreateMental_003Eb__133_5)
                .Factor(this.Settings.Intellect.SkillProgress),
            this.RepairAction.Factor(this.Settings.Intellect.RepairAction),
        };
        GlobalConfiguration.Crafting crafting = this.Settings.Crafting;
        if (crafting.CraftingPointsToIntelligence > 0f)
        {
            SkillAction craftingProgress = this
                .SkillProgress.Where(_003C_003Ec._003C_003E9__133_6 ??= _003C_003Ec._003C_003E9._003CCreateMental_003Eb__133_6)
                .Factor(1f / crafting.CraftingPointsToIntelligence);
            craftingProgress.SimpleCalculation = true;
            intellectActions.Add(craftingProgress);
        }
        this.Intellect = new Skill(
            this,
            ESkillId.Intellect,
            ESkillClass.Mental,
            intellectActions.ToArray(),
            new Buff[]
            {
                this.IntellectEliteAmmoCounter,
                this.IntellectEliteContainerScope,
                this.IntellectEliteNaturalLearner,
                this.IntellectLearningSpeed.PerLevel(0.02f),
                this.IntellectWeaponMaintance.PerLevel(0.02f),
                this.IntellectRepairPointsCostReduction.PerLevel(this.Settings.Intellect.RepairPointsCostReduction),
            }
        );

        this.Attention = new Skill(
            this,
            ESkillId.Attention,
            ESkillClass.Mental,
            new SkillAction[]
            {
                this.ExamineWithInstruction.Factor(this.Settings.Attention.ExamineWithInstruction),
                this
                    .FindAction.Where(_003C_003Ec._003C_003E9__133_0 ??= _003C_003Ec._003C_003E9._003CCreateMental_003Eb__133_0)
                    .Factor(this.Settings.Attention.FindActionTrue),
                this
                    .FindAction.Where(_003C_003Ec._003C_003E9__133_1 ??= _003C_003Ec._003C_003E9._003CCreateMental_003Eb__133_1)
                    .Factor(this.Settings.Attention.FindActionFalse),
            },
            new Buff[]
            {
                this.AttentionEliteExtraLootExp,
                this.AttentionEliteLuckySearch.Elite(0.5f).PerLevel(0f),
                this.AttentionLootSpeed.PerLevel(0.02f),
                this.AttentionExamine.PerLevel(0.02f),
            }
        );

        this.Charisma = new Skill(
            this,
            ESkillId.Charisma,
            ESkillClass.Mental,
            new SkillAction[]
            {
                this
                    .SkillProgress.Where(_003C_003Ec._003C_003E9__133_2 ??= _003C_003Ec._003C_003E9._003CCreateMental_003Eb__133_2)
                    .Factor(this.Settings.Charisma.SkillProgressInt),
                this
                    .SkillProgress.Where(_003C_003Ec._003C_003E9__133_3 ??= _003C_003Ec._003C_003E9._003CCreateMental_003Eb__133_3)
                    .Factor(this.Settings.Charisma.SkillProgressAtn),
                this
                    .SkillProgress.Where(_003C_003Ec._003C_003E9__133_4 ??= _003C_003Ec._003C_003E9._003CCreateMental_003Eb__133_4)
                    .Factor(this.Settings.Charisma.SkillProgressPer),
            },
            new Buff[]
            {
                this.CharismaDailyQuestsRerollDiscount.PerLevel(
                    this.Settings.Charisma.BonusSettings.LevelBonusSettings.RepeatableQuestChangeDiscount
                ),
                this.CharismaHealingDiscount.PerLevel(this.Settings.Charisma.BonusSettings.LevelBonusSettings.HealthRestoreDiscount),
                this.CharismaInsuranceDiscount.PerLevel(this.Settings.Charisma.BonusSettings.LevelBonusSettings.InsuranceDiscount),
                this.CharismaExfiltrationDiscount.PerLevel(this.Settings.Charisma.BonusSettings.LevelBonusSettings.PaidExitDiscount),
                this.CharismaEliteScavCaseDiscount.Elite(this.Settings.Charisma.BonusSettings.EliteBonusSettings.ScavCaseDiscount),
                this.CharismaEliteFenceRepPenaltyReduction.Elite(
                    this.Settings.Charisma.BonusSettings.EliteBonusSettings.FenceStandingLossDiscount
                ),
                this.CharismaEliteAdditionalDailyQuests.Elite(
                    this.Settings.Charisma.BonusSettings.EliteBonusSettings.RepeatableQuestExtraCount
                ),
            }
        );
    }

    [Token(Token = "0x600BDD1")]
    [Address(RVA = "0x9182E0", Offset = "0x916CE0", VA = "0x1809182E0")]
    private void CreatePhysical()
    {
        // Reimplemented token=0x0600BDD1 nativeRVA=0x9182E0.
        // Evidence: evidence/skillmanager-completion.json.
        var display = new _003C_003Ec__DisplayClass140_0 { _003C_003E4__this = this };
        this.Endurance = new Skill(
            this,
            ESkillId.Endurance,
            ESkillClass.Physical,
            new SkillAction[]
            {
                this.SprintAction.Factor(display._003CCreatePhysical_003Eb__0),
                this.MovementAction.Factor(display._003CCreatePhysical_003Eb__1),
            },
            new Buff[]
            {
                this.EnduranceBuffEnduranceInc.Max(0.5f).Elite(0.7f),
                this.EnduranceHands.PerLevel(0f).Elite(0.5f),
                this.EnduranceBuffJumpCostRed.Max(0.3f),
                this.EnduranceBuffBreathTimeInc.Max(1f),
                this.EnduranceBuffRestoration.Max(0.5f).Elite(0.75f),
                this.EnduranceBreathElite.PerLevel(0f).Elite(1f),
            }
        );

        this.Strength = new Skill(
            this,
            ESkillId.Strength,
            ESkillClass.Physical,
            new SkillAction[]
            {
                this.SprintAction.Factor(display._003CCreatePhysical_003Eb__2),
                this.MovementAction.Factor(display._003CCreatePhysical_003Eb__3),
                this.PushUp.Factor(display._003CCreatePhysical_003Eb__4),
                this.FistfightAction.Factor(0.2f),
                this.ThrowAction.Factor(0.2f),
            },
            new Buff[]
            {
                this.StrengthBuffJumpHeightInc.Max(0.2f),
                this.StrengthBuffLiftWeightInc.Max(0.3f),
                this.StrengthBuffMeleePowerInc.Max(0.3f),
                this.StrengthBuffSprintSpeedInc.Max(0.2f),
                this.StrengthBuffThrowDistanceInc.Max(0.2f),
                this.StrengthBuffAimFatigue.Max(0.2f),
                this.StrengthBuffElite,
                this.StrengthBuffMeleeCrits.PerLevel(0f).Elite(0.5f),
            }
        );

        this.Vitality = new Skill(
            this,
            ESkillId.Vitality,
            ESkillClass.Physical,
            new SkillAction[]
            {
                this.DamageTakenAction.Factor(this.Settings.Vitality.DamageTakenAction),
                this
                    .HealthNegativeEffect.Where(_003C_003Ec._003C_003E9__140_5 ??= _003C_003Ec._003C_003E9._003CCreatePhysical_003Eb__140_5)
                    .Factor(this.Settings.Vitality.HealthNegativeEffect),
            },
            new Buff[]
            {
                this.VitalityBuffBleedChanceRed.PerLevel(0.012f),
                this.VitalityBuffSurviobilityInc.PerLevel(0.004f),
                this.VitalityBuffRegeneration,
                this.VitalityBuffBleedStop,
            }
        );

        display.skillsRelatedToHealth = new[] { ESkillId.Strength, ESkillId.Endurance, ESkillId.Vitality };
        this.Health = new Skill(
            this,
            ESkillId.Health,
            ESkillClass.Physical,
            new SkillAction[] { this.SkillProgress.Where(display._003CCreatePhysical_003Eb__6).Factor(this.Settings.Health.SkillProgress) },
            new Buff[]
            {
                this.HealthBreakChanceRed.PerLevel(0.012f),
                this.HealthEnergy.PerLevel(0.006f),
                this.HealthHydration.PerLevel(0.006f),
                this.HealthEliteAbsorbDamage,
            }
        );

        SkillAction hydration = this.HydrationChanged.Where(
            _003C_003Ec._003C_003E9__140_7 ??= _003C_003Ec._003C_003E9._003CCreatePhysical_003Eb__140_7
        );
        SkillAction energy = this.EnergyChanged.Where(
            _003C_003Ec._003C_003E9__140_8 ??= _003C_003Ec._003C_003E9._003CCreatePhysical_003Eb__140_8
        );
        this.Metabolism = new Skill(
            this,
            ESkillId.Metabolism,
            ESkillClass.Physical,
            new SkillAction[]
            {
                hydration.Factor(this.Settings.Metabolism.HydrationRecoveryRate),
                energy.Factor(this.Settings.Metabolism.EnergyRecoveryRate),
            },
            new Buff[]
            {
                this.MetabolismEliteBuffNoDyhydration,
                this.MetabolismRatioPlus.PerLevel(0.01f),
                this.MetabolismMiscDebuffTime.PerLevel(0.01f),
            }
        );

        this.StressResistance = new Skill(
            this,
            ESkillId.StressResistance,
            ESkillClass.Physical,
            new SkillAction[]
            {
                this
                    .HealthNegativeEffect.Where(_003C_003Ec._003C_003E9__140_9 ??= _003C_003Ec._003C_003E9._003CCreatePhysical_003Eb__140_9)
                    .Factor(this.Settings.StressResistance.HealthNegativeEffect),
                this.LowHPDuration.Factor(this.Settings.StressResistance.LowHPDuration),
            },
            new Buff[] { this.StressPain.PerLevel(0.01f), this.StressTremor.PerLevel(0.012f), this.StressBerserk }
        );

        this.Immunity = new Skill(
            this,
            ESkillId.Immunity,
            ESkillClass.Physical,
            new SkillAction[]
            {
                this
                    .HealthNegativeEffect.Where(
                        _003C_003Ec._003C_003E9__140_10 ??= _003C_003Ec._003C_003E9._003CCreatePhysical_003Eb__140_10
                    )
                    .Factor(this.Settings.Immunity.HealthNegativeEffect),
                this.StimulatorNegativeBuff.Factor(this.Settings.Immunity.StimulatorNegativeBuff),
            },
            new Buff[]
            {
                this.ImmunityMiscEffects.PerLevel(0.01f),
                this.ImmunityPoisonBuff.PerLevel(0.01f),
                this.ImmunityPainKiller.PerLevel(0.006f),
                this.ImmunityAvoidPoisonChance.Default(0f).Elite(0.9f),
                this.ImmunityAvoidMiscEffectsChance.Default(0f).Elite(0.9f),
            }
        );
    }

    [Token(Token = "0x600BDD2")]
    [Address(RVA = "0x91A670", Offset = "0x919070", VA = "0x18091A670")]
    private void CreatePractical()
    {
        // Reimplemented token=0x0600BDD2 nativeRVA=0x91A670.
        // Evidence: evidence/skillmanager-completion.json.
        SkillAction craftTimer = this.HideoutCraftTimerAction.Factor(this._003CCreatePractical_003Eb__188_0);
        GlobalConfiguration.Crafting crafting = this.Settings.Crafting;
        this.Crafting = new ClientAuthorizedSkill(
            this,
            ESkillId.Crafting,
            ESkillClass.Practical,
            new SkillAction[]
            {
                craftTimer,
                this.UniqueCrafting.Factor(crafting.PointsPerUniqueCraftCycle / crafting.UniqueCraftsPerCycle),
            },
            new Buff[]
            {
                this.SingleCraftTimeReduce.PerLevel(this.Settings.Crafting.CraftTimeReductionPerLevel / 100f),
                this.ContinueCraftTimeReduce.PerLevel(this.Settings.Crafting.ProductionTimeReductionPerLevel / 100f),
                this.EliteCrafting,
            }
        );

        var hideoutActions = new List<SkillAction>
        {
            this.HideoutCompleteCraftAction.Factor(this.Settings.HideoutManagement.SkillPointsPerCraft),
            this.HideoutZoneUpgradeAction.Factor(this.Settings.HideoutManagement.SkillPointsPerAreaUpgrade),
        };
        foreach (var (area, pointsRate) in this.Settings.HideoutManagement.SkillPointsRate)
        {
            var display = new _003C_003Ec__DisplayClass188_0 { _003C_003E4__this = this, pointsRate = pointsRate };
            var consumption = new SkillDependency<(float, bool)>();
            // Factor subscribes a derived action. Both collections retain the original dependency.
            consumption.Factor(display._003CCreatePractical_003Eb__7);
            this.ConsumptionActions.Add(area, consumption);
            hideoutActions.Add(consumption);
        }
        this.HideoutManagement = new ClientAuthorizedSkill(
            this,
            ESkillId.HideoutManagement,
            ESkillClass.Practical,
            hideoutActions.ToArray(),
            new Buff[]
            {
                this.HideoutExtraSlots,
                this.ZoneBonusBoost.PerLevel((float)this.Settings.HideoutManagement.SkillBoostPercent),
                this.HideoutResourceConsumption.PerLevel(this.Settings.HideoutManagement.ConsumptionReductionPerLevel / 100f),
            }
        );

        this.CovertMovement = new Skill(
            this,
            ESkillId.CovertMovement,
            ESkillClass.Practical,
            new SkillAction[] { this.MovementAction.Factor(this._003CCreatePractical_003Eb__188_1) },
            new Buff[]
            {
                this.CovertMovementSoftSurfaceReduction.PerLevel(0.012f),
                this.CovertMovementHardSurfaceReduction.PerLevel(0.006f).Elite(0.6f),
                this.CovertMovementElite,
                this.CovertMovementSpeed.Custom(
                    _003C_003Ec._003C_003E9__188_2 ??= _003C_003Ec._003C_003E9._003CCreatePractical_003Eb__188_2
                ),
                this.CovertMovementEquipment.PerLevel(0.012f),
            }
        );

        this.Surgery = new Skill(
            this,
            ESkillId.Surgery,
            ESkillClass.Practical,
            new SkillAction[]
            {
                this.SurgeryAction.Factor(this.Settings.Surgery.SurgeryAction),
                this
                    .SkillProgress.Where(_003C_003Ec._003C_003E9__188_3 ??= _003C_003Ec._003C_003E9._003CCreatePractical_003Eb__188_3)
                    .Factor(this.Settings.Surgery.SkillProgress),
            },
            new Buff[] { this.SurgerySpeed.Max(0.2f).Elite(0.4f), this.SurgeryReducePenalty.PerLevel(0.01f).Elite(1f) }
        );

        this.Search = new Skill(
            this,
            ESkillId.Search,
            ESkillClass.Practical,
            new SkillAction[]
            {
                this.SearchAction.Factor(this.Settings.Search.SearchAction),
                this
                    .FindAction.Where(_003C_003Ec._003C_003E9__188_4 ??= _003C_003Ec._003C_003E9._003CCreatePractical_003Eb__188_4)
                    .Factor(this.Settings.Search.FindAction),
            },
            new Buff[] { this.SearchDouble, this.SearchBuffSpeed.PerLevel(0.01f) }
        );

        this.Sniping = new Skill(
            this,
            ESkillId.Sniping,
            ESkillClass.Practical,
            new SkillAction[]
            {
                this
                    .KillAction.Where(_003C_003Ec._003C_003E9__188_5 ??= _003C_003Ec._003C_003E9._003CCreatePractical_003Eb__188_5)
                    .Factor(1f),
            },
            Array.Empty<Buff>()
        );
        this.ProneMovement = new Skill(
            this,
            ESkillId.ProneMovement,
            ESkillClass.Practical,
            Array.Empty<SkillAction>(),
            Array.Empty<Buff>()
        );

        this.LightVests = new Skill(
            this,
            ESkillId.LightVests,
            ESkillClass.Practical,
            new SkillAction[] { this.LightArmorDamageTakenAction.Factor(0.05f) },
            new Buff[]
            {
                this.LightVestMoveSpeedPenaltyReduction.PerLevel(this.Settings.LightVests.MoveSpeedPenaltyReductionLVestsReducePerLevel),
                this.LightVestMeleeWeaponDamageReduction.PerLevel(this.Settings.LightVests.MeleeDamageLVestsReducePerLevel),
                this.LightVestRepairDegradationReduction.PerLevel(this.Settings.LightVests.WearAmountRepairLVestsReducePerLevel),
                this.LightVestBleedingProtection,
                this.LightVestDeteriorationChanceOnRepairReduce,
            }
        );
        this.HeavyVests = new Skill(
            this,
            ESkillId.HeavyVests,
            ESkillClass.Practical,
            new SkillAction[] { this.HeavyArmorDamageTakenAction.Factor(0.025f) },
            new Buff[]
            {
                this.HeavyVestMoveSpeedPenaltyReduction.PerLevel(this.Settings.HeavyVests.MoveSpeedPenaltyReductionHVestsReducePerLevel),
                this.HeavyVestBluntThroughputDamageReduction.PerLevel(this.Settings.HeavyVests.BluntThroughputDamageHVestsReducePerLevel),
                this.HeavyVestRepairDegradationReduction.PerLevel(this.Settings.HeavyVests.WearAmountRepairHVestsReducePerLevel),
                this.HeavyVestNoBodyDamageDeflectChance,
                this.HeavyVestDeteriorationChanceOnRepairReduce,
            }
        );

        this.WeaponModding = new Skill(
            this,
            ESkillId.WeaponModding,
            ESkillClass.Practical,
            Array.Empty<SkillAction>(),
            Array.Empty<Buff>()
        );
        this.AdvancedModding = new Skill(
            this,
            ESkillId.AdvancedModding,
            ESkillClass.Practical,
            Array.Empty<SkillAction>(),
            Array.Empty<Buff>()
        );
        this.Lockpicking = new Skill(this, ESkillId.Lockpicking, ESkillClass.Practical, Array.Empty<SkillAction>(), Array.Empty<Buff>());
        this.WeaponTreatment = new ClientAuthorizedSkill(
            this,
            ESkillId.WeaponTreatment,
            ESkillClass.Practical,
            new SkillAction[] { this.WeaponRepairedAction.Factor(this.Settings.WeaponTreatment.SkillPointsPerRepair) },
            new Buff[]
            {
                this.WeaponDurabilityLosOnShotReduce.PerLevel(this.Settings.WeaponTreatment.DurabilityLossReducePerLevel),
                this.WearAmountRepairGunsReducePerLevel.PerLevel(this.Settings.WeaponTreatment.WearAmountRepairGunsReducePerLevel),
                this.WearChanceRepairGunsReduceEliteLevel,
            }
        );

        this.MagDrills = new Skill(
            this,
            ESkillId.MagDrills,
            ESkillClass.Practical,
            new SkillAction[]
            {
                this.RaidLoadedAmmoAction.Factor(this.Settings.MagDrills.RaidLoadedAmmoAction),
                this.RaidUnloadedAmmoAction.Factor(this.Settings.MagDrills.RaidUnloadedAmmoAction),
                this.MagazineCheckAction.Factor(this.Settings.MagDrills.MagazineCheckAction),
            },
            new Buff[]
            {
                this.MagDrillsLoadSpeed.PerLevel(0.6f),
                this.MagDrillsUnloadSpeed.PerLevel(0.6f),
                this.MagDrillsInventoryCheckSpeed.PerLevel(0.8f),
                this.MagDrillsInventoryCheckAccuracy.Custom(
                    _003C_003Ec._003C_003E9__188_6 ??= _003C_003Ec._003C_003E9._003CCreatePractical_003Eb__188_6
                ),
                this.MagDrillsInstantCheck,
                this.MagDrillsLoadProgression,
            }
        );
        this.Freetrading = new Skill(this, ESkillId.Freetrading, ESkillClass.Practical, Array.Empty<SkillAction>(), Array.Empty<Buff>());
        this.Barter = new Skill(this, ESkillId.Barter, ESkillClass.Practical, Array.Empty<SkillAction>(), Array.Empty<Buff>());
    }

    [Token(Token = "0x600BDD3")]
    [Address(RVA = "0x91D220", Offset = "0x91BC20", VA = "0x18091D220")]
    private Skill[] GetBearSpecial()
    {
        // Reimplemented token=0x0600BDD3 nativeRVA=0x91D220.
        // Evidence: evidence/skillmanager-completion.json.
        this.BearAssaultoperations = new Skill(
            this,
            ESkillId.BearAssaultoperations,
            ESkillClass.Special,
            Array.Empty<SkillAction>(),
            Array.Empty<Buff>()
        );
        this.BearAuthority = new Skill(this, ESkillId.BearAuthority, ESkillClass.Special, Array.Empty<SkillAction>(), Array.Empty<Buff>());
        this.BearAksystems = new Skill(this, ESkillId.BearAksystems, ESkillClass.Special, Array.Empty<SkillAction>(), Array.Empty<Buff>());
        this.BearHeavycaliber = new Skill(
            this,
            ESkillId.BearHeavycaliber,
            ESkillClass.Special,
            Array.Empty<SkillAction>(),
            Array.Empty<Buff>()
        );
        this.BearRawpower = new Skill(this, ESkillId.BearRawpower, ESkillClass.Special, Array.Empty<SkillAction>(), Array.Empty<Buff>());
        return new[] { this.BearAssaultoperations, this.BearAuthority, this.BearAksystems, this.BearHeavycaliber, this.BearRawpower };
    }

    [Token(Token = "0x600BDD4")]
    [Address(RVA = "0x91D930", Offset = "0x91C330", VA = "0x18091D930")]
    private Skill[] GetUsecSpecial()
    {
        // Reimplemented token=0x0600BDD4 nativeRVA=0x91D930.
        // Evidence: evidence/skillmanager-completion.json.
        this.UsecArsystems = new Skill(this, ESkillId.UsecArsystems, ESkillClass.Special, Array.Empty<SkillAction>(), Array.Empty<Buff>());
        this.UsecDeepweaponmodding = new Skill(
            this,
            ESkillId.UsecDeepweaponmodding,
            ESkillClass.Special,
            Array.Empty<SkillAction>(),
            Array.Empty<Buff>()
        );
        this.UsecLongrangeoptics = new Skill(
            this,
            ESkillId.UsecLongrangeoptics,
            ESkillClass.Special,
            Array.Empty<SkillAction>(),
            Array.Empty<Buff>()
        );
        this.UsecNegotiations = new Skill(
            this,
            ESkillId.UsecNegotiations,
            ESkillClass.Special,
            Array.Empty<SkillAction>(),
            Array.Empty<Buff>()
        );
        this.UsecTactics = new Skill(this, ESkillId.UsecTactics, ESkillClass.Special, Array.Empty<SkillAction>(), Array.Empty<Buff>());
        return new[] { this.UsecArsystems, this.UsecDeepweaponmodding, this.UsecLongrangeoptics, this.UsecNegotiations, this.UsecTactics };
    }

    [Token(Token = "0x600BDD5")]
    [Address(RVA = "0x91E040", Offset = "0x91CA40", VA = "0x18091E040")]
    private void BotSkillset()
    {
        // Reimplemented token=0x0600BDD5 nativeRVA=0x91E040.
        // Evidence: evidence/skillmanager-completion.json.
        this.BotReload = new Skill(
            this,
            ESkillId.BotReload,
            ESkillClass.Special,
            Array.Empty<SkillAction>(),
            new Buff[] { this.BotReloadSpeed.PerLevel(0.1f) }
        );
        this.BotSoundGoef = new Skill(
            this,
            ESkillId.BotSound,
            ESkillClass.Special,
            Array.Empty<SkillAction>(),
            new Buff[] { this.BotSoundCoef.PerLevel(0.02f) }
        );
    }

    [Token(Token = "0x600BDE1")]
    [Address(RVA = "0x91EEC0", Offset = "0x91D8C0", VA = "0x18091EEC0")]
    public SkillManager(SkillsDescriptor descriptor)
        : this()
    {
        // Reimplemented token=0x0600BDE1 nativeRVA=0x91EEC0.
        // Evidence: evidence/skillmanager-completion.json.
        foreach (SkillsDescriptor.SkillInfoDescriptor info in descriptor.Common.EmptyIfNull())
        {
            this.GetSkill(info.Id)?.UpdateFromInfo(info);
        }

        GlobalConfiguration.MasteringGroup[] groups = Singleton<GlobalConfiguration>.Instance.Mastering;
        foreach (SkillsDescriptor.MasteringInfoDescriptor mastering in descriptor.Mastering.EmptyIfNull())
        {
            var display = new _003C_003Ec__DisplayClass245_0 { mastering = mastering };
            GlobalConfiguration.MasteringGroup group = groups.FirstOrDefault(display._003C_002Ector_003Eb__0);
            this.MasterNewWeapon(group, mastering.Progress, mastering.KillCount);
        }
    }

    [Token(Token = "0x600BDE2")]
    [Address(RVA = "0x91F4D0", Offset = "0x91DED0", VA = "0x18091F4D0")]
    private SkillManager()
    {
        // Reimplemented token=0x0600BDE2 nativeRVA=0x91F4D0.
        // Evidence: evidence/skillmanager-completion.json.
        this.WeaponBuffs = new Dictionary<Type, Dictionary<EBuffId, FloatBuff>>();
        this.WeaponBoolenBuffs = new Dictionary<Type, Dictionary<EBuffId, BooleanBuff>>();

        this.EnduranceBuffEnduranceInc = new FloatBuff { Id = EBuffId.EnduranceBuffEnduranceInc, BuffType = EBuffType.Switching };
        this.EnduranceHands = new FloatBuff { Id = EBuffId.EnduranceHands, BuffType = EBuffType.Elite };
        this.EnduranceBuffJumpCostRed = new FloatBuff { Id = EBuffId.EnduranceBuffJumpCostRed };
        this.EnduranceBuffBreathTimeInc = new FloatBuff { Id = EBuffId.EnduranceBuffBreathTimeInc };
        this.EnduranceBuffRestoration = new FloatBuff { Id = EBuffId.EnduranceBuffRestorationTimeRed, BuffType = EBuffType.Plebian };
        this.EnduranceBreathElite = new FloatBuff { Id = EBuffId.EnduranceBreathElite, BuffType = EBuffType.Elite };

        this.StrengthBuffLiftWeightInc = new FloatBuff { Id = EBuffId.StrengthBuffLiftWeightInc };
        this.StrengthBuffSprintSpeedInc = new FloatBuff { Id = EBuffId.StrengthBuffSprintSpeedInc };
        this.StrengthBuffJumpHeightInc = new FloatBuff { Id = EBuffId.StrengthBuffJumpHeightInc };
        this.StrengthBuffAimFatigue = new FloatBuff { Id = EBuffId.StrengthBuffAim };
        this.StrengthBuffThrowDistanceInc = new FloatBuff { Id = EBuffId.StrengthBuffThrowDistanceInc };
        this.StrengthBuffMeleePowerInc = new FloatBuff { Id = EBuffId.StrengthBuffMeleePowerInc };
        this.StrengthBuffElite = new BooleanBuff { Id = EBuffId.StrengthBuffElite, BuffType = EBuffType.Elite };
        this.StrengthBuffMeleeCrits = new FloatBuff { Id = EBuffId.StrengthBuffMeleeCrits, BuffType = EBuffType.Elite };

        this.VitalityBuffBleedChanceRed = new FloatBuff { Id = EBuffId.VitalityBuffBleedChanceRed };
        this.VitalityBuffSurviobilityInc = new FloatBuff { Id = EBuffId.VitalityBuffSurviobilityInc };
        this.VitalityBuffRegeneration = new BooleanBuff { Id = EBuffId.VitalityBuffRegeneration, BuffType = EBuffType.Elite };
        this.VitalityBuffBleedStop = new BooleanBuff { Id = EBuffId.VitalityBuffBleedStop, BuffType = EBuffType.Elite };

        this.HealthBreakChanceRed = new FloatBuff { Id = EBuffId.HealthBreakChanceRed };
        this.HealthOfflineRegenerationInc = new FloatBuff { Id = EBuffId.HealthOfflineRegenerationInc };
        this.HealthEnergy = new FloatBuff { Id = EBuffId.HealthEnergy };
        this.HealthHydration = new FloatBuff { Id = EBuffId.HealthHydration };
        this.HealthEliteAbsorbDamage = new BooleanBuff { Id = EBuffId.HealthEliteAbsorbDamage, BuffType = EBuffType.Elite };
        this.HealthElitePosion = new FloatBuff { Id = EBuffId.HealthElitePosion, BuffType = EBuffType.Elite };

        this.StressPain = new FloatBuff { Id = EBuffId.StressPainChance };
        this.StressTremor = new FloatBuff { Id = EBuffId.StressTremor };
        this.StressBerserk = new BooleanBuff { Id = EBuffId.StressBerserk, BuffType = EBuffType.Elite };

        this.MetabolismRatioPlus = new GainBuff { Id = EBuffId.MetabolismRatioPlus };
        this.MetabolismPoisonTime = new FloatBuff { Id = EBuffId.MetabolismPoisonTime };
        this.MetabolismMiscDebuffTime = new LossBuff { Id = EBuffId.MetabolismMiscDebuffTime };
        this.MetabolismEliteBuffNoDyhydration = new BooleanBuff
        {
            Id = EBuffId.MetabolismEliteBuffNoDyhydration,
            BuffType = EBuffType.Elite,
        };

        this.PerceptionHearing = new FloatBuff { Id = EBuffId.PerceptionHearing };
        this.PerceptionLootDot = new FloatBuff { Id = EBuffId.PerceptionLootDot };
        this.PerceptionEliteNoIdea = new BooleanBuff { Id = EBuffId.PerceptionmEliteNoIdea, BuffType = EBuffType.Elite };

        this.IntellectLearningSpeed = new FloatBuff { Id = EBuffId.IntellectLearningSpeed };
        this.IntellectWeaponMaintance = new FloatBuff { Id = EBuffId.IntellectWeaponMaintance };
        this.IntellectEliteNaturalLearner = new BooleanBuff { Id = EBuffId.IntellectEliteNaturalLearner, BuffType = EBuffType.Elite };
        this.IntellectEliteAmmoCounter = new BooleanBuff { Id = EBuffId.IntellectEliteAmmoCounter, BuffType = EBuffType.Elite };
        this.IntellectEliteContainerScope = new BooleanBuff { Id = EBuffId.IntellectEliteContainerScope, BuffType = EBuffType.Elite };
        this.IntellectRepairPointsCostReduction = new FloatBuff { Id = EBuffId.IntellectRepairPointsCostReduction };

        this.AttentionLootSpeed = new FloatBuff { Id = EBuffId.AttentionLootSpeed };
        this.AttentionExamine = new FloatBuff { Id = EBuffId.AttentionRareLoot };
        this.AttentionEliteLuckySearch = new FloatBuff { Id = EBuffId.AttentionEliteLuckySearch, BuffType = EBuffType.Elite };
        this.AttentionEliteExtraLootExp = new BooleanBuff { Id = EBuffId.AttentionEliteExtraLootExp, BuffType = EBuffType.Elite };

        this.MagDrillsLoadSpeed = new FloatBuff { Id = EBuffId.MagDrillsLoadSpeed };
        this.MagDrillsUnloadSpeed = new FloatBuff { Id = EBuffId.MagDrillsUnloadSpeed };
        this.MagDrillsInventoryCheckSpeed = new FloatBuff { Id = EBuffId.MagDrillsInventoryCheckSpeed };
        this.MagDrillsInventoryCheckAccuracy = new FloatBuff { Id = EBuffId.MagDrillsInventoryCheckAccuracy };
        this.MagDrillsInstantCheck = new BooleanBuff { Id = EBuffId.MagDrillsInstantCheck, BuffType = EBuffType.Elite };
        this.MagDrillsLoadProgression = new BooleanBuff { Id = EBuffId.MagDrillsLoadProgression, BuffType = EBuffType.Elite };

        this.CharismaBuff1 = new FloatBuff { Id = EBuffId.CharismaBuff1 };
        this.CharismaBuff2 = new FloatBuff { Id = EBuffId.CharismaBuff2 };
        this.CharismaDailyQuestsRerollDiscount = new FloatBuff { Id = EBuffId.CharismaDailyQuestsRerollDiscount };
        this.CharismaHealingDiscount = new FloatBuff { Id = EBuffId.CharismaHealingDiscount };
        this.CharismaInsuranceDiscount = new FloatBuff { Id = EBuffId.CharismaInsuranceDiscount };
        this.CharismaExfiltrationDiscount = new FloatBuff { Id = EBuffId.CharismaExfiltrationDiscount };
        this.CharismaEliteScavCaseDiscount = new FloatBuff { Id = EBuffId.CharismaScavCaseDiscount, BuffType = EBuffType.Elite };
        this.CharismaEliteFenceRepPenaltyReduction = new FloatBuff
        {
            Id = EBuffId.CharismaFenceRepPenaltyReduction,
            BuffType = EBuffType.Elite,
        };
        this.CharismaEliteAdditionalDailyQuests = new FloatBuff { Id = EBuffId.CharismaAdditionalDailyQuests, BuffType = EBuffType.Elite };
        this.CharismaEliteBuff1 = new BooleanBuff { Id = EBuffId.CharismaEliteBuff1, BuffType = EBuffType.Elite };
        this.CharismaEliteBuff2 = new FloatBuff { Id = EBuffId.CharismaEliteBuff2, BuffType = EBuffType.Elite };

        this.ImmunityMiscEffects = new LossBuff { Id = EBuffId.ImmunityMiscEffects };
        this.ImmunityPoisonBuff = new LossBuff { Id = EBuffId.ImmunityPoisonBuff };
        this.ImmunityPainKiller = new GainBuff { Id = EBuffId.ImmunityPainKiller };
        this.ImmunityAvoidPoisonChance = new ProbabilityBuff { Id = EBuffId.ImmunityPoisonChance, BuffType = EBuffType.Elite };
        this.ImmunityAvoidMiscEffectsChance = new ProbabilityBuff { Id = EBuffId.ImmunityMiscEffectsChance, BuffType = EBuffType.Elite };

        this.AimMasterSpeed = new FloatBuff { Id = EBuffId.AimMasterSpeed };
        this.AimMasterWiggle = new FloatBuff { Id = EBuffId.AimMasterWiggle };
        this.AimMasterElite = new BooleanBuff { BuffType = EBuffType.Elite, Id = EBuffId.AimMasterElite };
        this.RecoilControlImprove = new FloatBuff { Id = EBuffId.RecoilControlImprove };
        this.RecoilControlElite = new FloatBuff { Id = EBuffId.RecoilControlElite, BuffType = EBuffType.Elite };

        this.TroubleFixing = new FloatBuff { Id = EBuffId.TroubleFixing };
        this.TroubleFixingDurElite = new BooleanBuff { Id = EBuffId.TroubleFixingDurElite, BuffType = EBuffType.Elite };
        this.TroubleFixingMagElite = new BooleanBuff { Id = EBuffId.TroubleFixingMagElite, BuffType = EBuffType.Elite };
        this.TroubleFixingAmmoElite = new BooleanBuff { Id = EBuffId.TroubleFixingAmmoElite, BuffType = EBuffType.Elite };
        this.TroubleFixingExamineMalfElite = new BooleanBuff { Id = EBuffId.TroubleFixingExamineMalfElite, BuffType = EBuffType.Elite };

        this.ThrowingStrengthBuff = new FloatBuff { Id = EBuffId.ThrowingStrengthBuff };
        this.ThrowingEnergyExpenses = new FloatBuff { Id = EBuffId.ThrowingEnergyExpenses };
        this.ThrowingSpeedBuff = new FloatBuff { Id = EBuffId.ThrowingSpeedBuff };
        this.ThrowingEliteBuff = new BooleanBuff { BuffType = EBuffType.Elite, Id = EBuffId.ThrowingWeaponsBuffElite };

        this.DrawSpeed = new FloatBuff { Id = EBuffId.DrawSpeed };
        this.AimingVolumeReduction = new FloatBuff { Id = EBuffId.DrawSound };
        this.DrawElite = new BooleanBuff { Id = EBuffId.DrawElite, BuffType = EBuffType.Elite };
        this.DrawTremor = new BooleanBuff { Id = EBuffId.DrawTremor, BuffType = EBuffType.Elite };

        this.CovertMovementSoftSurfaceReduction = new FloatBuff { Id = EBuffId.CovertMovementSoundVolume };
        this.CovertMovementEquipment = new FloatBuff { Id = EBuffId.CovertMovementEquipment };
        this.CovertMovementSpeed = new FloatBuff { Id = EBuffId.CovertMovementSpeed };
        this.CovertMovementElite = new BooleanBuff { Id = EBuffId.CovertMovementElite, BuffType = EBuffType.Elite };
        this.CovertMovementHardSurfaceReduction = new FloatBuff { Id = EBuffId.CovertMovementLoud, BuffType = EBuffType.Plebian };

        this.ProneMovementSpeed = new FloatBuff { Id = EBuffId.ProneMovementSpeed };
        this.ProneMovementVolume = new FloatBuff { BuffType = EBuffType.Switching, Id = EBuffId.ProneMovementVolume };
        this.ProneMovementEliteSprint = new BooleanBuff { BuffType = EBuffType.Elite, Id = EBuffId.ProneMovementElite };

        this.SearchBuffSpeed = new FloatBuff { BuffType = EBuffType.Plebian, Id = EBuffId.SearchSpeed };
        this.SearchDouble = new BooleanBuff { BuffType = EBuffType.Elite, Id = EBuffId.SearchDouble };
        this.SurgeryReducePenalty = new FloatBuff { BuffType = EBuffType.Switching, Id = EBuffId.SurgeryReducePenalty };
        this.SurgerySpeed = new FloatBuff { BuffType = EBuffType.Switching, Id = EBuffId.SurgerySpeed };

        this.HideoutResourceConsumption = new FloatBuff { Id = EBuffId.HideoutResourceConsumption };
        this.ZoneBonusBoost = new FloatBuff { Id = EBuffId.HideoutZoneBonusBoost };
        this.HideoutExtraSlots = new BooleanBuff { BuffType = EBuffType.Elite, Id = EBuffId.HideoutExtraSlots };
        this.SingleCraftTimeReduce = new FloatBuff { Id = EBuffId.CraftingSingleTimeReduce };
        this.ContinueCraftTimeReduce = new FloatBuff { Id = EBuffId.CraftingContinueTimeReduce };
        this.EliteCrafting = new BooleanBuff { BuffType = EBuffType.Elite, Id = EBuffId.CraftingElite };

        this.WeaponDurabilityLosOnShotReduce = new FloatBuff { Id = EBuffId.WeaponDurabilityLossOnShotReduce };
        this.WearAmountRepairGunsReducePerLevel = new FloatBuff { Id = EBuffId.WearAmountRepairGunsReducePerLevel };
        this.WearChanceRepairGunsReduceEliteLevel = new BooleanBuff
        {
            BuffType = EBuffType.Elite,
            Id = EBuffId.WearChanceRepairGunsReduceEliteLevel,
        };

        this.LightVestMoveSpeedPenaltyReduction = new FloatBuff { Id = EBuffId.LightVestMoveSpeedPenaltyReduction };
        this.LightVestMeleeWeaponDamageReduction = new FloatBuff { Id = EBuffId.LightVestMeleeWeaponDamageReduction };
        this.LightVestRepairDegradationReduction = new FloatBuff { Id = EBuffId.LightVestRepairDegradationReduction };
        this.LightVestBleedingProtection = new BooleanBuff { BuffType = EBuffType.Elite, Id = EBuffId.LightVestBleedingProtection };
        this.LightVestDeteriorationChanceOnRepairReduce = new BooleanBuff
        {
            BuffType = EBuffType.Elite,
            Id = EBuffId.LightVestDeteriorationChanceOnRepairReduce,
        };

        this.HeavyVestMoveSpeedPenaltyReduction = new FloatBuff { Id = EBuffId.HeavyVestMoveSpeedPenaltyReduction };
        this.HeavyVestBluntThroughputDamageReduction = new FloatBuff { Id = EBuffId.HeavyVestBluntThroughputDamageReduction };
        this.HeavyVestRepairDegradationReduction = new FloatBuff { Id = EBuffId.HeavyVestRepairDegradationReduction };
        this.HeavyVestNoBodyDamageDeflectChance = new BooleanBuff
        {
            BuffType = EBuffType.Elite,
            Id = EBuffId.HeavyVestNoBodyDamageDeflectChance,
        };
        this.HeavyVestDeteriorationChanceOnRepairReduce = new BooleanBuff
        {
            BuffType = EBuffType.Elite,
            Id = EBuffId.HeavyVestDeteriorationChanceOnRepairReduce,
        };

        this.BotReloadSpeed = new FloatBuff();
        this.BotSoundCoef = new FloatBuff();

        this._unsubscribers = new List<Action>();
        this.Mastering = new Dictionary<string, Mastering>();
        this.WeaponSkills = new Dictionary<Type, WeaponSkill>();

        this.NoExpenseAimSkillTimer = new Player.BetterValueBlender();
        this.FastAimTimer = new Player.BetterValueBlender();

        this.SprintAction = new SkillDependency<MovementParams>();
        this.PushUp = new SkillDependency<MovementParams>();
        this.ProneAction = new SkillAction();
        this.MovementAction = new SkillDependency<MovementParams>();
        this.JumpAction = new SkillAction<float>();

        this.WeaponReloadAction = new SkillAction<Item>();
        this.WeaponShotAction = new SkillAction<Item>();
        this.WeaponChamberAction = new SkillAction<Item>();
        this.WeaponFixAction = new SkillAction();
        this.WeaponDrawAction = new SkillAction();
        this.WeaponAimAction = new SkillAction();
        this.ShotAfterAim = new SkillAction<float>();
        this.RecoilAction = new SkillAction();
        this.FistfightAction = new SkillAction();
        this.ThrowAction = new SkillAction();

        this.HoldBreathAction = new SkillAction();
        this.DamageTakenAction = new SkillAction();
        this.HealthNegativeEffect = new SkillAction<IHealthEffect>();
        this.LowHPDuration = new SkillAction();
        this.OnlineAction = new SkillAction();

        this.UniqueLoot = new SkillAction();
        this.ExamineAction = new SkillAction();
        this.ExamineWithInstruction = new SkillAction();
        this.LockpickAction = new SkillAction<bool>();
        this.RepairAction = new SkillAction();
        this.FindAction = new SkillAction<bool>();
        this.TradeAction = new SkillAction<int>();
        this.SearchAction = new SkillAction();
        this.RaidLoadedAmmoAction = new SkillAction();
        this.RaidUnloadedAmmoAction = new SkillAction();
        this.MagazineCheckAction = new SkillAction();

        this.AnySkillUp = new SkillAction<Skill>();
        this.SkillProgress = new SkillAction<Skill>();
        this.HydrationChanged = new SkillAction<float>();
        this.EnergyChanged = new SkillAction<float>();
        this.KillAction = new SkillAction<ShotParams>();
        this.SurgeryAction = new SkillAction();

        this.HideoutCraftTimerAction = new SkillDependency<float>();
        this.HideoutCompleteCraftAction = new SkillAction();
        this.HideoutZoneUpgradeAction = new SkillAction<float>();
        this.UniqueCrafting = new SkillAction();
        this.StimulatorNegativeBuff = new SkillAction();
        this.Exhaustion = new SkillAction();
        this.Dehydration = new SkillAction();
        this.WeaponRepairedAction = new SkillAction();
        this.LightArmorDamageTakenAction = new SkillAction();
        this.HeavyArmorDamageTakenAction = new SkillAction();
        this.ConsumptionActions = new Dictionary<EAreaType, SkillDependency<(float, bool)>>();

        this.CreatePhysical();
        this.CreateMental();
        this.CreatePractical();
        this.CreateCombat();
        this.BotSkillset();

        this.DisplayList = new Skill[]
        {
            this.Endurance,
            this.Strength,
            this.Vitality,
            this.Health,
            this.StressResistance,
            this.Metabolism,
            this.Immunity,
            this.Perception,
            this.Intellect,
            this.Attention,
            this.Charisma,
            this.Pistol,
            this.Revolver,
            this.SMG,
            this.Assault,
            this.Shotgun,
            this.Sniper,
            this.LMG,
            this.HMG,
            this.Launcher,
            this.AttachedLauncher,
            this.Throwing,
            this.Melee,
            this.DMR,
            this.AimDrills,
            this.TroubleShooting,
            this.Surgery,
            this.CovertMovement,
            this.Search,
            this.MagDrills,
            this.LightVests,
            this.HeavyVests,
            this.WeaponTreatment,
            this.Crafting,
            this.HideoutManagement,
        };
        this.Skills = new[] { this.BotReload, this.BotSoundGoef }.Concat(this.DisplayList).ToArray();

        foreach (Skill skill in this.Skills)
        {
            var display = new _003C_003Ec__DisplayClass246_0 { _003C_003E4__this = this, skill = skill };
            this._unsubscribers.Add(skill.SkillLevelChanged.Subscribe(display._003C_002Ector_003Eb__0));
            this._unsubscribers.Add(skill.SkillExperienceChanged.Subscribe(display._003C_002Ector_003Eb__1));
        }
        this.CreateWeaponSkillsDict();
    }

    [Token(Token = "0x600BDE3")]
    [Address(RVA = "0x922C90", Offset = "0x921690", VA = "0x180922C90")]
    public void Init(BonusController bonusController, [Optional] PerkManager perkManager)
    {
        // Reimplemented token=0x0600BDE3 nativeRVA=0x922C90.
        // Evidence: evidence/skillmanager-recovery.json.
        this.BonusController = bonusController;
        this.Perks = perkManager;
    }

    [Token(Token = "0x600BDE4")]
    [Address(RVA = "0x922D50", Offset = "0x921750", VA = "0x180922D50")]
    public void StartClientMode()
    {
        // Reimplemented token=0x0600BDE4 nativeRVA=0x922D50.
        // Evidence: evidence/skillmanager-recovery.json.
        foreach (Skill skill in this.Skills)
        {
            skill.Unsubscribe();
        }
        foreach (var (_, mastering) in this.Mastering)
        {
            mastering.Unsubscribe();
        }
    }

    [Token(Token = "0x600BDE5")]
    [Address(RVA = "0x923090", Offset = "0x921A90", VA = "0x180923090")]
    public float GetEffectiveness(int skillPointsEarned)
    {
        // Reimplemented token=0x0600BDE5 nativeRVA=0x923090.
        // Evidence: evidence/skillmanager-recovery.json.
        GlobalConfiguration config = Singleton<GlobalConfiguration>.Instance;
        if (skillPointsEarned < config.SkillFreshPoints)
        {
            return config.SkillFreshEffectiveness;
        }
        int threshold = unchecked(config.SkillFreshPoints + config.SkillPointsBeforeFatigue);
        if (skillPointsEarned < threshold)
        {
            return 1f;
        }
        float effectiveness = Mathf.Pow(config.SkillFatiguePerPoint, unchecked(skillPointsEarned - threshold + 1));
        return config.SkillMinEffectiveness > effectiveness ? config.SkillMinEffectiveness : effectiveness;
    }

    [Token(Token = "0x600BDEB")]
    [Address(RVA = "0x9232C0", Offset = "0x921CC0", VA = "0x1809232C0")]
    public void OnWeaponDraw(Item item)
    {
        // Reimplemented token=0x0600BDEB nativeRVA=0x9232C0.
        // Evidence: evidence/skillmanager-recovery.json.
        if (item == null)
        {
            return;
        }
        GlobalConfiguration.MasteringGroup group = MasteringGroup(item.Template.StringId);
        if (group != null && !this.Mastering.ContainsKey(group.Id))
        {
            this.MasterNewWeapon(group);
        }
    }

    [Token(Token = "0x600BDEC")]
    [Address(RVA = "0x923410", Offset = "0x921E10", VA = "0x180923410")]
    public static GlobalConfiguration.MasteringGroup MasteringGroup(string templateId)
    {
        // Reimplemented token=0x0600BDEC nativeRVA=0x923410.
        // Evidence: evidence/skillmanager-recovery.json.
        if (!Singleton<GlobalConfiguration>.Instance.Associations.ContainsKey(templateId))
        {
            Debug.LogWarning("Can't master something " + templateId);
            return null;
        }
        return Singleton<GlobalConfiguration>.Instance.Associations[templateId];
    }

    [Token(Token = "0x600BDED")]
    [Address(RVA = "0x923590", Offset = "0x921F90", VA = "0x180923590")]
    public double CalculateCharismaInsuranceDiscount(Profile.TraderInfo traderInfo)
    {
        // Reimplemented token=0x0600BDED nativeRVA=0x923590.
        // Evidence: evidence/skillmanager-recovery.json.
        double discount = this.CharismaInsuranceDiscount.Value;
        int level = Math.Min(this.Charisma.Level, 50);
        double loyalty = traderInfo.LoyaltyLevel;
        double traderDiscount = this.Settings.Charisma.BonusSettings.LevelBonusSettings.InsuranceTraderDiscount;
        return 1.0 - ((loyalty - 1.0) * level / 3.0 * traderDiscount + discount);
    }

    [Token(Token = "0x600BDEE")]
    [Address(RVA = "0x923720", Offset = "0x922120", VA = "0x180923720")]
    public void ChangeMasteringLevel(string weaponTemplateId, float value, bool silent = false)
    {
        // Reimplemented token=0x0600BDEE nativeRVA=0x923720.
        // Evidence: evidence/skillmanager-recovery.json.
        if (this.Skills == null)
        {
            return;
        }
        Mastering mastering;
        if (this.Mastering.ContainsKey(weaponTemplateId))
        {
            mastering = this.Mastering[weaponTemplateId];
        }
        else
        {
            var display = new _003C_003Ec__DisplayClass311_0 { weaponTemplateId = weaponTemplateId };
            var group = Singleton<GlobalConfiguration>.Instance.Mastering.FirstOrDefault(display._003CChangeMasteringLevel_003Eb__0);
            mastering = this.MasterNewWeapon(group, value);
        }
        mastering.SetCurrent(value, silent);
    }

    [Token(Token = "0x600BDEF")]
    [Address(RVA = "0x923980", Offset = "0x922380", VA = "0x180923980")]
    public Mastering MasterNewWeapon(GlobalConfiguration.MasteringGroup group, float progress = 0f, int killCount = 0)
    {
        // Reimplemented token=0x0600BDEF nativeRVA=0x923980.
        // Evidence: evidence/skillmanager-recovery.json.
        if (group == null)
        {
            Debug.LogWarning("You are trying to master something that not intended to be mastered");
            return null;
        }

        var display = new _003C_003Ec__DisplayClass312_0 { group = group, _003C_003E4__this = this };
        SkillAction action = this.WeaponShotAction.Where(display._003CMasterNewWeapon_003Eb__2).Factor(1f, nonWeaponSkill: false);
        display.newMastering = new Mastering(group, new[] { action }) { Current = progress, KillCount = killCount };
        this._unsubscribers.Add(display.newMastering.SkillLevelChanged.Subscribe(display._003CMasterNewWeapon_003Eb__0));
        this._unsubscribers.Add(display.newMastering.SkillExperienceChanged.Subscribe(display._003CMasterNewWeapon_003Eb__1));
        this.Mastering.Add(group.Id, display.newMastering);
        this.m_NewWeaponMastered?.Invoke(display.newMastering);
        return display.newMastering;
    }

    [Token(Token = "0x600BDF0")]
    [Address(RVA = "0x923EF0", Offset = "0x9228F0", VA = "0x180923EF0")]
    public bool TryGetSkill(ESkillId skillId, out Skill skill)
    {
        // Reimplemented token=0x0600BDF0 nativeRVA=0x923EF0.
        // Evidence: evidence/skillmanager-recovery.json.
        foreach (Skill candidate in this.Skills)
        {
            if (candidate.Id.Equals(skillId))
            {
                skill = candidate;
                return true;
            }
        }
        skill = null;
        return false;
    }

    [Token(Token = "0x600BDF1")]
    [Address(RVA = "0x924050", Offset = "0x922A50", VA = "0x180924050")]
    private void CreateWeaponSkillsDict()
    {
        // Reimplemented token=0x0600BDF1 nativeRVA=0x924050.
        // Evidence: evidence/skillmanager-completion.json.
        foreach (Skill skill in this.Skills)
        {
            if (skill is not WeaponSkill weaponSkill)
            {
                continue;
            }

            Type type = weaponSkill.Id switch
            {
                ESkillId.Pistol => typeof(InventoryLogic.Pistol),
                ESkillId.Revolver => typeof(InventoryLogic.Revolver),
                ESkillId.SMG => typeof(Smg),
                ESkillId.Assault => typeof(AssaultRifle),
                ESkillId.Shotgun => typeof(InventoryLogic.Shotgun),
                ESkillId.Sniper => typeof(SniperRifle),
                ESkillId.LMG => typeof(MachineGun),
                ESkillId.DMR => typeof(MarksmanRifle),
                _ => null,
            };
            if (type != null)
            {
                this.WeaponSkills.Add(type, weaponSkill);
            }
        }
    }

    [Token(Token = "0x600BDF2")]
    [Address(RVA = "0x924330", Offset = "0x922D30", VA = "0x180924330")]
    public WeaponSkill GetWeaponSkill(Item weapon)
    {
        // Reimplemented token=0x0600BDF2 nativeRVA=0x924330.
        // Evidence: evidence/skillmanager-recovery.json.
        for (Type type = weapon.GetType(); type != null; type = type.BaseType)
        {
            if (this.WeaponSkills.TryGetValue(type, out WeaponSkill skill))
            {
                return skill;
            }
        }
        return null;
    }

    [Token(Token = "0x600BDF3")]
    [Address(RVA = "0x924410", Offset = "0x922E10", VA = "0x180924410")]
    public Skill GetSkill(ESkillId skillId)
    {
        // Reimplemented token=0x0600BDF3 nativeRVA=0x924410.
        // Evidence: evidence/skillmanager-recovery.json.
        foreach (Skill skill in this.Skills)
        {
            if (skill.Id == skillId)
            {
                return skill;
            }
        }
        return null;
    }

    [Token(Token = "0x600BDF4")]
    [Address(RVA = "0x924470", Offset = "0x922E70", VA = "0x180924470")]
    [CanBeNull]
    public Mastering GetMastering(string templateId)
    {
        // Reimplemented token=0x0600BDF4 nativeRVA=0x924470.
        // Evidence: evidence/skillmanager-recovery.json.
        var display = new _003C_003Ec__DisplayClass317_0 { templateId = templateId };
        return this.Mastering.FirstOrDefault(display._003CGetMastering_003Eb__0).Value;
    }

    [Token(Token = "0x600BDF5")]
    [Address(RVA = "0x9245B0", Offset = "0x922FB0", VA = "0x1809245B0")]
    [CanBeNull]
    public Mastering GetMasteringGroup(string groupId)
    {
        // Reimplemented token=0x0600BDF5 nativeRVA=0x9245B0.
        // Evidence: evidence/skillmanager-recovery.json.
        this.Mastering.TryGetValue(groupId, out Mastering mastering);
        return mastering;
    }

    [Token(Token = "0x600BDF6")]
    [Address(RVA = "0x924620", Offset = "0x923020", VA = "0x180924620")]
    public void Terminate()
    {
        // Reimplemented token=0x0600BDF6 nativeRVA=0x924620.
        // Evidence: evidence/skillmanager-recovery.json.
        foreach (Action unsubscribe in this._unsubscribers)
        {
            unsubscribe();
        }
        this._unsubscribers.Clear();
        for (int i = 0; i < this.Skills.Length; i++)
        {
            this.Skills[i].Unsubscribe();
        }
        foreach (var entry in this.Mastering)
        {
            entry.Value.Unsubscribe();
        }
    }

    [Token(Token = "0x600BDF7")]
    [Address(RVA = "0x924A10", Offset = "0x923410", VA = "0x180924A10")]
    public void ApplyChanges(SkillManager skillManager)
    {
        // Reimplemented token=0x0600BDF7 nativeRVA=0x924A10.
        // Evidence: evidence/skillmanager-recovery.json.
        foreach (Skill newSkillInfo in skillManager.Skills)
        {
            var display = new _003C_003Ec__DisplayClass320_0 { newSkillInfo = newSkillInfo };
            this.Skills.FirstOrDefault(display._003CApplyChanges_003Eb__0)?.UpdateFromAnother(newSkillInfo);
        }
        foreach (var (id, incoming) in skillManager.Mastering)
        {
            if (this.Mastering.TryGetValue(id, out Mastering mastering))
            {
                mastering.UpdateFromAnother(incoming);
            }
        }
    }

    [Token(Token = "0x600BDF8")]
    [Address(RVA = "0x9250E0", Offset = "0x923AE0", VA = "0x1809250E0")]
    public void RefreshPerkDependentState()
    {
        // Reimplemented token=0x0600BDF8 nativeRVA=0x9250E0.
        // Evidence: evidence/skillmanager-recovery.json.
        if (this.Skills == null)
        {
            return;
        }
        foreach (Skill skill in this.Skills)
        {
            skill.RefreshPerkDependentState();
        }
    }

    [Token(Token = "0x600BDF9")]
    [Address(RVA = "0x925160", Offset = "0x923B60", VA = "0x180925160")]
    public int GetWeaponKillCount(string weaponTemplateId)
    {
        // Reimplemented token=0x0600BDF9 nativeRVA=0x925160.
        // Evidence: evidence/skillmanager-recovery.json.
        GlobalConfiguration.MasteringGroup group = MasteringGroup(weaponTemplateId);
        return group == null ? 0 : this.GetMasteringGroup(group.Id)?.KillCount ?? 0;
    }

    [Token(Token = "0x600BDFA")]
    [Address(RVA = "0x9251A0", Offset = "0x923BA0", VA = "0x1809251A0")]
    [CompilerGenerated]
    private bool _003CCreateCombat_003Eb__110_0(Item _)
    {
        // Reimplemented token=0x0600BDFA nativeRVA=0x9251A0.
        // Evidence: evidence/skillmanager-recovery.json.
        return this.FastAimTimer.Value > 0f && this.FastAimTimer.Target == 0f;
    }

    [Token(Token = "0x600BDFB")]
    [Address(RVA = "0x925220", Offset = "0x923C20", VA = "0x180925220")]
    [CompilerGenerated]
    private float _003CCreatePractical_003Eb__188_0(float craftTime)
    {
        // Reimplemented token=0x0600BDFB nativeRVA=0x925220.
        // Evidence: evidence/skillmanager-recovery.json.
        GlobalConfiguration.GlobalSkillsSettings settings = this.Settings;
        return settings.Crafting.PointsPerCraftingCycle / (settings.Crafting.CraftingCycleHours * 60f * 60f) * craftTime;
    }

    [Token(Token = "0x600BDFC")]
    [Address(RVA = "0x925280", Offset = "0x923C80", VA = "0x180925280")]
    [CompilerGenerated]
    private float _003CCreatePractical_003Eb__188_1(MovementParams movement)
    {
        // Reimplemented token=0x0600BDFC nativeRVA=0x925280.
        // Evidence: evidence/skillmanager-recovery.json.
        if (movement.Noise < 1f)
        {
            return this.Settings.CovertMovement.MovementAction;
        }
        return 0f;
    }
}
