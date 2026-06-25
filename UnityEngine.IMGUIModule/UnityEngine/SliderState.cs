using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000024 RID: 36
	[Token(Token = "0x2000024")]
	internal class SliderState
	{
		// Token: 0x060001F0 RID: 496 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001F0")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		[RequiredByNativeCode]
		public SliderState()
		{
		}

		// Token: 0x040000E9 RID: 233
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000E9")]
		public float dragStartPos;

		// Token: 0x040000EA RID: 234
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000EA")]
		public float dragStartValue;

		// Token: 0x040000EB RID: 235
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000EB")]
		public bool isDragging;
	}
}
