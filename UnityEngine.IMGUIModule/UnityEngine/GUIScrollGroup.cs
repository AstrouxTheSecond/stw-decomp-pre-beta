using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000021 RID: 33
	[Token(Token = "0x2000021")]
	internal sealed class GUIScrollGroup : GUILayoutGroup
	{
		// Token: 0x060001E4 RID: 484 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001E4")]
		[Address(RVA = "0xBA7140", Offset = "0xBA6540", VA = "0x10BA7140")]
		[RequiredByNativeCode]
		public GUIScrollGroup()
		{
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001E5")]
		[Address(RVA = "0xBA6C40", Offset = "0xBA6040", VA = "0x10BA6C40", Slot = "8")]
		public override void CalcWidth()
		{
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001E6")]
		[Address(RVA = "0xBA6CE0", Offset = "0xBA60E0", VA = "0x10BA6CE0", Slot = "10")]
		public override void SetHorizontal(float x, float width)
		{
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001E7")]
		[Address(RVA = "0xBA6B00", Offset = "0xBA5F00", VA = "0x10BA6B00", Slot = "9")]
		public override void CalcHeight()
		{
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001E8")]
		[Address(RVA = "0xBA6E60", Offset = "0xBA6260", VA = "0x10BA6E60", Slot = "11")]
		public override void SetVertical(float y, float height)
		{
		}

		// Token: 0x040000D7 RID: 215
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x40000D7")]
		public float calcMinWidth;

		// Token: 0x040000D8 RID: 216
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x40000D8")]
		public float calcMaxWidth;

		// Token: 0x040000D9 RID: 217
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x40000D9")]
		public float calcMinHeight;

		// Token: 0x040000DA RID: 218
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x40000DA")]
		public float calcMaxHeight;

		// Token: 0x040000DB RID: 219
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x40000DB")]
		public float clientWidth;

		// Token: 0x040000DC RID: 220
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x40000DC")]
		public float clientHeight;

		// Token: 0x040000DD RID: 221
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x40000DD")]
		public bool allowHorizontalScroll;

		// Token: 0x040000DE RID: 222
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000DE")]
		public bool allowVerticalScroll;

		// Token: 0x040000DF RID: 223
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000DF")]
		public bool needsHorizontalScrollbar;

		// Token: 0x040000E0 RID: 224
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000E0")]
		public bool needsVerticalScrollbar;

		// Token: 0x040000E1 RID: 225
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000E1")]
		public GUIStyle horizontalScrollbar;

		// Token: 0x040000E2 RID: 226
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x40000E2")]
		public GUIStyle verticalScrollbar;
	}
}
