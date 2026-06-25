using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x0200019A RID: 410
	[Token(Token = "0x200019A")]
	internal sealed class LoadLocalInstruction : LocalAccessInstruction, IBoxableInstruction
	{
		// Token: 0x060008E8 RID: 2280 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008E8")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		internal LoadLocalInstruction(int index)
		{
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060008E9 RID: 2281 RVA: 0x00004B00 File Offset: 0x00002D00
		[Token(Token = "0x170001CC")]
		public override int ProducedStack
		{
			[Token(Token = "0x60008E9")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060008EA RID: 2282 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001CD")]
		public override string InstructionName
		{
			[Token(Token = "0x60008EA")]
			[Address(RVA = "0xA10810", Offset = "0xA0FC10", VA = "0x10A10810", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x00004B18 File Offset: 0x00002D18
		[Token(Token = "0x60008EB")]
		[Address(RVA = "0xA10780", Offset = "0xA0FB80", VA = "0x10A10780", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008EC")]
		[Address(RVA = "0xA10720", Offset = "0xA0FB20", VA = "0x10A10720", Slot = "10")]
		public Instruction BoxIfIndexMatches(int index)
		{
			return null;
		}
	}
}
