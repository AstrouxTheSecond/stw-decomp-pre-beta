using System;
using Cpp2IlInjected;

namespace System.Text
{
	/// <summary>Provides a buffer that allows a fallback handler to return an alternate string to an encoder when it cannot encode an input character.</summary>
	// Token: 0x020001C7 RID: 455
	[Token(Token = "0x20001C7")]
	public abstract class EncoderFallbackBuffer
	{
		/// <summary>When overridden in a derived class, prepares the fallback buffer to handle the specified input character.</summary>
		/// <param name="charUnknown">An input character.</param>
		/// <param name="index">The index position of the character in the input buffer.</param>
		/// <returns>
		///   <see langword="true" /> if the fallback buffer can process <paramref name="charUnknown" />; <see langword="false" /> if the fallback buffer ignores <paramref name="charUnknown" />.</returns>
		// Token: 0x0600106F RID: 4207
		[Token(Token = "0x600106F")]
		[Address(Slot = "4")]
		public abstract bool Fallback(char charUnknown, int index);

		/// <summary>When overridden in a derived class, prepares the fallback buffer to handle the specified surrogate pair.</summary>
		/// <param name="charUnknownHigh">The high surrogate of the input pair.</param>
		/// <param name="charUnknownLow">The low surrogate of the input pair.</param>
		/// <param name="index">The index position of the surrogate pair in the input buffer.</param>
		/// <returns>
		///   <see langword="true" /> if the fallback buffer can process <paramref name="charUnknownHigh" /> and <paramref name="charUnknownLow" />; <see langword="false" /> if the fallback buffer ignores the surrogate pair.</returns>
		// Token: 0x06001070 RID: 4208
		[Token(Token = "0x6001070")]
		[Address(Slot = "5")]
		public abstract bool Fallback(char charUnknownHigh, char charUnknownLow, int index);

		/// <summary>When overridden in a derived class, retrieves the next character in the fallback buffer.</summary>
		/// <returns>The next character in the fallback buffer.</returns>
		// Token: 0x06001071 RID: 4209
		[Token(Token = "0x6001071")]
		[Address(Slot = "6")]
		public abstract char GetNextChar();

		/// <summary>When overridden in a derived class, causes the next call to the <see cref="M:System.Text.EncoderFallbackBuffer.GetNextChar" /> method to access the data buffer character position that is prior to the current character position.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="M:System.Text.EncoderFallbackBuffer.MovePrevious" /> operation was successful; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001072 RID: 4210
		[Token(Token = "0x6001072")]
		[Address(Slot = "7")]
		public abstract bool MovePrevious();

		/// <summary>When overridden in a derived class, gets the number of characters in the current <see cref="T:System.Text.EncoderFallbackBuffer" /> object that remain to be processed.</summary>
		/// <returns>The number of characters in the current fallback buffer that have not yet been processed.</returns>
		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06001073 RID: 4211
		[Token(Token = "0x1700019A")]
		public abstract int Remaining { [Token(Token = "0x6001073")] [Address(Slot = "8")] get; }

		/// <summary>Initializes all data and state information pertaining to this fallback buffer.</summary>
		// Token: 0x06001074 RID: 4212 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001074")]
		[Address(RVA = "0xA36CB0", Offset = "0xA360B0", VA = "0x10A36CB0", Slot = "9")]
		public virtual void Reset()
		{
		}

		// Token: 0x06001075 RID: 4213 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001075")]
		[Address(RVA = "0xA36C80", Offset = "0xA36080", VA = "0x10A36C80")]
		internal void InternalReset()
		{
		}

		// Token: 0x06001076 RID: 4214 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001076")]
		[Address(RVA = "0xA36C50", Offset = "0xA36050", VA = "0x10A36C50")]
		internal unsafe void InternalInitialize(char* charStart, char* charEnd, EncoderNLS encoder, bool setEncoder)
		{
		}

		// Token: 0x06001077 RID: 4215 RVA: 0x0000D1D0 File Offset: 0x0000B3D0
		[Token(Token = "0x6001077")]
		[Address(RVA = "0xA36C10", Offset = "0xA36010", VA = "0x10A36C10")]
		internal char InternalGetNextChar()
		{
			return '\0';
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x0000D1E8 File Offset: 0x0000B3E8
		[Token(Token = "0x6001078")]
		[Address(RVA = "0xA36A80", Offset = "0xA35E80", VA = "0x10A36A80", Slot = "10")]
		internal unsafe virtual bool InternalFallback(char ch, ref char* chars)
		{
			return default(bool);
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001079")]
		[Address(RVA = "0xA36CE0", Offset = "0xA360E0", VA = "0x10A36CE0")]
		internal void ThrowLastCharRecursive(int charRecursive)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.EncoderFallbackBuffer" /> class.</summary>
		// Token: 0x0600107A RID: 4218 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600107A")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected EncoderFallbackBuffer()
		{
		}

		// Token: 0x040008DB RID: 2267
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40008DB")]
		internal unsafe char* charStart;

		// Token: 0x040008DC RID: 2268
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40008DC")]
		internal unsafe char* charEnd;

		// Token: 0x040008DD RID: 2269
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008DD")]
		internal EncoderNLS encoder;

		// Token: 0x040008DE RID: 2270
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40008DE")]
		internal bool setEncoder;

		// Token: 0x040008DF RID: 2271
		[FieldOffset(Offset = "0x15")]
		[Token(Token = "0x40008DF")]
		internal bool bUsedEncoder;

		// Token: 0x040008E0 RID: 2272
		[FieldOffset(Offset = "0x16")]
		[Token(Token = "0x40008E0")]
		internal bool bFallingBack;

		// Token: 0x040008E1 RID: 2273
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008E1")]
		internal int iRecursionCount;
	}
}
