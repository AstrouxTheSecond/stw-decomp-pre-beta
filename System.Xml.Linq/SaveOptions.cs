using System;
using Cpp2IlInjected;

namespace System.Xml.Linq
{
	/// <summary>Specifies serialization options.</summary>
	// Token: 0x02000014 RID: 20
	[Token(Token = "0x2000014")]
	[Flags]
	public enum SaveOptions
	{
		/// <summary>Format (indent) the XML while serializing.</summary>
		// Token: 0x04000033 RID: 51
		[Token(Token = "0x4000033")]
		None = 0,
		/// <summary>Preserve all insignificant white space while serializing.</summary>
		// Token: 0x04000034 RID: 52
		[Token(Token = "0x4000034")]
		DisableFormatting = 1,
		/// <summary>Remove the duplicate namespace declarations while serializing.</summary>
		// Token: 0x04000035 RID: 53
		[Token(Token = "0x4000035")]
		OmitDuplicateNamespaces = 2
	}
}
