using System;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Provides an interface to enable a class to return line and position information.</summary>
	// Token: 0x020000CB RID: 203
	[Token(Token = "0x20000CB")]
	public interface IXmlLineInfo
	{
		/// <summary>Gets the current line number.</summary>
		/// <returns>The current line number or 0 if no line information is available (for example, <see cref="M:System.Xml.IXmlLineInfo.HasLineInfo" /> returns <see langword="false" />).</returns>
		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000A71 RID: 2673
		[Token(Token = "0x17000300")]
		int LineNumber { [Token(Token = "0x6000A71")] [Address(Slot = "0")] get; }

		/// <summary>Gets the current line position.</summary>
		/// <returns>The current line position or 0 if no line information is available (for example, <see cref="M:System.Xml.IXmlLineInfo.HasLineInfo" /> returns <see langword="false" />).</returns>
		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000A72 RID: 2674
		[Token(Token = "0x17000301")]
		int LinePosition { [Token(Token = "0x6000A72")] [Address(Slot = "1")] get; }
	}
}
