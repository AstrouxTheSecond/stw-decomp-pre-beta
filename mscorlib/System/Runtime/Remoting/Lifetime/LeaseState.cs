using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Lifetime
{
	/// <summary>Indicates the possible lease states of a lifetime lease.</summary>
	// Token: 0x0200047D RID: 1149
	[Token(Token = "0x200047D")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public enum LeaseState
	{
		/// <summary>The lease is not initialized.</summary>
		// Token: 0x04001572 RID: 5490
		[Token(Token = "0x4001572")]
		Null,
		/// <summary>The lease has been created, but is not yet active.</summary>
		// Token: 0x04001573 RID: 5491
		[Token(Token = "0x4001573")]
		Initial,
		/// <summary>The lease is active and has not expired.</summary>
		// Token: 0x04001574 RID: 5492
		[Token(Token = "0x4001574")]
		Active,
		/// <summary>The lease has expired and is seeking sponsorship.</summary>
		// Token: 0x04001575 RID: 5493
		[Token(Token = "0x4001575")]
		Renewing,
		/// <summary>The lease has expired and cannot be renewed.</summary>
		// Token: 0x04001576 RID: 5494
		[Token(Token = "0x4001576")]
		Expired
	}
}
