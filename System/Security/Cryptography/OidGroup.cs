using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Identifies Windows cryptographic object identifier (OID) groups.</summary>
	// Token: 0x02000131 RID: 305
	[Token(Token = "0x2000131")]
	public enum OidGroup
	{
		/// <summary>All the groups.</summary>
		// Token: 0x0400042C RID: 1068
		[Token(Token = "0x400042C")]
		All,
		/// <summary>The Windows group that is represented by CRYPT_HASH_ALG_OID_GROUP_ID.</summary>
		// Token: 0x0400042D RID: 1069
		[Token(Token = "0x400042D")]
		HashAlgorithm,
		/// <summary>The Windows group that is represented by CRYPT_ENCRYPT_ALG_OID_GROUP_ID.</summary>
		// Token: 0x0400042E RID: 1070
		[Token(Token = "0x400042E")]
		EncryptionAlgorithm,
		/// <summary>The Windows group that is represented by CRYPT_PUBKEY_ALG_OID_GROUP_ID.</summary>
		// Token: 0x0400042F RID: 1071
		[Token(Token = "0x400042F")]
		PublicKeyAlgorithm,
		/// <summary>The Windows group that is represented by CRYPT_SIGN_ALG_OID_GROUP_ID.</summary>
		// Token: 0x04000430 RID: 1072
		[Token(Token = "0x4000430")]
		SignatureAlgorithm,
		/// <summary>The Windows group that is represented by CRYPT_RDN_ATTR_OID_GROUP_ID.</summary>
		// Token: 0x04000431 RID: 1073
		[Token(Token = "0x4000431")]
		Attribute,
		/// <summary>The Windows group that is represented by CRYPT_EXT_OR_ATTR_OID_GROUP_ID.</summary>
		// Token: 0x04000432 RID: 1074
		[Token(Token = "0x4000432")]
		ExtensionOrAttribute,
		/// <summary>The Windows group that is represented by CRYPT_ENHKEY_USAGE_OID_GROUP_ID.</summary>
		// Token: 0x04000433 RID: 1075
		[Token(Token = "0x4000433")]
		EnhancedKeyUsage,
		/// <summary>The Windows group that is represented by CRYPT_POLICY_OID_GROUP_ID.</summary>
		// Token: 0x04000434 RID: 1076
		[Token(Token = "0x4000434")]
		Policy,
		/// <summary>The Windows group that is represented by CRYPT_TEMPLATE_OID_GROUP_ID.</summary>
		// Token: 0x04000435 RID: 1077
		[Token(Token = "0x4000435")]
		Template,
		/// <summary>The Windows group that is represented by CRYPT_KDF_OID_GROUP_ID.</summary>
		// Token: 0x04000436 RID: 1078
		[Token(Token = "0x4000436")]
		KeyDerivationFunction
	}
}
