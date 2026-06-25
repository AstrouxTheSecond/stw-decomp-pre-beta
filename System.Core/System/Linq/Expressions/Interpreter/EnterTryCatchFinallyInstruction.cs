using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000ED RID: 237
	[Token(Token = "0x20000ED")]
	internal sealed class EnterTryCatchFinallyInstruction : IndexedBranchInstruction
	{
		// Token: 0x06000619 RID: 1561 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000619")]
		[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
		internal void SetTryHandler(TryCatchFinallyHandler tryHandler)
		{
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x00003780 File Offset: 0x00001980
		[Token(Token = "0x1700016C")]
		public override int ProducedContinuations
		{
			[Token(Token = "0x600061A")]
			[Address(RVA = "0x6D72F0", Offset = "0x6D66F0", VA = "0x106D72F0", Slot = "7")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600061B")]
		[Address(RVA = "0x9B8BC0", Offset = "0x9B7FC0", VA = "0x109B8BC0")]
		private EnterTryCatchFinallyInstruction(int targetIndex, bool hasFinally)
		{
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600061C")]
		[Address(RVA = "0x9B86C0", Offset = "0x9B7AC0", VA = "0x109B86C0")]
		internal static EnterTryCatchFinallyInstruction CreateTryFinally(int labelIndex)
		{
			return null;
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600061D")]
		[Address(RVA = "0x9B8670", Offset = "0x9B7A70", VA = "0x109B8670")]
		internal static EnterTryCatchFinallyInstruction CreateTryCatch()
		{
			return null;
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00003798 File Offset: 0x00001998
		[Token(Token = "0x600061E")]
		[Address(RVA = "0x9B8710", Offset = "0x9B7B10", VA = "0x109B8710", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700016D")]
		public override string InstructionName
		{
			[Token(Token = "0x600061F")]
			[Address(RVA = "0x9B8BE0", Offset = "0x9B7FE0", VA = "0x109B8BE0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000620")]
		[Address(RVA = "0x9B8B60", Offset = "0x9B7F60", VA = "0x109B8B60", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000207 RID: 519
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000207")]
		private readonly bool _hasFinally;

		// Token: 0x04000208 RID: 520
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000208")]
		private TryCatchFinallyHandler _tryHandler;
	}
}
