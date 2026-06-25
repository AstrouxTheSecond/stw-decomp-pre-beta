using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000023 RID: 35
	[Token(Token = "0x2000023")]
	internal class ScrollViewState
	{
		// Token: 0x060001EF RID: 495 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001EF")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		[RequiredByNativeCode]
		public ScrollViewState()
		{
		}

		// Token: 0x040000E4 RID: 228
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000E4")]
		public Rect position;

		// Token: 0x040000E5 RID: 229
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000E5")]
		public Rect visibleRect;

		// Token: 0x040000E6 RID: 230
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000E6")]
		public Rect viewRect;

		// Token: 0x040000E7 RID: 231
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000E7")]
		public Vector2 scrollPosition;

		// Token: 0x040000E8 RID: 232
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000E8")]
		public bool apply;
	}
}
