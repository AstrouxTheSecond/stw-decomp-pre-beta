using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x0200019B RID: 411
	[Token(Token = "0x200019B")]
	internal sealed class LoadLocalBoxedInstruction : LocalAccessInstruction
	{
		// Token: 0x060008ED RID: 2285 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008ED")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		internal LoadLocalBoxedInstruction(int index)
		{
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060008EE RID: 2286 RVA: 0x00004B30 File Offset: 0x00002D30
		[Token(Token = "0x170001CE")]
		public override int ProducedStack
		{
			[Token(Token = "0x60008EE")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060008EF RID: 2287 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001CF")]
		public override string InstructionName
		{
			[Token(Token = "0x60008EF")]
			[Address(RVA = "0xA10540", Offset = "0xA0F940", VA = "0x10A10540", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x00004B48 File Offset: 0x00002D48
		[Token(Token = "0x60008F0")]
		[Address(RVA = "0xA10450", Offset = "0xA0F850", VA = "0x10A10450", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}
	}
}
