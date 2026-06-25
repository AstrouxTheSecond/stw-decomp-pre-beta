using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000E1 RID: 225
	[Token(Token = "0x20000E1")]
	internal struct RuntimeLabel
	{
		// Token: 0x060005D4 RID: 1492 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005D4")]
		[Address(RVA = "0xA1AC10", Offset = "0xA1A010", VA = "0x10A1AC10")]
		public RuntimeLabel(int index, int continuationStackDepth, int stackDepth)
		{
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005D5")]
		[Address(RVA = "0xA1AB60", Offset = "0xA19F60", VA = "0x10A1AB60", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x040001F0 RID: 496
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001F0")]
		public readonly int Index;

		// Token: 0x040001F1 RID: 497
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40001F1")]
		public readonly int StackDepth;

		// Token: 0x040001F2 RID: 498
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001F2")]
		public readonly int ContinuationStackDepth;
	}
}
