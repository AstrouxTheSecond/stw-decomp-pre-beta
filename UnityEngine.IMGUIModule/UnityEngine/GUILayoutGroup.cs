using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000020 RID: 32
	[Token(Token = "0x2000020")]
	[VisibleToOtherModules]
	internal class GUILayoutGroup : GUILayoutEntry
	{
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x00002CB4 File Offset: 0x00000EB4
		[Token(Token = "0x17000072")]
		public override int marginLeft
		{
			[Token(Token = "0x60001D4")]
			[Address(RVA = "0x1EC120", Offset = "0x1EB520", VA = "0x101EC120", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x00002CCC File Offset: 0x00000ECC
		[Token(Token = "0x17000073")]
		public override int marginRight
		{
			[Token(Token = "0x60001D5")]
			[Address(RVA = "0x1AAB40", Offset = "0x1A9F40", VA = "0x101AAB40", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x00002CE4 File Offset: 0x00000EE4
		[Token(Token = "0x17000074")]
		public override int marginTop
		{
			[Token(Token = "0x60001D6")]
			[Address(RVA = "0x1AAE60", Offset = "0x1AA260", VA = "0x101AAE60", Slot = "6")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x00002CFC File Offset: 0x00000EFC
		[Token(Token = "0x17000075")]
		public override int marginBottom
		{
			[Token(Token = "0x60001D7")]
			[Address(RVA = "0x1C6F00", Offset = "0x1C6300", VA = "0x101C6F00", Slot = "7")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001D8")]
		[Address(RVA = "0xBA1590", Offset = "0xBA0990", VA = "0x10BA1590")]
		public GUILayoutGroup()
		{
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001D9")]
		[Address(RVA = "0xB9E970", Offset = "0xB9DD70", VA = "0x10B9E970", Slot = "13")]
		public override void ApplyOptions(GUILayoutOption[] options)
		{
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001DA")]
		[Address(RVA = "0xB9EA70", Offset = "0xB9DE70", VA = "0x10B9EA70", Slot = "12")]
		protected override void ApplyStyleSettings(GUIStyle style)
		{
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001DB")]
		[Address(RVA = "0xB9FDA0", Offset = "0xB9F1A0", VA = "0x10B9FDA0")]
		public void ResetCursor()
		{
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x60001DC")]
		[Address(RVA = "0xB9FB20", Offset = "0xB9EF20", VA = "0x10B9FB20")]
		public GUILayoutEntry GetNext()
		{
			return null;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001DD")]
		[Address(RVA = "0xB9E920", Offset = "0xB9DD20", VA = "0x10B9E920")]
		public void Add(GUILayoutEntry e)
		{
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001DE")]
		[Address(RVA = "0xB9F310", Offset = "0xB9E710", VA = "0x10B9F310", Slot = "8")]
		public override void CalcWidth()
		{
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001DF")]
		[Address(RVA = "0xB9FDB0", Offset = "0xB9F1B0", VA = "0x10B9FDB0", Slot = "10")]
		public override void SetHorizontal(float x, float width)
		{
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001E0")]
		[Address(RVA = "0xB9EBB0", Offset = "0xB9DFB0", VA = "0x10B9EBB0", Slot = "9")]
		public override void CalcHeight()
		{
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001E1")]
		[Address(RVA = "0xBA0760", Offset = "0xB9FB60", VA = "0x10BA0760", Slot = "11")]
		public override void SetVertical(float y, float height)
		{
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x60001E2")]
		[Address(RVA = "0xBA1120", Offset = "0xBA0520", VA = "0x10BA1120", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000207E File Offset: 0x0000027E
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60001E3")]
		[Address(RVA = "0xBA14F0", Offset = "0xBA08F0", VA = "0x10BA14F0")]
		static GUILayoutGroup()
		{
		}

		// Token: 0x040000C2 RID: 194
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000C2")]
		public List<GUILayoutEntry> entries;

		// Token: 0x040000C3 RID: 195
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40000C3")]
		public bool isVertical;

		// Token: 0x040000C4 RID: 196
		[FieldOffset(Offset = "0x3D")]
		[Token(Token = "0x40000C4")]
		public bool resetCoords;

		// Token: 0x040000C5 RID: 197
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000C5")]
		public float spacing;

		// Token: 0x040000C6 RID: 198
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40000C6")]
		public bool sameSize;

		// Token: 0x040000C7 RID: 199
		[FieldOffset(Offset = "0x45")]
		[Token(Token = "0x40000C7")]
		public bool isWindow;

		// Token: 0x040000C8 RID: 200
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40000C8")]
		public int windowID;

		// Token: 0x040000C9 RID: 201
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40000C9")]
		private int m_Cursor;

		// Token: 0x040000CA RID: 202
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40000CA")]
		protected int m_StretchableCountX;

		// Token: 0x040000CB RID: 203
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40000CB")]
		protected int m_StretchableCountY;

		// Token: 0x040000CC RID: 204
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40000CC")]
		protected bool m_UserSpecifiedWidth;

		// Token: 0x040000CD RID: 205
		[FieldOffset(Offset = "0x59")]
		[Token(Token = "0x40000CD")]
		protected bool m_UserSpecifiedHeight;

		// Token: 0x040000CE RID: 206
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40000CE")]
		protected float m_ChildMinWidth;

		// Token: 0x040000CF RID: 207
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40000CF")]
		protected float m_ChildMaxWidth;

		// Token: 0x040000D0 RID: 208
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40000D0")]
		protected float m_ChildMinHeight;

		// Token: 0x040000D1 RID: 209
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40000D1")]
		protected float m_ChildMaxHeight;

		// Token: 0x040000D2 RID: 210
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40000D2")]
		protected int m_MarginLeft;

		// Token: 0x040000D3 RID: 211
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40000D3")]
		protected int m_MarginRight;

		// Token: 0x040000D4 RID: 212
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x40000D4")]
		protected int m_MarginTop;

		// Token: 0x040000D5 RID: 213
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40000D5")]
		protected int m_MarginBottom;

		// Token: 0x040000D6 RID: 214
		[Token(Token = "0x40000D6")]
		private static readonly GUILayoutEntry none;
	}
}
