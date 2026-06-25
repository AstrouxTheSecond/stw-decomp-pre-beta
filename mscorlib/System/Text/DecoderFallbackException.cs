using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Text
{
	/// <summary>The exception that is thrown when a decoder fallback operation fails. This class cannot be inherited.</summary>
	// Token: 0x020001BA RID: 442
	[Token(Token = "0x20001BA")]
	[Serializable]
	public sealed class DecoderFallbackException : ArgumentException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Text.DecoderFallbackException" /> class.</summary>
		// Token: 0x06001010 RID: 4112 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001010")]
		[Address(RVA = "0xA34C20", Offset = "0xA34020", VA = "0x10A34C20")]
		public DecoderFallbackException()
		{
		}

		// Token: 0x06001011 RID: 4113 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001011")]
		[Address(RVA = "0x7A3D20", Offset = "0x7A3120", VA = "0x107A3D20")]
		internal DecoderFallbackException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.DecoderFallbackException" /> class. Parameters specify the error message, the array of bytes being decoded, and the index of the byte that cannot be decoded.</summary>
		/// <param name="message">An error message.</param>
		/// <param name="bytesUnknown">The input byte array.</param>
		/// <param name="index">The index position in <paramref name="bytesUnknown" /> of the byte that cannot be decoded.</param>
		// Token: 0x06001012 RID: 4114 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001012")]
		[Address(RVA = "0xA34C70", Offset = "0xA34070", VA = "0x10A34C70")]
		public DecoderFallbackException(string message, byte[] bytesUnknown, int index)
		{
		}

		// Token: 0x040008BA RID: 2234
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40008BA")]
		private byte[] bytesUnknown;

		// Token: 0x040008BB RID: 2235
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40008BB")]
		private int index;
	}
}
