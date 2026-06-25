using System;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Specifies formatting options for the <see cref="T:System.Xml.XmlTextWriter" />.</summary>
	// Token: 0x0200007D RID: 125
	[Token(Token = "0x200007D")]
	public enum Formatting
	{
		/// <summary>No special formatting is applied. This is the default.</summary>
		// Token: 0x04000350 RID: 848
		[Token(Token = "0x4000350")]
		None,
		/// <summary>Causes child elements to be indented according to the <see cref="P:System.Xml.XmlTextWriter.Indentation" /> and <see cref="P:System.Xml.XmlTextWriter.IndentChar" /> settings. </summary>
		// Token: 0x04000351 RID: 849
		[Token(Token = "0x4000351")]
		Indented
	}
}
