using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x020000B2 RID: 178
	[Token(Token = "0x20000B2")]
	internal sealed class ByRefParameterExpression : TypedParameterExpression
	{
		// Token: 0x060004BD RID: 1213 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004BD")]
		[Address(RVA = "0x451C80", Offset = "0x451080", VA = "0x10451C80")]
		internal ByRefParameterExpression(Type type, string name)
		{
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00002FE8 File Offset: 0x000011E8
		[Token(Token = "0x60004BE")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "10")]
		internal override bool GetIsByRef()
		{
			return default(bool);
		}
	}
}
