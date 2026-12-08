// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F1E")]
public class RadioTransmitter : SpecItem, IRecodableItem, IRecodableItem<RadioTransmitterRecodableComponent>
{
    [Serializable]
    [Token(Token = "0x2002F1F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F925")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F926")]
        [FieldOffset(Offset = "0x8")]
        public static Func<string> _003C_003E9__4_0;

        [Token(Token = "0x400F927")]
        [FieldOffset(Offset = "0x10")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__4_1;

        [Token(Token = "0x601210F")]
        [Address(RVA = "0x10ECF90", Offset = "0x10EB990", VA = "0x1810ECF90")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601210F token=0x601210F RVA=0x10ECF90");
        }

        [Token(Token = "0x6012110")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012110 token=0x6012110 RVA=0x6C2000");
        }

        [Token(Token = "0x6012111")]
        [Address(RVA = "0xA8D1C0", Offset = "0xA8BBC0", VA = "0x180A8D1C0")]
        internal string _003C_002Ector_003Eb__4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012111 token=0x6012111 RVA=0xA8D1C0");
        }

        [Token(Token = "0x6012112")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__4_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012112 token=0x6012112 RVA=0xB5B000");
        }
    }

    [Token(Token = "0x400F923")]
    [FieldOffset(Offset = "0x78")]
    private RadioTransmitterTemplate _template;

    [Token(Token = "0x400F924")]
    [FieldOffset(Offset = "0x80")]
    [JsonProperty("RecodableComponent")]
    [Component]
    public readonly RadioTransmitterRecodableComponent RecodableComponent;

    [Token(Token = "0x17002DC7")]
    private RecodableComponent EFT_002EInventoryLogic_002EIRecodableItem_002ERecodableComponent
    {
        [Token(Token = "0x6012107")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "28")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012107 token=0x6012107 RVA=0x702D60"); }
    }

    [Token(Token = "0x6012108")]
    [Address(RVA = "0x10EC6D0", Offset = "0x10EB0D0", VA = "0x1810EC6D0")]
    public RadioTransmitter(string id, RadioTransmitterTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012108 token=0x6012108 RVA=0x10EC6D0");
    }

    [Token(Token = "0x6012109")]
    [Address(RVA = "0x10ECC90", Offset = "0x10EB690", VA = "0x1810ECC90", Slot = "29")]
    public bool IsEncoded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012109 token=0x6012109 RVA=0x10ECC90");
    }

    [Token(Token = "0x601210A")]
    [Address(RVA = "0x10ECCB0", Offset = "0x10EB6B0", VA = "0x1810ECCB0", Slot = "30")]
    public bool IsInitializedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601210A token=0x601210A RVA=0x10ECCB0");
    }

    [Token(Token = "0x601210B")]
    [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "34")]
    public RadioTransmitterRecodableComponent GetRecodableComponent()
    {
        // Reimplemented token=0x0601210B nativeRVA=0x702D60.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this.RecodableComponent;
    }

    [Token(Token = "0x601210C")]
    [Address(RVA = "0x10ECCE0", Offset = "0x10EB6E0", VA = "0x1810ECCE0", Slot = "31")]
    public void InitializeHandler(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601210C token=0x601210C RVA=0x10ECCE0");
    }

    [Token(Token = "0x601210D")]
    [Address(RVA = "0x10ECE20", Offset = "0x10EB820", VA = "0x1810ECE20", Slot = "32")]
    public void OnAddRecodableItem(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601210D token=0x601210D RVA=0x10ECE20");
    }

    [Token(Token = "0x601210E")]
    [Address(RVA = "0x10ECEC0", Offset = "0x10EB8C0", VA = "0x1810ECEC0", Slot = "33")]
    public void OnRemoveRecodableItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601210E token=0x601210E RVA=0x10ECEC0");
    }
}
