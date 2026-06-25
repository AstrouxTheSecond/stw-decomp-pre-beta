using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Implements a cryptographic Random Number Generator (RNG) using the implementation provided by the cryptographic service provider (CSP). This class cannot be inherited.</summary>
	// Token: 0x020003DC RID: 988
	[Token(Token = "0x20003DC")]
	public sealed class RNGCryptoServiceProvider : RandomNumberGenerator
	{
		// Token: 0x0600204F RID: 8271 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600204F")]
		[Address(RVA = "0x9D03B0", Offset = "0x9CF7B0", VA = "0x109D03B0")]
		static RNGCryptoServiceProvider()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.RNGCryptoServiceProvider" /> class.</summary>
		// Token: 0x06002050 RID: 8272 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002050")]
		[Address(RVA = "0x9D0400", Offset = "0x9CF800", VA = "0x109D0400")]
		public RNGCryptoServiceProvider()
		{
		}

		// Token: 0x06002051 RID: 8273 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002051")]
		[Address(RVA = "0x9D0010", Offset = "0x9CF410", VA = "0x109D0010")]
		private void Check()
		{
		}

		// Token: 0x06002052 RID: 8274 RVA: 0x00013F50 File Offset: 0x00012150
		[Token(Token = "0x6002052")]
		[Address(RVA = "0x9D03A0", Offset = "0x9CF7A0", VA = "0x109D03A0")]
		private static bool RngOpen()
		{
			return default(bool);
		}

		// Token: 0x06002053 RID: 8275 RVA: 0x00013F68 File Offset: 0x00012168
		[Token(Token = "0x6002053")]
		[Address(RVA = "0x9D0390", Offset = "0x9CF790", VA = "0x109D0390")]
		private static IntPtr RngInitialize(byte[] seed)
		{
			return 0;
		}

		// Token: 0x06002054 RID: 8276 RVA: 0x00013F80 File Offset: 0x00012180
		[Token(Token = "0x6002054")]
		[Address(RVA = "0x9D0370", Offset = "0x9CF770", VA = "0x109D0370")]
		private static IntPtr RngGetBytes(IntPtr handle, byte[] data)
		{
			return 0;
		}

		// Token: 0x06002055 RID: 8277 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002055")]
		[Address(RVA = "0x9D0360", Offset = "0x9CF760", VA = "0x109D0360")]
		private static void RngClose(IntPtr handle)
		{
		}

		/// <summary>Fills an array of bytes with a cryptographically strong sequence of random values.</summary>
		/// <param name="data">The array to fill with a cryptographically strong sequence of random values.</param>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The cryptographic service provider (CSP) cannot be acquired.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="data" /> is <see langword="null" />.</exception>
		// Token: 0x06002056 RID: 8278 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002056")]
		[Address(RVA = "0x9D01A0", Offset = "0x9CF5A0", VA = "0x109D01A0", Slot = "6")]
		public override void GetBytes(byte[] data)
		{
		}

		// Token: 0x06002057 RID: 8279 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002057")]
		[Address(RVA = "0x9D00A0", Offset = "0x9CF4A0", VA = "0x109D00A0", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x06002058 RID: 8280 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002058")]
		[Address(RVA = "0x9D0090", Offset = "0x9CF490", VA = "0x109D0090", Slot = "5")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x04001256 RID: 4694
		[Token(Token = "0x4001256")]
		private static object _lock;

		// Token: 0x04001257 RID: 4695
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001257")]
		private IntPtr _handle;
	}
}
