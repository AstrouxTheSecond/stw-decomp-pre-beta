using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000239 RID: 569
	[Token(Token = "0x2000239")]
	internal sealed class CastReferenceToEnumInstruction : CastInstruction
	{
		// Token: 0x06000ABC RID: 2748 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ABC")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public CastReferenceToEnumInstruction(Type t)
		{
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x00005E38 File Offset: 0x00004038
		[Token(Token = "0x6000ABD")]
		[Address(RVA = "0x9B5AA0", Offset = "0x9B4EA0", VA = "0x109B5AA0", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x040003E0 RID: 992
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003E0")]
		private readonly Type _t;
	}
}
