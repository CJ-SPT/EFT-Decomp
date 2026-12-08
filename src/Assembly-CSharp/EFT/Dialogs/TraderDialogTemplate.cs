// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.Dialogs;

[Token(Token = "0x2003432")]
[JsonObject(MemberSerialization.OptIn)]
public sealed class TraderDialogTemplate
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003433")]
    [CompilerGenerated]
    private struct _003CDownloadDialogImages_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x4010B08")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010B09")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010B0A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TraderDialogTemplate _003C_003E4__this;

        [Token(Token = "0x4010B0B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IImageLoader imagesLoader;

        [Token(Token = "0x4010B0C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private IEnumerator<DialogLineTemplate> _003C_003E7__wrap1;

        [Token(Token = "0x4010B0D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<Texture2D> _003C_003Eu__1;

        [Token(Token = "0x6013CD9")]
        [Address(RVA = "0x129E5B0", Offset = "0x129CFB0", VA = "0x18129E5B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CD9 token=0x6013CD9 RVA=0x129E5B0");
        }

        [Token(Token = "0x6013CDA")]
        [Address(RVA = "0x129EBF0", Offset = "0x129D5F0", VA = "0x18129EBF0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CDA token=0x6013CDA RVA=0x129EBF0");
        }
    }

    [Token(Token = "0x4010B00")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [JsonProperty("Id")]
    public readonly MongoID Id;

    [Token(Token = "0x4010B01")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [JsonProperty("MainVariable")]
    public readonly MongoID MainVariable;

    [Token(Token = "0x4010B02")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [JsonProperty("Trader")]
    public readonly MongoID MainTrader;

    [Token(Token = "0x4010B03")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [JsonProperty("SubTraders")]
    public readonly IReadOnlyList<MongoID> SubTraders;

    [Token(Token = "0x4010B04")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [JsonProperty("IsStart")]
    public readonly bool CanBeFirstDialog;

    [Token(Token = "0x4010B05")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [JsonProperty("Lines")]
    public readonly IReadOnlyList<DialogLineTemplate> Lines;

    [Token(Token = "0x4010B06")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [JsonProperty("StartPoints")]
    public readonly IReadOnlyDictionary<MongoID, int> StartPoints;

    [Token(Token = "0x4010B07")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [JsonProperty("localization")]
    public readonly IReadOnlyDictionary<string, Dictionary<string, string>> LocalizationDictionary;

    [Token(Token = "0x6013CD4")]
    [Address(RVA = "0x129DA30", Offset = "0x129C430", VA = "0x18129DA30")]
    [JsonConstructor]
    public TraderDialogTemplate(
        [JsonProperty("Id")] MongoID id,
        [JsonProperty("MainVariable")] MongoID mainVariable,
        [JsonProperty("Trader")] MongoID mainTrader,
        [JsonProperty("SubTraders")] IReadOnlyList<MongoID> subTraders,
        [JsonProperty("Lines")] IReadOnlyList<DialogLineTemplate> lines,
        [JsonProperty("localization")] Dictionary<string, Dictionary<string, string>> localization,
        [Optional] [JsonProperty("StartPoints")] Dictionary<MongoID, int> startPoints,
        [JsonProperty("IsStart")] bool canBeFirstDialog = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CD4 token=0x6013CD4 RVA=0x129DA30");
    }

    [Token(Token = "0x6013CD5")]
    [Address(RVA = "0x129DD50", Offset = "0x129C750", VA = "0x18129DD50")]
    private void SetupLocalization(IReadOnlyDictionary<string, Dictionary<string, string>> localizationDictionary)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CD5 token=0x6013CD5 RVA=0x129DD50");
    }

    [Token(Token = "0x6013CD6")]
    [Address(RVA = "0x129E1D0", Offset = "0x129CBD0", VA = "0x18129E1D0")]
    public int GetStartVariableValue(MongoID startPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CD6 token=0x6013CD6 RVA=0x129E1D0");
    }

    [Token(Token = "0x6013CD7")]
    [Address(RVA = "0x129E2B0", Offset = "0x129CCB0", VA = "0x18129E2B0")]
    public bool HasTraderId(MongoID traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CD7 token=0x6013CD7 RVA=0x129E2B0");
    }

    [Token(Token = "0x6013CD8")]
    [Address(RVA = "0x129E3A0", Offset = "0x129CDA0", VA = "0x18129E3A0")]
    [AsyncStateMachine(typeof(_003CDownloadDialogImages_003Ed__12))]
    public Task DownloadDialogImages(IImageLoader imagesLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CD8 token=0x6013CD8 RVA=0x129E3A0");
    }
}
