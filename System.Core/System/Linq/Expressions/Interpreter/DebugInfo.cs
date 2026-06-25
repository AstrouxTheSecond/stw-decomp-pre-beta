using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000189 RID: 393
	[Token(Token = "0x2000189")]
	internal sealed class DebugInfo
	{
		// Token: 0x06000853 RID: 2131 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000853")]
		[Address(RVA = "0x9B6320", Offset = "0x9B5720", VA = "0x109B6320")]
		public static DebugInfo GetMatchingDebugInfo(DebugInfo[] debugInfos, int index)
		{
			return null;
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000854")]
		[Address(RVA = "0x9B63E0", Offset = "0x9B57E0", VA = "0x109B63E0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000855")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public DebugInfo()
		{
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000856")]
		[Address(RVA = "0x9B6620", Offset = "0x9B5A20", VA = "0x109B6620")]
		static DebugInfo()
		{
		}

		// Token: 0x0400031C RID: 796
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400031C")]
		public int StartLine;

		// Token: 0x0400031D RID: 797
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400031D")]
		public int EndLine;

		// Token: 0x0400031E RID: 798
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400031E")]
		public int Index;

		// Token: 0x0400031F RID: 799
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400031F")]
		public string FileName;

		// Token: 0x04000320 RID: 800
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000320")]
		public bool IsClear;

		// Token: 0x04000321 RID: 801
		[Token(Token = "0x4000321")]
		private static readonly DebugInfo.DebugInfoComparer s_debugComparer;

		// Token: 0x0200018A RID: 394
		[Token(Token = "0x200018A")]
		private class DebugInfoComparer : IComparer<DebugInfo>
		{
			// Token: 0x06000857 RID: 2135 RVA: 0x00004A70 File Offset: 0x00002C70
			[Token(Token = "0x6000857")]
			[Address(RVA = "0x9B62F0", Offset = "0x9B56F0", VA = "0x109B62F0", Slot = "4")]
			int IComparer<DebugInfo>.Compare(DebugInfo d1, DebugInfo d2)
			{
				return 0;
			}

			// Token: 0x06000858 RID: 2136 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000858")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public DebugInfoComparer()
			{
			}
		}
	}
}
