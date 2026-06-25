using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020001A1 RID: 417
	[Token(Token = "0x20001A1")]
	internal sealed class StoreLocalBoxedInstruction : LocalAccessInstruction
	{
		// Token: 0x06000909 RID: 2313 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000909")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		internal StoreLocalBoxedInstruction(int index)
		{
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x0600090A RID: 2314 RVA: 0x00004C80 File Offset: 0x00002E80
		[Token(Token = "0x170001DC")]
		public override int ConsumedStack
		{
			[Token(Token = "0x600090A")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x0600090B RID: 2315 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001DD")]
		public override string InstructionName
		{
			[Token(Token = "0x600090B")]
			[Address(RVA = "0xA1B540", Offset = "0xA1A940", VA = "0x10A1B540", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x00004C98 File Offset: 0x00002E98
		[Token(Token = "0x600090C")]
		[Address(RVA = "0xA1B480", Offset = "0xA1A880", VA = "0x10A1B480", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}
	}
}
