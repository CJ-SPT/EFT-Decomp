// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C64")]
[GenerateBinarySerialization]
public sealed class PlayerVisualRepresentationDescriptor
{
    [Serializable]
    [Token(Token = "0x2001C65")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400A620")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400A621")]
        [FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<EBodyModelPart, MongoID>, EBodyModelPart> _003C_003E9__4_0;

        [Token(Token = "0x400A622")]
        [FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<EBodyModelPart, MongoID>, MongoID> _003C_003E9__4_1;

        [Token(Token = "0x600BC3E")]
        [Address(RVA = "0x8F7F20", Offset = "0x8F6920", VA = "0x1808F7F20")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC3E token=0x600BC3E RVA=0x8F7F20");
        }

        [Token(Token = "0x600BC3F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC3F token=0x600BC3F RVA=0x6C2000");
        }

        [Token(Token = "0x600BC40")]
        [Address(RVA = "0x8F7FC0", Offset = "0x8F69C0", VA = "0x1808F7FC0")]
        internal EBodyModelPart _003C_002Ector_003Eb__4_0(KeyValuePair<EBodyModelPart, MongoID> bodyPert)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC40 token=0x600BC40 RVA=0x8F7FC0");
        }

        [Token(Token = "0x600BC41")]
        [Address(RVA = "0x8F8000", Offset = "0x8F6A00", VA = "0x1808F8000")]
        internal MongoID _003C_002Ector_003Eb__4_1(KeyValuePair<EBodyModelPart, MongoID> bodyPart)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC41 token=0x600BC41 RVA=0x8F8000");
        }
    }

    [Token(Token = "0x400A61D")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("Info")]
    public PlayerInfo Info;

    [Token(Token = "0x400A61E")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("Customization")]
    [CanBeNull]
    [EFT.BinarySerialization.Nullable]
    public Dictionary<EBodyModelPart, MongoID> Customization;

    [Token(Token = "0x400A61F")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("Equipment")]
    [CanBeNull]
    [EFT.BinarySerialization.Nullable]
    public InventoryEquipmentDescriptor Equipment;

    [Token(Token = "0x600BC3C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PlayerVisualRepresentationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC3C token=0x600BC3C RVA=0x6C2000");
    }

    [Token(Token = "0x600BC3D")]
    [Address(RVA = "0x8F7A80", Offset = "0x8F6480", VA = "0x1808F7A80")]
    public PlayerVisualRepresentationDescriptor(PlayerVisualRepresentation playerVisual)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC3D token=0x600BC3D RVA=0x8F7A80");
    }
}
