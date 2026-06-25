using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Accesses the cryptography configuration information.</summary>
	// Token: 0x020003D7 RID: 983
	[Token(Token = "0x20003D7")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class CryptoConfig
	{
		/// <summary>Encodes the specified object identifier (OID).</summary>
		/// <param name="str">The OID to encode.</param>
		/// <returns>A byte array containing the encoded OID.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="str" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicUnexpectedOperationException">An error occurred while encoding the OID.</exception>
		// Token: 0x06002028 RID: 8232 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002028")]
		[Address(RVA = "0x9C42E0", Offset = "0x9C36E0", VA = "0x109C42E0")]
		public static byte[] EncodeOID(string str)
		{
			return null;
		}

		// Token: 0x06002029 RID: 8233 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002029")]
		[Address(RVA = "0x9C4180", Offset = "0x9C3580", VA = "0x109C4180")]
		private static byte[] EncodeLongNumber(long x)
		{
			return null;
		}

		/// <summary>Indicates whether the runtime should enforce the policy to create only Federal Information Processing Standard (FIPS) certified algorithms.</summary>
		/// <returns>
		///   <see langword="true" /> to enforce the policy; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x0600202A RID: 8234 RVA: 0x00013ED8 File Offset: 0x000120D8
		[Token(Token = "0x17000462")]
		[Attribute(Name = "MonoLimitationAttribute", RVA = "0x23F10", Offset = "0x23310")]
		public static bool AllowOnlyFipsAlgorithms
		{
			[Token(Token = "0x600202A")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Creates a new instance of the specified cryptographic object.</summary>
		/// <param name="name">The simple name of the cryptographic object of which to create an instance.</param>
		/// <returns>A new instance of the specified cryptographic object.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Reflection.TargetInvocationException">The algorithm described by the <paramref name="name" /> parameter was used with Federal Information Processing Standards (FIPS) mode enabled, but is not FIPS compatible.</exception>
		// Token: 0x0600202B RID: 8235 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600202B")]
		[Address(RVA = "0x9C4160", Offset = "0x9C3560", VA = "0x109C4160")]
		public static object CreateFromName(string name)
		{
			return null;
		}

		/// <summary>Creates a new instance of the specified cryptographic object with the specified arguments.</summary>
		/// <param name="name">The simple name of the cryptographic object of which to create an instance.</param>
		/// <param name="args">The arguments used to create the specified cryptographic object.</param>
		/// <returns>A new instance of the specified cryptographic object.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Reflection.TargetInvocationException">The algorithm described by the <paramref name="name" /> parameter was used with Federal Information Processing Standards (FIPS) mode enabled, but is not FIPS compatible.</exception>
		// Token: 0x0600202C RID: 8236 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600202C")]
		[Address(RVA = "0x9C2B40", Offset = "0x9C1F40", VA = "0x109C2B40")]
		public static object CreateFromName(string name, params object[] args)
		{
			return null;
		}

		// Token: 0x0600202D RID: 8237 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600202D")]
		[Address(RVA = "0x9C4710", Offset = "0x9C3B10", VA = "0x109C4710")]
		internal static string MapNameToOID(string name, object arg)
		{
			return null;
		}

		/// <summary>Gets the object identifier (OID) of the algorithm corresponding to the specified simple name.</summary>
		/// <param name="name">The simple name of the algorithm for which to get the OID.</param>
		/// <returns>The OID of the specified algorithm.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> parameter is <see langword="null" />.</exception>
		// Token: 0x0600202E RID: 8238 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600202E")]
		[Address(RVA = "0x9C4730", Offset = "0x9C3B30", VA = "0x109C4730")]
		public static string MapNameToOID(string name)
		{
			return null;
		}
	}
}
