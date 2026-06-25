using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020001FA RID: 506
	[Token(Token = "0x20001FA")]
	internal sealed class NullCheckInstruction : Instruction
	{
		// Token: 0x060009F8 RID: 2552 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009F8")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private NullCheckInstruction()
		{
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060009F9 RID: 2553 RVA: 0x000056A0 File Offset: 0x000038A0
		[Token(Token = "0x1700020E")]
		public override int ConsumedStack
		{
			[Token(Token = "0x60009F9")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060009FA RID: 2554 RVA: 0x000056B8 File Offset: 0x000038B8
		[Token(Token = "0x1700020F")]
		public override int ProducedStack
		{
			[Token(Token = "0x60009FA")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060009FB RID: 2555 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000210")]
		public override string InstructionName
		{
			[Token(Token = "0x60009FB")]
			[Address(RVA = "0xA18300", Offset = "0xA17700", VA = "0x10A18300", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x000056D0 File Offset: 0x000038D0
		[Token(Token = "0x60009FC")]
		[Address(RVA = "0xA18240", Offset = "0xA17640", VA = "0x10A18240", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60009FD")]
		[Address(RVA = "0xA182B0", Offset = "0xA176B0", VA = "0x10A182B0")]
		static NullCheckInstruction()
		{
		}

		// Token: 0x0400039C RID: 924
		[Token(Token = "0x400039C")]
		public static readonly Instruction Instance;
	}
}
