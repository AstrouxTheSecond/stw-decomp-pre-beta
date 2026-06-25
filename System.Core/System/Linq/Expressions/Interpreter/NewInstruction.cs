using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020001D5 RID: 469
	[Token(Token = "0x20001D5")]
	internal class NewInstruction : Instruction
	{
		// Token: 0x060009A2 RID: 2466 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009A2")]
		[Address(RVA = "0x1CA790", Offset = "0x1C9B90", VA = "0x101CA790")]
		public NewInstruction(ConstructorInfo constructor, int argumentCount)
		{
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x000052C8 File Offset: 0x000034C8
		[Token(Token = "0x17000204")]
		public override int ConsumedStack
		{
			[Token(Token = "0x60009A3")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x000052E0 File Offset: 0x000034E0
		[Token(Token = "0x17000205")]
		public override int ProducedStack
		{
			[Token(Token = "0x60009A4")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000206")]
		public override string InstructionName
		{
			[Token(Token = "0x60009A5")]
			[Address(RVA = "0xA15F90", Offset = "0xA15390", VA = "0x10A15F90", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x000052F8 File Offset: 0x000034F8
		[Token(Token = "0x60009A6")]
		[Address(RVA = "0xA15B70", Offset = "0xA14F70", VA = "0x10A15B70", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009A7")]
		[Address(RVA = "0xA15A80", Offset = "0xA14E80", VA = "0x10A15A80")]
		protected object[] GetArgs(InterpretedFrame frame, int first)
		{
			return null;
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009A8")]
		[Address(RVA = "0xA15D90", Offset = "0xA15190", VA = "0x10A15D90", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000378 RID: 888
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000378")]
		protected readonly ConstructorInfo _constructor;

		// Token: 0x04000379 RID: 889
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000379")]
		protected readonly int _argumentCount;
	}
}
