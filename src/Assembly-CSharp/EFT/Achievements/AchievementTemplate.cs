// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.Achievements;

[Token(Token = "0x20042B6")]
public sealed class AchievementTemplate
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20042B7")]
    [CompilerGenerated]
    private struct _003CLoadIconSprite_003Ed__59 : IAsyncStateMachine
    {
        [Token(Token = "0x401587C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401587D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401587E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IImageLoader session;

        [Token(Token = "0x401587F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public AchievementTemplate _003C_003E4__this;

        [Token(Token = "0x4015880")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Sprite> _003C_003Eu__1;

        [Token(Token = "0x6019511")]
        [Address(RVA = "0x1A1E110", Offset = "0x1A1CB10", VA = "0x181A1E110", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019511 token=0x6019511 RVA=0x1A1E110");
        }

        [Token(Token = "0x6019512")]
        [Address(RVA = "0x1A1E470", Offset = "0x1A1CE70", VA = "0x181A1E470", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019512 token=0x6019512 RVA=0x1A1E470");
        }
    }

    [Token(Token = "0x401586E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private int Index__BackingField;

    [Token(Token = "0x401586F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string Id__BackingField;

    [Token(Token = "0x4015870")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private string ImageUrl__BackingField;

    [Token(Token = "0x4015871")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private string AssetPath__BackingField;

    [Token(Token = "0x4015872")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool Hidden__BackingField;

    [Token(Token = "0x4015873")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x31")]
    [CompilerGenerated]
    private bool ShowConditions__BackingField;

    [Token(Token = "0x4015874")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x32")]
    [CompilerGenerated]
    private bool ShowProgressBar__BackingField;

    [Token(Token = "0x4015875")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private IReadOnlyList<QuestReward> Rewards__BackingField;

    [Token(Token = "0x4015876")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private ConditionsDict Conditions__BackingField;

    [Token(Token = "0x4015877")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private bool ShowProgress__BackingField;

    [Token(Token = "0x4015878")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    [CompilerGenerated]
    private EAchievementRarity Rarity__BackingField;

    [Token(Token = "0x4015879")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private ETaskPlayerSide PlayerSide__BackingField;

    [Token(Token = "0x401587A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    [JsonIgnore]
    public float GlobalProgress;

    [Token(Token = "0x401587B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Sprite Sprite__BackingField;

    [Token(Token = "0x17003F33")]
    [JsonProperty("index")]
    public int Index
    {
        [Token(Token = "0x60194F4")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060194F4 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Index__BackingField;
        }
        [Token(Token = "0x60194F5")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060194F5 nativeRVA=0x6C2010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Index__BackingField = value;
        }
    }

    [Token(Token = "0x17003F34")]
    [JsonProperty("id")]
    public string Id
    {
        [Token(Token = "0x60194F6")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060194F6 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id__BackingField;
        }
        [Token(Token = "0x60194F7")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194F7 token=0x60194F7 RVA=0x759C30"); }
    }

    [Token(Token = "0x17003F35")]
    [JsonProperty("imageUrl")]
    public string ImageUrl
    {
        [Token(Token = "0x60194F8")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060194F8 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ImageUrl__BackingField;
        }
        [Token(Token = "0x60194F9")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194F9 token=0x60194F9 RVA=0x710A20"); }
    }

    [Token(Token = "0x17003F36")]
    [JsonProperty("assetPath")]
    public string AssetPath
    {
        [Token(Token = "0x60194FA")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060194FA nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AssetPath__BackingField;
        }
        [Token(Token = "0x60194FB")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194FB token=0x60194FB RVA=0x7246B0"); }
    }

    [Token(Token = "0x17003F37")]
    [JsonProperty("hidden")]
    public bool Hidden
    {
        [Token(Token = "0x60194FC")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060194FC nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Hidden__BackingField;
        }
        [Token(Token = "0x60194FD")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060194FD nativeRVA=0x75CC60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Hidden__BackingField = value;
        }
    }

    [Token(Token = "0x17003F38")]
    [JsonProperty("showConditions")]
    public bool ShowConditions
    {
        [Token(Token = "0x60194FE")]
        [Address(RVA = "0xC814D0", Offset = "0xC7FED0", VA = "0x180C814D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060194FE nativeRVA=0xC814D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShowConditions__BackingField;
        }
        [Token(Token = "0x60194FF")]
        [Address(RVA = "0xC814E0", Offset = "0xC7FEE0", VA = "0x180C814E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060194FF nativeRVA=0xC814E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ShowConditions__BackingField = value;
        }
    }

    [Token(Token = "0x17003F39")]
    [JsonProperty("progressBarEnabled")]
    public bool ShowProgressBar
    {
        [Token(Token = "0x6019500")]
        [Address(RVA = "0xD5CA20", Offset = "0xD5B420", VA = "0x180D5CA20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06019500 nativeRVA=0xD5CA20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShowProgressBar__BackingField;
        }
        [Token(Token = "0x6019501")]
        [Address(RVA = "0xD5CA30", Offset = "0xD5B430", VA = "0x180D5CA30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06019501 nativeRVA=0xD5CA30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ShowProgressBar__BackingField = value;
        }
    }

    [Token(Token = "0x17003F3A")]
    [JsonProperty("rewards")]
    public IReadOnlyList<QuestReward> Rewards
    {
        [Token(Token = "0x6019502")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06019502 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Rewards__BackingField;
        }
        [Token(Token = "0x6019503")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019503 token=0x6019503 RVA=0x72C160"); }
    }

    [Token(Token = "0x17003F3B")]
    [JsonProperty("conditions")]
    public ConditionsDict Conditions
    {
        [Token(Token = "0x6019504")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06019504 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Conditions__BackingField;
        }
        [Token(Token = "0x6019505")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019505 token=0x6019505 RVA=0x7397B0"); }
    }

    [Token(Token = "0x17003F3C")]
    [JsonProperty("showProgress")]
    public bool ShowProgress
    {
        [Token(Token = "0x6019506")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06019506 nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShowProgress__BackingField;
        }
        [Token(Token = "0x6019507")]
        [Address(RVA = "0x751BC0", Offset = "0x7505C0", VA = "0x180751BC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06019507 nativeRVA=0x751BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ShowProgress__BackingField = value;
        }
    }

    [Token(Token = "0x17003F3D")]
    [JsonProperty("rarity")]
    public EAchievementRarity Rarity
    {
        [Token(Token = "0x6019508")]
        [Address(RVA = "0xC6E450", Offset = "0xC6CE50", VA = "0x180C6E450")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06019508 nativeRVA=0xC6E450.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Rarity__BackingField;
        }
        [Token(Token = "0x6019509")]
        [Address(RVA = "0xE16DD0", Offset = "0xE157D0", VA = "0x180E16DD0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06019509 nativeRVA=0xE16DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Rarity__BackingField = value;
        }
    }

    [Token(Token = "0x17003F3E")]
    [JsonProperty("side")]
    public ETaskPlayerSide PlayerSide
    {
        [Token(Token = "0x601950A")]
        [Address(RVA = "0x73EC80", Offset = "0x73D680", VA = "0x18073EC80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601950A nativeRVA=0x73EC80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerSide__BackingField;
        }
        [Token(Token = "0x601950B")]
        [Address(RVA = "0x8F0E30", Offset = "0x8EF830", VA = "0x1808F0E30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601950B nativeRVA=0x8F0E30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerSide__BackingField = value;
        }
    }

    [Token(Token = "0x17003F3F")]
    [JsonIgnore]
    public string Title
    {
        [Token(Token = "0x601950C")]
        [Address(RVA = "0x1A1DDB0", Offset = "0x1A1C7B0", VA = "0x181A1DDB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601950C token=0x601950C RVA=0x1A1DDB0"); }
    }

    [Token(Token = "0x17003F40")]
    [JsonIgnore]
    public string Description
    {
        [Token(Token = "0x601950D")]
        [Address(RVA = "0x1A1DE60", Offset = "0x1A1C860", VA = "0x181A1DE60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601950D token=0x601950D RVA=0x1A1DE60"); }
    }

    [Token(Token = "0x17003F41")]
    [JsonIgnore]
    public Sprite Sprite
    {
        [Token(Token = "0x601950E")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601950E nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Sprite__BackingField;
        }
        [Token(Token = "0x601950F")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601950F token=0x601950F RVA=0x722760"); }
    }

    [Token(Token = "0x60194F2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AchievementTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194F2 token=0x60194F2 RVA=0x6C2000");
    }

    [Token(Token = "0x60194F3")]
    [Address(RVA = "0x1A1DCA0", Offset = "0x1A1C6A0", VA = "0x181A1DCA0")]
    public AchievementTemplate(string id, string imageUrl, string assetPath, bool hidden)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194F3 token=0x60194F3 RVA=0x1A1DCA0");
    }

    [Token(Token = "0x6019510")]
    [Address(RVA = "0x1A1DF10", Offset = "0x1A1C910", VA = "0x181A1DF10")]
    [AsyncStateMachine(typeof(_003CLoadIconSprite_003Ed__59))]
    public Task LoadIconSprite(IImageLoader session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019510 token=0x6019510 RVA=0x1A1DF10");
    }
}
