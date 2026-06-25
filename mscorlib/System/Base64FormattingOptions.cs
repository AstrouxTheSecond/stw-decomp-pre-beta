using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Specifies whether relevant <see cref="Overload:System.Convert.ToBase64CharArray" /> and <see cref="Overload:System.Convert.ToBase64String" /> methods insert line breaks in their output.</summary>
	// Token: 0x020000C8 RID: 200
	[Token(Token = "0x20000C8")]
	[Flags]
	public enum Base64FormattingOptions
	{
		/// <summary>Does not insert line breaks after every 76 characters in the string representation.</summary>
		// Token: 0x040002CF RID: 719
		[Token(Token = "0x40002CF")]
		None = 0,
		/// <summary>Inserts line breaks after every 76 characters in the string representation.</summary>
		// Token: 0x040002D0 RID: 720
		[Token(Token = "0x40002D0")]
		InsertLineBreaks = 1
	}
}
