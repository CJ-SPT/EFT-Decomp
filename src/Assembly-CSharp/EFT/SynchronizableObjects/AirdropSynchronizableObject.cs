// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Airdrop;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JsonType;
using Mirror;
using UnityEngine;

namespace EFT.SynchronizableObjects;

[Token(Token = "0x20027CE")]
public class AirdropSynchronizableObject : SynchronizableObject
{
    [Token(Token = "0x20027CF")]
    public enum EAirdropViewType
    {
        [Token(Token = "0x400DEC7")]
        Default,

        [Token(Token = "0x400DEC8")]
        NewYear,
    }

    [Serializable]
    [Token(Token = "0x20027D0")]
    public struct AirdropViewData
    {
        [Token(Token = "0x400DEC9")]
        [FieldOffset(Offset = "0x0")]
        public EAirdropViewType ViewType;

        [Token(Token = "0x400DECA")]
        [FieldOffset(Offset = "0x8")]
        public GameObject[] EnableGameObjects;

        [Token(Token = "0x400DECB")]
        [FieldOffset(Offset = "0x10")]
        public BoxCollider LootContainerCollider;
    }

    [Serializable]
    [Token(Token = "0x20027D1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400DECC")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400DECD")]
        [FieldOffset(Offset = "0x8")]
        public static Func<JsonLootItem, Item> _003C_003E9__17_0;

        [Token(Token = "0x400DECE")]
        [FieldOffset(Offset = "0x10")]
        public static Func<Item, bool> _003C_003E9__17_1;

        [Token(Token = "0x400DECF")]
        [FieldOffset(Offset = "0x18")]
        public static Func<Item, IEnumerable<ResourceKey>> _003C_003E9__17_2;

        [Token(Token = "0x600F87F")]
        [Address(RVA = "0xE4DE00", Offset = "0xE4C800", VA = "0x180E4DE00")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F87F token=0x600F87F RVA=0xE4DE00");
        }

        [Token(Token = "0x600F880")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F880 token=0x600F880 RVA=0x6C2000");
        }

        [Token(Token = "0x600F881")]
        [Address(RVA = "0x76A280", Offset = "0x768C80", VA = "0x18076A280")]
        internal Item _003CParseItemData_003Eb__17_0(JsonLootItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F881 token=0x600F881 RVA=0x76A280");
        }

        [Token(Token = "0x600F882")]
        [Address(RVA = "0xE4DEA0", Offset = "0xE4C8A0", VA = "0x180E4DEA0")]
        internal bool _003CParseItemData_003Eb__17_1(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F882 token=0x600F882 RVA=0xE4DEA0");
        }

        [Token(Token = "0x600F883")]
        [Address(RVA = "0x97C5A0", Offset = "0x97AFA0", VA = "0x18097C5A0")]
        internal IEnumerable<ResourceKey> _003CParseItemData_003Eb__17_2(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F883 token=0x600F883 RVA=0x97C5A0");
        }
    }

    [Token(Token = "0x400DEB9")]
    [FieldOffset(Offset = "0x88")]
    public AirdropViewData[] AirdropViews;

    [Token(Token = "0x400DEBA")]
    [FieldOffset(Offset = "0x90")]
    public EAirdropType AirdropType;

    [Token(Token = "0x400DEBB")]
    [FieldOffset(Offset = "0x98")]
    public TaggedClip SqueakClip;

    [Token(Token = "0x400DEBC")]
    [FieldOffset(Offset = "0xA0")]
    public TaggedClip FlareSound;

    [Token(Token = "0x400DEBD")]
    [FieldOffset(Offset = "0xA8")]
    public GameObject AirdropFlare;

    [Token(Token = "0x400DEBE")]
    [FieldOffset(Offset = "0xB0")]
    public GameObject AirdropDust;

    [Token(Token = "0x400DEBF")]
    [FieldOffset(Offset = "0xB8")]
    public GameObject Parachute;

    [Token(Token = "0x400DEC0")]
    [FieldOffset(Offset = "0xC0")]
    public GameObject ParachuteJoint;

    [Token(Token = "0x400DEC1")]
    [FieldOffset(Offset = "0xC8")]
    public BoxCollider CollisionCollider;

    [Token(Token = "0x400DEC2")]
    [FieldOffset(Offset = "0xD0")]
    public MeshRenderer[] DecalRenderers;

    [Token(Token = "0x400DEC3")]
    [FieldOffset(Offset = "0xD8")]
    public Material GunDecal;

    [Token(Token = "0x400DEC4")]
    [FieldOffset(Offset = "0xE0")]
    public Material MedicineDecal;

    [Token(Token = "0x400DEC5")]
    [FieldOffset(Offset = "0xE8")]
    public Material SupplyDecal;

    [Token(Token = "0x600F87B")]
    [Address(RVA = "0xE4CCA0", Offset = "0xE4B6A0", VA = "0x180E4CCA0")]
    public void ApplyAirdropViewType(EAirdropViewType viewType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F87B token=0x600F87B RVA=0xE4CCA0");
    }

    [Token(Token = "0x600F87C")]
    [Address(RVA = "0xE4D0B0", Offset = "0xE4BAB0", VA = "0x180E4D0B0", Slot = "10")]
    public override void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F87C token=0x600F87C RVA=0xE4D0B0");
    }

    [Token(Token = "0x600F87D")]
    [Address(RVA = "0xE4D540", Offset = "0xE4BF40", VA = "0x180E4D540")]
    private Item ParseItemData(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F87D token=0x600F87D RVA=0xE4D540");
    }

    [Token(Token = "0x600F87E")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public AirdropSynchronizableObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F87E token=0x600F87E RVA=0x6C3700");
    }
}
