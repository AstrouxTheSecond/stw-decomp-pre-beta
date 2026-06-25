using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000227 RID: 551
	[Token(Token = "0x2000227")]
	internal sealed class CreateDelegateInstruction : Instruction
	{
		// Token: 0x06000A7E RID: 2686 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A7E")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		internal CreateDelegateInstruction(LightDelegateCreator delegateCreator)
		{
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000A7F RID: 2687 RVA: 0x00005B98 File Offset: 0x00003D98
		[Token(Token = "0x1700022B")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000A7F")]
			[Address(RVA = "0x9B6290", Offset = "0x9B5690", VA = "0x109B6290", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000A80 RID: 2688 RVA: 0x00005BB0 File Offset: 0x00003DB0
		[Token(Token = "0x1700022C")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000A80")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000A81 RID: 2689 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700022D")]
		public override string InstructionName
		{
			[Token(Token = "0x6000A81")]
			[Address(RVA = "0x9B62C0", Offset = "0x9B56C0", VA = "0x109B62C0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x00005BC8 File Offset: 0x00003DC8
		[Token(Token = "0x6000A82")]
		[Address(RVA = "0x9B6120", Offset = "0x9B5520", VA = "0x109B6120", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x040003C4 RID: 964
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003C4")]
		private readonly LightDelegateCreator _creator;
	}
}
