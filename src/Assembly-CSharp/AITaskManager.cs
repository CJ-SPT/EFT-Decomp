// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200060F")]
public class AITaskManager
{
    [Token(Token = "0x2000610")]
    public class AISimpleTaskData
    {
        [Token(Token = "0x4002174")]
        [FieldOffset(Offset = "0x10")]
        public int Id;

        [Token(Token = "0x4002175")]
        [FieldOffset(Offset = "0x18")]
        public Action Task;

        [Token(Token = "0x4002176")]
        [FieldOffset(Offset = "0x20")]
        public float Delay;

        [Token(Token = "0x4002177")]
        [FieldOffset(Offset = "0x24")]
        public float StartTime;

        [Token(Token = "0x4002178")]
        [FieldOffset(Offset = "0x28")]
        public bool IsCancelRequested;

        [Token(Token = "0x4002179")]
        [FieldOffset(Offset = "0x30")]
        public BotOwner Bot;

        [Token(Token = "0x6002EC7")]
        [Address(RVA = "0x1B97180", Offset = "0x1B95B80", VA = "0x181B97180")]
        public void Init(int id, Action task, float delay, float startTime, BotOwner bot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EC7 token=0x6002EC7 RVA=0x1B97180");
        }

        [Token(Token = "0x6002EC8")]
        [Address(RVA = "0x1B97260", Offset = "0x1B95C60", VA = "0x181B97260")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EC8 token=0x6002EC8 RVA=0x1B97260");
        }

        [Token(Token = "0x6002EC9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public AISimpleTaskData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EC9 token=0x6002EC9 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000611")]
    private class AIRegularTaskGroup
    {
        [Token(Token = "0x2000612")]
        public class AIRegularTaskData
        {
            [Token(Token = "0x4002181")]
            [FieldOffset(Offset = "0x10")]
            public int Id;

            [Token(Token = "0x4002182")]
            [FieldOffset(Offset = "0x18")]
            public IAITaskUpdatable Updatable;

            [Token(Token = "0x4002183")]
            [FieldOffset(Offset = "0x20")]
            public float LastUpdateTime;

            [Token(Token = "0x4002184")]
            [FieldOffset(Offset = "0x24")]
            public bool RemoveRequested;

            [Token(Token = "0x6002ECF")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public AIRegularTaskData()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002ECF token=0x6002ECF RVA=0x6C2000");
            }
        }

        [Token(Token = "0x2000613")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass11_0
        {
            [Token(Token = "0x4002185")]
            [FieldOffset(Offset = "0x10")]
            public AIRegularTaskData data;

            [Token(Token = "0x4002186")]
            [FieldOffset(Offset = "0x18")]
            public float delta;

            [Token(Token = "0x6002ED0")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass11_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002ED0 token=0x6002ED0 RVA=0x6C2000");
            }

            [Token(Token = "0x6002ED1")]
            [Address(RVA = "0x1B97A90", Offset = "0x1B96490", VA = "0x181B97A90")]
            internal void _003CUpdateGroup_003Eb__0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002ED1 token=0x6002ED1 RVA=0x1B97A90");
            }
        }

        [Token(Token = "0x400217A")]
        [FieldOffset(Offset = "0x10")]
        public readonly float DefaultUpdatePeriod;

        [Token(Token = "0x400217B")]
        [FieldOffset(Offset = "0x14")]
        public readonly int AverageTaskCount;

        [Token(Token = "0x400217C")]
        [FieldOffset(Offset = "0x18")]
        public readonly float MaxUpdatePeriod;

        [Token(Token = "0x400217D")]
        [FieldOffset(Offset = "0x20")]
        public readonly List<AIRegularTaskData> Datas;

        [Token(Token = "0x400217E")]
        [FieldOffset(Offset = "0x28")]
        public readonly Dictionary<int, AIRegularTaskData> DataById;

        [Token(Token = "0x400217F")]
        [FieldOffset(Offset = "0x30")]
        private int _idsCounter;

        [Token(Token = "0x4002180")]
        [FieldOffset(Offset = "0x34")]
        private int _lastHandledIndex;

        [Token(Token = "0x6002ECA")]
        [Address(RVA = "0x1B972C0", Offset = "0x1B95CC0", VA = "0x181B972C0")]
        public AIRegularTaskGroup(float defaultUpdPeriod, int avgTaskCount, float maxUpdPeriod)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002ECA token=0x6002ECA RVA=0x1B972C0");
        }

        [Token(Token = "0x6002ECB")]
        [Address(RVA = "0x1B97540", Offset = "0x1B95F40", VA = "0x181B97540")]
        public int AddNewTask(IAITaskUpdatable updatable)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002ECB token=0x6002ECB RVA=0x1B97540");
        }

        [Token(Token = "0x6002ECC")]
        [Address(RVA = "0x1B976C0", Offset = "0x1B960C0", VA = "0x181B976C0")]
        public void RemoveTask(int id)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002ECC token=0x6002ECC RVA=0x1B976C0");
        }

        [Token(Token = "0x6002ECD")]
        [Address(RVA = "0x1B97740", Offset = "0x1B96140", VA = "0x181B97740")]
        public void UpdateGroup(EAITaskGroupType groupType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002ECD token=0x6002ECD RVA=0x1B97740");
        }

        [Token(Token = "0x6002ECE")]
        [Address(RVA = "0x1B97A00", Offset = "0x1B96400", VA = "0x181B97A00")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002ECE token=0x6002ECE RVA=0x1B97A00");
        }
    }

    [Token(Token = "0x2000614")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x4002187")]
        [FieldOffset(Offset = "0x10")]
        public AISimpleTaskData tskData;

        [Token(Token = "0x6002ED2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002ED2 token=0x6002ED2 RVA=0x6C2000");
        }

        [Token(Token = "0x6002ED3")]
        [Address(RVA = "0x1B97AF0", Offset = "0x1B964F0", VA = "0x181B97AF0")]
        internal void _003CUpdateSimpleTasks_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002ED3 token=0x6002ED3 RVA=0x1B97AF0");
        }
    }

    [Token(Token = "0x400216D")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<AISimpleTaskData> _simpleTasks;

    [Token(Token = "0x400216E")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<int, AISimpleTaskData> _simpleTaskById;

    [Token(Token = "0x400216F")]
    [FieldOffset(Offset = "0x20")]
    private int _simpleTasksIdCounter;

    [Token(Token = "0x4002170")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<EAITaskGroupType, AIRegularTaskGroup> _regularTasks;

    [Token(Token = "0x4002171")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<IAITaskUpdatable, (EAITaskGroupType, int)> _disposeInfoPerUpdatable;

    [Token(Token = "0x4002172")]
    [FieldOffset(Offset = "0x38")]
    private readonly Queue<AISimpleTaskData> _simpleTaskDataPool;

    [Token(Token = "0x4002173")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Stopwatch _taskMeasureSw;

    [Token(Token = "0x6002EB7")]
    [Address(RVA = "0x1B95350", Offset = "0x1B93D50", VA = "0x181B95350")]
    public AITaskManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EB7 token=0x6002EB7 RVA=0x1B95350");
    }

    [Token(Token = "0x6002EB8")]
    [Address(RVA = "0x1B958F0", Offset = "0x1B942F0", VA = "0x181B958F0")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EB8 token=0x6002EB8 RVA=0x1B958F0");
    }

    [Token(Token = "0x6002EB9")]
    [Address(RVA = "0x1B95910", Offset = "0x1B94310", VA = "0x181B95910")]
    public int RegisterDelayedTask(float delay, Action task)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EB9 token=0x6002EB9 RVA=0x1B95910");
    }

    [Token(Token = "0x6002EBA")]
    [Address(RVA = "0x1B959E0", Offset = "0x1B943E0", VA = "0x181B959E0")]
    public int RegisterDelayedTask(BotOwner bot, float delay, Action task)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EBA token=0x6002EBA RVA=0x1B959E0");
    }

    [Token(Token = "0x6002EBB")]
    [Address(RVA = "0x1B95AC0", Offset = "0x1B944C0", VA = "0x181B95AC0")]
    public void CancelDelayedTask(int taskId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EBB token=0x6002EBB RVA=0x1B95AC0");
    }

    [Token(Token = "0x6002EBC")]
    [Address(RVA = "0x1B95B40", Offset = "0x1B94540", VA = "0x181B95B40")]
    public void RegisterRegularTask(EAITaskGroupType group, IAITaskUpdatable task)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EBC token=0x6002EBC RVA=0x1B95B40");
    }

    [Token(Token = "0x6002EBD")]
    [Address(RVA = "0x1B95D70", Offset = "0x1B94770", VA = "0x181B95D70")]
    public void UnregisterRegularTask(IAITaskUpdatable regularTask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EBD token=0x6002EBD RVA=0x1B95D70");
    }

    [Token(Token = "0x6002EBE")]
    [Address(RVA = "0x1B95EF0", Offset = "0x1B948F0", VA = "0x181B95EF0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EBE token=0x6002EBE RVA=0x1B95EF0");
    }

    [Token(Token = "0x6002EBF")]
    [Address(RVA = "0x1B96430", Offset = "0x1B94E30", VA = "0x181B96430")]
    private void UpdateSimpleTasks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EBF token=0x6002EBF RVA=0x1B96430");
    }

    [Token(Token = "0x6002EC0")]
    [Address(RVA = "0x1B969A0", Offset = "0x1B953A0", VA = "0x181B969A0")]
    private void UpdateRegularTasks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EC0 token=0x6002EC0 RVA=0x1B969A0");
    }

    [Token(Token = "0x6002EC1")]
    [Address(RVA = "0x1B96B50", Offset = "0x1B95550", VA = "0x181B96B50")]
    private static void MeasureTaskStep(string stepName, Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EC1 token=0x6002EC1 RVA=0x1B96B50");
    }

    [Token(Token = "0x6002EC2")]
    [Address(RVA = "0x1B96B80", Offset = "0x1B95580", VA = "0x181B96B80")]
    private static string GetSimpleTaskName(AISimpleTaskData tskData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EC2 token=0x6002EC2 RVA=0x1B96B80");
    }

    [Token(Token = "0x6002EC3")]
    [Address(RVA = "0x1B96D50", Offset = "0x1B95750", VA = "0x181B96D50")]
    private static string GetRegularTaskName(AIRegularTaskGroup.AIRegularTaskData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EC3 token=0x6002EC3 RVA=0x1B96D50");
    }

    [Token(Token = "0x6002EC4")]
    [Address(RVA = "0x1B96E30", Offset = "0x1B95830", VA = "0x181B96E30")]
    private AISimpleTaskData PopSimpleData(Action task, float delay, BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EC4 token=0x6002EC4 RVA=0x1B96E30");
    }

    [Token(Token = "0x6002EC5")]
    [Address(RVA = "0x1B97010", Offset = "0x1B95A10", VA = "0x181B97010")]
    private void PushSimpleData(AISimpleTaskData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EC5 token=0x6002EC5 RVA=0x1B97010");
    }

    [Token(Token = "0x6002EC6")]
    [Address(RVA = "0x1B970D0", Offset = "0x1B95AD0", VA = "0x181B970D0")]
    static AITaskManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EC6 token=0x6002EC6 RVA=0x1B970D0");
    }
}
