using System;
using System.Collections.Generic;
using System.Diagnostics;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000158 RID: 344
	[Token(Token = "0x2000158")]
	[DebuggerTypeProxy(typeof(InstructionArray.DebugView))]
	internal struct InstructionArray
	{
		// Token: 0x06000749 RID: 1865 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000749")]
		[Address(RVA = "0x6D1330", Offset = "0x6D0730", VA = "0x106D1330")]
		internal InstructionArray(int maxStackDepth, int maxContinuationDepth, Instruction[] instructions, object[] objects, RuntimeLabel[] labels, List<KeyValuePair<int, object>> debugCookies)
		{
		}

		// Token: 0x04000289 RID: 649
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000289")]
		internal readonly int MaxStackDepth;

		// Token: 0x0400028A RID: 650
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400028A")]
		internal readonly int MaxContinuationDepth;

		// Token: 0x0400028B RID: 651
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400028B")]
		internal readonly Instruction[] Instructions;

		// Token: 0x0400028C RID: 652
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400028C")]
		internal readonly object[] Objects;

		// Token: 0x0400028D RID: 653
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400028D")]
		internal readonly RuntimeLabel[] Labels;

		// Token: 0x0400028E RID: 654
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400028E")]
		internal readonly List<KeyValuePair<int, object>> DebugCookies;

		// Token: 0x02000159 RID: 345
		[Token(Token = "0x2000159")]
		internal sealed class DebugView
		{
		}
	}
}
