using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.UIElements.StyleSheets;
using UnityEngine.Yoga;

namespace UnityEngine.UIElements
{
	// Token: 0x02000028 RID: 40
	[Token(Token = "0x2000028")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public class VisualElement : Focusable, ITransform, IResolvedStyle
	{
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00002490 File Offset: 0x00000690
		[Token(Token = "0x17000035")]
		internal bool isCompositeRoot
		{
			[Token(Token = "0x60000B3")]
			[Address(RVA = "0x1C96A0", Offset = "0x1C8AA0", VA = "0x101C96A0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x17000036")]
		public override FocusController focusController
		{
			[Token(Token = "0x60000B4")]
			[Address(RVA = "0x37B350", Offset = "0x37A750", VA = "0x1037B350", Slot = "12")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x17000037")]
		public ITransform transform
		{
			[Token(Token = "0x60000B5")]
			[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x000024A8 File Offset: 0x000006A8
		[Token(Token = "0x17000038")]
		Matrix4x4 ITransform.matrix
		{
			[Token(Token = "0x60000B6")]
			[Address(RVA = "0x37A8E0", Offset = "0x379CE0", VA = "0x1037A8E0", Slot = "14")]
			get
			{
				return default(Matrix4x4);
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x000024C0 File Offset: 0x000006C0
		[Token(Token = "0x17000039")]
		internal bool isLayoutManual
		{
			[Token(Token = "0x60000B7")]
			[Address(RVA = "0x37B3A0", Offset = "0x37A7A0", VA = "0x1037B3A0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x000024D8 File Offset: 0x000006D8
		[Token(Token = "0x1700003A")]
		public Rect layout
		{
			[Token(Token = "0x60000B8")]
			[Address(RVA = "0x37B3B0", Offset = "0x37A7B0", VA = "0x1037B3B0")]
			get
			{
				return default(Rect);
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000024F0 File Offset: 0x000006F0
		[Token(Token = "0x60000B9")]
		[Address(RVA = "0x37A600", Offset = "0x379A00", VA = "0x1037A600")]
		internal static Rect TransformAlignedRect(Matrix4x4 lhc, Rect rect)
		{
			return default(Rect);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00002508 File Offset: 0x00000708
		[Token(Token = "0x60000BA")]
		[Address(RVA = "0x37A480", Offset = "0x379880", VA = "0x1037A480")]
		internal static Vector2 MultiplyMatrix44Point2(Matrix4x4 lhs, Vector2 point)
		{
			return default(Vector2);
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00002520 File Offset: 0x00000720
		[Token(Token = "0x1700003B")]
		internal Rect boundingBox
		{
			[Token(Token = "0x60000BB")]
			[Address(RVA = "0x37B2F0", Offset = "0x37A6F0", VA = "0x1037B2F0")]
			get
			{
				return default(Rect);
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00002538 File Offset: 0x00000738
		[Token(Token = "0x1700003C")]
		internal Rect worldBoundingBox
		{
			[Token(Token = "0x60000BC")]
			[Address(RVA = "0x37B6C0", Offset = "0x37AAC0", VA = "0x1037B6C0")]
			get
			{
				return default(Rect);
			}
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000BD")]
		[Address(RVA = "0x37A9C0", Offset = "0x379DC0", VA = "0x1037A9C0")]
		internal void UpdateBoundingBox()
		{
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000BE")]
		[Address(RVA = "0x37AD80", Offset = "0x37A180", VA = "0x1037AD80")]
		internal void UpdateWorldBoundingBox()
		{
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00002550 File Offset: 0x00000750
		[Token(Token = "0x1700003D")]
		public Rect worldBound
		{
			[Token(Token = "0x60000BF")]
			[Address(RVA = "0x37B5D0", Offset = "0x37A9D0", VA = "0x1037B5D0")]
			get
			{
				return default(Rect);
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00002568 File Offset: 0x00000768
		[Token(Token = "0x1700003E")]
		internal Rect rect
		{
			[Token(Token = "0x60000C0")]
			[Address(RVA = "0x37B4D0", Offset = "0x37A8D0", VA = "0x1037B4D0")]
			get
			{
				return default(Rect);
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00002580 File Offset: 0x00000780
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700003F")]
		internal bool isWorldTransformDirty
		{
			[Token(Token = "0x60000C1")]
			[Address(RVA = "0x2DE110", Offset = "0x2DD510", VA = "0x102DE110")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000C2")]
			[Address(RVA = "0x37B910", Offset = "0x37AD10", VA = "0x1037B910")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00002598 File Offset: 0x00000798
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000040")]
		internal bool isWorldTransformInverseDirty
		{
			[Token(Token = "0x60000C3")]
			[Address(RVA = "0x2DD170", Offset = "0x2DC570", VA = "0x102DD170")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000C4")]
			[Address(RVA = "0x37B920", Offset = "0x37AD20", VA = "0x1037B920")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x000025B0 File Offset: 0x000007B0
		[Token(Token = "0x17000041")]
		public Matrix4x4 worldTransform
		{
			[Token(Token = "0x60000C5")]
			[Address(RVA = "0x37B8B0", Offset = "0x37ACB0", VA = "0x1037B8B0")]
			get
			{
				return default(Matrix4x4);
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x000025C8 File Offset: 0x000007C8
		[Token(Token = "0x17000042")]
		internal Matrix4x4 worldTransformInverse
		{
			[Token(Token = "0x60000C6")]
			[Address(RVA = "0x37B7D0", Offset = "0x37ABD0", VA = "0x1037B7D0")]
			get
			{
				return default(Matrix4x4);
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C7")]
		[Address(RVA = "0x37AE70", Offset = "0x37A270", VA = "0x1037AE70")]
		private void UpdateWorldTransform()
		{
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x000025E0 File Offset: 0x000007E0
		[Token(Token = "0x17000043")]
		internal PseudoStates pseudoStates
		{
			[Token(Token = "0x60000C8")]
			[Address(RVA = "0x342430", Offset = "0x341830", VA = "0x10342430")]
			get
			{
				return (PseudoStates)0;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x000025F8 File Offset: 0x000007F8
		[Token(Token = "0x17000044")]
		public PickingMode pickingMode
		{
			[Token(Token = "0x60000C9")]
			[Address(RVA = "0x37B4C0", Offset = "0x37A8C0", VA = "0x1037B4C0")]
			[CompilerGenerated]
			get
			{
				return PickingMode.Position;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000CA RID: 202 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x17000045")]
		internal YogaNode yogaNode
		{
			[Token(Token = "0x60000CA")]
			[Address(RVA = "0x342470", Offset = "0x341870", VA = "0x10342470")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000CB RID: 203 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x17000046")]
		internal VisualElementStylesData specifiedStyle
		{
			[Token(Token = "0x60000CB")]
			[Address(RVA = "0x342480", Offset = "0x341880", VA = "0x10342480")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000CC RID: 204 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x17000047")]
		internal InheritedStylesData inheritedStyle
		{
			[Token(Token = "0x60000CC")]
			[Address(RVA = "0x1C6440", Offset = "0x1C5840", VA = "0x101C6440")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00002610 File Offset: 0x00000810
		[Token(Token = "0x17000048")]
		internal ComputedStyle computedStyle
		{
			[Token(Token = "0x60000CD")]
			[Address(RVA = "0x1C6E80", Offset = "0x1C6280", VA = "0x101C6E80")]
			[CompilerGenerated]
			get
			{
				return default(ComputedStyle);
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CE")]
		[Address(RVA = "0x37A560", Offset = "0x379960", VA = "0x1037A560", Slot = "6")]
		public sealed override void SendEvent(EventBase e)
		{
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CF")]
		[Address(RVA = "0x37A450", Offset = "0x379850", VA = "0x1037A450")]
		internal void IncrementVersion(VersionChangeType changeType)
		{
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00002628 File Offset: 0x00000828
		[Token(Token = "0x17000049")]
		public bool enabledInHierarchy
		{
			[Token(Token = "0x60000D0")]
			[Address(RVA = "0x37B330", Offset = "0x37A730", VA = "0x1037B330")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00002640 File Offset: 0x00000840
		[Token(Token = "0x1700004A")]
		public bool visible
		{
			[Token(Token = "0x60000D1")]
			[Address(RVA = "0x37B580", Offset = "0x37A980", VA = "0x1037B580")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00002658 File Offset: 0x00000858
		[Token(Token = "0x60000D2")]
		[Address(RVA = "0x37A410", Offset = "0x379810", VA = "0x1037A410", Slot = "17")]
		public virtual bool ContainsPoint(Vector2 localPoint)
		{
			return default(bool);
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00002670 File Offset: 0x00000870
		[Token(Token = "0x1700004B")]
		public VisualElement.Hierarchy hierarchy
		{
			[Token(Token = "0x60000D3")]
			[Address(RVA = "0x2D4190", Offset = "0x2D3590", VA = "0x102D4190")]
			[CompilerGenerated]
			get
			{
				return default(VisualElement.Hierarchy);
			}
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00002688 File Offset: 0x00000888
		[Token(Token = "0x60000D4")]
		[Address(RVA = "0x37A590", Offset = "0x379990", VA = "0x1037A590")]
		internal bool ShouldClip()
		{
			return default(bool);
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x1700004C")]
		internal BaseVisualElementPanel elementPanel
		{
			[Token(Token = "0x60000D5")]
			[Address(RVA = "0x210AD0", Offset = "0x20FED0", VA = "0x10210AD0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x1700004D")]
		public IPanel panel
		{
			[Token(Token = "0x60000D6")]
			[Address(RVA = "0x210AD0", Offset = "0x20FED0", VA = "0x10210AD0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60000D7")]
		[Address(RVA = "0x37A4D0", Offset = "0x3798D0", VA = "0x1037A4D0")]
		internal VisualElement RetargetElement(VisualElement retargetAgainst)
		{
			return null;
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x1700004E")]
		public IResolvedStyle resolvedStyle
		{
			[Token(Token = "0x60000D8")]
			[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x000026A0 File Offset: 0x000008A0
		[Token(Token = "0x1700004F")]
		Visibility IResolvedStyle.visibility
		{
			[Token(Token = "0x60000D9")]
			[Address(RVA = "0x37A870", Offset = "0x379C70", VA = "0x1037A870", Slot = "15")]
			get
			{
				return Visibility.Visible;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000DA RID: 218 RVA: 0x000026B8 File Offset: 0x000008B8
		[Token(Token = "0x17000050")]
		DisplayStyle IResolvedStyle.display
		{
			[Token(Token = "0x60000DA")]
			[Address(RVA = "0x37A800", Offset = "0x379C00", VA = "0x1037A800", Slot = "16")]
			get
			{
				return DisplayStyle.Flex;
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60000DB")]
		[Address(RVA = "0x37B1F0", Offset = "0x37A5F0", VA = "0x1037B1F0")]
		static VisualElement()
		{
		}

		// Token: 0x0400008B RID: 139
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400008B")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private bool <isCompositeRoot>k__BackingField;

		// Token: 0x0400008C RID: 140
		[Token(Token = "0x400008C")]
		private static List<string> s_EmptyClassList;

		// Token: 0x0400008D RID: 141
		[Token(Token = "0x400008D")]
		internal static readonly PropertyName userDataPropertyKey;

		// Token: 0x0400008E RID: 142
		[Token(Token = "0x400008E")]
		public static readonly string disabledUssClassName;

		// Token: 0x0400008F RID: 143
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400008F")]
		private Vector3 m_Position;

		// Token: 0x04000090 RID: 144
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000090")]
		private Quaternion m_Rotation;

		// Token: 0x04000091 RID: 145
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000091")]
		private Vector3 m_Scale;

		// Token: 0x04000092 RID: 146
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000092")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <isLayoutManual>k__BackingField;

		// Token: 0x04000093 RID: 147
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000093")]
		private Rect m_Layout;

		// Token: 0x04000094 RID: 148
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000094")]
		internal bool isBoundingBoxDirty;

		// Token: 0x04000095 RID: 149
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000095")]
		private Rect m_BoundingBox;

		// Token: 0x04000096 RID: 150
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000096")]
		internal bool isWorldBoundingBoxDirty;

		// Token: 0x04000097 RID: 151
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000097")]
		private Rect m_WorldBoundingBox;

		// Token: 0x04000098 RID: 152
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000098")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <isWorldTransformDirty>k__BackingField;

		// Token: 0x04000099 RID: 153
		[FieldOffset(Offset = "0x79")]
		[Token(Token = "0x4000099")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <isWorldTransformInverseDirty>k__BackingField;

		// Token: 0x0400009A RID: 154
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x400009A")]
		private Matrix4x4 m_WorldTransformCache;

		// Token: 0x0400009B RID: 155
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x400009B")]
		private Matrix4x4 m_WorldTransformInverseCache;

		// Token: 0x0400009C RID: 156
		[Token(Token = "0x400009C")]
		private static readonly Rect s_InfiniteRect;

		// Token: 0x0400009D RID: 157
		[FieldOffset(Offset = "0xFC")]
		[Token(Token = "0x400009D")]
		private PseudoStates m_PseudoStates;

		// Token: 0x0400009E RID: 158
		[FieldOffset(Offset = "0x100")]
		[Token(Token = "0x400009E")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private PickingMode <pickingMode>k__BackingField;

		// Token: 0x0400009F RID: 159
		[FieldOffset(Offset = "0x104")]
		[Token(Token = "0x400009F")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private YogaNode <yogaNode>k__BackingField;

		// Token: 0x040000A0 RID: 160
		[FieldOffset(Offset = "0x108")]
		[Token(Token = "0x40000A0")]
		internal VisualElementStylesData m_Style;

		// Token: 0x040000A1 RID: 161
		[FieldOffset(Offset = "0x10C")]
		[Token(Token = "0x40000A1")]
		private InheritedStylesData m_InheritedStylesData;

		// Token: 0x040000A2 RID: 162
		[FieldOffset(Offset = "0x110")]
		[Token(Token = "0x40000A2")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private ComputedStyle <computedStyle>k__BackingField;

		// Token: 0x040000A3 RID: 163
		[FieldOffset(Offset = "0x114")]
		[Token(Token = "0x40000A3")]
		internal int imguiContainerDescendantCount;

		// Token: 0x040000A4 RID: 164
		[FieldOffset(Offset = "0x118")]
		[Token(Token = "0x40000A4")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private VisualElement.Hierarchy <hierarchy>k__BackingField;

		// Token: 0x040000A5 RID: 165
		[FieldOffset(Offset = "0x11C")]
		[Token(Token = "0x40000A5")]
		private VisualElement m_PhysicalParent;

		// Token: 0x040000A6 RID: 166
		[Token(Token = "0x40000A6")]
		private static readonly List<VisualElement> s_EmptyList;

		// Token: 0x040000A7 RID: 167
		[FieldOffset(Offset = "0x120")]
		[Token(Token = "0x40000A7")]
		private List<VisualElement> m_Children;

		// Token: 0x040000A8 RID: 168
		[FieldOffset(Offset = "0x124")]
		[Token(Token = "0x40000A8")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private BaseVisualElementPanel <elementPanel>k__BackingField;

		// Token: 0x02000029 RID: 41
		[Token(Token = "0x2000029")]
		[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
		public struct Hierarchy
		{
			// Token: 0x17000051 RID: 81
			// (get) Token: 0x060000DC RID: 220 RVA: 0x0000218A File Offset: 0x0000038A
			[Token(Token = "0x17000051")]
			public VisualElement parent
			{
				[Token(Token = "0x60000DC")]
				[Address(RVA = "0x105E210", Offset = "0x105D610", VA = "0x1105E210")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000052 RID: 82
			// (get) Token: 0x060000DD RID: 221 RVA: 0x000026D0 File Offset: 0x000008D0
			[Token(Token = "0x17000052")]
			public int childCount
			{
				[Token(Token = "0x60000DD")]
				[Address(RVA = "0x105E1D0", Offset = "0x105D5D0", VA = "0x1105E1D0")]
				get
				{
					return 0;
				}
			}

			// Token: 0x17000053 RID: 83
			// (get) Token: 0x060000DE RID: 222 RVA: 0x0000218A File Offset: 0x0000038A
			[Token(Token = "0x17000053")]
			public VisualElement Item
			{
				[Token(Token = "0x60000DE")]
				[Address(RVA = "0x105E170", Offset = "0x105D570", VA = "0x1105E170")]
				get
				{
					return null;
				}
			}

			// Token: 0x060000DF RID: 223 RVA: 0x000026E8 File Offset: 0x000008E8
			[Token(Token = "0x60000DF")]
			[Address(RVA = "0x105E0E0", Offset = "0x105D4E0", VA = "0x1105E0E0")]
			public bool Equals(VisualElement.Hierarchy other)
			{
				return default(bool);
			}

			// Token: 0x060000E0 RID: 224 RVA: 0x00002700 File Offset: 0x00000900
			[Token(Token = "0x60000E0")]
			[Address(RVA = "0x105E0F0", Offset = "0x105D4F0", VA = "0x1105E0F0", Slot = "0")]
			public override bool Equals(object obj)
			{
				return default(bool);
			}

			// Token: 0x060000E1 RID: 225 RVA: 0x00002718 File Offset: 0x00000918
			[Token(Token = "0x60000E1")]
			[Address(RVA = "0x36AAB0", Offset = "0x369EB0", VA = "0x1036AAB0", Slot = "2")]
			public override int GetHashCode()
			{
				return 0;
			}

			// Token: 0x060000E2 RID: 226 RVA: 0x00002730 File Offset: 0x00000930
			[Token(Token = "0x60000E2")]
			[Address(RVA = "0x2C3090", Offset = "0x2C2490", VA = "0x102C3090")]
			public static bool operator ==(VisualElement.Hierarchy x, VisualElement.Hierarchy y)
			{
				return default(bool);
			}

			// Token: 0x040000A9 RID: 169
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000A9")]
			private readonly VisualElement m_Owner;
		}
	}
}
