using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000E8 RID: 232
	[Token(Token = "0x20000E8")]
	internal sealed class BranchTrueInstruction : OffsetInstruction
	{
		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700015E")]
		public override Instruction[] Cache
		{
			[Token(Token = "0x60005FD")]
			[Address(RVA = "0x9B42B0", Offset = "0x9B36B0", VA = "0x109B42B0", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700015F")]
		public override string InstructionName
		{
			[Token(Token = "0x60005FE")]
			[Address(RVA = "0x9B4310", Offset = "0x9B3710", VA = "0x109B4310", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x00003660 File Offset: 0x00001860
		[Token(Token = "0x17000160")]
		public override int ConsumedStack
		{
			[Token(Token = "0x60005FF")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x00003678 File Offset: 0x00001878
		[Token(Token = "0x6000600")]
		[Address(RVA = "0x9B4230", Offset = "0x9B3630", VA = "0x109B4230", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000601")]
		[Address(RVA = "0x9B3C00", Offset = "0x9B3000", VA = "0x109B3C00")]
		public BranchTrueInstruction()
		{
		}

		// Token: 0x040001FD RID: 509
		[Token(Token = "0x40001FD")]
		private static Instruction[] s_cache;
	}
}
