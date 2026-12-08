// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GameTriggers;

[Token(Token = "0x200331A")]
public class HandlerEffect : MonoBehaviour, ITriggerEntity
{
    [Token(Token = "0x200331B")]
    public interface IEffectApplier
    {
        [Token(Token = "0x6013624")]
        void Apply(ActiveHealthController healthController);
    }

    [Serializable]
    [Token(Token = "0x200331C")]
    public struct PanicMassFireApplier : IEffectApplier
    {
        [Token(Token = "0x40106EF")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private bool _;

        [Token(Token = "0x6013625")]
        [Address(RVA = "0x1231E80", Offset = "0x1230880", VA = "0x181231E80", Slot = "4")]
        public void Apply(ActiveHealthController healthController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013625 token=0x6013625 RVA=0x1231E80");
        }
    }

    [Serializable]
    [Token(Token = "0x200331D")]
    public struct HeavyBleedingApplier : IEffectApplier
    {
        [Token(Token = "0x40106F0")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private EBodyPart _bodyPart;

        [Token(Token = "0x6013626")]
        [Address(RVA = "0x1231EA0", Offset = "0x12308A0", VA = "0x181231EA0", Slot = "4")]
        public void Apply(ActiveHealthController healthController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013626 token=0x6013626 RVA=0x1231EA0");
        }
    }

    [Serializable]
    [Token(Token = "0x200331E")]
    public struct LightBleedingApplier : IEffectApplier
    {
        [Token(Token = "0x40106F1")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private EBodyPart _bodyPart;

        [Token(Token = "0x6013627")]
        [Address(RVA = "0x1231F10", Offset = "0x1230910", VA = "0x181231F10", Slot = "4")]
        public void Apply(ActiveHealthController healthController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013627 token=0x6013627 RVA=0x1231F10");
        }
    }

    [Serializable]
    [Token(Token = "0x200331F")]
    public struct ChronicStaminaFatigueApplier : IEffectApplier
    {
        [Token(Token = "0x40106F2")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private bool _;

        [Token(Token = "0x6013628")]
        [Address(RVA = "0x1231F80", Offset = "0x1230980", VA = "0x181231F80", Slot = "4")]
        public void Apply(ActiveHealthController healthController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013628 token=0x6013628 RVA=0x1231F80");
        }
    }

    [Serializable]
    [Token(Token = "0x2003320")]
    public struct ContusionApplier : IEffectApplier
    {
        [Token(Token = "0x40106F3")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private float _applyTime;

        [Token(Token = "0x40106F4")]
        [FieldOffset(Offset = "0x4")]
        [SerializeField]
        private float _applyStrength;

        [Token(Token = "0x6013629")]
        [Address(RVA = "0x1231FB0", Offset = "0x12309B0", VA = "0x181231FB0", Slot = "4")]
        public void Apply(ActiveHealthController healthController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013629 token=0x6013629 RVA=0x1231FB0");
        }
    }

    [Serializable]
    [Token(Token = "0x2003321")]
    public struct DisorientationApplier : IEffectApplier
    {
        [Token(Token = "0x40106F5")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private float _applyTime;

        [Token(Token = "0x601362A")]
        [Address(RVA = "0x1231FE0", Offset = "0x12309E0", VA = "0x181231FE0", Slot = "4")]
        public void Apply(ActiveHealthController healthController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601362A token=0x601362A RVA=0x1231FE0");
        }
    }

    [Serializable]
    [Token(Token = "0x2003322")]
    public struct EnduranceApplier : IEffectApplier
    {
        [Token(Token = "0x40106F6")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private bool _;

        [Token(Token = "0x601362B")]
        [Address(RVA = "0x1232010", Offset = "0x1230A10", VA = "0x181232010", Slot = "4")]
        public void Apply(ActiveHealthController healthController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601362B token=0x601362B RVA=0x1232010");
        }
    }

    [Serializable]
    [Token(Token = "0x2003323")]
    public struct FractureApplier : IEffectApplier
    {
        [Token(Token = "0x40106F7")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private EBodyPart _bodyPart;

        [Token(Token = "0x601362C")]
        [Address(RVA = "0x1232040", Offset = "0x1230A40", VA = "0x181232040", Slot = "4")]
        public void Apply(ActiveHealthController healthController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601362C token=0x601362C RVA=0x1232040");
        }
    }

    [Serializable]
    [Token(Token = "0x2003324")]
    public struct RestoreFullHealthsApplier : IEffectApplier
    {
        [Token(Token = "0x40106F8")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private bool _;

        [Token(Token = "0x601362D")]
        [Address(RVA = "0x1232070", Offset = "0x1230A70", VA = "0x181232070", Slot = "4")]
        public void Apply(ActiveHealthController healthController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601362D token=0x601362D RVA=0x1232070");
        }
    }

    [Serializable]
    [Token(Token = "0x2003325")]
    public struct HealthBoostApplier : IEffectApplier
    {
        [Token(Token = "0x40106F9")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private float _bodyPartHpPerSecond;

        [Token(Token = "0x601362E")]
        [Address(RVA = "0x1232090", Offset = "0x1230A90", VA = "0x181232090", Slot = "4")]
        public void Apply(ActiveHealthController healthController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601362E token=0x601362E RVA=0x1232090");
        }
    }

    [Serializable]
    [Token(Token = "0x2003326")]
    public struct ImmunityPreventedNegativeEffectApplier : IEffectApplier
    {
        [Token(Token = "0x40106FA")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private bool _;

        [Token(Token = "0x601362F")]
        [Address(RVA = "0x12320C0", Offset = "0x1230AC0", VA = "0x1812320C0", Slot = "4")]
        public void Apply(ActiveHealthController healthController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601362F token=0x601362F RVA=0x12320C0");
        }
    }

    [Serializable]
    [Token(Token = "0x2003327")]
    public struct IntoxicationApplier : IEffectApplier
    {
        [Token(Token = "0x40106FB")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private bool _;

        [Token(Token = "0x6013630")]
        [Address(RVA = "0x12320F0", Offset = "0x1230AF0", VA = "0x1812320F0", Slot = "4")]
        public void Apply(ActiveHealthController healthController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013630 token=0x6013630 RVA=0x12320F0");
        }
    }

    [Serializable]
    [Token(Token = "0x2003328")]
    public struct MisfireEffectHealth : IEffectApplier
    {
        [Token(Token = "0x40106FC")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private float _workTime;

        [Token(Token = "0x6013631")]
        [Address(RVA = "0x1232110", Offset = "0x1230B10", VA = "0x181232110", Slot = "4")]
        public void Apply(ActiveHealthController healthController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013631 token=0x6013631 RVA=0x1232110");
        }
    }

    [Serializable]
    [Token(Token = "0x2003329")]
    public struct OverEncumberedApplier : IEffectApplier
    {
        [Token(Token = "0x40106FD")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private bool _state;

        [Token(Token = "0x6013632")]
        [Address(RVA = "0x1232190", Offset = "0x1230B90", VA = "0x181232190", Slot = "4")]
        public void Apply(ActiveHealthController healthController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013632 token=0x6013632 RVA=0x1232190");
        }
    }

    [Serializable]
    [Token(Token = "0x200332A")]
    public struct PainKillerApplier : IEffectApplier
    {
        [Token(Token = "0x40106FE")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private bool _;

        [Token(Token = "0x6013633")]
        [Address(RVA = "0x12321C0", Offset = "0x1230BC0", VA = "0x1812321C0", Slot = "4")]
        public void Apply(ActiveHealthController healthController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013633 token=0x6013633 RVA=0x12321C0");
        }
    }

    [Serializable]
    [Token(Token = "0x200332B")]
    public struct RadExposureApplier : IEffectApplier
    {
        [Token(Token = "0x40106FF")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private bool _;

        [Token(Token = "0x6013634")]
        [Address(RVA = "0x12321E0", Offset = "0x1230BE0", VA = "0x1812321E0", Slot = "4")]
        public void Apply(ActiveHealthController healthController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013634 token=0x6013634 RVA=0x12321E0");
        }
    }

    [Serializable]
    [Token(Token = "0x200332C")]
    public struct SandingScreenApplier : IEffectApplier
    {
        [Token(Token = "0x4010700")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private float _applyTime;

        [Token(Token = "0x6013635")]
        [Address(RVA = "0x1232200", Offset = "0x1230C00", VA = "0x181232200", Slot = "4")]
        public void Apply(ActiveHealthController healthController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013635 token=0x6013635 RVA=0x1232200");
        }
    }

    [Serializable]
    [Token(Token = "0x200332D")]
    public struct AddStaminaZeroEffectApplier : IEffectApplier
    {
        [Token(Token = "0x4010701")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private float _applyTime;

        [Token(Token = "0x6013636")]
        [Address(RVA = "0x1232230", Offset = "0x1230C30", VA = "0x181232230", Slot = "4")]
        public void Apply(ActiveHealthController healthController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013636 token=0x6013636 RVA=0x1232230");
        }
    }

    [Serializable]
    [Token(Token = "0x200332E")]
    public struct DoWoundApplier : IEffectApplier
    {
        [Token(Token = "0x4010702")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private float _value;

        [Token(Token = "0x4010703")]
        [FieldOffset(Offset = "0x4")]
        [SerializeField]
        private EBodyPart _bodyPart;

        [Token(Token = "0x6013637")]
        [Address(RVA = "0x12322A0", Offset = "0x1230CA0", VA = "0x1812322A0", Slot = "4")]
        public void Apply(ActiveHealthController healthController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013637 token=0x6013637 RVA=0x12322A0");
        }
    }

    [Serializable]
    [Token(Token = "0x200332F")]
    public struct RemoveAllEffects : IEffectApplier
    {
        [Token(Token = "0x4010704")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private EBodyPart[] _bodyParts;

        [Token(Token = "0x6013638")]
        [Address(RVA = "0x12322D0", Offset = "0x1230CD0", VA = "0x1812322D0", Slot = "4")]
        public void Apply(ActiveHealthController healthController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013638 token=0x6013638 RVA=0x12322D0");
        }
    }

    [Serializable]
    [Token(Token = "0x2003330")]
    public struct EffectsSet
    {
        [Token(Token = "0x2003331")]
        [CompilerGenerated]
        private sealed class _003Cget_Effects_003Ed__21
            : IEnumerable<IEffectApplier>,
                IEnumerable,
                IEnumerator<IEffectApplier>,
                IEnumerator,
                IDisposable
        {
            [Token(Token = "0x4010719")]
            [FieldOffset(Offset = "0x10")]
            private int _003C_003E1__state;

            [Token(Token = "0x401071A")]
            [FieldOffset(Offset = "0x18")]
            private IEffectApplier _003C_003E2__current;

            [Token(Token = "0x401071B")]
            [FieldOffset(Offset = "0x20")]
            private int _003C_003El__initialThreadId;

            [Token(Token = "0x401071C")]
            [FieldOffset(Offset = "0x28")]
            public EffectsSet _003C_003E4__this;

            [Token(Token = "0x401071D")]
            [FieldOffset(Offset = "0xC8")]
            public EffectsSet _003C_003E3___003C_003E4__this;

            [Token(Token = "0x401071E")]
            [FieldOffset(Offset = "0x168")]
            private RemoveAllEffects[] _003C_003E7__wrap1;

            [Token(Token = "0x401071F")]
            [FieldOffset(Offset = "0x170")]
            private int _003C_003E7__wrap2;

            [Token(Token = "0x4010720")]
            [FieldOffset(Offset = "0x178")]
            private DoWoundApplier[] _003C_003E7__wrap3;

            [Token(Token = "0x4010721")]
            [FieldOffset(Offset = "0x180")]
            private AddStaminaZeroEffectApplier[] _003C_003E7__wrap4;

            [Token(Token = "0x4010722")]
            [FieldOffset(Offset = "0x188")]
            private SandingScreenApplier[] _003C_003E7__wrap5;

            [Token(Token = "0x4010723")]
            [FieldOffset(Offset = "0x190")]
            private RadExposureApplier[] _003C_003E7__wrap6;

            [Token(Token = "0x4010724")]
            [FieldOffset(Offset = "0x198")]
            private PainKillerApplier[] _003C_003E7__wrap7;

            [Token(Token = "0x4010725")]
            [FieldOffset(Offset = "0x1A0")]
            private OverEncumberedApplier[] _003C_003E7__wrap8;

            [Token(Token = "0x4010726")]
            [FieldOffset(Offset = "0x1A8")]
            private MisfireEffectHealth[] _003C_003E7__wrap9;

            [Token(Token = "0x4010727")]
            [FieldOffset(Offset = "0x1B0")]
            private IntoxicationApplier[] _003C_003E7__wrap10;

            [Token(Token = "0x4010728")]
            [FieldOffset(Offset = "0x1B8")]
            private ImmunityPreventedNegativeEffectApplier[] _003C_003E7__wrap11;

            [Token(Token = "0x4010729")]
            [FieldOffset(Offset = "0x1C0")]
            private HealthBoostApplier[] _003C_003E7__wrap12;

            [Token(Token = "0x401072A")]
            [FieldOffset(Offset = "0x1C8")]
            private RestoreFullHealthsApplier[] _003C_003E7__wrap13;

            [Token(Token = "0x401072B")]
            [FieldOffset(Offset = "0x1D0")]
            private FractureApplier[] _003C_003E7__wrap14;

            [Token(Token = "0x401072C")]
            [FieldOffset(Offset = "0x1D8")]
            private EnduranceApplier[] _003C_003E7__wrap15;

            [Token(Token = "0x401072D")]
            [FieldOffset(Offset = "0x1E0")]
            private DisorientationApplier[] _003C_003E7__wrap16;

            [Token(Token = "0x401072E")]
            [FieldOffset(Offset = "0x1E8")]
            private ContusionApplier[] _003C_003E7__wrap17;

            [Token(Token = "0x401072F")]
            [FieldOffset(Offset = "0x1F0")]
            private ChronicStaminaFatigueApplier[] _003C_003E7__wrap18;

            [Token(Token = "0x4010730")]
            [FieldOffset(Offset = "0x1F8")]
            private LightBleedingApplier[] _003C_003E7__wrap19;

            [Token(Token = "0x4010731")]
            [FieldOffset(Offset = "0x200")]
            private HeavyBleedingApplier[] _003C_003E7__wrap20;

            [Token(Token = "0x4010732")]
            [FieldOffset(Offset = "0x208")]
            private PanicMassFireApplier[] _003C_003E7__wrap21;

            [Token(Token = "0x17003217")]
            private IEffectApplier System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EGameTriggers_002EHandlerEffect_002EIEffectApplier_003E_002ECurrent
            {
                [Token(Token = "0x601363D")]
                [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
                [DebuggerHidden]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601363D token=0x601363D RVA=0x765DD0"); }
            }

            [Token(Token = "0x17003218")]
            private object System_002ECollections_002EIEnumerator_002ECurrent
            {
                [Token(Token = "0x601363F")]
                [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
                [DebuggerHidden]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601363F token=0x601363F RVA=0x765DD0"); }
            }

            [Token(Token = "0x601363A")]
            [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
            [DebuggerHidden]
            public _003Cget_Effects_003Ed__21(int _003C_003E1__state)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601363A token=0x601363A RVA=0x76B320");
            }

            [Token(Token = "0x601363B")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
            [DebuggerHidden]
            private void System_002EIDisposable_002EDispose()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601363B token=0x601363B RVA=0x6C2000");
            }

            [Token(Token = "0x601363C")]
            [Address(RVA = "0x12324D0", Offset = "0x1230ED0", VA = "0x1812324D0", Slot = "8")]
            private bool MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601363C token=0x601363C RVA=0x12324D0");
            }

            [Token(Token = "0x601363E")]
            [Address(RVA = "0x1233460", Offset = "0x1231E60", VA = "0x181233460", Slot = "10")]
            [DebuggerHidden]
            private void System_002ECollections_002EIEnumerator_002EReset()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601363E token=0x601363E RVA=0x1233460");
            }

            [Token(Token = "0x6013640")]
            [Address(RVA = "0x12334A0", Offset = "0x1231EA0", VA = "0x1812334A0", Slot = "4")]
            [DebuggerHidden]
            private IEnumerator<IEffectApplier> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EGameTriggers_002EHandlerEffect_002EIEffectApplier_003E_002EGetEnumerator()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013640 token=0x6013640 RVA=0x12334A0");
            }

            [Token(Token = "0x6013641")]
            [Address(RVA = "0x12334A0", Offset = "0x1231EA0", VA = "0x1812334A0", Slot = "5")]
            [DebuggerHidden]
            private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013641 token=0x6013641 RVA=0x12334A0");
            }
        }

        [Token(Token = "0x4010705")]
        [FieldOffset(Offset = "0x0")]
        public RemoveAllEffects[] RemoveAll;

        [Token(Token = "0x4010706")]
        [FieldOffset(Offset = "0x8")]
        public DoWoundApplier[] DoWound;

        [Token(Token = "0x4010707")]
        [FieldOffset(Offset = "0x10")]
        public AddStaminaZeroEffectApplier[] AddStamina;

        [Token(Token = "0x4010708")]
        [FieldOffset(Offset = "0x18")]
        public SandingScreenApplier[] Sanding;

        [Token(Token = "0x4010709")]
        [FieldOffset(Offset = "0x20")]
        public RadExposureApplier[] RadExposure;

        [Token(Token = "0x401070A")]
        [FieldOffset(Offset = "0x28")]
        public PainKillerApplier[] PainKiller;

        [Token(Token = "0x401070B")]
        [FieldOffset(Offset = "0x30")]
        public OverEncumberedApplier[] OverEncumbered;

        [Token(Token = "0x401070C")]
        [FieldOffset(Offset = "0x38")]
        public MisfireEffectHealth[] Misfire;

        [Token(Token = "0x401070D")]
        [FieldOffset(Offset = "0x40")]
        public IntoxicationApplier[] Intoxication;

        [Token(Token = "0x401070E")]
        [FieldOffset(Offset = "0x48")]
        public ImmunityPreventedNegativeEffectApplier[] ImmunityPrevented;

        [Token(Token = "0x401070F")]
        [FieldOffset(Offset = "0x50")]
        public HealthBoostApplier[] HealthBoost;

        [Token(Token = "0x4010710")]
        [FieldOffset(Offset = "0x58")]
        public RestoreFullHealthsApplier[] RestoreFullHealths;

        [Token(Token = "0x4010711")]
        [FieldOffset(Offset = "0x60")]
        public FractureApplier[] Fracture;

        [Token(Token = "0x4010712")]
        [FieldOffset(Offset = "0x68")]
        public EnduranceApplier[] Endurance;

        [Token(Token = "0x4010713")]
        [FieldOffset(Offset = "0x70")]
        public DisorientationApplier[] Disorientation;

        [Token(Token = "0x4010714")]
        [FieldOffset(Offset = "0x78")]
        public ContusionApplier[] Contusion;

        [Token(Token = "0x4010715")]
        [FieldOffset(Offset = "0x80")]
        public ChronicStaminaFatigueApplier[] ChronicStamina;

        [Token(Token = "0x4010716")]
        [FieldOffset(Offset = "0x88")]
        public LightBleedingApplier[] LightBleeding;

        [Token(Token = "0x4010717")]
        [FieldOffset(Offset = "0x90")]
        public HeavyBleedingApplier[] HeavyBleeding;

        [Token(Token = "0x4010718")]
        [FieldOffset(Offset = "0x98")]
        public PanicMassFireApplier[] PanicMassFire;

        [Token(Token = "0x17003216")]
        public IEnumerable<IEffectApplier> Effects
        {
            [Token(Token = "0x6013639")]
            [Address(RVA = "0x1232350", Offset = "0x1230D50", VA = "0x181232350")]
            [IteratorStateMachine(typeof(_003Cget_Effects_003Ed__21))]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013639 token=0x6013639 RVA=0x1232350"); }
        }
    }

    [Token(Token = "0x2003332")]
    [CompilerGenerated]
    private sealed class _003Cget_InputTriggerIds_003Ed__28
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4010733")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010734")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x4010735")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4010736")]
        [FieldOffset(Offset = "0x28")]
        public HandlerEffect _003C_003E4__this;

        [Token(Token = "0x17003219")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x6013645")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013645 token=0x6013645 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700321A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013647")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013647 token=0x6013647 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6013642")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_InputTriggerIds_003Ed__28(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013642 token=0x6013642 RVA=0x76B320");
        }

        [Token(Token = "0x6013643")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013643 token=0x6013643 RVA=0x6C2000");
        }

        [Token(Token = "0x6013644")]
        [Address(RVA = "0x122D110", Offset = "0x122BB10", VA = "0x18122D110", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013644 token=0x6013644 RVA=0x122D110");
        }

        [Token(Token = "0x6013646")]
        [Address(RVA = "0x1233650", Offset = "0x1232050", VA = "0x181233650", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013646 token=0x6013646 RVA=0x1233650");
        }

        [Token(Token = "0x6013648")]
        [Address(RVA = "0x1233690", Offset = "0x1232090", VA = "0x181233690", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013648 token=0x6013648 RVA=0x1233690");
        }

        [Token(Token = "0x6013649")]
        [Address(RVA = "0x1233690", Offset = "0x1232090", VA = "0x181233690", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013649 token=0x6013649 RVA=0x1233690");
        }
    }

    [Token(Token = "0x2003333")]
    [CompilerGenerated]
    private sealed class _003Cget_OutputTriggerIds_003Ed__30
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4010737")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010738")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x4010739")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x1700321B")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x601364D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601364D token=0x601364D RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700321C")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601364F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601364F token=0x601364F RVA=0x765DD0"); }
        }

        [Token(Token = "0x601364A")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_OutputTriggerIds_003Ed__30(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601364A token=0x601364A RVA=0x76B320");
        }

        [Token(Token = "0x601364B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601364B token=0x601364B RVA=0x6C2000");
        }

        [Token(Token = "0x601364C")]
        [Address(RVA = "0x117AC60", Offset = "0x1179660", VA = "0x18117AC60", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601364C token=0x601364C RVA=0x117AC60");
        }

        [Token(Token = "0x601364E")]
        [Address(RVA = "0x1233760", Offset = "0x1232160", VA = "0x181233760", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601364E token=0x601364E RVA=0x1233760");
        }

        [Token(Token = "0x6013650")]
        [Address(RVA = "0x12337A0", Offset = "0x12321A0", VA = "0x1812337A0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013650 token=0x6013650 RVA=0x12337A0");
        }

        [Token(Token = "0x6013651")]
        [Address(RVA = "0x12337A0", Offset = "0x12321A0", VA = "0x1812337A0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013651 token=0x6013651 RVA=0x12337A0");
        }
    }

    [Token(Token = "0x40106EC")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _chance;

    [Token(Token = "0x40106ED")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private string _triggerId;

    [Token(Token = "0x40106EE")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private EffectsSet _effects;

    [Token(Token = "0x17003212")]
    public IEnumerable<string> InputTriggerIds
    {
        [Token(Token = "0x601361E")]
        [Address(RVA = "0x1231CF0", Offset = "0x12306F0", VA = "0x181231CF0", Slot = "4")]
        [IteratorStateMachine(typeof(_003Cget_InputTriggerIds_003Ed__28))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601361E token=0x601361E RVA=0x1231CF0"); }
    }

    [Token(Token = "0x17003213")]
    public IEnumerable<string> OutputTriggerIds
    {
        [Token(Token = "0x601361F")]
        [Address(RVA = "0x1231DA0", Offset = "0x12307A0", VA = "0x181231DA0", Slot = "5")]
        [IteratorStateMachine(typeof(_003Cget_OutputTriggerIds_003Ed__30))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601361F token=0x601361F RVA=0x1231DA0"); }
    }

    [Token(Token = "0x17003214")]
    public bool IsClientAuthority
    {
        [Token(Token = "0x6013620")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x06013620 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17003215")]
    public GameObject GameObject
    {
        [Token(Token = "0x6013621")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013621 token=0x6013621 RVA=0x1229920"); }
    }

    [Token(Token = "0x601361C")]
    [Address(RVA = "0x1231870", Offset = "0x1230270", VA = "0x181231870")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601361C token=0x601361C RVA=0x1231870");
    }

    [Token(Token = "0x601361D")]
    [Address(RVA = "0x1231920", Offset = "0x1230320", VA = "0x181231920")]
    private void HandleEvent(TriggerEvent triggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601361D token=0x601361D RVA=0x1231920");
    }

    [Token(Token = "0x6013622")]
    [Address(RVA = "0x1231DF0", Offset = "0x12307F0", VA = "0x181231DF0", Slot = "6")]
    public bool TryRenameId(string oldId, string newId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013622 token=0x6013622 RVA=0x1231DF0");
    }

    [Token(Token = "0x6013623")]
    [Address(RVA = "0xDFFFB0", Offset = "0xDFE9B0", VA = "0x180DFFFB0")]
    public HandlerEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013623 token=0x6013623 RVA=0xDFFFB0");
    }
}
