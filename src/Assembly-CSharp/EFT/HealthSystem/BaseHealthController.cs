// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using EFT.Ballistics;
using EFT.InventoryLogic;
using EFT.NetworkPackets;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using UnityEngine;

namespace EFT.HealthSystem;

[Token(Token = "0x2002BC5")]
public abstract class BaseHealthController<TEffectType> : IHealthController, IBaseHealthController
    where TEffectType : IHealthEffect
{
    [Token(Token = "0x2002BC6")]
    protected sealed class BodyPartState
    {
        [Token(Token = "0x400F0CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool IsDestroyed;

        [Token(Token = "0x400F0CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public HealthValue Health;

        [Token(Token = "0x60112D3")]
        public BodyPartState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112D3 token=0x60112D3 RVA=unavailable");
        }
    }

    [Token(Token = "0x2002BC7")]
    private sealed class BodyPartHealHelper : IComparable<BodyPartHealHelper>
    {
        [Serializable]
        [Token(Token = "0x2002BC8")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x400F0D8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x400F0D9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static Func<EDamageEffectType, EDamageEffectType> _003C_003E9__15_0;

            [Token(Token = "0x400F0DA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static Func<EDamageEffectType, DamageEffectSpecification> _003C_003E9__15_1;

            [Token(Token = "0x60112E1")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112E1 token=0x60112E1 RVA=unavailable");
            }

            [Token(Token = "0x60112E2")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112E2 token=0x60112E2 RVA=unavailable");
            }

            [Token(Token = "0x60112E3")]
            internal EDamageEffectType _003C_002Ector_003Eb__15_0(EDamageEffectType effectType)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112E3 token=0x60112E3 RVA=unavailable");
            }

            [Token(Token = "0x60112E4")]
            internal DamageEffectSpecification _003C_002Ector_003Eb__15_1(EDamageEffectType _)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112E4 token=0x60112E4 RVA=unavailable");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2002BC9")]
        [CompilerGenerated]
        private struct _003C_003Ec__DisplayClass19_0
        {
            [Token(Token = "0x400F0DB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public HealthEffectsComponent healthEffects;

            [Token(Token = "0x400F0DC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public MedKitComponent medKit;

            [Token(Token = "0x400F0DD")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public float itemResourceUsageMultiplier;
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2002BCA")]
        [CompilerGenerated]
        private struct _003C_003Ec__DisplayClass21_0
        {
            [Token(Token = "0x400F0DE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public HealthEffectsComponent healthEffects;

            [Token(Token = "0x400F0DF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public BodyPartHealHelper _003C_003E4__this;
        }

        [Token(Token = "0x400F0CE")]
        private const float EQUALITY_TOLERANCE = 0.05f;

        [Token(Token = "0x400F0CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private bool _hasHeavyBleeding;

        [Token(Token = "0x400F0D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private bool _hasLightBleeding;

        [Token(Token = "0x400F0D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private bool _hasFracture;

        [Token(Token = "0x400F0D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public readonly EBodyPart BodyPart;

        [Token(Token = "0x400F0D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly BodyPartState _bodyState;

        [Token(Token = "0x400F0D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly List<TEffectType> _effects;

        [Token(Token = "0x400F0D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly List<EDamageEffectType> _effectsToHeal;

        [Token(Token = "0x400F0D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly Dictionary<EDamageEffectType, DamageEffectSpecification> _specsCache;

        [Token(Token = "0x400F0D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private bool CanBeHealed__BackingField;

        [Token(Token = "0x17002A08")]
        public bool CanBeHealed
        {
            [Token(Token = "0x60112D4")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112D4 token=0x60112D4 RVA=unavailable"); }
            [Token(Token = "0x60112D5")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112D5 token=0x60112D5 RVA=unavailable");
            }
        }

        [Token(Token = "0x17002A09")]
        private bool HasEffectsToHeal
        {
            [Token(Token = "0x60112D6")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112D6 token=0x60112D6 RVA=unavailable"); }
        }

        [Token(Token = "0x60112D7")]
        public BodyPartHealHelper(EBodyPart bodyPart, BodyPartState bodyState)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112D7 token=0x60112D7 RVA=unavailable");
        }

        [Token(Token = "0x60112D8")]
        public void AddEffect(TEffectType effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112D8 token=0x60112D8 RVA=unavailable");
        }

        [Token(Token = "0x60112D9")]
        public void RemoveEffect(TEffectType effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112D9 token=0x60112D9 RVA=unavailable");
        }

        [Token(Token = "0x60112DA")]
        private int GetHealPriorityTier()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112DA token=0x60112DA RVA=unavailable");
        }

        [Token(Token = "0x60112DB")]
        public bool CanApply(HealthEffectsComponent healthEffects, [CanBeNull] MedKitComponent medKit, float itemResourceUsageMultiplier)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112DB token=0x60112DB RVA=unavailable");
        }

        [Token(Token = "0x60112DC")]
        public void ResetCache()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112DC token=0x60112DC RVA=unavailable");
        }

        [Token(Token = "0x60112DD")]
        public void UpdateCache(HealthEffectsComponent healthEffects, [CanBeNull] MedKitComponent medKit, float itemResourceUsageMultiplier)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112DD token=0x60112DD RVA=unavailable");
        }

        [Token(Token = "0x60112DE")]
        public int CompareTo(BodyPartHealHelper another)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112DE token=0x60112DE RVA=unavailable");
        }

        [Token(Token = "0x60112DF")]
        [CompilerGenerated]
        private static bool _003CCanApply_003Eg__CanHealEffect_007C19_0(EDamageEffectType effectType, ref _003C_003Ec__DisplayClass19_0 P_1)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112DF token=0x60112DF RVA=unavailable");
        }

        [Token(Token = "0x60112E0")]
        [CompilerGenerated]
        private void _003CUpdateCache_003Eg__TryCacheEffect_007C21_0(EDamageEffectType effectType, ref _003C_003Ec__DisplayClass21_0 P_1)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112E0 token=0x60112E0 RVA=unavailable");
        }
    }

    [Token(Token = "0x2002BCB")]
    protected class HealControllerLogger : AbstractLogger
    {
        [Token(Token = "0x60112E5")]
        public HealControllerLogger()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112E5 token=0x60112E5 RVA=unavailable");
        }

        [Token(Token = "0x60112E6")]
        public void LogAddEffectToEffectsCollection(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112E6 token=0x60112E6 RVA=unavailable");
        }

        [Token(Token = "0x60112E7")]
        public void LogRemoveEffectFromEffectsCollection(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112E7 token=0x60112E7 RVA=unavailable");
        }

        [Token(Token = "0x60112E8")]
        public void LogEffectAdded(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112E8 token=0x60112E8 RVA=unavailable");
        }

        [Token(Token = "0x60112E9")]
        public void LogActivateBuff(IStimulatorBuff buff)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112E9 token=0x60112E9 RVA=unavailable");
        }
    }

    [Serializable]
    [Token(Token = "0x2002BCC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F0E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F0E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<BodyPartHealHelper, bool> _003C_003E9__187_0;

        [Token(Token = "0x400F0E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<EffectInfoStorage> _003C_003E9__195_0;

        [Token(Token = "0x60112EA")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112EA token=0x60112EA RVA=unavailable");
        }

        [Token(Token = "0x60112EB")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112EB token=0x60112EB RVA=unavailable");
        }

        [Token(Token = "0x60112EC")]
        internal bool _003CGetBodyPartToApply_003Eb__187_0(BodyPartHealHelper bodyPartHelper)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112EC token=0x60112EC RVA=unavailable");
        }

        [Token(Token = "0x60112ED")]
        internal EffectInfoStorage _003C_002Ector_003Eb__195_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112ED token=0x60112ED RVA=unavailable");
        }
    }

    [Token(Token = "0x2002BCD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass152_0
    {
        [Token(Token = "0x400F0E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public EBodyPart bodyPart;

        [Token(Token = "0x60112EE")]
        public _003C_003Ec__DisplayClass152_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112EE token=0x60112EE RVA=unavailable");
        }

        [Token(Token = "0x60112EF")]
        internal bool _003CIsBodyPartBroken_003Eb__0(TEffectType e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112EF token=0x60112EF RVA=unavailable");
        }
    }

    [Token(Token = "0x2002BCE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass160_0<TEffect>
        where TEffect : IHealthEffect
    {
        [Token(Token = "0x400F0E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public EBodyPart bodyPart;

        [Token(Token = "0x60112F0")]
        public _003C_003Ec__DisplayClass160_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112F0 token=0x60112F0 RVA=unavailable");
        }

        [Token(Token = "0x60112F1")]
        internal bool _003CFindExistingEffects_003Eb__0(TEffect e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112F1 token=0x60112F1 RVA=unavailable");
        }
    }

    [Token(Token = "0x2002BCF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass162_0<TEffect>
        where TEffect : IHealthEffect
    {
        [Token(Token = "0x400F0E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public EBodyPart bodyPart;

        [Token(Token = "0x60112F2")]
        public _003C_003Ec__DisplayClass162_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112F2 token=0x60112F2 RVA=unavailable");
        }

        [Token(Token = "0x60112F3")]
        internal bool _003CFindActiveEffects_003Eb__0(TEffect e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112F3 token=0x60112F3 RVA=unavailable");
        }
    }

    [Token(Token = "0x2002BD0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass163_0
    {
        [Token(Token = "0x400F0E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public EBodyPart bodyPart;

        [Token(Token = "0x60112F4")]
        public _003C_003Ec__DisplayClass163_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112F4 token=0x60112F4 RVA=unavailable");
        }

        [Token(Token = "0x60112F5")]
        internal bool _003CGetAllActiveEffects_003Eb__0(IHealthEffect e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112F5 token=0x60112F5 RVA=unavailable");
        }
    }

    [Token(Token = "0x2002BD1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass164_0
    {
        [Token(Token = "0x400F0E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public EBodyPart bodyPart;

        [Token(Token = "0x60112F6")]
        public _003C_003Ec__DisplayClass164_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112F6 token=0x60112F6 RVA=unavailable");
        }

        [Token(Token = "0x60112F7")]
        internal bool _003CGetAllEffects_003Eb__0(IHealthEffect e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112F7 token=0x60112F7 RVA=unavailable");
        }
    }

    [Token(Token = "0x2002BD2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass166_0
    {
        [Token(Token = "0x400F0E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public EBodyPart bodyPart;

        [Token(Token = "0x60112F8")]
        public _003C_003Ec__DisplayClass166_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112F8 token=0x60112F8 RVA=unavailable");
        }

        [Token(Token = "0x60112F9")]
        internal bool _003CGetAllResidualEffects_003Eb__0(IHealthEffect e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112F9 token=0x60112F9 RVA=unavailable");
        }
    }

    [Token(Token = "0x2002BD3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass186_0
    {
        [Token(Token = "0x400F0E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public HealthEffectsComponent healthEffects;

        [Token(Token = "0x400F0EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public MedKitComponent medKit;

        [Token(Token = "0x400F0EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float itemResourceUsageMultiplier;

        [Token(Token = "0x60112FA")]
        public _003C_003Ec__DisplayClass186_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112FA token=0x60112FA RVA=unavailable");
        }

        [Token(Token = "0x60112FB")]
        internal bool _003CCanApplyToBodyPart_003Eb__0(BodyPartHealHelper partHelper)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112FB token=0x60112FB RVA=unavailable");
        }
    }

    [Token(Token = "0x2002BD4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass189_0
    {
        [Token(Token = "0x400F0EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public EBodyPart[] priorityOrder;

        [Token(Token = "0x400F0ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int defaultPriority;

        [Token(Token = "0x60112FC")]
        public _003C_003Ec__DisplayClass189_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112FC token=0x60112FC RVA=unavailable");
        }

        [Token(Token = "0x60112FD")]
        internal int _003CPrioritizeBodyParts_003Eb__0(BodyPartHealHelper originObject)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112FD token=0x60112FD RVA=unavailable");
        }
    }

    [Token(Token = "0x2002BD5")]
    [CompilerGenerated]
    private sealed class _003CBodyPartsPriority_003Ed__188
        : IEnumerable<EBodyPart>,
            IEnumerable,
            IEnumerator<EBodyPart>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400F0EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private int _003C_003E1__state;

        [Token(Token = "0x400F0EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private EBodyPart _003C_003E2__current;

        [Token(Token = "0x400F0F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400F0F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseHealthController<TEffectType> _003C_003E4__this;

        [Token(Token = "0x400F0F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private HealthEffectsComponent healthEffects;

        [Token(Token = "0x400F0F3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public HealthEffectsComponent _003C_003E3__healthEffects;

        [Token(Token = "0x400F0F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private MedKitComponent medKit;

        [Token(Token = "0x400F0F5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public MedKitComponent _003C_003E3__medKit;

        [Token(Token = "0x400F0F6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private float itemResourceUsageMultiplier;

        [Token(Token = "0x400F0F7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float _003C_003E3__itemResourceUsageMultiplier;

        [Token(Token = "0x400F0F8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private IEnumerator<BodyPartHealHelper> _003C_003E7__wrap1;

        [Token(Token = "0x17002A0A")]
        private EBodyPart System_002ECollections_002EGeneric_002EIEnumerator_003CEBodyPart_003E_002ECurrent
        {
            [Token(Token = "0x6011302")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011302 token=0x6011302 RVA=unavailable"); }
        }

        [Token(Token = "0x17002A0B")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6011304")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011304 token=0x6011304 RVA=unavailable"); }
        }

        [Token(Token = "0x60112FE")]
        [DebuggerHidden]
        public _003CBodyPartsPriority_003Ed__188(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112FE token=0x60112FE RVA=unavailable");
        }

        [Token(Token = "0x60112FF")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112FF token=0x60112FF RVA=unavailable");
        }

        [Token(Token = "0x6011300")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011300 token=0x6011300 RVA=unavailable");
        }

        [Token(Token = "0x6011301")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011301 token=0x6011301 RVA=unavailable");
        }

        [Token(Token = "0x6011303")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011303 token=0x6011303 RVA=unavailable");
        }

        [Token(Token = "0x6011305")]
        [DebuggerHidden]
        private IEnumerator<EBodyPart> System_002ECollections_002EGeneric_002EIEnumerable_003CEBodyPart_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011305 token=0x6011305 RVA=unavailable");
        }

        [Token(Token = "0x6011306")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011306 token=0x6011306 RVA=unavailable");
        }
    }

    [Token(Token = "0x400F0AA")]
    private const string INCOMPATIBLE_ITEM_KEY = "Inventory/IncompatibleItem";

    [Token(Token = "0x400F0AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<IStimulatorBuff> m_StimulatorBuffEvent;

    [Token(Token = "0x400F0AC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<IStimulatorBuff> m_StimulatorBuffActivationEvent;

    [Token(Token = "0x400F0AD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private float FallSafeHeight__BackingField;

    [Token(Token = "0x400F0AE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private bool IsAlive__BackingField;

    [Token(Token = "0x400F0AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private bool MetabolismDisabled__BackingField;

    [Token(Token = "0x400F0B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private float _energyRate;

    [Token(Token = "0x400F0B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private float _hydrationRate;

    [Token(Token = "0x400F0B2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private float TemperatureRate__BackingField;

    [Token(Token = "0x400F0B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private float DamageCoeff__BackingField;

    [Token(Token = "0x400F0B4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private float _staminaCoeff;

    [Token(Token = "0x400F0B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private float DamageMultiplier__BackingField;

    [Token(Token = "0x400F0B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private int UpdateTime__BackingField;

    [Token(Token = "0x400F0B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected Action _unpauseEffectsAction;

    [Token(Token = "0x400F0B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected ObjectPool<EffectInfoStorage> _effectsInfoPool;

    [Token(Token = "0x400F0B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private float CarryingWeightAbsoluteModifier__BackingField;

    [Token(Token = "0x400F0BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private float CarryingWeightRelativeModifier__BackingField;

    [Token(Token = "0x400F0BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected readonly HealControllerLogger _logger;

    [Token(Token = "0x400F0BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected HealthValue _energy;

    [Token(Token = "0x400F0BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected HealthValue _hydration;

    [Token(Token = "0x400F0BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected HealthValue _temperature;

    [Token(Token = "0x400F0BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected HealthValue _poison;

    [Token(Token = "0x400F0C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected InventoryController _inventory;

    [Token(Token = "0x400F0C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected SkillManager _skills;

    [Token(Token = "0x400F0C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected float HealRate;

    [Token(Token = "0x400F0C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected float DamageRate;

    [Token(Token = "0x400F0C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected bool ImmuneToTearGas;

    [Token(Token = "0x400F0C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected bool CanHealTroughTearGas;

    [Token(Token = "0x400F0C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly Dictionary<EBodyPart, BodyPartState> _bodyState;

    [Token(Token = "0x400F0C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly Dictionary<EBodyPart, BodyPartHealHelper> _bodyPartHelpersIndex;

    [Token(Token = "0x400F0C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly Dictionary<EBodyPart, Dictionary<string, float>> _bodyPartEffects;

    [Token(Token = "0x400F0C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly List<BodyPartHealHelper> _bodyPartHelpers;

    [Token(Token = "0x400F0CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected readonly List<TEffectType> _effects;

    [Token(Token = "0x400F0CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly List<TEffectType> _manualUpdateEffects;

    [Token(Token = "0x170029F3")]
    public virtual float FallSafeHeight
    {
        [Token(Token = "0x601127E")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601127E token=0x601127E RVA=unavailable"); }
        [Token(Token = "0x601127F")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601127F token=0x601127F RVA=unavailable"); }
    }

    [Token(Token = "0x170029F4")]
    public bool IsAlive
    {
        [Token(Token = "0x6011280")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011280 token=0x6011280 RVA=unavailable"); }
        [Token(Token = "0x6011281")]
        [CompilerGenerated]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011281 token=0x6011281 RVA=unavailable");
        }
    }

    [Token(Token = "0x170029F5")]
    public ValueStruct Energy
    {
        [Token(Token = "0x6011282")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011282 token=0x6011282 RVA=unavailable"); }
    }

    [Token(Token = "0x170029F6")]
    public ValueStruct Hydration
    {
        [Token(Token = "0x6011283")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011283 token=0x6011283 RVA=unavailable"); }
    }

    [Token(Token = "0x170029F7")]
    public ValueStruct Temperature
    {
        [Token(Token = "0x6011284")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011284 token=0x6011284 RVA=unavailable"); }
    }

    [Token(Token = "0x170029F8")]
    public ValueStruct Poison
    {
        [Token(Token = "0x6011285")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011285 token=0x6011285 RVA=unavailable"); }
    }

    [Token(Token = "0x170029F9")]
    protected bool MetabolismDisabled
    {
        [Token(Token = "0x6011286")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011286 token=0x6011286 RVA=unavailable"); }
        [Token(Token = "0x6011287")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011287 token=0x6011287 RVA=unavailable"); }
    }

    [Token(Token = "0x170029FA")]
    public float EnergyRate
    {
        [Token(Token = "0x6011288")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011288 token=0x6011288 RVA=unavailable"); }
        [Token(Token = "0x6011289")]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011289 token=0x6011289 RVA=unavailable");
        }
    }

    [Token(Token = "0x170029FB")]
    public float HydrationRate
    {
        [Token(Token = "0x601128A")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601128A token=0x601128A RVA=unavailable"); }
        [Token(Token = "0x601128B")]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601128B token=0x601128B RVA=unavailable");
        }
    }

    [Token(Token = "0x170029FC")]
    public float TemperatureRate
    {
        [Token(Token = "0x601128C")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601128C token=0x601128C RVA=unavailable"); }
        [Token(Token = "0x601128D")]
        [CompilerGenerated]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601128D token=0x601128D RVA=unavailable");
        }
    }

    [Token(Token = "0x170029FD")]
    public float DamageCoeff
    {
        [Token(Token = "0x601128E")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601128E token=0x601128E RVA=unavailable"); }
        [Token(Token = "0x601128F")]
        [CompilerGenerated]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601128F token=0x601128F RVA=unavailable");
        }
    }

    [Token(Token = "0x170029FE")]
    public virtual float StaminaCoeff
    {
        [Token(Token = "0x6011290")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011290 token=0x6011290 RVA=unavailable"); }
        [Token(Token = "0x6011291")]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011291 token=0x6011291 RVA=unavailable");
        }
    }

    [Token(Token = "0x170029FF")]
    public float DamageMultiplier
    {
        [Token(Token = "0x6011292")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011292 token=0x6011292 RVA=unavailable"); }
        [Token(Token = "0x6011293")]
        [CompilerGenerated]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011293 token=0x6011293 RVA=unavailable");
        }
    }

    [Token(Token = "0x17002A00")]
    public int UpdateTime
    {
        [Token(Token = "0x6011294")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011294 token=0x6011294 RVA=unavailable"); }
        [Token(Token = "0x6011295")]
        [CompilerGenerated]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011295 token=0x6011295 RVA=unavailable");
        }
    }

    [Token(Token = "0x17002A01")]
    public float CarryingWeightAbsoluteModifier
    {
        [Token(Token = "0x6011297")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011297 token=0x6011297 RVA=unavailable"); }
        [Token(Token = "0x6011298")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011298 token=0x6011298 RVA=unavailable"); }
    }

    [Token(Token = "0x17002A02")]
    public float CarryingWeightRelativeModifier
    {
        [Token(Token = "0x6011299")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011299 token=0x6011299 RVA=unavailable"); }
        [Token(Token = "0x601129A")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601129A token=0x601129A RVA=unavailable"); }
    }

    [Token(Token = "0x17002A03")]
    public float HealthRate
    {
        [Token(Token = "0x601129B")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601129B token=0x601129B RVA=unavailable"); }
    }

    [Token(Token = "0x17002A04")]
    protected static GlobalConfiguration.HealthSettings _settings
    {
        [Token(Token = "0x601129C")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601129C token=0x601129C RVA=unavailable"); }
    }

    [Token(Token = "0x17002A05")]
    protected IReadOnlyList<TEffectType> Effects
    {
        [Token(Token = "0x601129D")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601129D token=0x601129D RVA=unavailable"); }
    }

    [Token(Token = "0x17002A06")]
    protected Dictionary<EBodyPart, BodyPartState> BodyState
    {
        [Token(Token = "0x601129E")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601129E token=0x601129E RVA=unavailable"); }
    }

    [Token(Token = "0x17002A07")]
    public HealthEffects BodyPartEffects
    {
        [Token(Token = "0x60112B6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112B6 token=0x60112B6 RVA=unavailable"); }
    }

    [Token(Token = "0x14000352")]
    public abstract event Action<IHealthEffect> EffectStartedEvent;

    [Token(Token = "0x14000353")]
    public abstract event Action<IHealthEffect> EffectUpdatedEvent;

    [Token(Token = "0x14000354")]
    public abstract event Action<IHealthEffect> EffectResidualEvent;

    [Token(Token = "0x14000355")]
    public abstract event Action<IHealthEffect> EffectRemovedEvent;

    [Token(Token = "0x14000356")]
    public abstract event Action<IHealthEffect> EffectAddedEvent;

    [Token(Token = "0x14000357")]
    public abstract event Action<IHealthEffect> EffectStatusUpdateEvent;

    [Token(Token = "0x14000358")]
    public abstract event Action<EBodyPart, float, DamageInfo> ApplyDamageEvent;

    [Token(Token = "0x14000359")]
    public abstract event Action<EBodyPart, float, DamageInfo> HealthChangedEvent;

    [Token(Token = "0x1400035A")]
    public abstract event Action<float, IHealthEffect> EnergyChangedEvent;

    [Token(Token = "0x1400035B")]
    public abstract event Action<float, IHealthEffect> HydrationChangedEvent;

    [Token(Token = "0x1400035C")]
    public abstract event Action<float> TemperatureChangedEvent;

    [Token(Token = "0x1400035D")]
    public abstract event Action<float> PoisonChangedEvent;

    [Token(Token = "0x1400035E")]
    public abstract event Action<EBodyPart, EDamageType> BodyPartDestroyedEvent;

    [Token(Token = "0x1400035F")]
    public abstract event Action<EBodyPart, ValueStruct> BodyPartRestoredEvent;

    [Token(Token = "0x14000360")]
    public abstract event Action<IHealthEffect> HealerDoneEvent;

    [Token(Token = "0x14000361")]
    public abstract event Action<EDamageType> DiedEvent;

    [Token(Token = "0x14000362")]
    public abstract event Action<Vector3, float, float> BurnEyesEvent;

    [Token(Token = "0x14000363")]
    public event Action<IStimulatorBuff> StimulatorBuffEvent
    {
        [Token(Token = "0x601127A")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601127A token=0x601127A RVA=unavailable"); }
        [Token(Token = "0x601127B")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601127B token=0x601127B RVA=unavailable"); }
    }

    [Token(Token = "0x14000364")]
    public event Action<IStimulatorBuff> StimulatorBuffActivationEvent
    {
        [Token(Token = "0x601127C")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601127C token=0x601127C RVA=unavailable"); }
        [Token(Token = "0x601127D")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601127D token=0x601127D RVA=unavailable"); }
    }

    [Token(Token = "0x6011296")]
    public void UnpauseAllEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011296 token=0x6011296 RVA=unavailable");
    }

    [Token(Token = "0x601129F")]
    protected virtual bool RemoveEffectFromList(TEffectType effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601129F token=0x601129F RVA=unavailable");
    }

    [Token(Token = "0x60112A0")]
    protected void RemoveEffectFromBodyPart(TEffectType effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112A0 token=0x60112A0 RVA=unavailable");
    }

    [Token(Token = "0x60112A1")]
    protected void AddEffectForBodyPart(TEffectType effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112A1 token=0x60112A1 RVA=unavailable");
    }

    [Token(Token = "0x60112A2")]
    protected void AddBodyState(EBodyPart bodyPart, BodyPartState bodyState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112A2 token=0x60112A2 RVA=unavailable");
    }

    [Token(Token = "0x60112A3")]
    protected virtual void AddEffectToList(TEffectType effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112A3 token=0x60112A3 RVA=unavailable");
    }

    [Token(Token = "0x60112A4")]
    protected void ChangeHealthRate(float oldDelta, float newDelta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112A4 token=0x60112A4 RVA=unavailable");
    }

    [Token(Token = "0x60112A5")]
    protected void UpdateWeightModifier()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112A5 token=0x60112A5 RVA=unavailable");
    }

    [Token(Token = "0x60112A6")]
    public ValueStruct GetBodyPartHealth(EBodyPart bodyPart, bool rounded = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112A6 token=0x60112A6 RVA=unavailable");
    }

    [Token(Token = "0x60112A7")]
    public bool IsBodyPartBroken(EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112A7 token=0x60112A7 RVA=unavailable");
    }

    [Token(Token = "0x60112A8")]
    public bool IsBodyPartDestroyed(EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112A8 token=0x60112A8 RVA=unavailable");
    }

    [Token(Token = "0x60112A9")]
    public void GetBodyPartsInCriticalCondition(float threshold, out int all, out int vital)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112A9 token=0x60112A9 RVA=unavailable");
    }

    [Token(Token = "0x60112AA")]
    public virtual void SetEncumbered(bool encumbered)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112AA token=0x60112AA RVA=unavailable");
    }

    [Token(Token = "0x60112AB")]
    public virtual void SetOverEncumbered(bool encumbered)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112AB token=0x60112AB RVA=unavailable");
    }

    [Token(Token = "0x60112AC")]
    public virtual void AddFatigue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112AC token=0x60112AC RVA=unavailable");
    }

    [Token(Token = "0x60112AD")]
    public virtual void AddImmunityNotificationEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112AD token=0x60112AD RVA=unavailable");
    }

    [Token(Token = "0x60112AE")]
    public TEffect FindExistingEffect<TEffect>([Optional] [MetadataOffset(Offset = "0x10F546")] EBodyPart bodyPart)
        where TEffect : IHealthEffect
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112AE token=0x60112AE RVA=unavailable");
    }

    [Token(Token = "0x60112AF")]
    protected IEnumerable<TEffect> FindExistingEffects<TEffect>([Optional] [MetadataOffset(Offset = "0x10F547")] EBodyPart bodyPart)
        where TEffect : IHealthEffect
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112AF token=0x60112AF RVA=unavailable");
    }

    [Token(Token = "0x60112B0")]
    public TEffect FindActiveEffect<TEffect>([Optional] [MetadataOffset(Offset = "0x10F548")] EBodyPart bodyPart)
        where TEffect : IHealthEffect
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112B0 token=0x60112B0 RVA=unavailable");
    }

    [Token(Token = "0x60112B1")]
    public IEnumerable<TEffect> FindActiveEffects<TEffect>([Optional] [MetadataOffset(Offset = "0x10F549")] EBodyPart bodyPart)
        where TEffect : IHealthEffect
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112B1 token=0x60112B1 RVA=unavailable");
    }

    [Token(Token = "0x60112B2")]
    public IEnumerable<IHealthEffect> GetAllActiveEffects([Optional] [MetadataOffset(Offset = "0x10F54A")] EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112B2 token=0x60112B2 RVA=unavailable");
    }

    [Token(Token = "0x60112B3")]
    public IEnumerable<IHealthEffect> GetAllEffects([Optional] [MetadataOffset(Offset = "0x10F54B")] EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112B3 token=0x60112B3 RVA=unavailable");
    }

    [Token(Token = "0x60112B4")]
    public IEnumerable<IHealthEffect> GetAllEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112B4 token=0x60112B4 RVA=unavailable");
    }

    [Token(Token = "0x60112B5")]
    public IEnumerable<IHealthEffect> GetAllResidualEffects([Optional] [MetadataOffset(Offset = "0x10F54C")] EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112B5 token=0x60112B5 RVA=unavailable");
    }

    [Token(Token = "0x60112B7")]
    public bool IsItemForHealing(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112B7 token=0x60112B7 RVA=unavailable");
    }

    [Token(Token = "0x60112B8")]
    public virtual bool TryTriggerTearGasCoughIfNeeded(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112B8 token=0x60112B8 RVA=unavailable");
    }

    [Token(Token = "0x60112B9")]
    public abstract bool ApplyItem(Item item, OneAndList<EBodyPart> bodyPart, [Optional] float? amount);

    [Token(Token = "0x60112BA")]
    public abstract bool ApplyItem(Item item, EBodyPart bodyPart, [Optional] float? amount);

    [Token(Token = "0x60112BB")]
    public abstract void CancelApplyingItem();

    [Token(Token = "0x60112BC")]
    protected abstract void ManualEffectUpdate(TEffectType effect, float deltaTime);

    [Token(Token = "0x60112BD")]
    public virtual void ManualUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112BD token=0x60112BD RVA=unavailable");
    }

    [Token(Token = "0x60112BE")]
    protected void StimulatorBuffEventCall(IStimulatorBuff buff, bool isUpdateCall = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112BE token=0x60112BE RVA=unavailable");
    }

    [Token(Token = "0x60112BF")]
    public void PropagateAllEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112BF token=0x60112BF RVA=unavailable");
    }

    [Token(Token = "0x60112C0")]
    public virtual Profile.HealthInfo Store([Optional] Profile.HealthInfo health)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112C0 token=0x60112C0 RVA=unavailable");
    }

    [Token(Token = "0x60112C1")]
    public virtual string[] ActiveBuffsNames()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112C1 token=0x60112C1 RVA=unavailable");
    }

    [Token(Token = "0x60112C2")]
    public IResult HasPartsToApply(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112C2 token=0x60112C2 RVA=unavailable");
    }

    [Token(Token = "0x60112C3")]
    public virtual bool CanApplyItem(Item item, EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112C3 token=0x60112C3 RVA=unavailable");
    }

    [Token(Token = "0x60112C4")]
    protected virtual bool TryGetBodyPartToApply(Item item, EBodyPart bodyPart, out EBodyPart? damagedBodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112C4 token=0x60112C4 RVA=unavailable");
    }

    [Token(Token = "0x60112C5")]
    public OneAndList<EBodyPart> BodyPartsPriority(Item item, bool continuousHealEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112C5 token=0x60112C5 RVA=unavailable");
    }

    [Token(Token = "0x60112C6")]
    private bool TryGetBodyPartToApply(Item item, EBodyPart bodyPart, bool fastSearch, out EBodyPart? damagedBodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112C6 token=0x60112C6 RVA=unavailable");
    }

    [Token(Token = "0x60112C7")]
    private bool CanApplyToBodyPart(
        HealthEffectsComponent healthEffects,
        MedKitComponent medKit,
        EBodyPart bodyPart,
        float itemResourceUsageMultiplier
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112C7 token=0x60112C7 RVA=unavailable");
    }

    [Token(Token = "0x60112C8")]
    private EBodyPart? GetBodyPartToApply(
        HealthEffectsComponent healthEffects,
        MedKitComponent medKit,
        EBodyPart bodyPart,
        float itemResourceUsageMultiplier
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112C8 token=0x60112C8 RVA=unavailable");
    }

    [Token(Token = "0x60112C9")]
    [IteratorStateMachine(typeof(BaseHealthController<>._003CBodyPartsPriority_003Ed__188))]
    private IEnumerable<EBodyPart> BodyPartsPriority(
        HealthEffectsComponent healthEffects,
        [CanBeNull] MedKitComponent medKit,
        float itemResourceUsageMultiplier
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112C9 token=0x60112C9 RVA=unavailable");
    }

    [Token(Token = "0x60112CA")]
    private IEnumerable<BodyPartHealHelper> PrioritizeBodyParts(IEnumerable<BodyPartHealHelper> originList, EBodyPart[] priorityOrder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112CA token=0x60112CA RVA=unavailable");
    }

    [Token(Token = "0x60112CB")]
    private IResult ReadyToApplyItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112CB token=0x60112CB RVA=unavailable");
    }

    [Token(Token = "0x60112CC")]
    protected float ResolveFoodDrinkUseAmount(Item item, FoodDrinkComponent foodDrink, float? amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112CC token=0x60112CC RVA=unavailable");
    }

    [Token(Token = "0x60112CD")]
    protected float GetItemResourceUsageMultiplier(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112CD token=0x60112CD RVA=unavailable");
    }

    [Token(Token = "0x60112CE")]
    public void DisableMetabolism()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112CE token=0x60112CE RVA=unavailable");
    }

    [Token(Token = "0x60112CF")]
    public void SyncEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112CF token=0x60112CF RVA=unavailable");
    }

    [Token(Token = "0x60112D0")]
    protected BaseHealthController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112D0 token=0x60112D0 RVA=unavailable");
    }

    [Token(Token = "0x60112D1")]
    [CompilerGenerated]
    private ref float _003CChangeHealthRate_003Eg__GetRate_007C149_0(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112D1 token=0x60112D1 RVA=unavailable");
    }

    [Token(Token = "0x60112D2")]
    [CompilerGenerated]
    internal static bool _003CTryGetBodyPartToApply_003Eg__BodyPartToResult_007C185_0(EBodyPart? part, out EBodyPart? result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060112D2 token=0x60112D2 RVA=unavailable");
    }
}
