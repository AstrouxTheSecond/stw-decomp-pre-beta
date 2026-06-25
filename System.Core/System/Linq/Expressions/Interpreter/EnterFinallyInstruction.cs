using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000EF RID: 239
	[Token(Token = "0x20000EF")]
	internal sealed class EnterFinallyInstruction : IndexedBranchInstruction
	{
		// Token: 0x06000626 RID: 1574 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000626")]
		[Address(RVA = "0x3830B0", Offset = "0x3824B0", VA = "0x103830B0")]
		private EnterFinallyInstruction(int labelIndex)
		{
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000170")]
		public override string InstructionName
		{
			[Token(Token = "0x6000627")]
			[Address(RVA = "0x9B8640", Offset = "0x9B7A40", VA = "0x109B8640", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x000037E0 File Offset: 0x000019E0
		[Token(Token = "0x17000171")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000628")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x000037F8 File Offset: 0x000019F8
		[Token(Token = "0x17000172")]
		public override int ConsumedContinuations
		{
			[Token(Token = "0x6000629")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "6")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600062A")]
		[Address(RVA = "0x9B8470", Offset = "0x9B7870", VA = "0x109B8470")]
		internal static EnterFinallyInstruction Create(int labelIndex)
		{
			return null;
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00003810 File Offset: 0x00001A10
		[Token(Token = "0x600062B")]
		[Address(RVA = "0x9B8590", Offset = "0x9B7990", VA = "0x109B8590", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600062C")]
		[Address(RVA = "0x9B8600", Offset = "0x9B7A00", VA = "0x109B8600")]
		static EnterFinallyInstruction()
		{
		}

		// Token: 0x0400020A RID: 522
		[Token(Token = "0x400020A")]
		private static readonly EnterFinallyInstruction[] s_cache;
	}
}
