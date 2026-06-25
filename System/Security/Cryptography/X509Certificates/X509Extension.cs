using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Represents an X509 extension.</summary>
	// Token: 0x02000152 RID: 338
	[Token(Token = "0x2000152")]
	public class X509Extension : AsnEncodedData
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509Extension" /> class.</summary>
		// Token: 0x0600073B RID: 1851 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600073B")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		protected X509Extension()
		{
		}

		/// <summary>Gets a Boolean value indicating whether the extension is critical.</summary>
		/// <returns>
		///   <see langword="true" /> if the extension is critical; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600073C RID: 1852 RVA: 0x00004998 File Offset: 0x00002B98
		// (set) Token: 0x0600073D RID: 1853 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700012F")]
		public bool Critical
		{
			[Token(Token = "0x600073C")]
			[Address(RVA = "0x1C96A0", Offset = "0x1C8AA0", VA = "0x101C96A0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600073D")]
			[Address(RVA = "0x2B08A0", Offset = "0x2AFCA0", VA = "0x102B08A0")]
			set
			{
			}
		}

		/// <summary>Copies the extension properties of the specified <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object.</summary>
		/// <param name="asnEncodedData">The <see cref="T:System.Security.Cryptography.AsnEncodedData" /> to be copied.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asnEncodedData" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="asnEncodedData" /> does not have a valid X.509 extension.</exception>
		// Token: 0x0600073E RID: 1854 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600073E")]
		[Address(RVA = "0x94D7F0", Offset = "0x94CBF0", VA = "0x1094D7F0", Slot = "4")]
		public override void CopyFrom(AsnEncodedData asnEncodedData)
		{
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600073F")]
		[Address(RVA = "0x94D8C0", Offset = "0x94CCC0", VA = "0x1094D8C0")]
		internal string FormatUnkownData(byte[] data)
		{
			return null;
		}

		// Token: 0x040004BA RID: 1210
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004BA")]
		private bool _critical;
	}
}
