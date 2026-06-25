using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000F1 RID: 241
	[Token(Token = "0x20000F1")]
	internal sealed class EnterFaultInstruction : IndexedBranchInstruction
	{
		// Token: 0x06000632 RID: 1586 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000632")]
		[Address(RVA = "0x3830B0", Offset = "0x3824B0", VA = "0x103830B0")]
		private EnterFaultInstruction(int labelIndex)
		{
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000175")]
		public override string InstructionName
		{
			[Token(Token = "0x6000633")]
			[Address(RVA = "0x9B8440", Offset = "0x9B7840", VA = "0x109B8440", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x00003858 File Offset: 0x00001A58
		[Token(Token = "0x17000176")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000634")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000635")]
		[Address(RVA = "0x9B8280", Offset = "0x9B7680", VA = "0x109B8280")]
		internal static EnterFaultInstruction Create(int labelIndex)
		{
			return null;
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00003870 File Offset: 0x00001A70
		[Token(Token = "0x6000636")]
		[Address(RVA = "0x9B83A0", Offset = "0x9B77A0", VA = "0x109B83A0", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000637")]
		[Address(RVA = "0x9B8400", Offset = "0x9B7800", VA = "0x109B8400")]
		static EnterFaultInstruction()
		{
		}

		// Token: 0x0400020C RID: 524
		[Token(Token = "0x400020C")]
		private static readonly EnterFaultInstruction[] s_cache;
	}
}
