using System;
using System.Diagnostics.CodeAnalysis;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000F4 RID: 244
	[Token(Token = "0x20000F4")]
	internal sealed class LeaveExceptionFilterInstruction : Instruction
	{
		// Token: 0x06000643 RID: 1603 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000643")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		private LeaveExceptionFilterInstruction()
		{
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700017C")]
		public override string InstructionName
		{
			[Token(Token = "0x6000644")]
			[Address(RVA = "0x6D70C0", Offset = "0x6D64C0", VA = "0x106D70C0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x00003900 File Offset: 0x00001B00
		[Token(Token = "0x1700017D")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000645")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x00003918 File Offset: 0x00001B18
		[Token(Token = "0x6000646")]
		[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "8")]
		[ExcludeFromCodeCoverage]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000647")]
		[Address(RVA = "0x6D7070", Offset = "0x6D6470", VA = "0x106D7070")]
		static LeaveExceptionFilterInstruction()
		{
		}

		// Token: 0x0400020F RID: 527
		[Token(Token = "0x400020F")]
		internal static readonly LeaveExceptionFilterInstruction Instance;
	}
}
