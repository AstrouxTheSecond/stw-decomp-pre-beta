using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000215 RID: 533
	[Token(Token = "0x2000215")]
	internal sealed class PopInstruction : Instruction
	{
		// Token: 0x06000A4E RID: 2638 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A4E")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private PopInstruction()
		{
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000A4F RID: 2639 RVA: 0x00005988 File Offset: 0x00003B88
		[Token(Token = "0x17000221")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000A4F")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000A50 RID: 2640 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000222")]
		public override string InstructionName
		{
			[Token(Token = "0x6000A50")]
			[Address(RVA = "0xA197C0", Offset = "0xA18BC0", VA = "0x10A197C0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x000059A0 File Offset: 0x00003BA0
		[Token(Token = "0x6000A51")]
		[Address(RVA = "0xA19740", Offset = "0xA18B40", VA = "0x10A19740", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000A52")]
		[Address(RVA = "0xA19770", Offset = "0xA18B70", VA = "0x10A19770")]
		static PopInstruction()
		{
		}

		// Token: 0x040003B4 RID: 948
		[Token(Token = "0x40003B4")]
		internal static readonly PopInstruction Instance;
	}
}
