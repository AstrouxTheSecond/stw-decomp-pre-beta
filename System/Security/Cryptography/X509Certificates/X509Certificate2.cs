using System;
using System.Runtime.Serialization;
using System.Text;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Represents an X.509 certificate.</summary>
	// Token: 0x02000143 RID: 323
	[Token(Token = "0x2000143")]
	[Serializable]
	public class X509Certificate2 : X509Certificate
	{
		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700010D")]
		internal X509Certificate2Impl Impl
		{
			[Token(Token = "0x60006CF")]
			[Address(RVA = "0x55C8F0", Offset = "0x55BCF0", VA = "0x1055C8F0")]
			get
			{
				return null;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2" /> class.</summary>
		// Token: 0x060006D0 RID: 1744 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006D0")]
		[Address(RVA = "0x55C840", Offset = "0x55BC40", VA = "0x1055C840")]
		public X509Certificate2()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2" /> class using a certificate file name and a password used to access the certificate.</summary>
		/// <param name="fileName">The name of a certificate file.</param>
		/// <param name="password">The password required to access the X.509 certificate data.</param>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">An error with the certificate occurs. For example:  
		///
		/// The certificate file does not exist.  
		///
		/// The certificate is invalid.  
		///
		/// The certificate's password is incorrect.</exception>
		// Token: 0x060006D1 RID: 1745 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006D1")]
		[Address(RVA = "0x55C890", Offset = "0x55BC90", VA = "0x1055C890")]
		public X509Certificate2(string fileName, string password)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2" /> class using the specified serialization and stream context information.</summary>
		/// <param name="info">The serialization information required to deserialize the new <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2" />.</param>
		/// <param name="context">Contextual information about the source of the stream to be deserialized.</param>
		// Token: 0x060006D2 RID: 1746 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006D2")]
		[Address(RVA = "0x55C7F0", Offset = "0x55BBF0", VA = "0x1055C7F0")]
		protected X509Certificate2(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets the date in local time after which a certificate is no longer valid.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> object that represents the expiration date for the certificate.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The certificate is unreadable.</exception>
		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x00004800 File Offset: 0x00002A00
		[Token(Token = "0x1700010E")]
		public DateTime NotAfter
		{
			[Token(Token = "0x60006D3")]
			[Address(RVA = "0x55C980", Offset = "0x55BD80", VA = "0x1055C980")]
			get
			{
				return default(DateTime);
			}
		}

		/// <summary>Gets the date in local time on which a certificate becomes valid.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> object that represents the effective date of the certificate.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The certificate is unreadable.</exception>
		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060006D4 RID: 1748 RVA: 0x00004818 File Offset: 0x00002A18
		[Token(Token = "0x1700010F")]
		public DateTime NotBefore
		{
			[Token(Token = "0x60006D4")]
			[Address(RVA = "0x55C9D0", Offset = "0x55BDD0", VA = "0x1055C9D0")]
			get
			{
				return default(DateTime);
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Security.Cryptography.AsymmetricAlgorithm" /> object that represents the private key associated with a certificate.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.AsymmetricAlgorithm" /> object, which is either an RSA or DSA cryptographic service provider.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The key value is not an RSA or DSA key, or the key is unreadable.</exception>
		/// <exception cref="T:System.ArgumentNullException">The value being set for this property is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The key algorithm for this private key is not supported.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicUnexpectedOperationException">The X.509 keys do not match.</exception>
		/// <exception cref="T:System.ArgumentException">The cryptographic service provider key is <see langword="null" />.</exception>
		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000110")]
		public AsymmetricAlgorithm PrivateKey
		{
			[Token(Token = "0x60006D5")]
			[Address(RVA = "0x55CA20", Offset = "0x55BE20", VA = "0x1055CA20")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a <see cref="P:System.Security.Cryptography.X509Certificates.X509Certificate2.PublicKey" /> object associated with a certificate.</summary>
		/// <returns>A <see cref="P:System.Security.Cryptography.X509Certificates.X509Certificate2.PublicKey" /> object.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The key value is not an RSA or DSA key, or the key is unreadable.</exception>
		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060006D6 RID: 1750 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000111")]
		public PublicKey PublicKey
		{
			[Token(Token = "0x60006D6")]
			[Address(RVA = "0x55CA60", Offset = "0x55BE60", VA = "0x1055CA60")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the serial number of a certificate as a big-endian hexadecimal string.</summary>
		/// <returns>The serial number of the certificate as a big-endian hexadecimal string.</returns>
		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000112")]
		public string SerialNumber
		{
			[Token(Token = "0x60006D7")]
			[Address(RVA = "0x451A00", Offset = "0x450E00", VA = "0x10451A00")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the algorithm used to create the signature of a certificate.</summary>
		/// <returns>The object identifier of the signature algorithm.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The certificate is unreadable.</exception>
		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000113")]
		public Oid SignatureAlgorithm
		{
			[Token(Token = "0x60006D8")]
			[Address(RVA = "0x55CAA0", Offset = "0x55BEA0", VA = "0x1055CAA0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the thumbprint of a certificate.</summary>
		/// <returns>The thumbprint of the certificate.</returns>
		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000114")]
		public string Thumbprint
		{
			[Token(Token = "0x60006D9")]
			[Address(RVA = "0x357860", Offset = "0x356C60", VA = "0x10357860")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the X.509 format version of a certificate.</summary>
		/// <returns>The certificate format.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The certificate is unreadable.</exception>
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x00004830 File Offset: 0x00002A30
		[Token(Token = "0x17000115")]
		public int Version
		{
			[Token(Token = "0x60006DA")]
			[Address(RVA = "0x55CAE0", Offset = "0x55BEE0", VA = "0x1055CAE0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Populates an <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2" /> object using data from a byte array, a password, and flags for determining how to import the private key.</summary>
		/// <param name="rawData">A byte array containing data from an X.509 certificate.</param>
		/// <param name="password">The password required to access the X.509 certificate data.</param>
		/// <param name="keyStorageFlags">A bitwise combination of the enumeration values that control where and how to import the certificate.</param>
		// Token: 0x060006DB RID: 1755 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006DB")]
		[Address(RVA = "0x55C1E0", Offset = "0x55B5E0", VA = "0x1055C1E0", Slot = "14")]
		[MonoTODO]
		public override void Import(byte[] rawData, string password, X509KeyStorageFlags keyStorageFlags)
		{
		}

		/// <summary>Populates an <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2" /> object with information from a certificate file, a password, and a <see cref="T:System.Security.Cryptography.X509Certificates.X509KeyStorageFlags" /> value.</summary>
		/// <param name="fileName">The name of a certificate file.</param>
		/// <param name="password">The password required to access the X.509 certificate data.</param>
		/// <param name="keyStorageFlags">A bitwise combination of the enumeration values that control where and how to import the certificate.</param>
		// Token: 0x060006DC RID: 1756 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006DC")]
		[Address(RVA = "0x55C210", Offset = "0x55B610", VA = "0x1055C210", Slot = "15")]
		[MonoTODO]
		public override void Import(string fileName, string password, X509KeyStorageFlags keyStorageFlags)
		{
		}

		/// <summary>Resets the state of an <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2" /> object.</summary>
		// Token: 0x060006DD RID: 1757 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006DD")]
		[Address(RVA = "0x55C240", Offset = "0x55B640", VA = "0x1055C240", Slot = "17")]
		public override void Reset()
		{
		}

		/// <summary>Displays an X.509 certificate in text format.</summary>
		/// <returns>The certificate information.</returns>
		// Token: 0x060006DE RID: 1758 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006DE")]
		[Address(RVA = "0x55C750", Offset = "0x55BB50", VA = "0x1055C750", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Displays an X.509 certificate in text format.</summary>
		/// <param name="verbose">
		///   <see langword="true" /> to display the public key, private key, extensions, and so forth; <see langword="false" /> to display information that is similar to the <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2" /> class, including thumbprint, serial number, subject and issuer names, and so on.</param>
		/// <returns>The certificate information.</returns>
		// Token: 0x060006DF RID: 1759 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006DF")]
		[Address(RVA = "0x55C290", Offset = "0x55B690", VA = "0x1055C290", Slot = "13")]
		public override string ToString(bool verbose)
		{
			return null;
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006E0")]
		[Address(RVA = "0x55C140", Offset = "0x55B540", VA = "0x1055C140")]
		private static void AppendBuffer(StringBuilder sb, byte[] buffer)
		{
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60006E1")]
		[Address(RVA = "0x55C7A0", Offset = "0x55BBA0", VA = "0x1055C7A0")]
		static X509Certificate2()
		{
		}

		// Token: 0x04000495 RID: 1173
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000495")]
		private string friendlyName;

		// Token: 0x04000496 RID: 1174
		[Token(Token = "0x4000496")]
		private static byte[] signedData;
	}
}
