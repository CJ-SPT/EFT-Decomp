// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20007B4")]
[CreateAssetMenu]
public sealed class EFTBackendSettings : ScriptableObject
{
    [Token(Token = "0x20007B5")]
    public enum EBackendLabel
    {
        [Token(Token = "0x4002D37")]
        Production,

        [Token(Token = "0x4002D38")]
        Stage,

        [Token(Token = "0x4002D39")]
        Development,

        [Token(Token = "0x4002D3A")]
        Custom,

        [Token(Token = "0x4002D3B")]
        Unknown,
    }

    [Serializable]
    [Token(Token = "0x20007B6")]
    public struct BackendUrl : IComparable<BackendUrl>
    {
        [Token(Token = "0x4002D3C")]
        [FieldOffset(Offset = "0x0")]
        public string Url;

        [Token(Token = "0x4002D3D")]
        [FieldOffset(Offset = "0x8")]
        public EBackendLabel Label;

        [Token(Token = "0x60036DA")]
        [Address(RVA = "0xCA7900", Offset = "0xCA6300", VA = "0x180CA7900")]
        public BackendUrl(string url, EBackendLabel label)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036DA token=0x60036DA RVA=0xCA7900");
        }

        [Token(Token = "0x60036DB")]
        [Address(RVA = "0x1C51DF0", Offset = "0x1C507F0", VA = "0x181C51DF0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036DB token=0x60036DB RVA=0x1C51DF0");
        }

        [Token(Token = "0x60036DC")]
        [Address(RVA = "0x1C52010", Offset = "0x1C50A10", VA = "0x181C52010")]
        public bool Equals(BackendUrl other)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036DC token=0x60036DC RVA=0x1C52010");
        }

        [Token(Token = "0x60036DD")]
        [Address(RVA = "0x1C520D0", Offset = "0x1C50AD0", VA = "0x181C520D0", Slot = "0")]
        public override bool Equals(object obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036DD token=0x60036DD RVA=0x1C520D0");
        }

        [Token(Token = "0x60036DE")]
        [Address(RVA = "0x1409B80", Offset = "0x1408580", VA = "0x181409B80", Slot = "2")]
        public override int GetHashCode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036DE token=0x60036DE RVA=0x1409B80");
        }

        [Token(Token = "0x60036DF")]
        [Address(RVA = "0x1C52170", Offset = "0x1C50B70", VA = "0x181C52170", Slot = "4")]
        public int CompareTo(BackendUrl other)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036DF token=0x60036DF RVA=0x1C52170");
        }
    }

    [Token(Token = "0x4002D31")]
    private const string EFT_BACKEND_URLS_ASSET_NAME = "EFTBackendURLs";

    [Token(Token = "0x4002D32")]
    private const string SELECTED_BACKEND_URL = "EscapeFromTarkov/selectedBackendUrl";

    [Token(Token = "0x4002D33")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    public BackendUrl[] AvailableUrls;

    [Token(Token = "0x4002D34")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static readonly EFTBackendSettings Instance__BackingField;

    [Token(Token = "0x4002D35")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private string SelectedBackendUrl__BackingField;

    [Token(Token = "0x17000912")]
    private string SelectedBackendUrlEditorPrefsPath
    {
        [Token(Token = "0x60036D3")]
        [Address(RVA = "0x1C51940", Offset = "0x1C50340", VA = "0x181C51940")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036D3 token=0x60036D3 RVA=0x1C51940"); }
    }

    [Token(Token = "0x17000913")]
    private string SelectedBackendLabelEditorPrefsPath
    {
        [Token(Token = "0x60036D4")]
        [Address(RVA = "0x1C519B0", Offset = "0x1C503B0", VA = "0x181C519B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036D4 token=0x60036D4 RVA=0x1C519B0"); }
    }

    [Token(Token = "0x17000914")]
    public static EFTBackendSettings Instance
    {
        [Token(Token = "0x60036D5")]
        [Address(RVA = "0x1C51A20", Offset = "0x1C50420", VA = "0x181C51A20")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036D5 token=0x60036D5 RVA=0x1C51A20"); }
    }

    [Token(Token = "0x17000915")]
    public string SelectedBackendUrl
    {
        [Token(Token = "0x60036D6")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060036D6 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SelectedBackendUrl__BackingField;
        }
        [Token(Token = "0x60036D7")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036D7 token=0x60036D7 RVA=0x710A20"); }
    }

    [Token(Token = "0x60036D8")]
    [Address(RVA = "0x1C51A60", Offset = "0x1C50460", VA = "0x181C51A60")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036D8 token=0x60036D8 RVA=0x1C51A60");
    }

    [Token(Token = "0x60036D9")]
    [Address(RVA = "0x1C51C50", Offset = "0x1C50650", VA = "0x181C51C50")]
    public EFTBackendSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036D9 token=0x60036D9 RVA=0x1C51C50");
    }
}
