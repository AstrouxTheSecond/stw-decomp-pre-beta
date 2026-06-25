using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Specifies whether applicable <see cref="Overload:System.String.Split" /> method overloads include or omit empty substrings from the return value.</summary>
	// Token: 0x02000132 RID: 306
	[Token(Token = "0x2000132")]
	[Flags]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x4C8F0", Offset = "0x4BCF0")]
	public enum StringSplitOptions
	{
		/// <summary>The return value includes array elements that contain an empty string</summary>
		// Token: 0x040004AC RID: 1196
		[Token(Token = "0x40004AC")]
		None = 0,
		/// <summary>The return value does not include array elements that contain an empty string</summary>
		// Token: 0x040004AD RID: 1197
		[Token(Token = "0x40004AD")]
		RemoveEmptyEntries = 1
	}
}
