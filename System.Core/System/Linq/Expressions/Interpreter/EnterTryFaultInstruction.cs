using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000EE RID: 238
	[Token(Token = "0x20000EE")]
	internal sealed class EnterTryFaultInstruction : IndexedBranchInstruction
	{
		// Token: 0x06000621 RID: 1569 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000621")]
		[Address(RVA = "0x3830B0", Offset = "0x3824B0", VA = "0x103830B0")]
		internal EnterTryFaultInstruction(int targetIndex)
		{
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700016E")]
		public override string InstructionName
		{
			[Token(Token = "0x6000622")]
			[Address(RVA = "0x9B8E50", Offset = "0x9B8250", VA = "0x109B8E50", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x000037B0 File Offset: 0x000019B0
		[Token(Token = "0x1700016F")]
		public override int ProducedContinuations
		{
			[Token(Token = "0x6000623")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "7")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000624")]
		[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
		internal void SetTryHandler(TryFaultHandler tryHandler)
		{
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x000037C8 File Offset: 0x000019C8
		[Token(Token = "0x6000625")]
		[Address(RVA = "0x9B8C20", Offset = "0x9B8020", VA = "0x109B8C20", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x04000209 RID: 521
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000209")]
		private TryFaultHandler _tryHandler;
	}
}
