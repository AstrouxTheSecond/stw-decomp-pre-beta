using System;
using Cpp2IlInjected;
using Mono.Security.Cryptography;

namespace System.Security.Cryptography
{
	/// <summary>Performs asymmetric encryption and decryption using the implementation of the <see cref="T:System.Security.Cryptography.RSA" /> algorithm provided by the cryptographic service provider (CSP). This class cannot be inherited.</summary>
	// Token: 0x020003C3 RID: 963
	[Token(Token = "0x20003C3")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public sealed class RSACryptoServiceProvider : RSA
	{
		/// <summary>Gets or sets a value indicating whether the key should be persisted in the computer's key store instead of the user profile store.</summary>
		/// <returns>
		///   <see langword="true" /> if the key should be persisted in the computer key store; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06001F95 RID: 8085 RVA: 0x00013B60 File Offset: 0x00011D60
		[Token(Token = "0x17000451")]
		public static bool UseMachineKeyStore
		{
			[Token(Token = "0x6001F95")]
			[Address(RVA = "0x9D0CF0", Offset = "0x9D00F0", VA = "0x109D0CF0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.RSACryptoServiceProvider" /> class using the default key.</summary>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The cryptographic service provider (CSP) cannot be acquired.</exception>
		// Token: 0x06001F96 RID: 8086 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F96")]
		[Address(RVA = "0x9D0B30", Offset = "0x9CFF30", VA = "0x109D0B30")]
		public RSACryptoServiceProvider()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.RSACryptoServiceProvider" /> class with the specified parameters.</summary>
		/// <param name="parameters">The parameters to be passed to the cryptographic service provider (CSP).</param>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The CSP cannot be acquired.</exception>
		// Token: 0x06001F97 RID: 8087 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F97")]
		[Address(RVA = "0x9D0A30", Offset = "0x9CFE30", VA = "0x109D0A30")]
		public RSACryptoServiceProvider(CspParameters parameters)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.RSACryptoServiceProvider" /> class with the specified key size.</summary>
		/// <param name="dwKeySize">The size of the key to use in bits.</param>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The cryptographic service provider (CSP) cannot be acquired.</exception>
		// Token: 0x06001F98 RID: 8088 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F98")]
		[Address(RVA = "0x9D0C60", Offset = "0x9D0060", VA = "0x109D0C60")]
		public RSACryptoServiceProvider(int dwKeySize)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.RSACryptoServiceProvider" /> class with the specified key size and parameters.</summary>
		/// <param name="dwKeySize">The size of the key to use in bits.</param>
		/// <param name="parameters">The parameters to be passed to the cryptographic service provider (CSP).</param>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The CSP cannot be acquired.  
		///  -or-  
		///  The key cannot be created.</exception>
		// Token: 0x06001F99 RID: 8089 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F99")]
		[Address(RVA = "0x9D0B60", Offset = "0x9CFF60", VA = "0x109D0B60")]
		public RSACryptoServiceProvider(int dwKeySize, CspParameters parameters)
		{
		}

		// Token: 0x06001F9A RID: 8090 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F9A")]
		[Address(RVA = "0x9D0470", Offset = "0x9CF870", VA = "0x109D0470")]
		private void Common(int dwKeySize, bool parameters)
		{
		}

		// Token: 0x06001F9B RID: 8091 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F9B")]
		[Address(RVA = "0x9D0760", Offset = "0x9CFB60", VA = "0x109D0760")]
		private void Common(CspParameters p)
		{
		}

		// Token: 0x06001F9C RID: 8092 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F9C")]
		[Address(RVA = "0x428810", Offset = "0x427C10", VA = "0x10428810", Slot = "1")]
		protected override void Finalize()
		{
		}

		/// <summary>Gets the size of the current key.</summary>
		/// <returns>The size of the key in bits.</returns>
		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06001F9D RID: 8093 RVA: 0x00013B78 File Offset: 0x00011D78
		[Token(Token = "0x17000452")]
		public override int KeySize
		{
			[Token(Token = "0x6001F9D")]
			[Address(RVA = "0x9D0C90", Offset = "0x9D0090", VA = "0x109D0C90", Slot = "6")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Security.Cryptography.RSACryptoServiceProvider" /> object contains only a public key.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Security.Cryptography.RSACryptoServiceProvider" /> object contains only a public key; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06001F9E RID: 8094 RVA: 0x00013B90 File Offset: 0x00011D90
		[Token(Token = "0x17000453")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public bool PublicOnly
		{
			[Token(Token = "0x6001F9E")]
			[Address(RVA = "0x9D0CC0", Offset = "0x9D00C0", VA = "0x109D0CC0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Exports the <see cref="T:System.Security.Cryptography.RSAParameters" />.</summary>
		/// <param name="includePrivateParameters">
		///   <see langword="true" /> to include private parameters; otherwise, <see langword="false" />.</param>
		/// <returns>The parameters for <see cref="T:System.Security.Cryptography.RSA" />.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The key cannot be exported.</exception>
		// Token: 0x06001F9F RID: 8095 RVA: 0x00013BA8 File Offset: 0x00011DA8
		[Token(Token = "0x6001F9F")]
		[Address(RVA = "0x9D0830", Offset = "0x9CFC30", VA = "0x109D0830", Slot = "10")]
		public override RSAParameters ExportParameters(bool includePrivateParameters)
		{
			return default(RSAParameters);
		}

		/// <summary>Imports the specified <see cref="T:System.Security.Cryptography.RSAParameters" />.</summary>
		/// <param name="parameters">The parameters for <see cref="T:System.Security.Cryptography.RSA" />.</param>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The cryptographic service provider (CSP) cannot be acquired.  
		///  -or-  
		///  The <paramref name="parameters" /> parameter has missing fields.</exception>
		// Token: 0x06001FA0 RID: 8096 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FA0")]
		[Address(RVA = "0x9C8B60", Offset = "0x9C7F60", VA = "0x109C8B60", Slot = "11")]
		public override void ImportParameters(RSAParameters parameters)
		{
		}

		// Token: 0x06001FA1 RID: 8097 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FA1")]
		[Address(RVA = "0x9C8A60", Offset = "0x9C7E60", VA = "0x109C8A60", Slot = "5")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x06001FA2 RID: 8098 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FA2")]
		[Address(RVA = "0x9D09B0", Offset = "0x9CFDB0", VA = "0x109D09B0")]
		private void OnKeyGenerated(object sender, EventArgs e)
		{
		}

		// Token: 0x0400120A RID: 4618
		[Token(Token = "0x400120A")]
		private static CspProviderFlags s_UseMachineKeyStore;

		// Token: 0x0400120B RID: 4619
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400120B")]
		private KeyPairPersistence store;

		// Token: 0x0400120C RID: 4620
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400120C")]
		private bool persistKey;

		// Token: 0x0400120D RID: 4621
		[FieldOffset(Offset = "0x15")]
		[Token(Token = "0x400120D")]
		private bool persisted;

		// Token: 0x0400120E RID: 4622
		[FieldOffset(Offset = "0x16")]
		[Token(Token = "0x400120E")]
		private bool privateKeyExportable;

		// Token: 0x0400120F RID: 4623
		[FieldOffset(Offset = "0x17")]
		[Token(Token = "0x400120F")]
		private bool m_disposed;

		// Token: 0x04001210 RID: 4624
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001210")]
		private RSAManaged rsa;
	}
}
