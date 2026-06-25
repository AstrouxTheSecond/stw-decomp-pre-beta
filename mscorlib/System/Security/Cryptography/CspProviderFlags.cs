using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Specifies flags that modify the behavior of the cryptographic service providers (CSP).</summary>
	// Token: 0x0200039E RID: 926
	[Token(Token = "0x200039E")]
	[Flags]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6E50", Offset = "0x6250")]
	[Serializable]
	public enum CspProviderFlags
	{
		/// <summary>Do not specify any settings.</summary>
		// Token: 0x04001180 RID: 4480
		[Token(Token = "0x4001180")]
		NoFlags = 0,
		/// <summary>Use key information from the computer's key store.</summary>
		// Token: 0x04001181 RID: 4481
		[Token(Token = "0x4001181")]
		UseMachineKeyStore = 1,
		/// <summary>Use key information from the default key container.</summary>
		// Token: 0x04001182 RID: 4482
		[Token(Token = "0x4001182")]
		UseDefaultKeyContainer = 2,
		/// <summary>Use key information that cannot be exported.</summary>
		// Token: 0x04001183 RID: 4483
		[Token(Token = "0x4001183")]
		UseNonExportableKey = 4,
		/// <summary>Use key information from the current key.</summary>
		// Token: 0x04001184 RID: 4484
		[Token(Token = "0x4001184")]
		UseExistingKey = 8,
		/// <summary>Allow a key to be exported for archival or recovery.</summary>
		// Token: 0x04001185 RID: 4485
		[Token(Token = "0x4001185")]
		UseArchivableKey = 16,
		/// <summary>Notify the user through a dialog box or another method when certain actions are attempting to use a key.  This flag is not compatible with the <see cref="F:System.Security.Cryptography.CspProviderFlags.NoPrompt" /> flag.</summary>
		// Token: 0x04001186 RID: 4486
		[Token(Token = "0x4001186")]
		UseUserProtectedKey = 32,
		/// <summary>Prevent the CSP from displaying any user interface (UI) for this context.</summary>
		// Token: 0x04001187 RID: 4487
		[Token(Token = "0x4001187")]
		NoPrompt = 64,
		/// <summary>Create a temporary key that is released when the associated Rivest-Shamir-Adleman (RSA) object is closed. Do not use this flag if you want your key to be independent of the RSA object.</summary>
		// Token: 0x04001188 RID: 4488
		[Token(Token = "0x4001188")]
		CreateEphemeralKey = 128
	}
}
