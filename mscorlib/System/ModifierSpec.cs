using System;
using System.Text;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x0200019F RID: 415
	[Token(Token = "0x200019F")]
	internal interface ModifierSpec
	{
		// Token: 0x06000F93 RID: 3987
		[Token(Token = "0x6000F93")]
		[Address(Slot = "0")]
		Type Resolve(Type type);

		// Token: 0x06000F94 RID: 3988
		[Token(Token = "0x6000F94")]
		[Address(Slot = "1")]
		StringBuilder Append(StringBuilder sb);
	}
}
