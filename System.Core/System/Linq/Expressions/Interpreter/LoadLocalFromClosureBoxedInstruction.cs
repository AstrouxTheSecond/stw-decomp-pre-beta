using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x0200019D RID: 413
	[Token(Token = "0x200019D")]
	internal sealed class LoadLocalFromClosureBoxedInstruction : LocalAccessInstruction
	{
		// Token: 0x060008F5 RID: 2293 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008F5")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		internal LoadLocalFromClosureBoxedInstruction(int index)
		{
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060008F6 RID: 2294 RVA: 0x00004B90 File Offset: 0x00002D90
		[Token(Token = "0x170001D2")]
		public override int ProducedStack
		{
			[Token(Token = "0x60008F6")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060008F7 RID: 2295 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D3")]
		public override string InstructionName
		{
			[Token(Token = "0x60008F7")]
			[Address(RVA = "0xA10600", Offset = "0xA0FA00", VA = "0x10A10600", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x00004BA8 File Offset: 0x00002DA8
		[Token(Token = "0x60008F8")]
		[Address(RVA = "0xA10570", Offset = "0xA0F970", VA = "0x10A10570", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}
	}
}
