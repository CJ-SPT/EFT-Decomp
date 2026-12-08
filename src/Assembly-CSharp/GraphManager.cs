// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20000EA")]
public class GraphManager : MonoBehaviour
{
    [Token(Token = "0x20000EB")]
    public struct Matrix4x4Wrapper
    {
        [Token(Token = "0x40005F6")]
        [FieldOffset(Offset = "0x0")]
        public Vector3 Translation;

        [Token(Token = "0x40005F7")]
        [FieldOffset(Offset = "0xC")]
        public Quaternion Rotation;

        [Token(Token = "0x40005F8")]
        [FieldOffset(Offset = "0x1C")]
        public Vector3 Scale;

        [Token(Token = "0x40005F9")]
        [FieldOffset(Offset = "0x28")]
        public Matrix4x4 TRS;

        [Token(Token = "0x60005E6")]
        [Address(RVA = "0x16FE780", Offset = "0x16FD180", VA = "0x1816FE780")]
        public Matrix4x4Wrapper(Vector3 translation, Quaternion rotation, Vector3 scale)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005E6 token=0x60005E6 RVA=0x16FE780");
        }
    }

    [Token(Token = "0x20000EC")]
    public struct GPUDataPair
    {
        [Token(Token = "0x40005FA")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private float Value__BackingField;

        [Token(Token = "0x40005FB")]
        [FieldOffset(Offset = "0x4")]
        [CompilerGenerated]
        private Color Color__BackingField;

        [Token(Token = "0x40005FC")]
        [FieldOffset(Offset = "0x14")]
        [CompilerGenerated]
        private bool Mark__BackingField;

        [Token(Token = "0x40005FD")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private Color MarkColor__BackingField;

        [Token(Token = "0x170001C7")]
        public float Value
        {
            [Token(Token = "0x60005EA")]
            [Address(RVA = "0xEAEAF0", Offset = "0xEAD4F0", VA = "0x180EAEAF0")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005EA token=0x60005EA RVA=0xEAEAF0");
            }
            [Token(Token = "0x60005EB")]
            [Address(RVA = "0xEAEB00", Offset = "0xEAD500", VA = "0x180EAEB00")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005EB token=0x60005EB RVA=0xEAEB00"); }
        }

        [Token(Token = "0x170001C8")]
        public Color Color
        {
            [Token(Token = "0x60005EC")]
            [Address(RVA = "0x16FE8F0", Offset = "0x16FD2F0", VA = "0x1816FE8F0")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005EC token=0x60005EC RVA=0x16FE8F0");
            }
            [Token(Token = "0x60005ED")]
            [Address(RVA = "0x16FE900", Offset = "0x16FD300", VA = "0x1816FE900")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005ED token=0x60005ED RVA=0x16FE900"); }
        }

        [Token(Token = "0x170001C9")]
        public bool Mark
        {
            [Token(Token = "0x60005EE")]
            [Address(RVA = "0xBFB2E0", Offset = "0xBF9CE0", VA = "0x180BFB2E0")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005EE token=0x60005EE RVA=0xBFB2E0");
            }
            [Token(Token = "0x60005EF")]
            [Address(RVA = "0xBFB2F0", Offset = "0xBF9CF0", VA = "0x180BFB2F0")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005EF token=0x60005EF RVA=0xBFB2F0"); }
        }

        [Token(Token = "0x170001CA")]
        public Color MarkColor
        {
            [Token(Token = "0x60005F0")]
            [Address(RVA = "0x76CF50", Offset = "0x76B950", VA = "0x18076CF50")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005F0 token=0x60005F0 RVA=0x76CF50");
            }
            [Token(Token = "0x60005F1")]
            [Address(RVA = "0x16FE910", Offset = "0x16FD310", VA = "0x1816FE910")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005F1 token=0x60005F1 RVA=0x16FE910"); }
        }

        [Token(Token = "0x60005E7")]
        [Address(RVA = "0x16FE880", Offset = "0x16FD280", VA = "0x1816FE880")]
        public GPUDataPair(float value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005E7 token=0x60005E7 RVA=0x16FE880");
        }

        [Token(Token = "0x60005E8")]
        [Address(RVA = "0x16FE8A0", Offset = "0x16FD2A0", VA = "0x1816FE8A0")]
        public GPUDataPair(float value, Color color)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005E8 token=0x60005E8 RVA=0x16FE8A0");
        }

        [Token(Token = "0x60005E9")]
        [Address(RVA = "0x16FE8C0", Offset = "0x16FD2C0", VA = "0x1816FE8C0")]
        public GPUDataPair(float value, Color color, bool mark, Color markColor)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005E9 token=0x60005E9 RVA=0x16FE8C0");
        }
    }

    [Token(Token = "0x20000ED")]
    public class GPUGraphData
    {
        [Token(Token = "0x40005FE")]
        [FieldOffset(Offset = "0x10")]
        public GameObject ParentUI;

        [Token(Token = "0x40005FF")]
        [FieldOffset(Offset = "0x18")]
        public List<GPUDataPair> DataPairs;

        [Token(Token = "0x4000600")]
        [FieldOffset(Offset = "0x20")]
        public string Name;

        [Token(Token = "0x4000601")]
        [FieldOffset(Offset = "0x28")]
        public GameObject CanvasUI;

        [Token(Token = "0x4000602")]
        [FieldOffset(Offset = "0x30")]
        public Canvas Canvas;

        [Token(Token = "0x4000603")]
        [FieldOffset(Offset = "0x38")]
        public RectTransform CanvasRect;

        [Token(Token = "0x4000604")]
        [FieldOffset(Offset = "0x40")]
        public GameObject MaxUI;

        [Token(Token = "0x4000605")]
        [FieldOffset(Offset = "0x48")]
        public GameObject MinUI;

        [Token(Token = "0x4000606")]
        [FieldOffset(Offset = "0x50")]
        public GameObject AvgUI;

        [Token(Token = "0x4000607")]
        [FieldOffset(Offset = "0x58")]
        public Text MaxText;

        [Token(Token = "0x4000608")]
        [FieldOffset(Offset = "0x60")]
        public Text MinText;

        [Token(Token = "0x4000609")]
        [FieldOffset(Offset = "0x68")]
        public Text AvgText;

        [Token(Token = "0x400060A")]
        [FieldOffset(Offset = "0x70")]
        public RectTransform MaxTransform;

        [Token(Token = "0x400060B")]
        [FieldOffset(Offset = "0x78")]
        public RectTransform AvgTransform;

        [Token(Token = "0x400060C")]
        [FieldOffset(Offset = "0x80")]
        public RectTransform MinTransform;

        [Token(Token = "0x400060D")]
        [FieldOffset(Offset = "0x88")]
        [CompilerGenerated]
        private bool IsWorldSpace__BackingField;

        [Token(Token = "0x400060E")]
        [FieldOffset(Offset = "0x8C")]
        [CompilerGenerated]
        private Matrix4x4Wrapper TRS__BackingField;

        [Token(Token = "0x400060F")]
        [FieldOffset(Offset = "0xF4")]
        [CompilerGenerated]
        private int MaxNumPoints__BackingField;

        [Token(Token = "0x4000610")]
        [FieldOffset(Offset = "0xF8")]
        private int PrevMaxNumPoints;

        [Token(Token = "0x4000611")]
        [FieldOffset(Offset = "0xFC")]
        [CompilerGenerated]
        private float MinValue__BackingField;

        [Token(Token = "0x4000612")]
        [FieldOffset(Offset = "0x100")]
        [CompilerGenerated]
        private float MaxValue__BackingField;

        [Token(Token = "0x4000613")]
        [FieldOffset(Offset = "0x104")]
        [CompilerGenerated]
        private bool AutoMaxValue__BackingField;

        [Token(Token = "0x4000614")]
        [FieldOffset(Offset = "0x105")]
        [CompilerGenerated]
        private bool AutoMinValue__BackingField;

        [Token(Token = "0x4000615")]
        [FieldOffset(Offset = "0x108")]
        [CompilerGenerated]
        private float CurrentValue__BackingField;

        [Token(Token = "0x4000616")]
        [FieldOffset(Offset = "0x10C")]
        [CompilerGenerated]
        private float AverageValue__BackingField;

        [Token(Token = "0x4000617")]
        [FieldOffset(Offset = "0x110")]
        [CompilerGenerated]
        private float CurrentRange__BackingField;

        [Token(Token = "0x4000618")]
        [FieldOffset(Offset = "0x114")]
        [CompilerGenerated]
        private Vector4 Rectangle__BackingField;

        [Token(Token = "0x170001CB")]
        public bool IsWorldSpace
        {
            [Token(Token = "0x60005F2")]
            [Address(RVA = "0x742320", Offset = "0x740D20", VA = "0x180742320")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060005F2 nativeRVA=0x742320.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.IsWorldSpace__BackingField;
            }
            [Token(Token = "0x60005F3")]
            [Address(RVA = "0x742330", Offset = "0x740D30", VA = "0x180742330")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x060005F3 nativeRVA=0x742330.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.IsWorldSpace__BackingField = value;
            }
        }

        [Token(Token = "0x170001CC")]
        public Matrix4x4Wrapper TRS
        {
            [Token(Token = "0x60005F4")]
            [Address(RVA = "0x16FE920", Offset = "0x16FD320", VA = "0x1816FE920")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005F4 token=0x60005F4 RVA=0x16FE920"); }
            [Token(Token = "0x60005F5")]
            [Address(RVA = "0x16FE980", Offset = "0x16FD380", VA = "0x1816FE980")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005F5 token=0x60005F5 RVA=0x16FE980"); }
        }

        [Token(Token = "0x170001CD")]
        public int MaxNumPoints
        {
            [Token(Token = "0x60005F6")]
            [Address(RVA = "0x729B50", Offset = "0x728550", VA = "0x180729B50")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060005F6 nativeRVA=0x729B50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.MaxNumPoints__BackingField;
            }
            [Token(Token = "0x60005F7")]
            [Address(RVA = "0x729B60", Offset = "0x728560", VA = "0x180729B60")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x060005F7 nativeRVA=0x729B60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.MaxNumPoints__BackingField = value;
            }
        }

        [Token(Token = "0x170001CE")]
        public float MinValue
        {
            [Token(Token = "0x60005F8")]
            [Address(RVA = "0x776870", Offset = "0x775270", VA = "0x180776870")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060005F8 nativeRVA=0x776870.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.MinValue__BackingField;
            }
            [Token(Token = "0x60005F9")]
            [Address(RVA = "0x77E260", Offset = "0x77CC60", VA = "0x18077E260")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x060005F9 nativeRVA=0x77E260.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.MinValue__BackingField = value;
            }
        }

        [Token(Token = "0x170001CF")]
        public float MaxValue
        {
            [Token(Token = "0x60005FA")]
            [Address(RVA = "0xBE6B40", Offset = "0xBE5540", VA = "0x180BE6B40")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060005FA nativeRVA=0xBE6B40.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.MaxValue__BackingField;
            }
            [Token(Token = "0x60005FB")]
            [Address(RVA = "0x16FE9D0", Offset = "0x16FD3D0", VA = "0x1816FE9D0")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x060005FB nativeRVA=0x16FE9D0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.MaxValue__BackingField = value;
            }
        }

        [Token(Token = "0x170001D0")]
        public bool AutoMaxValue
        {
            [Token(Token = "0x60005FC")]
            [Address(RVA = "0x16FE9E0", Offset = "0x16FD3E0", VA = "0x1816FE9E0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060005FC nativeRVA=0x16FE9E0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.AutoMaxValue__BackingField;
            }
            [Token(Token = "0x60005FD")]
            [Address(RVA = "0x16FE9F0", Offset = "0x16FD3F0", VA = "0x1816FE9F0")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x060005FD nativeRVA=0x16FE9F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.AutoMaxValue__BackingField = value;
            }
        }

        [Token(Token = "0x170001D1")]
        public bool AutoMinValue
        {
            [Token(Token = "0x60005FE")]
            [Address(RVA = "0x16FEA00", Offset = "0x16FD400", VA = "0x1816FEA00")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060005FE nativeRVA=0x16FEA00.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.AutoMinValue__BackingField;
            }
            [Token(Token = "0x60005FF")]
            [Address(RVA = "0x16FEA10", Offset = "0x16FD410", VA = "0x1816FEA10")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x060005FF nativeRVA=0x16FEA10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.AutoMinValue__BackingField = value;
            }
        }

        [Token(Token = "0x170001D2")]
        public float CurrentValue
        {
            [Token(Token = "0x6000600")]
            [Address(RVA = "0x702D90", Offset = "0x701790", VA = "0x180702D90")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06000600 nativeRVA=0x702D90.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.CurrentValue__BackingField;
            }
            [Token(Token = "0x6000601")]
            [Address(RVA = "0x16FEA20", Offset = "0x16FD420", VA = "0x1816FEA20")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x06000601 nativeRVA=0x16FEA20.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.CurrentValue__BackingField = value;
            }
        }

        [Token(Token = "0x170001D3")]
        public float AverageValue
        {
            [Token(Token = "0x6000602")]
            [Address(RVA = "0x13AA180", Offset = "0x13A8B80", VA = "0x1813AA180")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06000602 nativeRVA=0x13AA180.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.AverageValue__BackingField;
            }
            [Token(Token = "0x6000603")]
            [Address(RVA = "0x16FEA30", Offset = "0x16FD430", VA = "0x1816FEA30")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x06000603 nativeRVA=0x16FEA30.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.AverageValue__BackingField = value;
            }
        }

        [Token(Token = "0x170001D4")]
        public float CurrentRange
        {
            [Token(Token = "0x6000604")]
            [Address(RVA = "0x16FEA40", Offset = "0x16FD440", VA = "0x1816FEA40")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06000604 nativeRVA=0x16FEA40.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.CurrentRange__BackingField;
            }
            [Token(Token = "0x6000605")]
            [Address(RVA = "0x16FEA50", Offset = "0x16FD450", VA = "0x1816FEA50")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x06000605 nativeRVA=0x16FEA50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.CurrentRange__BackingField = value;
            }
        }

        [Token(Token = "0x170001D5")]
        public Vector4 Rectangle
        {
            [Token(Token = "0x6000606")]
            [Address(RVA = "0x16FEA60", Offset = "0x16FD460", VA = "0x1816FEA60")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000606 token=0x6000606 RVA=0x16FEA60"); }
            [Token(Token = "0x6000607")]
            [Address(RVA = "0x16FEA70", Offset = "0x16FD470", VA = "0x1816FEA70")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000607 token=0x6000607 RVA=0x16FEA70"); }
        }

        [Token(Token = "0x6000608")]
        [Address(RVA = "0x16FEA80", Offset = "0x16FD480", VA = "0x1816FEA80")]
        public GPUGraphData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000608 token=0x6000608 RVA=0x16FEA80");
        }

        [Token(Token = "0x6000609")]
        [Address(RVA = "0x16FEC50", Offset = "0x16FD650", VA = "0x1816FEC50")]
        public void ResetDefault()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000609 token=0x6000609 RVA=0x16FEC50");
        }

        [Token(Token = "0x600060A")]
        [Address(RVA = "0x16FEC80", Offset = "0x16FD680", VA = "0x1816FEC80")]
        public void ResetUI()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600060A token=0x600060A RVA=0x16FEC80");
        }

        [Token(Token = "0x600060B")]
        [Address(RVA = "0x16FF370", Offset = "0x16FDD70", VA = "0x1816FF370")]
        public void UpdateStats(float dataPoint)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600060B token=0x600060B RVA=0x16FF370");
        }

        [Token(Token = "0x600060C")]
        [Address(RVA = "0x16FF510", Offset = "0x16FDF10", VA = "0x1816FF510")]
        public void InitializeParentUI()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600060C token=0x600060C RVA=0x16FF510");
        }

        [Token(Token = "0x600060D")]
        [Address(RVA = "0x16FFA30", Offset = "0x16FE430", VA = "0x1816FFA30")]
        public void UpdateUI()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600060D token=0x600060D RVA=0x16FFA30");
        }

        [Token(Token = "0x600060E")]
        [Address(RVA = "0x17016B0", Offset = "0x17000B0", VA = "0x1817016B0")]
        public void AddPair(float dataPoint)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600060E token=0x600060E RVA=0x17016B0");
        }

        [Token(Token = "0x600060F")]
        [Address(RVA = "0x1701830", Offset = "0x1700230", VA = "0x181701830")]
        public void AddPair(float dataPoint, Color color)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600060F token=0x600060F RVA=0x1701830");
        }

        [Token(Token = "0x6000610")]
        [Address(RVA = "0x17019C0", Offset = "0x17003C0", VA = "0x1817019C0")]
        public void AddPair(float dataPoint, Color color, Rect rectangle)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000610 token=0x6000610 RVA=0x17019C0");
        }

        [Token(Token = "0x6000611")]
        [Address(RVA = "0x1701A30", Offset = "0x1700430", VA = "0x181701A30")]
        public void AddPair(float dataPoint, Color color, bool mark, Color markColor, Rect rectangle)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000611 token=0x6000611 RVA=0x1701A30");
        }

        [Token(Token = "0x6000612")]
        [Address(RVA = "0x1701AC0", Offset = "0x17004C0", VA = "0x181701AC0")]
        private void AddPair(GPUDataPair dataPair, Rect rectangle)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000612 token=0x6000612 RVA=0x1701AC0");
        }

        [Token(Token = "0x6000613")]
        [Address(RVA = "0x1701E30", Offset = "0x1700830", VA = "0x181701E30")]
        public void AddPair(float dataPoint, Matrix4x4Wrapper trs)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000613 token=0x6000613 RVA=0x1701E30");
        }

        [Token(Token = "0x6000614")]
        [Address(RVA = "0x1701EC0", Offset = "0x17008C0", VA = "0x181701EC0")]
        public void AddPair(float dataPoint, Color color, Matrix4x4Wrapper trs)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000614 token=0x6000614 RVA=0x1701EC0");
        }

        [Token(Token = "0x6000615")]
        [Address(RVA = "0x1701F60", Offset = "0x1700960", VA = "0x181701F60")]
        public void Shrink()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000615 token=0x6000615 RVA=0x1701F60");
        }

        [Token(Token = "0x6000616")]
        [Address(RVA = "0x1702000", Offset = "0x1700A00", VA = "0x181702000")]
        public void Reset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000616 token=0x6000616 RVA=0x1702000");
        }

        [Token(Token = "0x6000617")]
        [Address(RVA = "0x17020F0", Offset = "0x1700AF0", VA = "0x1817020F0")]
        public void Update()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000617 token=0x6000617 RVA=0x17020F0");
        }

        [Token(Token = "0x6000618")]
        [Address(RVA = "0x17021C0", Offset = "0x1700BC0", VA = "0x1817021C0")]
        public float GetX(int index, float offset)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000618 token=0x6000618 RVA=0x17021C0");
        }

        [Token(Token = "0x6000619")]
        [Address(RVA = "0x17021F0", Offset = "0x1700BF0", VA = "0x1817021F0")]
        public float GetY(int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000619 token=0x6000619 RVA=0x17021F0");
        }

        [Token(Token = "0x600061A")]
        [Address(RVA = "0x1702280", Offset = "0x1700C80", VA = "0x181702280")]
        public void Render(Material graphMaterial)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600061A token=0x600061A RVA=0x1702280");
        }

        [Token(Token = "0x600061B")]
        [Address(RVA = "0x1702990", Offset = "0x1701390", VA = "0x181702990")]
        private Vector3 ConvertPoint(Vector3 pos)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600061B token=0x600061B RVA=0x1702990");
        }

        [Token(Token = "0x600061C")]
        [Address(RVA = "0x1702C70", Offset = "0x1701670", VA = "0x181702C70")]
        public void UpdateText()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600061C token=0x600061C RVA=0x1702C70");
        }
    }

    [Token(Token = "0x20000EE")]
    public class GraphManagerInstance
    {
        [Token(Token = "0x4000619")]
        [FieldOffset(Offset = "0x10")]
        public Dictionary<string, GPUGraphData> Graphs;

        [Token(Token = "0x600061D")]
        [Address(RVA = "0x1703040", Offset = "0x1701A40", VA = "0x181703040")]
        public GraphManagerInstance()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600061D token=0x600061D RVA=0x1703040");
        }

        [Token(Token = "0x600061E")]
        [Address(RVA = "0x1703100", Offset = "0x1701B00", VA = "0x181703100")]
        public void Update()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600061E token=0x600061E RVA=0x1703100");
        }

        [Token(Token = "0x600061F")]
        [Address(RVA = "0x1703350", Offset = "0x1701D50", VA = "0x181703350")]
        public GPUGraphData Retrieve(string key, float value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600061F token=0x600061F RVA=0x1703350");
        }

        [Token(Token = "0x6000620")]
        [Address(RVA = "0x1703640", Offset = "0x1702040", VA = "0x181703640")]
        public void ResetAll()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000620 token=0x6000620 RVA=0x1703640");
        }

        [Token(Token = "0x6000621")]
        [Address(RVA = "0x1703800", Offset = "0x1702200", VA = "0x181703800")]
        public bool Reset(string key)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000621 token=0x6000621 RVA=0x1703800");
        }

        [Token(Token = "0x6000622")]
        [Address(RVA = "0x17038D0", Offset = "0x17022D0", VA = "0x1817038D0")]
        public void Plot(string key, float value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000622 token=0x6000622 RVA=0x17038D0");
        }

        [Token(Token = "0x6000623")]
        [Address(RVA = "0x1703910", Offset = "0x1702310", VA = "0x181703910")]
        public void Plot(string key, float value, Matrix4x4Wrapper trs)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000623 token=0x6000623 RVA=0x1703910");
        }

        [Token(Token = "0x6000624")]
        [Address(RVA = "0x17039D0", Offset = "0x17023D0", VA = "0x1817039D0")]
        public void Plot(string key, float value, Color color)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000624 token=0x6000624 RVA=0x17039D0");
        }

        [Token(Token = "0x6000625")]
        [Address(RVA = "0x1703A20", Offset = "0x1702420", VA = "0x181703A20")]
        public void Plot(string key, float value, Color color, Rect rectangle)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000625 token=0x6000625 RVA=0x1703A20");
        }

        [Token(Token = "0x6000626")]
        [Address(RVA = "0x1703AD0", Offset = "0x17024D0", VA = "0x181703AD0")]
        public void Plot(string key, float value, Color color, bool mark, Color markColor, Rect rectangle)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000626 token=0x6000626 RVA=0x1703AD0");
        }

        [Token(Token = "0x6000627")]
        [Address(RVA = "0x1703B90", Offset = "0x1702590", VA = "0x181703B90")]
        public void Plot(string key, float value, Color color, Matrix4x4Wrapper trs)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000627 token=0x6000627 RVA=0x1703B90");
        }
    }

    [Token(Token = "0x40005F2")]
    [FieldOffset(Offset = "0x0")]
    public static GraphManagerInstance Graph;

    [Token(Token = "0x40005F3")]
    [FieldOffset(Offset = "0x8")]
    public static GameObject GraphManagerUI;

    [Token(Token = "0x40005F4")]
    [FieldOffset(Offset = "0x10")]
    public static GameObject GraphsUI;

    [Token(Token = "0x40005F5")]
    [FieldOffset(Offset = "0x20")]
    private Material m_GraphMaterial;

    [Token(Token = "0x60005DA")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
    private static bool IsInVR()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005DA token=0x60005DA RVA=0x6C3680");
    }

    [Token(Token = "0x60005DB")]
    [Address(RVA = "0x16FCDF0", Offset = "0x16FB7F0", VA = "0x1816FCDF0")]
    public static void DrawRectangle(Vector4 rect, bool isWorldSpace, Matrix4x4 trs, bool invertCoordinate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005DB token=0x60005DB RVA=0x16FCDF0");
    }

    [Token(Token = "0x60005DC")]
    [Address(RVA = "0x16FD3A0", Offset = "0x16FBDA0", VA = "0x1816FD3A0")]
    public static void DrawLine(Vector3 A, Vector3 B, bool invertCoordinate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005DC token=0x60005DC RVA=0x16FD3A0");
    }

    [Token(Token = "0x60005DD")]
    [Address(RVA = "0x16FD400", Offset = "0x16FBE00", VA = "0x1816FD400")]
    private static void StartRender(Material material, bool isWorldSpace)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005DD token=0x60005DD RVA=0x16FD400");
    }

    [Token(Token = "0x60005DE")]
    [Address(RVA = "0x16FD4B0", Offset = "0x16FBEB0", VA = "0x1816FD4B0")]
    private static void EndRender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005DE token=0x60005DE RVA=0x16FD4B0");
    }

    [Token(Token = "0x60005DF")]
    [Address(RVA = "0x16FD500", Offset = "0x16FBF00", VA = "0x1816FD500")]
    private static GameObject CreateGlobalObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005DF token=0x60005DF RVA=0x16FD500");
    }

    [Token(Token = "0x60005E0")]
    [Address(RVA = "0x16FDC40", Offset = "0x16FC640", VA = "0x1816FDC40")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005E0 token=0x60005E0 RVA=0x16FDC40");
    }

    [Token(Token = "0x60005E1")]
    [Address(RVA = "0x16FDED0", Offset = "0x16FC8D0", VA = "0x1816FDED0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005E1 token=0x60005E1 RVA=0x16FDED0");
    }

    [Token(Token = "0x60005E2")]
    [Address(RVA = "0x16FDFD0", Offset = "0x16FC9D0", VA = "0x1816FDFD0")]
    private void RenderGraph()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005E2 token=0x60005E2 RVA=0x16FDFD0");
    }

    [Token(Token = "0x60005E3")]
    [Address(RVA = "0x16FE1A0", Offset = "0x16FCBA0", VA = "0x1816FE1A0")]
    public static void SaveCurrentResults(string filePath)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005E3 token=0x60005E3 RVA=0x16FE1A0");
    }

    [Token(Token = "0x60005E4")]
    [Address(RVA = "0x16FE770", Offset = "0x16FD170", VA = "0x1816FE770")]
    public void OnRenderObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005E4 token=0x60005E4 RVA=0x16FE770");
    }

    [Token(Token = "0x60005E5")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public GraphManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005E5 token=0x60005E5 RVA=0x6C3700");
    }
}
