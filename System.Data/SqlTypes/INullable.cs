using System;
using Cpp2IlInjected;

namespace System.Data.SqlTypes
{
	/// <summary>All the <see cref="N:System.Data.SqlTypes" /> objects and structures implement the <see langword="INullable" /> interface.</summary>
	// Token: 0x0200009B RID: 155
	[Token(Token = "0x200009B")]
	public interface INullable
	{
		/// <summary>Indicates whether a structure is null. This property is read-only.</summary>
		/// <returns>
		///   <see cref="T:System.Data.SqlTypes.SqlBoolean" />
		///   <see langword="true" /> if the value of this object is null. Otherwise, <see langword="false" />.</returns>
		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600083D RID: 2109
		[Token(Token = "0x17000137")]
		bool IsNull { [Token(Token = "0x600083D")] [Address(Slot = "0")] get; }
	}
}
