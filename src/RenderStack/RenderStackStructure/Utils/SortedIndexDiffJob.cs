// REVIEWED GAME SOURCE. Selected managed utility behavior recovered from native code.
// Evidence: evidence/renderstack-utility-next-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace RenderStackStructure.Utils;

[Token(Token = "0x20002C4")]
[BurstCompile(OptimizeFor = OptimizeFor.Performance)]
internal struct SortedIndexDiffJob : IJob
{
    [Token(Token = "0x400126F")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    [NoAlias]
    public NativeArray<int> OldIndices;

    [Token(Token = "0x4001270")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    [NoAlias]
    public NativeArray<int> NewIndices;

    [Token(Token = "0x4001271")]
    [FieldOffset(Offset = "0x20")]
    [WriteOnly]
    [NoAlias]
    public NativeArray<int> AddedIndices;

    [Token(Token = "0x4001272")]
    [FieldOffset(Offset = "0x30")]
    [WriteOnly]
    [NoAlias]
    public NativeArray<int> RemovedIndices;

    [Token(Token = "0x4001273")]
    [FieldOffset(Offset = "0x40")]
    [NoAlias]
    public NativeArray<int> Counts;

    [Token(Token = "0x4001274")]
    [FieldOffset(Offset = "0x50")]
    public int OldCount;

    [Token(Token = "0x4001275")]
    [FieldOffset(Offset = "0x54")]
    public int NewCount;

    [Token(Token = "0x60012AA")]
    [Address(RVA = "0x4B79B40", Offset = "0x4B78540", VA = "0x184B79B40", Slot = "4")]
    public void Execute()
    {
        // Reimplemented token=0x060012AA nativeRVA=0x4B79B40.
        // Evidence: evidence/renderstack-utility-next-native.json.
        int oldIndex = 0;
        int newIndex = 0;
        int addedCount = 0;
        int removedCount = 0;

        while (oldIndex < OldCount && newIndex < NewCount)
        {
            int oldValue = OldIndices[oldIndex];
            int newValue = NewIndices[newIndex];
            if (oldValue == newValue)
            {
                oldIndex++;
                newIndex++;
            }
            else if (oldValue < newValue)
            {
                RemovedIndices[removedCount++] = oldValue;
                oldIndex++;
            }
            else
            {
                AddedIndices[addedCount++] = newValue;
                newIndex++;
            }
        }

        while (oldIndex < OldCount)
        {
            RemovedIndices[removedCount++] = OldIndices[oldIndex++];
        }
        while (newIndex < NewCount)
        {
            AddedIndices[addedCount++] = NewIndices[newIndex++];
        }

        Counts[0] = addedCount;
        Counts[1] = removedCount;
    }
}
