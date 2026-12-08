// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using EFT.Game.Spawning;
using Il2CppDummyDll;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT;

[Token(Token = "0x200188F")]
public sealed class SpawnsLogger : AbstractLogger
{
    [Token(Token = "0x2001890")]
    internal delegate SpawnsLogger LoggerFactory(IDictionary<string, Player> players, IDictionary<string, Player> bots);

    [Token(Token = "0x2001891")]
    private enum ActionId
    {
        [Token(Token = "0x400922A")]
        PlayerSpawned,

        [Token(Token = "0x400922B")]
        PlayerSpawnedWithTeleport,

        [Token(Token = "0x400922C")]
        BotSpawned,

        [Token(Token = "0x400922D")]
        BotSpawnedWithTeleport,
    }

    [Token(Token = "0x2001892")]
    public sealed class PlayerSpawnData
    {
        [Token(Token = "0x400922E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string ProfileId;

        [Token(Token = "0x400922F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int PlayerId;

        [Token(Token = "0x4009230")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public ESpawnCategory Category;

        [Token(Token = "0x4009231")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EPlayerSide Side;

        [Token(Token = "0x4009232")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public Vector3 Position;

        [Token(Token = "0x4009233")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string GroupId;

        [Token(Token = "0x4009234")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public Vector3? DiscardedPosition;

        [Token(Token = "0x4009235")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public SpawnData[] Players;

        [Token(Token = "0x4009236")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public SpawnData[] Bots;

        [Token(Token = "0x6009CAB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PlayerSpawnData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CAB token=0x6009CAB RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001893")]
    public class SpawnData
    {
        [Token(Token = "0x4009237")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string ProfileId;

        [Token(Token = "0x4009238")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ESpawnCategory Category;

        [Token(Token = "0x4009239")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public EPlayerSide Side;

        [Token(Token = "0x400923A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Vector3 Position;

        [Token(Token = "0x400923B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string GroupId;

        [Token(Token = "0x6009CAC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SpawnData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CAC token=0x6009CAC RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2001894")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400923C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400923D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<string, Player>, SpawnData> _003C_003E9__11_0;

        [Token(Token = "0x400923E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<string, Player>, bool> _003C_003E9__11_1;

        [Token(Token = "0x400923F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<KeyValuePair<string, Player>, SpawnData> _003C_003E9__11_2;

        [Token(Token = "0x4009240")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<KeyValuePair<string, Player>, SpawnData> _003C_003E9__12_0;

        [Token(Token = "0x4009241")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<KeyValuePair<string, Player>, bool> _003C_003E9__12_1;

        [Token(Token = "0x4009242")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<KeyValuePair<string, Player>, SpawnData> _003C_003E9__12_2;

        [Token(Token = "0x6009CAD")]
        [Address(RVA = "0x2565B90", Offset = "0x2564590", VA = "0x182565B90")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CAD token=0x6009CAD RVA=0x2565B90");
        }

        [Token(Token = "0x6009CAE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CAE token=0x6009CAE RVA=0x6C2000");
        }

        [Token(Token = "0x6009CAF")]
        [Address(RVA = "0x2565C30", Offset = "0x2564630", VA = "0x182565C30")]
        internal SpawnData _003CFill_003Eb__11_0(KeyValuePair<string, Player> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CAF token=0x6009CAF RVA=0x2565C30");
        }

        [Token(Token = "0x6009CB0")]
        [Address(RVA = "0x2565E00", Offset = "0x2564800", VA = "0x182565E00")]
        internal bool _003CFill_003Eb__11_1(KeyValuePair<string, Player> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CB0 token=0x6009CB0 RVA=0x2565E00");
        }

        [Token(Token = "0x6009CB1")]
        [Address(RVA = "0x2565E80", Offset = "0x2564880", VA = "0x182565E80")]
        internal SpawnData _003CFill_003Eb__11_2(KeyValuePair<string, Player> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CB1 token=0x6009CB1 RVA=0x2565E80");
        }

        [Token(Token = "0x6009CB2")]
        [Address(RVA = "0x2566100", Offset = "0x2564B00", VA = "0x182566100")]
        internal SpawnData _003CFillWithoutJson_003Eb__12_0(KeyValuePair<string, Player> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CB2 token=0x6009CB2 RVA=0x2566100");
        }

        [Token(Token = "0x6009CB3")]
        [Address(RVA = "0x25662D0", Offset = "0x2564CD0", VA = "0x1825662D0")]
        internal bool _003CFillWithoutJson_003Eb__12_1(KeyValuePair<string, Player> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CB3 token=0x6009CB3 RVA=0x25662D0");
        }

        [Token(Token = "0x6009CB4")]
        [Address(RVA = "0x2566350", Offset = "0x2564D50", VA = "0x182566350")]
        internal SpawnData _003CFillWithoutJson_003Eb__12_2(KeyValuePair<string, Player> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CB4 token=0x6009CB4 RVA=0x2566350");
        }
    }

    [Token(Token = "0x4009225")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly IDictionary<string, Player> _players;

    [Token(Token = "0x4009226")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly IDictionary<string, Player> _bots;

    [Token(Token = "0x4009227")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private StringBuilder _playersStringBuilder;

    [Token(Token = "0x4009228")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private StringBuilder _botsStringBuilder;

    [Token(Token = "0x6009CA0")]
    [Address(RVA = "0x2563A00", Offset = "0x2562400", VA = "0x182563A00")]
    internal SpawnsLogger(IDictionary<string, Player> players, IDictionary<string, Player> bots)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CA0 token=0x6009CA0 RVA=0x2563A00");
    }

    [Token(Token = "0x6009CA1")]
    [Address(RVA = "0x2563C40", Offset = "0x2562640", VA = "0x182563C40")]
    [Conditional("UNITY_EDITOR")]
    [Conditional("SERVER")]
    internal void PlayerSpawned(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CA1 token=0x6009CA1 RVA=0x2563C40");
    }

    [Token(Token = "0x6009CA2")]
    [Address(RVA = "0x2563D40", Offset = "0x2562740", VA = "0x182563D40")]
    [Conditional("UNITY_EDITOR")]
    [Conditional("SERVER")]
    internal void PlayerSpawned(Player player, Vector3 discardedPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CA2 token=0x6009CA2 RVA=0x2563D40");
    }

    [Token(Token = "0x6009CA3")]
    [Address(RVA = "0x2563E80", Offset = "0x2562880", VA = "0x182563E80")]
    [Conditional("UNITY_EDITOR")]
    [Conditional("SERVER")]
    internal void BotSpawned(Player player, bool isBoss)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CA3 token=0x6009CA3 RVA=0x2563E80");
    }

    [Token(Token = "0x6009CA4")]
    [Address(RVA = "0x2563F90", Offset = "0x2562990", VA = "0x182563F90")]
    [Conditional("UNITY_EDITOR")]
    [Conditional("SERVER")]
    internal void BotSpawned(Player player, bool isBoss, Vector3 discardedPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CA4 token=0x6009CA4 RVA=0x2563F90");
    }

    [Token(Token = "0x6009CA5")]
    [Address(RVA = "0x25640E0", Offset = "0x2562AE0", VA = "0x1825640E0")]
    private void Fill(IDictionary<object, object> properties, Player player, ESpawnCategory category, [Optional] Vector3? discardedPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CA5 token=0x6009CA5 RVA=0x25640E0");
    }

    [Token(Token = "0x6009CA6")]
    [Address(RVA = "0x25648B0", Offset = "0x25632B0", VA = "0x1825648B0")]
    private void FillWithoutJson(
        IDictionary<object, object> properties,
        Player player,
        ESpawnCategory category,
        [Optional] Vector3? discardedPosition
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CA6 token=0x6009CA6 RVA=0x25648B0");
    }
}
