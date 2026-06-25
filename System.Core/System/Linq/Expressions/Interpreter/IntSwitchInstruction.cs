using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000F8 RID: 248
	[Token(Token = "0x20000F8")]
	internal sealed class IntSwitchInstruction<T> : Instruction
	{
		// Token: 0x0600065D RID: 1629 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600065D")]
		[Address(RVA = "0xAF2A80", Offset = "0xAF1E80", VA = "0x10AF2A80")]
		internal IntSwitchInstruction(Dictionary<T, int> cases)
		{
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000187")]
		public override string InstructionName
		{
			[Token(Token = "0x600065E")]
			[Address(RVA = "0xAF2AB0", Offset = "0xAF1EB0", VA = "0x10AF2AB0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x00003A08 File Offset: 0x00001C08
		[Token(Token = "0x17000188")]
		public override int ConsumedStack
		{
			[Token(Token = "0x600065F")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x00003A20 File Offset: 0x00001C20
		[Token(Token = "0x6000660")]
		[Address(RVA = "0xAF2940", Offset = "0xAF1D40", VA = "0x10AF2940", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x0400021C RID: 540
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400021C")]
		private readonly Dictionary<T, int> _cases;
	}
}
