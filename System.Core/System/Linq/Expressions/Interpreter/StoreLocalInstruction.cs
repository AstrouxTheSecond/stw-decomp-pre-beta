using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x0200019F RID: 415
	[Token(Token = "0x200019F")]
	internal sealed class StoreLocalInstruction : LocalAccessInstruction, IBoxableInstruction
	{
		// Token: 0x060008FF RID: 2303 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008FF")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		internal StoreLocalInstruction(int index)
		{
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000900 RID: 2304 RVA: 0x00004C08 File Offset: 0x00002E08
		[Token(Token = "0x170001D7")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000900")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000901 RID: 2305 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D8")]
		public override string InstructionName
		{
			[Token(Token = "0x6000901")]
			[Address(RVA = "0xA1B640", Offset = "0xA1AA40", VA = "0x10A1B640", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x00004C20 File Offset: 0x00002E20
		[Token(Token = "0x6000902")]
		[Address(RVA = "0xA1B5D0", Offset = "0xA1A9D0", VA = "0x10A1B5D0", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000903")]
		[Address(RVA = "0xA1B570", Offset = "0xA1A970", VA = "0x10A1B570", Slot = "10")]
		public Instruction BoxIfIndexMatches(int index)
		{
			return null;
		}
	}
}
