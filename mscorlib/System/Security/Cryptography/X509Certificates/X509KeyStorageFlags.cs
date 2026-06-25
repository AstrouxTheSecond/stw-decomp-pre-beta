using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Defines where and how to import the private key of an X.509 certificate.</summary>
	// Token: 0x020003E2 RID: 994
	[Token(Token = "0x20003E2")]
	[Flags]
	public enum X509KeyStorageFlags
	{
		/// <summary>The default key set is used.  The user key set is usually the default.</summary>
		// Token: 0x04001265 RID: 4709
		[Token(Token = "0x4001265")]
		DefaultKeySet = 0,
		/// <summary>Private keys are stored in the current user store rather than the local computer store. This occurs even if the certificate specifies that the keys should go in the local computer store.</summary>
		// Token: 0x04001266 RID: 4710
		[Token(Token = "0x4001266")]
		UserKeySet = 1,
		/// <summary>Private keys are stored in the local computer store rather than the current user store.</summary>
		// Token: 0x04001267 RID: 4711
		[Token(Token = "0x4001267")]
		MachineKeySet = 2,
		/// <summary>Imported keys are marked as exportable.</summary>
		// Token: 0x04001268 RID: 4712
		[Token(Token = "0x4001268")]
		Exportable = 4,
		/// <summary>Notify the user through a dialog box or other method that the key is accessed.  The Cryptographic Service Provider (CSP) in use defines the precise behavior.</summary>
		// Token: 0x04001269 RID: 4713
		[Token(Token = "0x4001269")]
		UserProtected = 8,
		/// <summary>The key associated with a PFX file is persisted when importing a certificate.</summary>
		// Token: 0x0400126A RID: 4714
		[Token(Token = "0x400126A")]
		PersistKeySet = 16,
		/// <summary>The key associated with a PFX file is created in memory and not persisted on disk when importing a certificate.</summary>
		// Token: 0x0400126B RID: 4715
		[Token(Token = "0x400126B")]
		EphemeralKeySet = 32
	}
}
