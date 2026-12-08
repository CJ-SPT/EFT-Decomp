// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JsonType;

namespace EFT.Interactive;

[Token(Token = "0x20035C2")]
public class EditorItemService : SelfInitializedSingleton<EditorItemService>
{
    [Token(Token = "0x20035C3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x40113A4")]
        [FieldOffset(Offset = "0x10")]
        public string templateId;

        [Token(Token = "0x6014A52")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A52 token=0x6014A52 RVA=0x6C2000");
        }

        [Token(Token = "0x6014A53")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CGetItem_003Eb__0(ItemPreset preset)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A53 token=0x6014A53 RVA=0x966AF0");
        }
    }

    [Token(Token = "0x401139E")]
    private const int DEFAULT_RELOAD_RETRIES_COUNT = 1;

    [Token(Token = "0x401139F")]
    [FieldOffset(Offset = "0x10")]
    public ItemTemplates ItemTemplates;

    [Token(Token = "0x40113A0")]
    [FieldOffset(Offset = "0x18")]
    public Dictionary<string, ItemPreset> ItemPresets;

    [Token(Token = "0x40113A1")]
    [FieldOffset(Offset = "0x20")]
    private int _templatesReloadRetries;

    [Token(Token = "0x40113A2")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private ObjectsFactory ObjectFactory__BackingField;

    [Token(Token = "0x40113A3")]
    [FieldOffset(Offset = "0x30")]
    private bool _initializing;

    [Token(Token = "0x17003619")]
    public ObjectsFactory ObjectFactory
    {
        [Token(Token = "0x6014A48")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014A48 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ObjectFactory__BackingField;
        }
        [Token(Token = "0x6014A49")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A49 token=0x6014A49 RVA=0x7246B0"); }
    }

    [Token(Token = "0x6014A4A")]
    [Address(RVA = "0x13B6D20", Offset = "0x13B5720", VA = "0x1813B6D20")]
    public EditorItemService()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A4A token=0x6014A4A RVA=0x13B6D20");
    }

    [Token(Token = "0x6014A4B")]
    [Address(RVA = "0x13B6DD0", Offset = "0x13B57D0", VA = "0x1813B6DD0")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A4B token=0x6014A4B RVA=0x13B6DD0");
    }

    [Token(Token = "0x6014A4C")]
    [Address(RVA = "0x13B70A0", Offset = "0x13B5AA0", VA = "0x1813B70A0")]
    public Item GetItem(string templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A4C token=0x6014A4C RVA=0x13B70A0");
    }

    [Token(Token = "0x6014A4D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private static void DisplayProgress(string header, string message, float progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A4D token=0x6014A4D RVA=0x6C2000");
    }

    [Token(Token = "0x6014A4E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private static void ClearProgress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A4E token=0x6014A4E RVA=0x6C2000");
    }

    [Token(Token = "0x6014A4F")]
    [Address(RVA = "0x13B7300", Offset = "0x13B5D00", VA = "0x1813B7300")]
    private void InitItemFactory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A4F token=0x6014A4F RVA=0x13B7300");
    }

    [Token(Token = "0x6014A50")]
    [Address(RVA = "0x13B73C0", Offset = "0x13B5DC0", VA = "0x1813B73C0")]
    private void InitItemTemplates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A50 token=0x6014A50 RVA=0x13B73C0");
    }

    [Token(Token = "0x6014A51")]
    [Address(RVA = "0x13B75E0", Offset = "0x13B5FE0", VA = "0x1813B75E0")]
    private void InitItemPresets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A51 token=0x6014A51 RVA=0x13B75E0");
    }
}
