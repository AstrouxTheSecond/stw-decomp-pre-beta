using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000E5 RID: 229
	[Token(Token = "0x20000E5")]
	internal class ByRefMethodInfoCallInstruction : MethodInfoCallInstruction
	{
		// Token: 0x060005F1 RID: 1521 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005F1")]
		[Address(RVA = "0x9B47A0", Offset = "0x9B3BA0", VA = "0x109B47A0")]
		internal ByRefMethodInfoCallInstruction(MethodInfo target, int argumentCount, ByRefUpdater[] byrefArgs)
		{
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x00003600 File Offset: 0x00001800
		[Token(Token = "0x17000159")]
		public override int ProducedStack
		{
			[Token(Token = "0x60005F2")]
			[Address(RVA = "0x9B47D0", Offset = "0x9B3BD0", VA = "0x109B47D0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00003618 File Offset: 0x00001818
		[Token(Token = "0x60005F3")]
		[Address(RVA = "0x9B4340", Offset = "0x9B3740", VA = "0x109B4340", Slot = "8")]
		public sealed override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x040001FA RID: 506
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001FA")]
		private readonly ByRefUpdater[] _byrefArgs;
	}
}
