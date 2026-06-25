using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000191 RID: 401
	[Token(Token = "0x2000191")]
	internal sealed class ArrayByRefUpdater : ByRefUpdater
	{
		// Token: 0x060008C9 RID: 2249 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008C9")]
		[Address(RVA = "0x9B37A0", Offset = "0x9B2BA0", VA = "0x109B37A0")]
		public ArrayByRefUpdater(LocalDefinition array, LocalDefinition index, int argumentIndex)
		{
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008CA")]
		[Address(RVA = "0x9B3690", Offset = "0x9B2A90", VA = "0x109B3690", Slot = "4")]
		public override void Update(InterpretedFrame frame, object value)
		{
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008CB")]
		[Address(RVA = "0x9B3620", Offset = "0x9B2A20", VA = "0x109B3620", Slot = "5")]
		public override void UndefineTemps(InstructionList instructions, LocalVariables locals)
		{
		}

		// Token: 0x04000335 RID: 821
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000335")]
		private readonly LocalDefinition _array;

		// Token: 0x04000336 RID: 822
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000336")]
		private readonly LocalDefinition _index;
	}
}
