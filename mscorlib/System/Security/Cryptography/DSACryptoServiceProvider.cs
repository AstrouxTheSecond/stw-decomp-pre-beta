using System;
using Cpp2IlInjected;
using Mono.Security.Cryptography;

namespace System.Security.Cryptography
{
	/// <summary>Defines a wrapper object to access the cryptographic service provider (CSP) implementation of the <see cref="T:System.Security.Cryptography.DSA" /> algorithm. This class cannot be inherited.</summary>
	// Token: 0x020003D9 RID: 985
	[Token(Token = "0x20003D9")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public sealed class DSACryptoServiceProvider : DSA
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.DSACryptoServiceProvider" /> class.</summary>
		// Token: 0x06002038 RID: 8248 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002038")]
		[Address(RVA = "0x9C8C50", Offset = "0x9C8050", VA = "0x109C8C50")]
		public DSACryptoServiceProvider()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.DSACryptoServiceProvider" /> class with the specified key size.</summary>
		/// <param name="dwKeySize">The size of the key for the asymmetric algorithm in bits.</param>
		// Token: 0x06002039 RID: 8249 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002039")]
		[Address(RVA = "0x9C8C20", Offset = "0x9C8020", VA = "0x109C8C20")]
		public DSACryptoServiceProvider(int dwKeySize)
		{
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600203A")]
		[Address(RVA = "0x9C88C0", Offset = "0x9C7CC0", VA = "0x109C88C0")]
		private void Common(int dwKeySize, bool parameters)
		{
		}

		// Token: 0x0600203B RID: 8251 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600203B")]
		[Address(RVA = "0x428810", Offset = "0x427C10", VA = "0x10428810", Slot = "1")]
		protected override void Finalize()
		{
		}

		/// <summary>Gets the size of the key used by the asymmetric algorithm in bits.</summary>
		/// <returns>The size of the key used by the asymmetric algorithm.</returns>
		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x0600203C RID: 8252 RVA: 0x00013F08 File Offset: 0x00012108
		[Token(Token = "0x17000463")]
		public override int KeySize
		{
			[Token(Token = "0x600203C")]
			[Address(RVA = "0x3646B0", Offset = "0x363AB0", VA = "0x103646B0", Slot = "6")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Security.Cryptography.DSACryptoServiceProvider" /> object contains only a public key.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Security.Cryptography.DSACryptoServiceProvider" /> object contains only a public key; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x0600203D RID: 8253 RVA: 0x00013F20 File Offset: 0x00012120
		[Token(Token = "0x17000464")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public bool PublicOnly
		{
			[Token(Token = "0x600203D")]
			[Address(RVA = "0x9C8C80", Offset = "0x9C8080", VA = "0x109C8C80")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Exports the <see cref="T:System.Security.Cryptography.DSAParameters" />.</summary>
		/// <param name="includePrivateParameters">
		///   <see langword="true" /> to include private parameters; otherwise, <see langword="false" />.</param>
		/// <returns>The parameters for <see cref="T:System.Security.Cryptography.DSA" />.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The key cannot be exported.</exception>
		// Token: 0x0600203E RID: 8254 RVA: 0x00013F38 File Offset: 0x00012138
		[Token(Token = "0x600203E")]
		[Address(RVA = "0x9C8AB0", Offset = "0x9C7EB0", VA = "0x109C8AB0", Slot = "10")]
		public override DSAParameters ExportParameters(bool includePrivateParameters)
		{
			return default(DSAParameters);
		}

		/// <summary>Imports the specified <see cref="T:System.Security.Cryptography.DSAParameters" />.</summary>
		/// <param name="parameters">The parameters for <see cref="T:System.Security.Cryptography.DSA" />.</param>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The cryptographic service provider (CSP) cannot be acquired.  
		///  -or-  
		///  The <paramref name="parameters" /> parameter has missing fields.</exception>
		// Token: 0x0600203F RID: 8255 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600203F")]
		[Address(RVA = "0x9C8B60", Offset = "0x9C7F60", VA = "0x109C8B60", Slot = "11")]
		public override void ImportParameters(DSAParameters parameters)
		{
		}

		// Token: 0x06002040 RID: 8256 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002040")]
		[Address(RVA = "0x9C8A60", Offset = "0x9C7E60", VA = "0x109C8A60", Slot = "5")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x06002041 RID: 8257 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002041")]
		[Address(RVA = "0x9C8BA0", Offset = "0x9C7FA0", VA = "0x109C8BA0")]
		private void OnKeyGenerated(object sender, EventArgs e)
		{
		}

		// Token: 0x04001242 RID: 4674
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001242")]
		private KeyPairPersistence store;

		// Token: 0x04001243 RID: 4675
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001243")]
		private bool persistKey;

		// Token: 0x04001244 RID: 4676
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001244")]
		private bool persisted;

		// Token: 0x04001245 RID: 4677
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001245")]
		private bool privateKeyExportable;

		// Token: 0x04001246 RID: 4678
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001246")]
		private bool m_disposed;

		// Token: 0x04001247 RID: 4679
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001247")]
		private DSAManaged dsa;

		// Token: 0x04001248 RID: 4680
		[Token(Token = "0x4001248")]
		private static bool useMachineKeyStore;
	}
}
