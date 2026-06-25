using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020001AD RID: 429
	[Token(Token = "0x20001AD")]
	internal sealed class RuntimeVariablesInstruction : Instruction
	{
		// Token: 0x06000935 RID: 2357 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000935")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public RuntimeVariablesInstruction(int count)
		{
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000936 RID: 2358 RVA: 0x00004E00 File Offset: 0x00003000
		[Token(Token = "0x170001EC")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000936")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000937 RID: 2359 RVA: 0x00004E18 File Offset: 0x00003018
		[Token(Token = "0x170001ED")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000937")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000938 RID: 2360 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001EE")]
		public override string InstructionName
		{
			[Token(Token = "0x6000938")]
			[Address(RVA = "0xA1AD90", Offset = "0xA1A190", VA = "0x10A1AD90", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x00004E30 File Offset: 0x00003030
		[Token(Token = "0x6000939")]
		[Address(RVA = "0xA1AC30", Offset = "0xA1A030", VA = "0x10A1AC30", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x0400034C RID: 844
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400034C")]
		private readonly int _count;
	}
}
