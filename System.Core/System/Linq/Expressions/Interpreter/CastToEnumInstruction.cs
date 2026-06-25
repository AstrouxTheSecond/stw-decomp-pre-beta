using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000238 RID: 568
	[Token(Token = "0x2000238")]
	internal sealed class CastToEnumInstruction : CastInstruction
	{
		// Token: 0x06000ABA RID: 2746 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ABA")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public CastToEnumInstruction(Type t)
		{
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x00005E20 File Offset: 0x00004020
		[Token(Token = "0x6000ABB")]
		[Address(RVA = "0x9B5F30", Offset = "0x9B5330", VA = "0x109B5F30", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x040003DF RID: 991
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003DF")]
		private readonly Type _t;
	}
}
