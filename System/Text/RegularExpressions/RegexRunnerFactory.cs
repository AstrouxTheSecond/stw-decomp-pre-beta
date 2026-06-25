using System;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	/// <summary>Creates a <see cref="T:System.Text.RegularExpressions.RegexRunner" /> class for a compiled regular expression.</summary>
	// Token: 0x020000AF RID: 175
	[Token(Token = "0x20000AF")]
	[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x4460", Offset = "0x3860")]
	public abstract class RegexRunnerFactory
	{
		/// <summary>When overridden in a derived class, creates a <see cref="T:System.Text.RegularExpressions.RegexRunner" /> object for a specific compiled regular expression.</summary>
		/// <returns>A <see cref="T:System.Text.RegularExpressions.RegexRunner" /> object designed to execute a specific compiled regular expression.</returns>
		// Token: 0x06000420 RID: 1056
		[Token(Token = "0x6000420")]
		[Address(Slot = "4")]
		protected internal abstract RegexRunner CreateInstance();
	}
}
