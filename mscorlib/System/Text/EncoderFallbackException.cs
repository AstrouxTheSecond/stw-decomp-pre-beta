using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Text
{
	/// <summary>The exception that is thrown when an encoder fallback operation fails. This class cannot be inherited.</summary>
	// Token: 0x020001C5 RID: 453
	[Token(Token = "0x20001C5")]
	[Serializable]
	public sealed class EncoderFallbackException : ArgumentException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Text.EncoderFallbackException" /> class.</summary>
		// Token: 0x06001065 RID: 4197 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001065")]
		[Address(RVA = "0xA36F80", Offset = "0xA36380", VA = "0x10A36F80")]
		public EncoderFallbackException()
		{
		}

		// Token: 0x06001066 RID: 4198 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001066")]
		[Address(RVA = "0x7A3D20", Offset = "0x7A3120", VA = "0x107A3D20")]
		internal EncoderFallbackException(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001067")]
		[Address(RVA = "0xA36FD0", Offset = "0xA363D0", VA = "0x10A36FD0")]
		internal EncoderFallbackException(string message, char charUnknown, int index)
		{
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001068")]
		[Address(RVA = "0xA36D80", Offset = "0xA36180", VA = "0x10A36D80")]
		internal EncoderFallbackException(string message, char charUnknownHigh, char charUnknownLow, int index)
		{
		}

		// Token: 0x040008D3 RID: 2259
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40008D3")]
		private char charUnknown;

		// Token: 0x040008D4 RID: 2260
		[FieldOffset(Offset = "0x4A")]
		[Token(Token = "0x40008D4")]
		private char charUnknownHigh;

		// Token: 0x040008D5 RID: 2261
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40008D5")]
		private char charUnknownLow;

		// Token: 0x040008D6 RID: 2262
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40008D6")]
		private int index;
	}
}
