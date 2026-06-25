using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Defines the kinds of <see cref="T:System.Uri" />s for the <see cref="M:System.Uri.IsWellFormedUriString(System.String,System.UriKind)" /> and several <see cref="Overload:System.Uri.#ctor" /> methods.</summary>
	// Token: 0x0200007B RID: 123
	[Token(Token = "0x200007B")]
	public enum UriKind
	{
		/// <summary>The kind of the Uri is indeterminate.</summary>
		// Token: 0x040001AE RID: 430
		[Token(Token = "0x40001AE")]
		RelativeOrAbsolute,
		/// <summary>The Uri is an absolute Uri.</summary>
		// Token: 0x040001AF RID: 431
		[Token(Token = "0x40001AF")]
		Absolute,
		/// <summary>The Uri is a relative Uri.</summary>
		// Token: 0x040001B0 RID: 432
		[Token(Token = "0x40001B0")]
		Relative
	}
}
