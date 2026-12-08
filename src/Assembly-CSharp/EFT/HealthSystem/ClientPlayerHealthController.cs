// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.NetworkPackets;
using Il2CppDummyDll;

namespace EFT.HealthSystem;

[Token(Token = "0x2002CFD")]
public sealed class ClientPlayerHealthController : NetworkHealthController
{
    [Serializable]
    [Token(Token = "0x2002CFE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F321")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F322")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Callback<IMedsController> _003C_003E9__7_0;

        [Token(Token = "0x400F323")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Callback<IMedsController> _003C_003E9__7_1;

        [Token(Token = "0x601165E")]
        [Address(RVA = "0x1040520", Offset = "0x103EF20", VA = "0x181040520")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601165E token=0x601165E RVA=0x1040520");
        }

        [Token(Token = "0x601165F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601165F token=0x601165F RVA=0x6C2000");
        }

        [Token(Token = "0x6011660")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CApplyItem_003Eb__7_0(Result<IMedsController> hands)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011660 token=0x6011660 RVA=0x6C2000");
        }

        [Token(Token = "0x6011661")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CApplyItem_003Eb__7_1(Result<IMedsController> hands)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011661 token=0x6011661 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002CFF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x400F324")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public List<Effect> pausedEffects;

        [Token(Token = "0x400F325")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public List<EffectInfoStorage> pausedEffectsInfo;

        [Token(Token = "0x400F326")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientPlayerHealthController _003C_003E4__this;

        [Token(Token = "0x6011662")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011662 token=0x6011662 RVA=0x6C2000");
        }

        [Token(Token = "0x6011663")]
        [Address(RVA = "0x10405C0", Offset = "0x103EFC0", VA = "0x1810405C0")]
        internal void _003CPauseAllEffects_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011663 token=0x6011663 RVA=0x10405C0");
        }
    }

    [Token(Token = "0x400F320")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private readonly ClientPlayer _player;

    [Token(Token = "0x17002ACB")]
    protected override Player Player
    {
        [Token(Token = "0x6011656")]
        [Address(RVA = "0x809770", Offset = "0x808170", VA = "0x180809770", Slot = "137")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011656 token=0x6011656 RVA=0x809770"); }
    }

    [Token(Token = "0x17002ACC")]
    public override float StaminaCoeff
    {
        [Token(Token = "0x6011657")]
        [Address(RVA = "0x103F2E0", Offset = "0x103DCE0", VA = "0x18103F2E0", Slot = "119")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011657 token=0x6011657 RVA=0x103F2E0"); }
        [Token(Token = "0x6011658")]
        [Address(RVA = "0x103F320", Offset = "0x103DD20", VA = "0x18103F320", Slot = "120")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011658 token=0x6011658 RVA=0x103F320"); }
    }

    [Token(Token = "0x6011659")]
    [Address(RVA = "0x103F380", Offset = "0x103DD80", VA = "0x18103F380")]
    public ClientPlayerHealthController(
        byte[] serializedState,
        ClientPlayer player,
        InventoryController inventoryController,
        SkillManager skillManager
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011659 token=0x6011659 RVA=0x103F380");
    }

    [Token(Token = "0x601165A")]
    [Address(RVA = "0x103F400", Offset = "0x103DE00", VA = "0x18103F400", Slot = "128")]
    public override bool ApplyItem(Item item, OneAndList<EBodyPart> bodyParts, [Optional] float? amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601165A token=0x601165A RVA=0x103F400");
    }

    [Token(Token = "0x601165B")]
    [Address(RVA = "0x103FAA0", Offset = "0x103E4A0", VA = "0x18103FAA0", Slot = "129")]
    public override bool ApplyItem(Item item, EBodyPart bodyPart, [Optional] float? amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601165B token=0x601165B RVA=0x103FAA0");
    }

    [Token(Token = "0x601165C")]
    [Address(RVA = "0x103FBB0", Offset = "0x103E5B0", VA = "0x18103FBB0", Slot = "130")]
    public override void CancelApplyingItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601165C token=0x601165C RVA=0x103FBB0");
    }

    [Token(Token = "0x601165D")]
    [Address(RVA = "0x103FC10", Offset = "0x103E610", VA = "0x18103FC10")]
    public void PauseAllEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601165D token=0x601165D RVA=0x103FC10");
    }
}
