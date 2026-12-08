// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.NetworkPackets;
using Il2CppDummyDll;

namespace EFT.HealthSystem;

[Token(Token = "0x2002CFA")]
public class PlayerHealthController : ActiveHealthController
{
    [Serializable]
    [Token(Token = "0x2002CFB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F31B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F31C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Callback<IMedsController> _003C_003E9__7_0;

        [Token(Token = "0x400F31D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Callback<IMedsController> _003C_003E9__7_1;

        [Token(Token = "0x601164D")]
        [Address(RVA = "0x103EC10", Offset = "0x103D610", VA = "0x18103EC10")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601164D token=0x601164D RVA=0x103EC10");
        }

        [Token(Token = "0x601164E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601164E token=0x601164E RVA=0x6C2000");
        }

        [Token(Token = "0x601164F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CApplyItem_003Eb__7_0(Result<IMedsController> hands)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601164F token=0x601164F RVA=0x6C2000");
        }

        [Token(Token = "0x6011650")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CApplyItem_003Eb__7_1(Result<IMedsController> hands)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011650 token=0x6011650 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400F31A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    protected bool _started;

    [Token(Token = "0x17002ACA")]
    public override float StaminaCoeff
    {
        [Token(Token = "0x6011645")]
        [Address(RVA = "0x103E2A0", Offset = "0x103CCA0", VA = "0x18103E2A0", Slot = "119")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011645 token=0x6011645 RVA=0x103E2A0"); }
        [Token(Token = "0x6011646")]
        [Address(RVA = "0x103E2E0", Offset = "0x103CCE0", VA = "0x18103E2E0", Slot = "120")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011646 token=0x6011646 RVA=0x103E2E0"); }
    }

    [Token(Token = "0x6011647")]
    [Address(RVA = "0x103E340", Offset = "0x103CD40", VA = "0x18103E340")]
    public PlayerHealthController(
        Profile.HealthInfo healthInfo,
        Player player,
        InventoryController inventoryController,
        SkillManager skillManager,
        bool aiHealth
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011647 token=0x6011647 RVA=0x103E340");
    }

    [Token(Token = "0x6011648")]
    [Address(RVA = "0x103E4A0", Offset = "0x103CEA0", VA = "0x18103E4A0")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011648 token=0x6011648 RVA=0x103E4A0");
    }

    [Token(Token = "0x6011649")]
    [Address(RVA = "0x103E560", Offset = "0x103CF60", VA = "0x18103E560", Slot = "131")]
    protected override void ManualEffectUpdate(Effect effect, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011649 token=0x6011649 RVA=0x103E560");
    }

    [Token(Token = "0x601164A")]
    [Address(RVA = "0x103E6E0", Offset = "0x103D0E0", VA = "0x18103E6E0", Slot = "128")]
    public override bool ApplyItem(Item item, OneAndList<EBodyPart> bodyParts, [Optional] float? amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601164A token=0x601164A RVA=0x103E6E0");
    }

    [Token(Token = "0x601164B")]
    [Address(RVA = "0x103EAF0", Offset = "0x103D4F0", VA = "0x18103EAF0", Slot = "129")]
    public override bool ApplyItem(Item item, EBodyPart bodyPart, [Optional] float? amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601164B token=0x601164B RVA=0x103EAF0");
    }

    [Token(Token = "0x601164C")]
    [Address(RVA = "0x103EC00", Offset = "0x103D600", VA = "0x18103EC00", Slot = "130")]
    public override void CancelApplyingItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601164C token=0x601164C RVA=0x103EC00");
    }
}
