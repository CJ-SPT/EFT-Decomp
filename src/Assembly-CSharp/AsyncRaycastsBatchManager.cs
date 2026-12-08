// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

[Token(Token = "0x20008A0")]
public class AsyncRaycastsBatchManager
{
    [Token(Token = "0x20008A1")]
    public class RaycastJobContainer
    {
        [Token(Token = "0x4003217")]
        [FieldOffset(Offset = "0x10")]
        private BatchData _rootData;

        [Token(Token = "0x4003218")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private RaycastCommand Command__BackingField;

        [Token(Token = "0x4003219")]
        [FieldOffset(Offset = "0x50")]
        [CompilerGenerated]
        private RaycastHit Result__BackingField;

        [Token(Token = "0x400321A")]
        [FieldOffset(Offset = "0x80")]
        [CompilerGenerated]
        private bool Cocked__BackingField;

        [Token(Token = "0x400321B")]
        [FieldOffset(Offset = "0x81")]
        [CompilerGenerated]
        private bool ResultIsActual__BackingField;

        [Token(Token = "0x170009D2")]
        public RaycastCommand Command
        {
            [Token(Token = "0x6003CEB")]
            [Address(RVA = "0x1CF2290", Offset = "0x1CF0C90", VA = "0x181CF2290")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CEB token=0x6003CEB RVA=0x1CF2290"); }
            [Token(Token = "0x6003CEC")]
            [Address(RVA = "0x1CF22C0", Offset = "0x1CF0CC0", VA = "0x181CF22C0")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CEC token=0x6003CEC RVA=0x1CF22C0");
            }
        }

        [Token(Token = "0x170009D3")]
        public RaycastHit Result
        {
            [Token(Token = "0x6003CED")]
            [Address(RVA = "0x1CF22E0", Offset = "0x1CF0CE0", VA = "0x181CF22E0")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CED token=0x6003CED RVA=0x1CF22E0"); }
            [Token(Token = "0x6003CEE")]
            [Address(RVA = "0x1CF2300", Offset = "0x1CF0D00", VA = "0x181CF2300")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CEE token=0x6003CEE RVA=0x1CF2300");
            }
        }

        [Token(Token = "0x170009D4")]
        public bool Cocked
        {
            [Token(Token = "0x6003CEF")]
            [Address(RVA = "0xA53B50", Offset = "0xA52550", VA = "0x180A53B50")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06003CEF nativeRVA=0xA53B50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Cocked__BackingField;
            }
            [Token(Token = "0x6003CF0")]
            [Address(RVA = "0xA53B60", Offset = "0xA52560", VA = "0x180A53B60")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x06003CF0 nativeRVA=0xA53B60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Cocked__BackingField = value;
            }
        }

        [Token(Token = "0x170009D5")]
        public bool ResultIsActual
        {
            [Token(Token = "0x6003CF1")]
            [Address(RVA = "0x1087AA0", Offset = "0x10864A0", VA = "0x181087AA0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06003CF1 nativeRVA=0x1087AA0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ResultIsActual__BackingField;
            }
            [Token(Token = "0x6003CF2")]
            [Address(RVA = "0x1087AB0", Offset = "0x10864B0", VA = "0x181087AB0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x06003CF2 nativeRVA=0x1087AB0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.ResultIsActual__BackingField = value;
            }
        }

        [Token(Token = "0x6003CF3")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public RaycastJobContainer(BatchData root)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CF3 token=0x6003CF3 RVA=0x700780");
        }

        [Token(Token = "0x6003CF4")]
        [Address(RVA = "0x1CF2320", Offset = "0x1CF0D20", VA = "0x181CF2320")]
        public void SetNewCommand(RaycastCommand newCommand)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CF4 token=0x6003CF4 RVA=0x1CF2320");
        }

        [Token(Token = "0x6003CF5")]
        [Address(RVA = "0x1CF2350", Offset = "0x1CF0D50", VA = "0x181CF2350")]
        public void SetResult(RaycastHit result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CF5 token=0x6003CF5 RVA=0x1CF2350");
        }

        [Token(Token = "0x6003CF6")]
        [Address(RVA = "0x1CF2380", Offset = "0x1CF0D80", VA = "0x181CF2380")]
        public void CheckCompleteBatch()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CF6 token=0x6003CF6 RVA=0x1CF2380");
        }

        [Token(Token = "0x6003CF7")]
        [Address(RVA = "0x1CF23A0", Offset = "0x1CF0DA0", VA = "0x181CF23A0")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CF7 token=0x6003CF7 RVA=0x1CF23A0");
        }
    }

    [Token(Token = "0x20008A2")]
    public class BatchData
    {
        [Token(Token = "0x400321C")]
        [FieldOffset(Offset = "0x10")]
        private readonly string _batchId;

        [Token(Token = "0x400321D")]
        [FieldOffset(Offset = "0x18")]
        private readonly List<RaycastJobContainer> _registeredContainers;

        [Token(Token = "0x400321E")]
        [FieldOffset(Offset = "0x20")]
        private JobHandle _castHandle;

        [Token(Token = "0x400321F")]
        [FieldOffset(Offset = "0x30")]
        private NativeArray<RaycastCommand> _commands;

        [Token(Token = "0x4003220")]
        [FieldOffset(Offset = "0x40")]
        private NativeArray<RaycastHit> _results;

        [Token(Token = "0x4003221")]
        [FieldOffset(Offset = "0x50")]
        private bool _batchInProgress;

        [Token(Token = "0x6003CF8")]
        [Address(RVA = "0x1CF2450", Offset = "0x1CF0E50", VA = "0x181CF2450")]
        public BatchData(string batchid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CF8 token=0x6003CF8 RVA=0x1CF2450");
        }

        [Token(Token = "0x6003CF9")]
        [Address(RVA = "0x1CF2570", Offset = "0x1CF0F70", VA = "0x181CF2570")]
        public void RegisterContainer(RaycastJobContainer container)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CF9 token=0x6003CF9 RVA=0x1CF2570");
        }

        [Token(Token = "0x6003CFA")]
        [Address(RVA = "0x1CF2660", Offset = "0x1CF1060", VA = "0x181CF2660")]
        public void UnregisterContainer(RaycastJobContainer container)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CFA token=0x6003CFA RVA=0x1CF2660");
        }

        [Token(Token = "0x6003CFB")]
        [Address(RVA = "0x1CF2710", Offset = "0x1CF1110", VA = "0x181CF2710")]
        public void ExecuteBatch()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CFB token=0x6003CFB RVA=0x1CF2710");
        }

        [Token(Token = "0x6003CFC")]
        [Address(RVA = "0x1CF2BB0", Offset = "0x1CF15B0", VA = "0x181CF2BB0")]
        public void CheckCompleteBatch()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CFC token=0x6003CFC RVA=0x1CF2BB0");
        }

        [Token(Token = "0x6003CFD")]
        [Address(RVA = "0x1CF2D60", Offset = "0x1CF1760", VA = "0x181CF2D60")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CFD token=0x6003CFD RVA=0x1CF2D60");
        }
    }

    [Token(Token = "0x4003215")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<string, BatchData> _batchDataById;

    [Token(Token = "0x4003216")]
    [FieldOffset(Offset = "0x0")]
    private static AsyncRaycastsBatchManager _instance;

    [Token(Token = "0x170009D1")]
    public static AsyncRaycastsBatchManager Instance
    {
        [Token(Token = "0x6003CE6")]
        [Address(RVA = "0x1CF1C10", Offset = "0x1CF0610", VA = "0x181CF1C10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CE6 token=0x6003CE6 RVA=0x1CF1C10"); }
    }

    [Token(Token = "0x6003CE7")]
    [Address(RVA = "0x1CF1D90", Offset = "0x1CF0790", VA = "0x181CF1D90")]
    public RaycastJobContainer CreateContainerForBatch(string batchId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CE7 token=0x6003CE7 RVA=0x1CF1D90");
    }

    [Token(Token = "0x6003CE8")]
    [Address(RVA = "0x1CF20D0", Offset = "0x1CF0AD0", VA = "0x181CF20D0")]
    public void ExecuteBatch(string batchId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CE8 token=0x6003CE8 RVA=0x1CF20D0");
    }

    [Token(Token = "0x6003CE9")]
    [Address(RVA = "0x1CF2150", Offset = "0x1CF0B50", VA = "0x181CF2150")]
    public void ManuallyCompleteBatch(string batchId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CE9 token=0x6003CE9 RVA=0x1CF2150");
    }

    [Token(Token = "0x6003CEA")]
    [Address(RVA = "0x1CF21D0", Offset = "0x1CF0BD0", VA = "0x181CF21D0")]
    public AsyncRaycastsBatchManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CEA token=0x6003CEA RVA=0x1CF21D0");
    }
}
