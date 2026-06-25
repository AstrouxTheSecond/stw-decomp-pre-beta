using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Defines the interface for extending properties to other components in a container.</summary>
	// Token: 0x020000EA RID: 234
	[Token(Token = "0x20000EA")]
	public interface IExtenderProvider
	{
		/// <summary>Specifies whether this object can provide its extender properties to the specified object.</summary>
		/// <param name="extendee">The <see cref="T:System.Object" /> to receive the extender properties.</param>
		/// <returns>
		///   <see langword="true" /> if this object can provide extender properties to the specified object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000506 RID: 1286
		[Token(Token = "0x6000506")]
		[Address(Slot = "0")]
		bool CanExtend(object extendee);
	}
}
