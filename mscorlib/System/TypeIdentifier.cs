using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x0200019A RID: 410
	[Token(Token = "0x200019A")]
	internal interface TypeIdentifier : TypeName, IEquatable<TypeName>
	{
		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000F88 RID: 3976
		[Token(Token = "0x17000172")]
		string InternalName { [Token(Token = "0x6000F88")] [Address(Slot = "0")] get; }
	}
}
