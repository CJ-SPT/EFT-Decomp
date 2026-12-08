// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.Interactive;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;

namespace EFT;

[Token(Token = "0x20018DC")]
public sealed class LocalTransitController : ClientTransitController
{
    [Serializable]
    [Token(Token = "0x20018DD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400937D")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400937E")]
        [FieldOffset(Offset = "0x8")]
        public static Func<string, string, string> _003C_003E9__1_0;

        [Token(Token = "0x6009E32")]
        [Address(RVA = "0x258A490", Offset = "0x2588E90", VA = "0x18258A490")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E32 token=0x6009E32 RVA=0x258A490");
        }

        [Token(Token = "0x6009E33")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E33 token=0x6009E33 RVA=0x6C2000");
        }

        [Token(Token = "0x6009E34")]
        [Address(RVA = "0x258A530", Offset = "0x2588F30", VA = "0x18258A530")]
        internal string _003C_002Ector_003Eb__1_0(string current, string location)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E34 token=0x6009E34 RVA=0x258A530");
        }
    }

    [Token(Token = "0x20018DE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass1_0
    {
        [Token(Token = "0x400937F")]
        [FieldOffset(Offset = "0x10")]
        public LocalTransitController _003C_003E4__this;

        [Token(Token = "0x4009380")]
        [FieldOffset(Offset = "0x18")]
        public Player player;

        [Token(Token = "0x6009E35")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass1_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E35 token=0x6009E35 RVA=0x6C2000");
        }

        [Token(Token = "0x6009E36")]
        [Address(RVA = "0x258A580", Offset = "0x2588F80", VA = "0x18258A580")]
        internal void _003C_002Ector_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E36 token=0x6009E36 RVA=0x258A580");
        }
    }

    [Token(Token = "0x400937C")]
    [FieldOffset(Offset = "0xB8")]
    private readonly LocalRaidSettings _localRaidSettings;

    [Token(Token = "0x6009E27")]
    [Address(RVA = "0x25879A0", Offset = "0x25863A0", VA = "0x1825879A0")]
    public LocalTransitController(
        TransitGlobalSettings settings,
        LocationSettings.Location.TransitParameters[] parameters,
        Profile profile,
        LocalRaidSettings localRaidSettings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E27 token=0x6009E27 RVA=0x25879A0");
    }

    [Token(Token = "0x6009E28")]
    [Address(RVA = "0x2588600", Offset = "0x2587000", VA = "0x182588600")]
    private void OnItemAdded(AddItemEventArgs addItemEventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E28 token=0x6009E28 RVA=0x2588600");
    }

    [Token(Token = "0x6009E29")]
    [Address(RVA = "0x2588AB0", Offset = "0x25874B0", VA = "0x182588AB0")]
    public void UpdateTimers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E29 token=0x6009E29 RVA=0x2588AB0");
    }

    [Token(Token = "0x6009E2A")]
    [Address(RVA = "0x2588E20", Offset = "0x2587820", VA = "0x182588E20")]
    public void HandleExits()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E2A token=0x6009E2A RVA=0x2588E20");
    }

    [Token(Token = "0x6009E2B")]
    [Address(RVA = "0x2588EC0", Offset = "0x25878C0", VA = "0x182588EC0", Slot = "11")]
    public override Task Transit(TransitPoint point, int playersCount, string hash, Dictionary<string, ProfileKey> keys, Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E2B token=0x6009E2B RVA=0x2588EC0");
    }

    [Token(Token = "0x6009E2C")]
    [Address(RVA = "0x2589630", Offset = "0x2588030", VA = "0x182589630", Slot = "7")]
    public override void InteractWithTransit(Player player, InteractWithTransitPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E2C token=0x6009E2C RVA=0x2589630");
    }

    [Token(Token = "0x6009E2D")]
    [Address(RVA = "0x2589880", Offset = "0x2588280", VA = "0x182589880", Slot = "9")]
    public override void Sizes(int pointId, Dictionary<int, byte> sizes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E2D token=0x6009E2D RVA=0x2589880");
    }

    [Token(Token = "0x6009E2E")]
    [Address(RVA = "0x2589B60", Offset = "0x2588560", VA = "0x182589B60", Slot = "10")]
    public override void Timers(int pointId, Dictionary<int, ushort> timers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E2E token=0x6009E2E RVA=0x2589B60");
    }

    [Token(Token = "0x6009E2F")]
    [Address(RVA = "0x2589EB0", Offset = "0x25888B0", VA = "0x182589EB0")]
    private void PlayerEnter([NotNull] TransitPoint point, [NotNull] Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E2F token=0x6009E2F RVA=0x2589EB0");
    }

    [Token(Token = "0x6009E30")]
    [Address(RVA = "0x258A130", Offset = "0x2588B30", VA = "0x18258A130")]
    private void PlayerExit([NotNull] TransitPoint point, [NotNull] Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E30 token=0x6009E30 RVA=0x258A130");
    }

    [Token(Token = "0x6009E31")]
    [Address(RVA = "0x258A210", Offset = "0x2588C10", VA = "0x18258A210", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E31 token=0x6009E31 RVA=0x258A210");
    }
}
