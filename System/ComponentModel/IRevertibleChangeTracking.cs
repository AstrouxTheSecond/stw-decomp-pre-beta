using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides support for rolling back the changes</summary>
	// Token: 0x020000EB RID: 235
	[Token(Token = "0x20000EB")]
	public interface IRevertibleChangeTracking : IChangeTracking
	{
		/// <summary>Resets the object's state to unchanged by rejecting the modifications.</summary>
		// Token: 0x06000507 RID: 1287
		[Token(Token = "0x6000507")]
		[Address(Slot = "0")]
		void RejectChanges();
	}
}
