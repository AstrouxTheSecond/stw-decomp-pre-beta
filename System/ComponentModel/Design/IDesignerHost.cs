using System;
using Cpp2IlInjected;

namespace System.ComponentModel.Design
{
	/// <summary>Provides an interface for managing designer transactions and components.</summary>
	// Token: 0x02000128 RID: 296
	[Token(Token = "0x2000128")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IDesignerHost : IServiceProvider
	{
		/// <summary>Gets the designer instance that contains the specified component.</summary>
		/// <param name="component">The <see cref="T:System.ComponentModel.IComponent" /> to retrieve the designer for.</param>
		/// <returns>An <see cref="T:System.ComponentModel.Design.IDesigner" />, or <see langword="null" /> if there is no designer for the specified component.</returns>
		// Token: 0x06000689 RID: 1673
		[Token(Token = "0x6000689")]
		[Address(Slot = "0")]
		IDesigner GetDesigner(IComponent component);
	}
}
