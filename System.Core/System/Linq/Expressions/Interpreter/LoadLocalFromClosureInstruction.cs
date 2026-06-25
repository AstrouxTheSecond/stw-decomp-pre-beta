using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x0200019C RID: 412
	[Token(Token = "0x200019C")]
	internal sealed class LoadLocalFromClosureInstruction : LocalAccessInstruction
	{
		// Token: 0x060008F1 RID: 2289 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008F1")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		internal LoadLocalFromClosureInstruction(int index)
		{
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060008F2 RID: 2290 RVA: 0x00004B60 File Offset: 0x00002D60
		[Token(Token = "0x170001D0")]
		public override int ProducedStack
		{
			[Token(Token = "0x60008F2")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060008F3 RID: 2291 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D1")]
		public override string InstructionName
		{
			[Token(Token = "0x60008F3")]
			[Address(RVA = "0xA106F0", Offset = "0xA0FAF0", VA = "0x10A106F0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x00004B78 File Offset: 0x00002D78
		[Token(Token = "0x60008F4")]
		[Address(RVA = "0xA10630", Offset = "0xA0FA30", VA = "0x10A10630", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}
	}
}
