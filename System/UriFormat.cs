using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Controls how URI information is escaped.</summary>
	// Token: 0x0200007D RID: 125
	[Token(Token = "0x200007D")]
	public enum UriFormat
	{
		/// <summary>Escaping is performed according to the rules in RFC 2396.</summary>
		// Token: 0x040001C4 RID: 452
		[Token(Token = "0x40001C4")]
		UriEscaped = 1,
		/// <summary>No escaping is performed.</summary>
		// Token: 0x040001C5 RID: 453
		[Token(Token = "0x40001C5")]
		Unescaped,
		/// <summary>Characters that have a reserved meaning in the requested URI components remain escaped. All others are not escaped.</summary>
		// Token: 0x040001C6 RID: 454
		[Token(Token = "0x40001C6")]
		SafeUnescaped
	}
}
