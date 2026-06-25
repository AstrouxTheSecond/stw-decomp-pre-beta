using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000214 RID: 532
	[Token(Token = "0x2000214")]
	internal sealed class LoadCachedObjectInstruction : Instruction
	{
		// Token: 0x06000A49 RID: 2633 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A49")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		internal LoadCachedObjectInstruction(uint index)
		{
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000A4A RID: 2634 RVA: 0x00005958 File Offset: 0x00003B58
		[Token(Token = "0x1700021F")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000A4A")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000A4B RID: 2635 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000220")]
		public override string InstructionName
		{
			[Token(Token = "0x6000A4B")]
			[Address(RVA = "0xA10390", Offset = "0xA0F790", VA = "0x10A10390", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x00005970 File Offset: 0x00003B70
		[Token(Token = "0x6000A4C")]
		[Address(RVA = "0xA102A0", Offset = "0xA0F6A0", VA = "0x10A102A0", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A4D")]
		[Address(RVA = "0xA10330", Offset = "0xA0F730", VA = "0x10A10330", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x040003B3 RID: 947
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003B3")]
		private readonly uint _index;
	}
}
