using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Specifies the location of the X.509 certificate store.</summary>
	// Token: 0x02000138 RID: 312
	[Token(Token = "0x2000138")]
	public enum StoreLocation
	{
		/// <summary>The X.509 certificate store used by the current user.</summary>
		// Token: 0x04000447 RID: 1095
		[Token(Token = "0x4000447")]
		CurrentUser = 1,
		/// <summary>The X.509 certificate store assigned to the local machine.</summary>
		// Token: 0x04000448 RID: 1096
		[Token(Token = "0x4000448")]
		LocalMachine
	}
}
