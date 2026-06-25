using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000E7 RID: 231
	[Token(Token = "0x20000E7")]
	internal sealed class BranchFalseInstruction : OffsetInstruction
	{
		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700015B")]
		public override Instruction[] Cache
		{
			[Token(Token = "0x60005F8")]
			[Address(RVA = "0x9B3C10", Offset = "0x9B3010", VA = "0x109B3C10", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700015C")]
		public override string InstructionName
		{
			[Token(Token = "0x60005F9")]
			[Address(RVA = "0x9B3C70", Offset = "0x9B3070", VA = "0x109B3C70", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x00003630 File Offset: 0x00001830
		[Token(Token = "0x1700015D")]
		public override int ConsumedStack
		{
			[Token(Token = "0x60005FA")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x00003648 File Offset: 0x00001848
		[Token(Token = "0x60005FB")]
		[Address(RVA = "0x9B3B80", Offset = "0x9B2F80", VA = "0x109B3B80", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005FC")]
		[Address(RVA = "0x9B3C00", Offset = "0x9B3000", VA = "0x109B3C00")]
		public BranchFalseInstruction()
		{
		}

		// Token: 0x040001FC RID: 508
		[Token(Token = "0x40001FC")]
		private static Instruction[] s_cache;
	}
}
