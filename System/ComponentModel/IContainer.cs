using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides functionality for containers. Containers are objects that logically contain zero or more components.</summary>
	// Token: 0x020000E8 RID: 232
	[Token(Token = "0x20000E8")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IContainer : IDisposable
	{
		/// <summary>Gets all the components in the <see cref="T:System.ComponentModel.IContainer" />.</summary>
		/// <returns>A collection of <see cref="T:System.ComponentModel.IComponent" /> objects that represents all the components in the <see cref="T:System.ComponentModel.IContainer" />.</returns>
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060004FF RID: 1279
		[Token(Token = "0x170000BB")]
		ComponentCollection Components { [Token(Token = "0x60004FF")] [Address(Slot = "0")] get; }

		/// <summary>Removes a component from the <see cref="T:System.ComponentModel.IContainer" />.</summary>
		/// <param name="component">The <see cref="T:System.ComponentModel.IComponent" /> to remove.</param>
		// Token: 0x06000500 RID: 1280
		[Token(Token = "0x6000500")]
		[Address(Slot = "1")]
		void Remove(IComponent component);
	}
}
