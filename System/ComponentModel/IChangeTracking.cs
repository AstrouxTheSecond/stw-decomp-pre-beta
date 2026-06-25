using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Defines the mechanism for querying the object for changes and resetting of the changed status.</summary>
	// Token: 0x020000E6 RID: 230
	[Token(Token = "0x20000E6")]
	public interface IChangeTracking
	{
		/// <summary>Gets the object's changed status.</summary>
		/// <returns>
		///   <see langword="true" /> if the object's content has changed since the last call to <see cref="M:System.ComponentModel.IChangeTracking.AcceptChanges" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060004FC RID: 1276
		[Token(Token = "0x170000B9")]
		bool IsChanged { [Token(Token = "0x60004FC")] [Address(Slot = "0")] get; }

		/// <summary>Resets the object's state to unchanged by accepting the modifications.</summary>
		// Token: 0x060004FD RID: 1277
		[Token(Token = "0x60004FD")]
		[Address(Slot = "1")]
		void AcceptChanges();
	}
}
