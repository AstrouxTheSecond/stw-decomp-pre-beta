using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000199 RID: 409
	[Token(Token = "0x2000199")]
	internal interface TypeName : IEquatable<TypeName>
	{
		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000F87 RID: 3975
		[Token(Token = "0x17000171")]
		string DisplayName { [Token(Token = "0x6000F87")] [Address(Slot = "0")] get; }
	}
}
