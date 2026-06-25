using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000228 RID: 552
	[Token(Token = "0x2000228")]
	internal sealed class TypeIsInstruction : Instruction
	{
		// Token: 0x06000A83 RID: 2691 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A83")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		internal TypeIsInstruction(Type type)
		{
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000A84 RID: 2692 RVA: 0x00005BE0 File Offset: 0x00003DE0
		[Token(Token = "0x1700022E")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000A84")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000A85 RID: 2693 RVA: 0x00005BF8 File Offset: 0x00003DF8
		[Token(Token = "0x1700022F")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000A85")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000A86 RID: 2694 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000230")]
		public override string InstructionName
		{
			[Token(Token = "0x6000A86")]
			[Address(RVA = "0xA1E330", Offset = "0xA1D730", VA = "0x10A1E330", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x00005C10 File Offset: 0x00003E10
		[Token(Token = "0x6000A87")]
		[Address(RVA = "0xA1E270", Offset = "0xA1D670", VA = "0x10A1E270", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A88")]
		[Address(RVA = "0xA1E2D0", Offset = "0xA1D6D0", VA = "0x10A1E2D0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x040003C5 RID: 965
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003C5")]
		private readonly Type _type;
	}
}
