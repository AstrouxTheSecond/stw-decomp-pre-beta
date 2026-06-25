using System;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Establishes a <see cref="P:System.Xml.Serialization.IXmlTextParser.Normalized" /> property for use by the .NET Framework infrastructure.</summary>
	// Token: 0x02000111 RID: 273
	[Token(Token = "0x2000111")]
	public interface IXmlTextParser
	{
		/// <summary>Gets or sets whether white space and attribute values are normalized.</summary>
		/// <returns>
		///     <see langword="true" /> if white space attributes values are normalized; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000C8A RID: 3210
		// (set) Token: 0x06000C8B RID: 3211
		[Token(Token = "0x17000348")]
		bool Normalized { [Token(Token = "0x6000C8A")] [Address(Slot = "0")] get; [Token(Token = "0x6000C8B")] [Address(Slot = "1")] set; }
	}
}
