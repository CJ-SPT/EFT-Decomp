// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x200341B")]
public sealed class DialogSetVariableAction : DialogAction
{
    [Token(Token = "0x200341C")]
    public sealed class SaveStateData
    {
        [Token(Token = "0x4010AD1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private MongoID VariableId__BackingField;

        [Token(Token = "0x4010AD2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [CompilerGenerated]
        private int Value__BackingField;

        [Token(Token = "0x4010AD3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        [CompilerGenerated]
        private DialogLineTemplate.ESaveStateType Storage__BackingField;

        [Token(Token = "0x170033AC")]
        [JsonProperty("variableId")]
        public MongoID VariableId
        {
            [Token(Token = "0x6013C34")]
            [Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C34 token=0x6013C34 RVA=0x7FA000"); }
            [Token(Token = "0x6013C35")]
            [Address(RVA = "0x7FA020", Offset = "0x7F8A20", VA = "0x1807FA020")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C35 token=0x6013C35 RVA=0x7FA020"); }
        }

        [Token(Token = "0x170033AD")]
        [JsonProperty("value")]
        public int Value
        {
            [Token(Token = "0x6013C36")]
            [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06013C36 nativeRVA=0x75EB90.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Value__BackingField;
            }
            [Token(Token = "0x6013C37")]
            [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x06013C37 nativeRVA=0x75EBA0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Value__BackingField = value;
            }
        }

        [Token(Token = "0x170033AE")]
        [JsonProperty("saveScope")]
        public DialogLineTemplate.ESaveStateType Storage
        {
            [Token(Token = "0x6013C38")]
            [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06013C38 nativeRVA=0x871A50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Storage__BackingField;
            }
            [Token(Token = "0x6013C39")]
            [Address(RVA = "0x871A60", Offset = "0x870460", VA = "0x180871A60")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x06013C39 nativeRVA=0x871A60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Storage__BackingField = value;
            }
        }

        [Token(Token = "0x6013C3A")]
        [Address(RVA = "0x129A3C0", Offset = "0x1298DC0", VA = "0x18129A3C0")]
        [JsonConstructor]
        public SaveStateData(
            [JsonProperty("variableId")] MongoID variableId,
            [JsonProperty("value")] int value,
            [Optional] [MetadataOffset(Offset = "0x1100A7")] [JsonProperty("saveScope")] DialogLineTemplate.ESaveStateType storage
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C3A token=0x6013C3A RVA=0x129A3C0");
        }

        [Token(Token = "0x6013C3B")]
        [Address(RVA = "0x129A440", Offset = "0x1298E40", VA = "0x18129A440")]
        public void Deconstruct(out MongoID variable, out int value, out DialogLineTemplate.ESaveStateType type)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C3B token=0x6013C3B RVA=0x129A440");
        }

        [Token(Token = "0x6013C3C")]
        [Address(RVA = "0x129A4C0", Offset = "0x1298EC0", VA = "0x18129A4C0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C3C token=0x6013C3C RVA=0x129A4C0");
        }
    }

    [Token(Token = "0x4010ACD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [JsonProperty("variableId")]
    private MongoID _variableId;

    [Token(Token = "0x4010ACE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [JsonProperty("value")]
    private int _value;

    [Token(Token = "0x4010ACF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    [JsonProperty("saveScope")]
    private DialogLineTemplate.ESaveStateType _storage;

    [Token(Token = "0x4010AD0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private SaveStateData _variable;

    [Token(Token = "0x170033A9")]
    public SaveStateData Variable
    {
        [Token(Token = "0x6013C30")]
        [Address(RVA = "0x129A1A0", Offset = "0x1298BA0", VA = "0x18129A1A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C30 token=0x6013C30 RVA=0x129A1A0"); }
    }

    [Token(Token = "0x170033AA")]
    public override bool Queued
    {
        [Token(Token = "0x6013C31")]
        [Address(RVA = "0x129A2F0", Offset = "0x1298CF0", VA = "0x18129A2F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C31 token=0x6013C31 RVA=0x129A2F0"); }
    }

    [Token(Token = "0x170033AB")]
    public override EActionType Type
    {
        [Token(Token = "0x6013C32")]
        [Address(RVA = "0xB5BCB0", Offset = "0xB5A6B0", VA = "0x180B5BCB0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C32 token=0x6013C32 RVA=0xB5BCB0"); }
    }

    [Token(Token = "0x6013C2E")]
    [Address(RVA = "0x1298800", Offset = "0x1297200", VA = "0x181298800")]
    [JsonConstructor]
    public DialogSetVariableAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C2E token=0x6013C2E RVA=0x1298800");
    }

    [Token(Token = "0x6013C2F")]
    [Address(RVA = "0x129A0B0", Offset = "0x1298AB0", VA = "0x18129A0B0")]
    public DialogSetVariableAction(SaveStateData variable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C2F token=0x6013C2F RVA=0x129A0B0");
    }

    [Token(Token = "0x6013C33")]
    [Address(RVA = "0x129A320", Offset = "0x1298D20", VA = "0x18129A320", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C33 token=0x6013C33 RVA=0x129A320");
    }
}
