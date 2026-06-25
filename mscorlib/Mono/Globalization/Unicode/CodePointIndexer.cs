using System;
using Cpp2IlInjected;

namespace Mono.Globalization.Unicode
{
	// Token: 0x0200001E RID: 30
	[Token(Token = "0x200001E")]
	internal class CodePointIndexer
	{
		// Token: 0x06000072 RID: 114 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000072")]
		[Address(RVA = "0x89A950", Offset = "0x899D50", VA = "0x1089A950")]
		public CodePointIndexer(int[] starts, int[] ends, int defaultIndex, int defaultCP)
		{
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00002358 File Offset: 0x00000558
		[Token(Token = "0x6000073")]
		[Address(RVA = "0x89A8B0", Offset = "0x899CB0", VA = "0x1089A8B0")]
		public int ToIndex(int cp)
		{
			return 0;
		}

		// Token: 0x0400004D RID: 77
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400004D")]
		private readonly CodePointIndexer.TableRange[] ranges;

		// Token: 0x0400004E RID: 78
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400004E")]
		public readonly int TotalCount;

		// Token: 0x0400004F RID: 79
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400004F")]
		private int defaultIndex;

		// Token: 0x04000050 RID: 80
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000050")]
		private int defaultCP;

		// Token: 0x0200001F RID: 31
		[Token(Token = "0x200001F")]
		[Serializable]
		internal struct TableRange
		{
			// Token: 0x06000074 RID: 116 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000074")]
			[Address(RVA = "0x8AC570", Offset = "0x8AB970", VA = "0x108AC570")]
			public TableRange(int start, int end, int indexStart)
			{
			}

			// Token: 0x04000051 RID: 81
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000051")]
			public readonly int Start;

			// Token: 0x04000052 RID: 82
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000052")]
			public readonly int End;

			// Token: 0x04000053 RID: 83
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000053")]
			public readonly int Count;

			// Token: 0x04000054 RID: 84
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000054")]
			public readonly int IndexStart;

			// Token: 0x04000055 RID: 85
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000055")]
			public readonly int IndexEnd;
		}
	}
}
