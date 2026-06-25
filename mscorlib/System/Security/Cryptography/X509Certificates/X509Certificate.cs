using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Provides methods that help you use X.509 v.3 certificates.</summary>
	// Token: 0x020003E5 RID: 997
	[Token(Token = "0x20003E5")]
	[MonoTODO]
	[Attribute(Name = "MonoTODOAttribute", RVA = "0x243C0", Offset = "0x237C0")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x243C0", Offset = "0x237C0")]
	[Serializable]
	public class X509Certificate : IDeserializationCallback, ISerializable, IDisposable
	{
		// Token: 0x0600206E RID: 8302 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600206E")]
		[Address(RVA = "0xAC1150", Offset = "0xAC0550", VA = "0x10AC1150")]
		internal X509Certificate(byte[] data, bool dates)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> class defined from a sequence of bytes representing an X.509v3 certificate.</summary>
		/// <param name="data">A byte array containing data from an X.509 certificate.</param>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">An error with the certificate occurs. For example:  
		///
		/// The certificate file does not exist.  
		///
		/// The certificate is invalid.  
		///
		/// The certificate's password is incorrect.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="rawData" /> parameter is <see langword="null" />.  
		///  -or-  
		///  The length of the <paramref name="rawData" /> parameter is 0.</exception>
		// Token: 0x0600206F RID: 8303 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600206F")]
		[Address(RVA = "0xAC0E30", Offset = "0xAC0230", VA = "0x10AC0E30")]
		public X509Certificate(byte[] data)
		{
		}

		// Token: 0x06002070 RID: 8304 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002070")]
		[Address(RVA = "0xAC1000", Offset = "0xAC0400", VA = "0x10AC1000")]
		internal X509Certificate(X509CertificateImpl impl)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> class using another <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> class.</summary>
		/// <param name="cert">A <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> class from which to initialize this class.</param>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">An error with the certificate occurs. For example:  
		///
		/// The certificate file does not exist.  
		///
		/// The certificate is invalid.  
		///
		/// The certificate's password is incorrect.</exception>
		/// <exception cref="T:System.ArgumentNullException">The value of the <paramref name="cert" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06002071 RID: 8305 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002071")]
		[Address(RVA = "0xAC0E70", Offset = "0xAC0270", VA = "0x10AC0E70")]
		public X509Certificate(X509Certificate cert)
		{
		}

		// Token: 0x06002072 RID: 8306 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002072")]
		[Address(RVA = "0xAC0C10", Offset = "0xAC0010", VA = "0x10AC0C10")]
		internal void ImportHandle(X509CertificateImpl impl)
		{
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06002073 RID: 8307 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000465")]
		internal X509CertificateImpl Impl
		{
			[Token(Token = "0x6002073")]
			[Address(RVA = "0xAC1190", Offset = "0xAC0590", VA = "0x10AC1190")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06002074 RID: 8308 RVA: 0x00013F98 File Offset: 0x00012198
		[Token(Token = "0x17000466")]
		internal bool IsValid
		{
			[Token(Token = "0x6002074")]
			[Address(RVA = "0xAC1200", Offset = "0xAC0600", VA = "0x10AC1200")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Compares two <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> objects for equality.</summary>
		/// <param name="other">An <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> object to compare to the current object.</param>
		/// <returns>
		///   <see langword="true" /> if the current <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> object is equal to the object specified by the <paramref name="other" /> parameter; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002075 RID: 8309 RVA: 0x00013FB0 File Offset: 0x000121B0
		[Token(Token = "0x6002075")]
		[Address(RVA = "0xAC08E0", Offset = "0xABFCE0", VA = "0x10AC08E0", Slot = "7")]
		public virtual bool Equals(X509Certificate other)
		{
			return default(bool);
		}

		/// <summary>Returns the hash value for the X.509v3 certificate as an array of bytes.</summary>
		/// <returns>The hash value for the X.509 certificate.</returns>
		// Token: 0x06002076 RID: 8310 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002076")]
		[Address(RVA = "0xAC09E0", Offset = "0xABFDE0", VA = "0x10AC09E0", Slot = "8")]
		public virtual byte[] GetCertHash()
		{
			return null;
		}

		/// <summary>Returns the SHA1 hash value for the X.509v3 certificate as a hexadecimal string.</summary>
		/// <returns>The hexadecimal string representation of the X.509 certificate hash value.</returns>
		// Token: 0x06002077 RID: 8311 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002077")]
		[Address(RVA = "0xAC09B0", Offset = "0xABFDB0", VA = "0x10AC09B0", Slot = "9")]
		public virtual string GetCertHashString()
		{
			return null;
		}

		/// <summary>Returns the hash code for the X.509v3 certificate as an integer.</summary>
		/// <returns>The hash code for the X.509 certificate as an integer.</returns>
		// Token: 0x06002078 RID: 8312 RVA: 0x00013FC8 File Offset: 0x000121C8
		[Token(Token = "0x6002078")]
		[Address(RVA = "0xAC0A60", Offset = "0xABFE60", VA = "0x10AC0A60", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Returns the raw data for the entire X.509v3 certificate as an array of bytes.</summary>
		/// <returns>A byte array containing the X.509 certificate data.</returns>
		// Token: 0x06002079 RID: 8313 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002079")]
		[Address(RVA = "0xAC0AB0", Offset = "0xABFEB0", VA = "0x10AC0AB0", Slot = "10")]
		public virtual byte[] GetRawCertData()
		{
			return null;
		}

		/// <summary>Returns the serial number of the X.509v3 certificate as an array of bytes in little-endian order.</summary>
		/// <returns>The serial number of the X.509 certificate as an array of bytes in little-endian order.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The certificate context is invalid.</exception>
		// Token: 0x0600207A RID: 8314 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600207A")]
		[Address(RVA = "0xAC0B90", Offset = "0xABFF90", VA = "0x10AC0B90", Slot = "11")]
		public virtual byte[] GetSerialNumber()
		{
			return null;
		}

		/// <summary>Returns the serial number of the X.509v3 certificate as a little-endian hexadecimal string .</summary>
		/// <returns>The serial number of the X.509 certificate as a little-endian hexadecimal string.</returns>
		// Token: 0x0600207B RID: 8315 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600207B")]
		[Address(RVA = "0xAC0B30", Offset = "0xABFF30", VA = "0x10AC0B30", Slot = "12")]
		public virtual string GetSerialNumberString()
		{
			return null;
		}

		/// <summary>Returns a string representation of the current <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> object.</summary>
		/// <returns>A string representation of the current <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> object.</returns>
		// Token: 0x0600207C RID: 8316 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600207C")]
		[Address(RVA = "0xAC0DC0", Offset = "0xAC01C0", VA = "0x10AC0DC0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Returns a string representation of the current <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> object, with extra information, if specified.</summary>
		/// <param name="fVerbose">
		///   <see langword="true" /> to produce the verbose form of the string representation; otherwise, <see langword="false" />.</param>
		/// <returns>A string representation of the current <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> object.</returns>
		// Token: 0x0600207D RID: 8317 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600207D")]
		[Address(RVA = "0xAC0DD0", Offset = "0xAC01D0", VA = "0x10AC0DD0", Slot = "13")]
		public virtual string ToString(bool fVerbose)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> class.</summary>
		// Token: 0x0600207E RID: 8318 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600207E")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public X509Certificate()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> class using a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object and a <see cref="T:System.Runtime.Serialization.StreamingContext" /> structure.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that describes serialization information.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> structure that describes how serialization should be performed.</param>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">An error with the certificate occurs. For example:  
		///
		/// The certificate file does not exist.  
		///
		/// The certificate is invalid.  
		///
		/// The certificate's password is incorrect.</exception>
		// Token: 0x0600207F RID: 8319 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600207F")]
		[Address(RVA = "0xAC1080", Offset = "0xAC0480", VA = "0x10AC1080")]
		public X509Certificate(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets the name of the certificate authority that issued the X.509v3 certificate.</summary>
		/// <returns>The name of the certificate authority that issued the X.509v3 certificate.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The certificate handle is invalid.</exception>
		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06002080 RID: 8320 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000467")]
		public string Issuer
		{
			[Token(Token = "0x6002080")]
			[Address(RVA = "0xAC1230", Offset = "0xAC0630", VA = "0x10AC1230")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the subject distinguished name from the certificate.</summary>
		/// <returns>The subject distinguished name from the certificate.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The certificate handle is invalid.</exception>
		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06002081 RID: 8321 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000468")]
		public string Subject
		{
			[Token(Token = "0x6002081")]
			[Address(RVA = "0xAC12C0", Offset = "0xAC06C0", VA = "0x10AC12C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Compares two <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> objects for equality.</summary>
		/// <param name="obj">An <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> object to compare to the current object.</param>
		/// <returns>
		///   <see langword="true" /> if the current <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> object is equal to the object specified by the <paramref name="other" /> parameter; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002082 RID: 8322 RVA: 0x00013FE0 File Offset: 0x000121E0
		[Token(Token = "0x6002082")]
		[Address(RVA = "0xAC0870", Offset = "0xABFC70", VA = "0x10AC0870", Slot = "0")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Populates the <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> object using data from a byte array, a password, and flags for determining how the private key is imported.</summary>
		/// <param name="rawData">A byte array containing data from an X.509 certificate.</param>
		/// <param name="password">The password required to access the X.509 certificate data.</param>
		/// <param name="keyStorageFlags">A bitwise combination of the enumeration values that control where and how to import the certificate.</param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="rawData" /> parameter is <see langword="null" />.  
		///  -or-  
		///  The length of the <paramref name="rawData" /> parameter is 0.</exception>
		// Token: 0x06002083 RID: 8323 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002083")]
		[Address(RVA = "0xAC0C40", Offset = "0xAC0040", VA = "0x10AC0C40", Slot = "14")]
		[MonoTODO]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x244B0", Offset = "0x238B0")]
		[Attribute(Name = "MonoTODOAttribute", RVA = "0x244B0", Offset = "0x238B0")]
		public virtual void Import(byte[] rawData, string password, X509KeyStorageFlags keyStorageFlags)
		{
		}

		/// <summary>Populates the <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> object with information from a certificate file, a password, and a <see cref="T:System.Security.Cryptography.X509Certificates.X509KeyStorageFlags" /> value.</summary>
		/// <param name="fileName">The name of a certificate file represented as a string.</param>
		/// <param name="password">The password required to access the X.509 certificate data.</param>
		/// <param name="keyStorageFlags">A bitwise combination of the enumeration values that control where and how to import the certificate.</param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="fileName" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06002084 RID: 8324 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002084")]
		[Address(RVA = "0x55C210", Offset = "0x55B610", VA = "0x1055C210", Slot = "15")]
		[MonoTODO]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x244B0", Offset = "0x238B0")]
		[Attribute(Name = "MonoTODOAttribute", RVA = "0x244B0", Offset = "0x238B0")]
		public virtual void Import(string fileName, string password, X509KeyStorageFlags keyStorageFlags)
		{
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface and is called back by the deserialization event when deserialization is complete.</summary>
		/// <param name="sender">The source of the deserialization event.</param>
		// Token: 0x06002085 RID: 8325 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002085")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "4")]
		void IDeserializationCallback.OnDeserialization(object sender)
		{
		}

		/// <summary>Gets serialization information with all the data needed to recreate an instance of the current <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> object.</summary>
		/// <param name="info">The object to populate with serialization information.</param>
		/// <param name="context">The destination context of the serialization.</param>
		// Token: 0x06002086 RID: 8326 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002086")]
		[Address(RVA = "0xAC0D10", Offset = "0xAC0110", VA = "0x10AC0D10", Slot = "5")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Releases all resources used by the current <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> object.</summary>
		// Token: 0x06002087 RID: 8327 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002087")]
		[Address(RVA = "0x6097C0", Offset = "0x608BC0", VA = "0x106097C0", Slot = "6")]
		public void Dispose()
		{
		}

		/// <summary>Releases all of the unmanaged resources used by this <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06002088 RID: 8328 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002088")]
		[Address(RVA = "0xAC0840", Offset = "0xABFC40", VA = "0x10AC0840", Slot = "16")]
		protected virtual void Dispose(bool disposing)
		{
		}

		/// <summary>Resets the state of the <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2" /> object.</summary>
		// Token: 0x06002089 RID: 8329 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002089")]
		[Address(RVA = "0xAC0C80", Offset = "0xAC0080", VA = "0x10AC0C80", Slot = "17")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public virtual void Reset()
		{
		}

		// Token: 0x04001279 RID: 4729
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001279")]
		private X509CertificateImpl impl;

		// Token: 0x0400127A RID: 4730
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400127A")]
		private bool hideDates;

		// Token: 0x0400127B RID: 4731
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400127B")]
		private string issuer_name;

		// Token: 0x0400127C RID: 4732
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400127C")]
		private string subject_name;
	}
}
