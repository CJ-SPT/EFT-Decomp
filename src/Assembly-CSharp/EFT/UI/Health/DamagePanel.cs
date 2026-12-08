// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.Ballistics;
using EFT.HealthSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Health;

[Token(Token = "0x2003F83")]
public class DamagePanel : UIElement
{
    [Token(Token = "0x2003F84")]
    private sealed class BodyPartDamageList : List<DamageStats>
    {
        [Token(Token = "0x401498B")]
        [FieldOffset(Offset = "0x28")]
        public readonly DamageStats.EDamageResult ResultType;

        [Token(Token = "0x601839C")]
        [Address(RVA = "0x18D7650", Offset = "0x18D6050", VA = "0x1818D7650")]
        public BodyPartDamageList(DamageStats.EDamageResult resultType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601839C token=0x601839C RVA=0x18D7650");
        }
    }

    [Serializable]
    [Token(Token = "0x2003F85")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401498C")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401498D")]
        [FieldOffset(Offset = "0x8")]
        public static Action<BodyPartDamageList, DamageIcon> _003C_003E9__7_0;

        [Token(Token = "0x601839D")]
        [Address(RVA = "0x18D76D0", Offset = "0x18D60D0", VA = "0x1818D76D0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601839D token=0x601839D RVA=0x18D76D0");
        }

        [Token(Token = "0x601839E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601839E token=0x601839E RVA=0x6C2000");
        }

        [Token(Token = "0x601839F")]
        [Address(RVA = "0x18D7770", Offset = "0x18D6170", VA = "0x1818D7770")]
        internal void _003CShow_003Eb__7_0(BodyPartDamageList dmg, DamageIcon view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601839F token=0x601839F RVA=0x18D7770");
        }
    }

    [Token(Token = "0x2003F86")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x401498E")]
        [FieldOffset(Offset = "0x10")]
        public IHealthController healthController;

        [Token(Token = "0x401498F")]
        [FieldOffset(Offset = "0x18")]
        public DamagePanel _003C_003E4__this;

        [Token(Token = "0x60183A0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183A0 token=0x60183A0 RVA=0x6C2000");
        }

        [Token(Token = "0x60183A1")]
        [Address(RVA = "0x18D77A0", Offset = "0x18D61A0", VA = "0x1818D77A0")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183A1 token=0x60183A1 RVA=0x18D77A0");
        }
    }

    [Token(Token = "0x4014987")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private DamageIcon _damageIconTemplate;

    [Token(Token = "0x4014988")]
    [FieldOffset(Offset = "0x78")]
    private BindableList<BodyPartDamageList> _bindableDamages;

    [Token(Token = "0x4014989")]
    [FieldOffset(Offset = "0x80")]
    private IHealthController _healthController;

    [Token(Token = "0x401498A")]
    [FieldOffset(Offset = "0x88")]
    private EBodyPart _bodyPart;

    [Token(Token = "0x17003CA5")]
    private bool HealthIsAtMaximum
    {
        [Token(Token = "0x6018396")]
        [Address(RVA = "0x18D6A40", Offset = "0x18D5440", VA = "0x1818D6A40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018396 token=0x6018396 RVA=0x18D6A40"); }
    }

    [Token(Token = "0x6018397")]
    [Address(RVA = "0x18D6B00", Offset = "0x18D5500", VA = "0x1818D6B00")]
    public void Show(IHealthController healthController, EBodyPart bodyPart, DamageHistory damage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018397 token=0x6018397 RVA=0x18D6B00");
    }

    [Token(Token = "0x6018398")]
    [Address(RVA = "0x18D7280", Offset = "0x18D5C80", VA = "0x1818D7280")]
    private void OnHealthChanged(EBodyPart bodyPart, float diff, DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018398 token=0x6018398 RVA=0x18D7280");
    }

    [Token(Token = "0x6018399")]
    [Address(RVA = "0x18D72C0", Offset = "0x18D5CC0", VA = "0x1818D72C0")]
    private BodyPartDamageList CreateDamageList(DamageStats.EDamageResult resultType, List<DamageStats> damageHistory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018399 token=0x6018399 RVA=0x18D72C0");
    }

    [Token(Token = "0x601839A")]
    [Address(RVA = "0x18D7570", Offset = "0x18D5F70", VA = "0x1818D7570")]
    private void CleanUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601839A token=0x601839A RVA=0x18D7570");
    }

    [Token(Token = "0x601839B")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public DamagePanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601839B token=0x601839B RVA=0xBD6320");
    }
}
