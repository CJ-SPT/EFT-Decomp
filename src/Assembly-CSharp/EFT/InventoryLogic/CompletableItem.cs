// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E6F")]
public class CompletableItem : Item
{
    [Token(Token = "0x2002E70")]
    public sealed class CompletableCondition
    {
        [Token(Token = "0x400F745")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private MongoID CompletableItem__BackingField;

        [Token(Token = "0x400F746")]
        [FieldOffset(Offset = "0x28")]
        [CompilerGenerated]
        private bool IsCompleted__BackingField;

        [Token(Token = "0x17002CAE")]
        [JsonProperty("CompletableItem")]
        public MongoID CompletableItem
        {
            [Token(Token = "0x6011D42")]
            [Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D42 token=0x6011D42 RVA=0x7FA000"); }
            [Token(Token = "0x6011D43")]
            [Address(RVA = "0x7FA020", Offset = "0x7F8A20", VA = "0x1807FA020")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D43 token=0x6011D43 RVA=0x7FA020"); }
        }

        [Token(Token = "0x17002CAF")]
        [JsonProperty("IsCompleted")]
        public bool IsCompleted
        {
            [Token(Token = "0x6011D44")]
            [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06011D44 nativeRVA=0x90B210.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.IsCompleted__BackingField;
            }
            [Token(Token = "0x6011D45")]
            [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x06011D45 nativeRVA=0x90B200.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.IsCompleted__BackingField = value;
            }
        }

        [Token(Token = "0x6011D46")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public CompletableCondition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D46 token=0x6011D46 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002E71")]
    public sealed class QuestStatusCondition
    {
        [Token(Token = "0x400F747")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private string QuestId__BackingField;

        [Token(Token = "0x400F748")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private bool Started__BackingField;

        [Token(Token = "0x400F749")]
        [FieldOffset(Offset = "0x19")]
        [CompilerGenerated]
        private bool Completed__BackingField;

        [Token(Token = "0x400F74A")]
        [FieldOffset(Offset = "0x1A")]
        [CompilerGenerated]
        private bool Failed__BackingField;

        [Token(Token = "0x17002CB0")]
        [JsonProperty("QuestId")]
        public string QuestId
        {
            [Token(Token = "0x6011D47")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06011D47 nativeRVA=0x747140.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.QuestId__BackingField;
            }
            [Token(Token = "0x6011D48")]
            [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D48 token=0x6011D48 RVA=0x700780"); }
        }

        [Token(Token = "0x17002CB1")]
        [JsonProperty("Started")]
        public bool Started
        {
            [Token(Token = "0x6011D49")]
            [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06011D49 nativeRVA=0x8BBC40.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Started__BackingField;
            }
            [Token(Token = "0x6011D4A")]
            [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x06011D4A nativeRVA=0x9624D0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Started__BackingField = value;
            }
        }

        [Token(Token = "0x17002CB2")]
        [JsonProperty("Completed")]
        public bool Completed
        {
            [Token(Token = "0x6011D4B")]
            [Address(RVA = "0x10BAFC0", Offset = "0x10B99C0", VA = "0x1810BAFC0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06011D4B nativeRVA=0x10BAFC0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Completed__BackingField;
            }
            [Token(Token = "0x6011D4C")]
            [Address(RVA = "0x8709A0", Offset = "0x86F3A0", VA = "0x1808709A0")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x06011D4C nativeRVA=0x8709A0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Completed__BackingField = value;
            }
        }

        [Token(Token = "0x17002CB3")]
        [JsonProperty("Failed")]
        public bool Failed
        {
            [Token(Token = "0x6011D4D")]
            [Address(RVA = "0x10BAFD0", Offset = "0x10B99D0", VA = "0x1810BAFD0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06011D4D nativeRVA=0x10BAFD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Failed__BackingField;
            }
            [Token(Token = "0x6011D4E")]
            [Address(RVA = "0x10BAFE0", Offset = "0x10B99E0", VA = "0x1810BAFE0")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x06011D4E nativeRVA=0x10BAFE0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Failed__BackingField = value;
            }
        }

        [Token(Token = "0x6011D4F")]
        [Address(RVA = "0x10BAFF0", Offset = "0x10B99F0", VA = "0x1810BAFF0")]
        public bool IsStatusMatch(EQuestStatus status)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D4F token=0x6011D4F RVA=0x10BAFF0");
        }

        [Token(Token = "0x6011D50")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public QuestStatusCondition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D50 token=0x6011D50 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400F744")]
    [FieldOffset(Offset = "0x78")]
    private readonly CompletableTemplate _template;

    [Token(Token = "0x17002CA8")]
    public override bool QuestItem
    {
        [Token(Token = "0x6011D3A")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "6")]
        get
        {
            // Reimplemented token=0x06011D3A nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17002CA9")]
    public bool IsPersonal
    {
        [Token(Token = "0x6011D3B")]
        [Address(RVA = "0x10BADD0", Offset = "0x10B97D0", VA = "0x1810BADD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D3B token=0x6011D3B RVA=0x10BADD0"); }
    }

    [Token(Token = "0x17002CAA")]
    public int RequiredLevel
    {
        [Token(Token = "0x6011D3D")]
        [Address(RVA = "0x10BAE70", Offset = "0x10B9870", VA = "0x1810BAE70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D3D token=0x6011D3D RVA=0x10BAE70"); }
    }

    [Token(Token = "0x17002CAB")]
    public QuestStatusCondition[] RequiredQuestsStatus
    {
        [Token(Token = "0x6011D3E")]
        [Address(RVA = "0x10BAE90", Offset = "0x10B9890", VA = "0x1810BAE90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D3E token=0x6011D3E RVA=0x10BAE90"); }
    }

    [Token(Token = "0x17002CAC")]
    public CompletableCondition[] RequiredCompletedItems
    {
        [Token(Token = "0x6011D3F")]
        [Address(RVA = "0x10BAEB0", Offset = "0x10B98B0", VA = "0x1810BAEB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D3F token=0x6011D3F RVA=0x10BAEB0"); }
    }

    [Token(Token = "0x17002CAD")]
    public float NotificationDuration
    {
        [Token(Token = "0x6011D40")]
        [Address(RVA = "0x10BAED0", Offset = "0x10B98D0", VA = "0x1810BAED0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D40 token=0x6011D40 RVA=0x10BAED0"); }
    }

    [Token(Token = "0x6011D3C")]
    [Address(RVA = "0x10BAE00", Offset = "0x10B9800", VA = "0x1810BAE00")]
    public bool AllowForSide(EPlayerSide side)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D3C token=0x6011D3C RVA=0x10BAE00");
    }

    [Token(Token = "0x6011D41")]
    [Address(RVA = "0x10BAEF0", Offset = "0x10B98F0", VA = "0x1810BAEF0")]
    public CompletableItem(string id, CompletableTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D41 token=0x6011D41 RVA=0x10BAEF0");
    }
}
