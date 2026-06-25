using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000212 RID: 530
	[Token(Token = "0x2000212")]
	internal sealed class RuntimeVariables : IRuntimeVariables
	{
		// Token: 0x06000A42 RID: 2626 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A42")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		private RuntimeVariables(IStrongBox[] boxes)
		{
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A43")]
		[Address(RVA = "0xA1ADC0", Offset = "0xA1A1C0", VA = "0x10A1ADC0")]
		internal static IRuntimeVariables Create(IStrongBox[] boxes)
		{
			return null;
		}

		// Token: 0x040003B1 RID: 945
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003B1")]
		private readonly IStrongBox[] _boxes;
	}
}
