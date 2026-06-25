using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x0200001E RID: 30
	[Token(Token = "0x200001E")]
	[VisibleToOtherModules]
	internal class GUILayoutEntry
	{
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001BF RID: 447 RVA: 0x0000216E File Offset: 0x0000036E
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700006B")]
		public GUIStyle style
		{
			[Token(Token = "0x60001BF")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
			[Token(Token = "0x60001C0")]
			[Address(RVA = "0xB9E8F0", Offset = "0xB9DCF0", VA = "0x10B9E8F0")]
			set
			{
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x00002C24 File Offset: 0x00000E24
		[Token(Token = "0x1700006C")]
		public virtual int marginLeft
		{
			[Token(Token = "0x60001C1")]
			[Address(RVA = "0xB9E7F0", Offset = "0xB9DBF0", VA = "0x10B9E7F0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x00002C3C File Offset: 0x00000E3C
		[Token(Token = "0x1700006D")]
		public virtual int marginRight
		{
			[Token(Token = "0x60001C2")]
			[Address(RVA = "0xB9E830", Offset = "0xB9DC30", VA = "0x10B9E830", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x00002C54 File Offset: 0x00000E54
		[Token(Token = "0x1700006E")]
		public virtual int marginTop
		{
			[Token(Token = "0x60001C3")]
			[Address(RVA = "0xB9E870", Offset = "0xB9DC70", VA = "0x10B9E870", Slot = "6")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x00002C6C File Offset: 0x00000E6C
		[Token(Token = "0x1700006F")]
		public virtual int marginBottom
		{
			[Token(Token = "0x60001C4")]
			[Address(RVA = "0xB9E770", Offset = "0xB9DB70", VA = "0x10B9E770", Slot = "7")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x00002C84 File Offset: 0x00000E84
		[Token(Token = "0x17000070")]
		public int marginHorizontal
		{
			[Token(Token = "0x60001C5")]
			[Address(RVA = "0xB9E7B0", Offset = "0xB9DBB0", VA = "0x10B9E7B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x00002C9C File Offset: 0x00000E9C
		[Token(Token = "0x17000071")]
		public int marginVertical
		{
			[Token(Token = "0x60001C6")]
			[Address(RVA = "0xB9E8B0", Offset = "0xB9DCB0", VA = "0x10B9E8B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001C7")]
		[Address(RVA = "0xB9E650", Offset = "0xB9DA50", VA = "0x10B9E650")]
		public GUILayoutEntry(float _minWidth, float _maxWidth, float _minHeight, float _maxHeight, GUIStyle _style)
		{
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001C8")]
		[Address(RVA = "0xB9E550", Offset = "0xB9D950", VA = "0x10B9E550")]
		public GUILayoutEntry(float _minWidth, float _maxWidth, float _minHeight, float _maxHeight, GUIStyle _style, GUILayoutOption[] options)
		{
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001C9")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "8")]
		public virtual void CalcWidth()
		{
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001CA")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "9")]
		public virtual void CalcHeight()
		{
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001CB")]
		[Address(RVA = "0xB9DD30", Offset = "0xB9D130", VA = "0x10B9DD30", Slot = "10")]
		public virtual void SetHorizontal(float x, float width)
		{
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001CC")]
		[Address(RVA = "0xB9DD70", Offset = "0xB9D170", VA = "0x10B9DD70", Slot = "11")]
		public virtual void SetVertical(float y, float height)
		{
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001CD")]
		[Address(RVA = "0xB9DC30", Offset = "0xB9D030", VA = "0x10B9DC30", Slot = "12")]
		protected virtual void ApplyStyleSettings(GUIStyle style)
		{
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001CE")]
		[Address(RVA = "0xB9D8F0", Offset = "0xB9CCF0", VA = "0x10B9D8F0", Slot = "13")]
		public virtual void ApplyOptions(GUILayoutOption[] options)
		{
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x60001CF")]
		[Address(RVA = "0xB9DDB0", Offset = "0xB9D1B0", VA = "0x10B9DDB0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000207E File Offset: 0x0000027E
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60001D0")]
		[Address(RVA = "0xB9E4D0", Offset = "0xB9D8D0", VA = "0x10B9E4D0")]
		static GUILayoutEntry()
		{
		}

		// Token: 0x040000B4 RID: 180
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000B4")]
		public float minWidth;

		// Token: 0x040000B5 RID: 181
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000B5")]
		public float maxWidth;

		// Token: 0x040000B6 RID: 182
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000B6")]
		public float minHeight;

		// Token: 0x040000B7 RID: 183
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000B7")]
		public float maxHeight;

		// Token: 0x040000B8 RID: 184
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000B8")]
		public Rect rect;

		// Token: 0x040000B9 RID: 185
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000B9")]
		public int stretchWidth;

		// Token: 0x040000BA RID: 186
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40000BA")]
		public int stretchHeight;

		// Token: 0x040000BB RID: 187
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000BB")]
		public bool consideredForMargin;

		// Token: 0x040000BC RID: 188
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40000BC")]
		private GUIStyle m_Style;

		// Token: 0x040000BD RID: 189
		[Token(Token = "0x40000BD")]
		internal static Rect kDummyRect;

		// Token: 0x040000BE RID: 190
		[Token(Token = "0x40000BE")]
		protected static int indent;
	}
}
