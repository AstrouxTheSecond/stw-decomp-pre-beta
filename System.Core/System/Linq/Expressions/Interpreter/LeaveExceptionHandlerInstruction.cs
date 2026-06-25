using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000F6 RID: 246
	[Token(Token = "0x20000F6")]
	internal sealed class LeaveExceptionHandlerInstruction : IndexedBranchInstruction
	{
		// Token: 0x0600064E RID: 1614 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600064E")]
		[Address(RVA = "0x6D72C0", Offset = "0x6D66C0", VA = "0x106D72C0")]
		private LeaveExceptionHandlerInstruction(int labelIndex, bool hasValue)
		{
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000181")]
		public override string InstructionName
		{
			[Token(Token = "0x600064F")]
			[Address(RVA = "0x6D7300", Offset = "0x6D6700", VA = "0x106D7300", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x00003978 File Offset: 0x00001B78
		[Token(Token = "0x17000182")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000650")]
			[Address(RVA = "0x6D72F0", Offset = "0x6D66F0", VA = "0x106D72F0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x00003990 File Offset: 0x00001B90
		[Token(Token = "0x17000183")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000651")]
			[Address(RVA = "0x6D72F0", Offset = "0x6D66F0", VA = "0x106D72F0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000652")]
		[Address(RVA = "0x6D70F0", Offset = "0x6D64F0", VA = "0x106D70F0")]
		internal static LeaveExceptionHandlerInstruction Create(int labelIndex, bool hasValue)
		{
			return null;
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x000039A8 File Offset: 0x00001BA8
		[Token(Token = "0x6000653")]
		[Address(RVA = "0x6D7220", Offset = "0x6D6620", VA = "0x106D7220", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000654")]
		[Address(RVA = "0x6D7280", Offset = "0x6D6680", VA = "0x106D7280")]
		static LeaveExceptionHandlerInstruction()
		{
		}

		// Token: 0x04000213 RID: 531
		[Token(Token = "0x4000213")]
		private static readonly LeaveExceptionHandlerInstruction[] s_cache;

		// Token: 0x04000214 RID: 532
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000214")]
		private readonly bool _hasValue;
	}
}
