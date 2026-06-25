using System;
using Cpp2IlInjected;

namespace System.Text
{
	/// <summary>Provides a buffer that allows a fallback handler to return an alternate string to a decoder when it cannot decode an input byte sequence.</summary>
	// Token: 0x020001BC RID: 444
	[Token(Token = "0x20001BC")]
	public abstract class DecoderFallbackBuffer
	{
		/// <summary>When overridden in a derived class, prepares the fallback buffer to handle the specified input byte sequence.</summary>
		/// <param name="bytesUnknown">An input array of bytes.</param>
		/// <param name="index">The index position of a byte in <paramref name="bytesUnknown" />.</param>
		/// <returns>
		///   <see langword="true" /> if the fallback buffer can process <paramref name="bytesUnknown" />; <see langword="false" /> if the fallback buffer ignores <paramref name="bytesUnknown" />.</returns>
		// Token: 0x06001019 RID: 4121
		[Token(Token = "0x6001019")]
		[Address(Slot = "4")]
		public abstract bool Fallback(byte[] bytesUnknown, int index);

		/// <summary>When overridden in a derived class, retrieves the next character in the fallback buffer.</summary>
		/// <returns>The next character in the fallback buffer.</returns>
		// Token: 0x0600101A RID: 4122
		[Token(Token = "0x600101A")]
		[Address(Slot = "5")]
		public abstract char GetNextChar();

		/// <summary>When overridden in a derived class, gets the number of characters in the current <see cref="T:System.Text.DecoderFallbackBuffer" /> object that remain to be processed.</summary>
		/// <returns>The number of characters in the current fallback buffer that have not yet been processed.</returns>
		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600101B RID: 4123
		[Token(Token = "0x17000188")]
		public abstract int Remaining { [Token(Token = "0x600101B")] [Address(Slot = "6")] get; }

		/// <summary>Initializes all data and state information pertaining to this fallback buffer.</summary>
		// Token: 0x0600101C RID: 4124 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600101C")]
		[Address(RVA = "0xA34A20", Offset = "0xA33E20", VA = "0x10A34A20", Slot = "7")]
		public virtual void Reset()
		{
		}

		// Token: 0x0600101D RID: 4125 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600101D")]
		[Address(RVA = "0xA349F0", Offset = "0xA33DF0", VA = "0x10A349F0")]
		internal void InternalReset()
		{
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600101E")]
		[Address(RVA = "0x65E1F0", Offset = "0x65D5F0", VA = "0x1065E1F0")]
		internal unsafe void InternalInitialize(byte* byteStart, char* charEnd)
		{
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x0000CE58 File Offset: 0x0000B058
		[Token(Token = "0x600101F")]
		[Address(RVA = "0xA34710", Offset = "0xA33B10", VA = "0x10A34710", Slot = "8")]
		internal unsafe virtual bool InternalFallback(byte[] bytes, byte* pBytes, ref char* chars)
		{
			return default(bool);
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x0000CE70 File Offset: 0x0000B070
		[Token(Token = "0x6001020")]
		[Address(RVA = "0xA34890", Offset = "0xA33C90", VA = "0x10A34890", Slot = "9")]
		internal unsafe virtual int InternalFallback(byte[] bytes, byte* pBytes)
		{
			return 0;
		}

		// Token: 0x06001021 RID: 4129 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001021")]
		[Address(RVA = "0xA34A50", Offset = "0xA33E50", VA = "0x10A34A50")]
		internal void ThrowLastBytesRecursive(byte[] bytesUnknown)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.DecoderFallbackBuffer" /> class.</summary>
		// Token: 0x06001022 RID: 4130 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001022")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected DecoderFallbackBuffer()
		{
		}

		// Token: 0x040008C0 RID: 2240
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40008C0")]
		internal unsafe byte* byteStart;

		// Token: 0x040008C1 RID: 2241
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40008C1")]
		internal unsafe char* charEnd;
	}
}
