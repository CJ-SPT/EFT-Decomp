// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.GameTriggers;

[Token(Token = "0x20033AB")]
public class LocalClientTriggersModule : TriggersModule
{
    [Serializable]
    [Token(Token = "0x20033AC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40108FE")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40108FF")]
        [FieldOffset(Offset = "0x8")]
        public static Func<WorldInteractiveObject, string> _003C_003E9__4_0;

        [Token(Token = "0x4010900")]
        [FieldOffset(Offset = "0x10")]
        public static Func<WorldInteractiveObject, WorldInteractiveObject> _003C_003E9__4_1;

        [Token(Token = "0x601398A")]
        [Address(RVA = "0x126E800", Offset = "0x126D200", VA = "0x18126E800")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601398A token=0x601398A RVA=0x126E800");
        }

        [Token(Token = "0x601398B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601398B token=0x601398B RVA=0x6C2000");
        }

        [Token(Token = "0x601398C")]
        [Address(RVA = "0x126E8A0", Offset = "0x126D2A0", VA = "0x18126E8A0")]
        internal string _003CAwake_003Eb__4_0(WorldInteractiveObject wio)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601398C token=0x601398C RVA=0x126E8A0");
        }

        [Token(Token = "0x601398D")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal WorldInteractiveObject _003CAwake_003Eb__4_1(WorldInteractiveObject wio)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601398D token=0x601398D RVA=0x7BF0C0");
        }
    }

    [Token(Token = "0x40108FD")]
    [FieldOffset(Offset = "0x28")]
    private Dictionary<string, WorldInteractiveObject> _worldInteractiveObjects;

    [Token(Token = "0x601397D")]
    [Address(RVA = "0x126D8A0", Offset = "0x126C2A0", VA = "0x18126D8A0", Slot = "8")]
    protected override IEnumerable<WorldInteractiveObject> WorldInteractiveObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601397D token=0x601397D RVA=0x126D8A0");
    }

    [Token(Token = "0x601397E")]
    [Address(RVA = "0x126D8F0", Offset = "0x126C2F0", VA = "0x18126D8F0")]
    private bool TryGetPlayer(int playerRaidId, out Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601397E token=0x601397E RVA=0x126D8F0");
    }

    [Token(Token = "0x601397F")]
    [Address(RVA = "0x126DB20", Offset = "0x126C520", VA = "0x18126DB20", Slot = "9")]
    protected override bool TryFindSkillManager(int playerRaidId, out SkillManager result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601397F token=0x601397F RVA=0x126DB20");
    }

    [Token(Token = "0x6013980")]
    [Address(RVA = "0x126DC60", Offset = "0x126C660", VA = "0x18126DC60")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013980 token=0x6013980 RVA=0x126DC60");
    }

    [Token(Token = "0x6013981")]
    [Address(RVA = "0x126DFC0", Offset = "0x126C9C0", VA = "0x18126DFC0", Slot = "10")]
    public override bool ApplyDamage(int playerRaidId, DamageData[] damageData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013981 token=0x6013981 RVA=0x126DFC0");
    }

    [Token(Token = "0x6013982")]
    [Address(RVA = "0x126E250", Offset = "0x126CC50", VA = "0x18126E250", Slot = "11")]
    public override void Interact(WorldInteractiveObject worldInteractiveObject, EInteractionType interactionType, int profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013982 token=0x6013982 RVA=0x126E250");
    }

    [Token(Token = "0x6013983")]
    [Address(RVA = "0x126E280", Offset = "0x126CC80", VA = "0x18126E280", Slot = "12")]
    public override void Interact(string interactableId, EInteractionType interactionType, int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013983 token=0x6013983 RVA=0x126E280");
    }

    [Token(Token = "0x6013984")]
    [Address(RVA = "0x126E300", Offset = "0x126CD00", VA = "0x18126E300", Slot = "13")]
    public override void Interact(string interactableId, EInteractionType interactionType, EDoorState consideringState, int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013984 token=0x6013984 RVA=0x126E300");
    }

    [Token(Token = "0x6013985")]
    [Address(RVA = "0x126E3A0", Offset = "0x126CDA0", VA = "0x18126E3A0", Slot = "4")]
    public override bool TryGetQuestController(int playerRaidId, out QuestController questController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013985 token=0x6013985 RVA=0x126E3A0");
    }

    [Token(Token = "0x6013986")]
    [Address(RVA = "0x126E580", Offset = "0x126CF80", VA = "0x18126E580", Slot = "5")]
    public override bool TryGetHealthsController(int playerRaidId, out ActiveHealthController healthController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013986 token=0x6013986 RVA=0x126E580");
    }

    [Token(Token = "0x6013987")]
    [Address(RVA = "0x126E680", Offset = "0x126D080", VA = "0x18126E680", Slot = "6")]
    protected override bool TryFindInteractiveObject(string id, out WorldInteractiveObject result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013987 token=0x6013987 RVA=0x126E680");
    }

    [Token(Token = "0x6013988")]
    [Address(RVA = "0x126E6F0", Offset = "0x126D0F0", VA = "0x18126E6F0", Slot = "7")]
    public override bool TryFindInventoryController(int playerRaidId, out InventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013988 token=0x6013988 RVA=0x126E6F0");
    }

    [Token(Token = "0x6013989")]
    [Address(RVA = "0x126D7A0", Offset = "0x126C1A0", VA = "0x18126D7A0")]
    public LocalClientTriggersModule()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013989 token=0x6013989 RVA=0x126D7A0");
    }
}
