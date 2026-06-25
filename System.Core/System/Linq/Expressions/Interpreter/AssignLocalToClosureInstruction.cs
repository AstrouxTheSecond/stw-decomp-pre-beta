using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020001A2 RID: 418
	[Token(Token = "0x20001A2")]
	internal sealed class AssignLocalToClosureInstruction : LocalAccessInstruction
	{
		// Token: 0x0600090D RID: 2317 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600090D")]
		[Address(RVA = "0x6D0FF0", Offset = "0x6D03F0", VA = "0x106D0FF0")]
		internal AssignLocalToClosureInstruction(int index)
		{
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x00004CB0 File Offset: 0x00002EB0
		[Token(Token = "0x170001DE")]
		public override int ConsumedStack
		{
			[Token(Token = "0x600090E")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x00004CC8 File Offset: 0x00002EC8
		[Token(Token = "0x170001DF")]
		public override int ProducedStack
		{
			[Token(Token = "0x600090F")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001E0")]
		public override string InstructionName
		{
			[Token(Token = "0x6000910")]
			[Address(RVA = "0x9B3B50", Offset = "0x9B2F50", VA = "0x109B3B50", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x00004CE0 File Offset: 0x00002EE0
		[Token(Token = "0x6000911")]
		[Address(RVA = "0x9B3AD0", Offset = "0x9B2ED0", VA = "0x109B3AD0", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}
	}
}
