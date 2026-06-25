using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides functionality required by all components.</summary>
	// Token: 0x020000E7 RID: 231
	[Token(Token = "0x20000E7")]
	[TypeConverter]
	[TypeConverter(typeof(ComponentConverter))]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0xD700", Offset = "0xCB00")]
	public interface IComponent : IDisposable
	{
		/// <summary>Gets or sets the <see cref="T:System.ComponentModel.ISite" /> associated with the <see cref="T:System.ComponentModel.IComponent" />.</summary>
		/// <returns>The <see cref="T:System.ComponentModel.ISite" /> object associated with the component; or <see langword="null" />, if the component does not have a site.</returns>
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060004FE RID: 1278
		[Token(Token = "0x170000BA")]
		ISite Site { [Token(Token = "0x60004FE")] [Address(Slot = "0")] get; }
	}
}
