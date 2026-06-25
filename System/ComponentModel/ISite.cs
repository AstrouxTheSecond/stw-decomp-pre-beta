using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides functionality required by sites.</summary>
	// Token: 0x020000EC RID: 236
	[Token(Token = "0x20000EC")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface ISite : IServiceProvider
	{
		/// <summary>Gets the <see cref="T:System.ComponentModel.IContainer" /> associated with the <see cref="T:System.ComponentModel.ISite" /> when implemented by a class.</summary>
		/// <returns>The <see cref="T:System.ComponentModel.IContainer" /> instance associated with the <see cref="T:System.ComponentModel.ISite" />.</returns>
		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000508 RID: 1288
		[Token(Token = "0x170000BC")]
		IContainer Container { [Token(Token = "0x6000508")] [Address(Slot = "0")] get; }

		/// <summary>Determines whether the component is in design mode when implemented by a class.</summary>
		/// <returns>
		///   <see langword="true" /> if the component is in design mode; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000509 RID: 1289
		[Token(Token = "0x170000BD")]
		bool DesignMode { [Token(Token = "0x6000509")] [Address(Slot = "1")] get; }

		/// <summary>Gets or sets the name of the component associated with the <see cref="T:System.ComponentModel.ISite" /> when implemented by a class.</summary>
		/// <returns>The name of the component associated with the <see cref="T:System.ComponentModel.ISite" />; or <see langword="null" />, if no name is assigned to the component.</returns>
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600050A RID: 1290
		[Token(Token = "0x170000BE")]
		string Name { [Token(Token = "0x600050A")] [Address(Slot = "2")] get; }
	}
}
