using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000E4 RID: 228
	[Token(Token = "0x20000E4")]
	internal class MethodInfoCallInstruction : CallInstruction
	{
		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x000035B8 File Offset: 0x000017B8
		[Token(Token = "0x17000157")]
		public override int ArgumentCount
		{
			[Token(Token = "0x60005EB")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "10")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005EC")]
		[Address(RVA = "0xA121E0", Offset = "0xA115E0", VA = "0x10A121E0")]
		internal MethodInfoCallInstruction(MethodInfo target, int argumentCount)
		{
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x000035D0 File Offset: 0x000017D0
		[Token(Token = "0x17000158")]
		public override int ProducedStack
		{
			[Token(Token = "0x60005ED")]
			[Address(RVA = "0xA12210", Offset = "0xA11610", VA = "0x10A12210", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x000035E8 File Offset: 0x000017E8
		[Token(Token = "0x60005EE")]
		[Address(RVA = "0xA11EE0", Offset = "0xA112E0", VA = "0x10A11EE0", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005EF")]
		[Address(RVA = "0xA11DE0", Offset = "0xA111E0", VA = "0x10A11DE0")]
		protected object[] GetArgs(InterpretedFrame frame, int first, int skip)
		{
			return null;
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005F0")]
		[Address(RVA = "0xA121A0", Offset = "0xA115A0", VA = "0x10A121A0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x040001F8 RID: 504
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001F8")]
		protected readonly MethodInfo _target;

		// Token: 0x040001F9 RID: 505
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001F9")]
		protected readonly int _argumentCount;
	}
}
