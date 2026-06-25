using System;
using Cpp2IlInjected;

namespace System.ComponentModel.Design
{
	/// <summary>Provides an interface that can list extender providers.</summary>
	// Token: 0x0200012A RID: 298
	[Token(Token = "0x200012A")]
	public interface IExtenderListService
	{
		/// <summary>Gets the set of extender providers for the component.</summary>
		/// <returns>An array of type <see cref="T:System.ComponentModel.IExtenderProvider" /> that lists the active extender providers. If there are no providers, an empty array is returned.</returns>
		// Token: 0x0600068C RID: 1676
		[Token(Token = "0x600068C")]
		[Address(Slot = "0")]
		IExtenderProvider[] GetExtenderProviders();
	}
}
