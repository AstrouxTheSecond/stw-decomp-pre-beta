using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	/// <summary>Specifies how to format the value of a user-defined type and can be used to override the default formatting for a field.</summary>
	// Token: 0x020005D7 RID: 1495
	[Token(Token = "0x20005D7")]
	public enum EventFieldFormat
	{
		/// <summary>Default.</summary>
		// Token: 0x04001870 RID: 6256
		[Token(Token = "0x4001870")]
		Default,
		/// <summary>String.</summary>
		// Token: 0x04001871 RID: 6257
		[Token(Token = "0x4001871")]
		String = 2,
		/// <summary>Boolean</summary>
		// Token: 0x04001872 RID: 6258
		[Token(Token = "0x4001872")]
		Boolean,
		/// <summary>Hexadecimal.</summary>
		// Token: 0x04001873 RID: 6259
		[Token(Token = "0x4001873")]
		Hexadecimal,
		/// <summary>XML.</summary>
		// Token: 0x04001874 RID: 6260
		[Token(Token = "0x4001874")]
		Xml = 11,
		/// <summary>JSON.</summary>
		// Token: 0x04001875 RID: 6261
		[Token(Token = "0x4001875")]
		Json,
		/// <summary>HResult.</summary>
		// Token: 0x04001876 RID: 6262
		[Token(Token = "0x4001876")]
		HResult = 15
	}
}
