using System;
using Cpp2IlInjected;

namespace System.Text
{
	// Token: 0x020001D0 RID: 464
	[Token(Token = "0x20001D0")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	internal abstract class EncodingNLS : Encoding
	{
		// Token: 0x06001101 RID: 4353 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001101")]
		[Address(RVA = "0xB89840", Offset = "0xB88C40", VA = "0x10B89840")]
		protected EncodingNLS(int codePage)
		{
		}

		// Token: 0x06001102 RID: 4354 RVA: 0x0000D710 File Offset: 0x0000B910
		[Token(Token = "0x6001102")]
		[Address(RVA = "0xB88C80", Offset = "0xB88080", VA = "0x10B88C80", Slot = "11")]
		public override int GetByteCount(char[] chars, int index, int count)
		{
			return 0;
		}

		// Token: 0x06001103 RID: 4355 RVA: 0x0000D728 File Offset: 0x0000B928
		[Token(Token = "0x6001103")]
		[Address(RVA = "0xB88C00", Offset = "0xB88000", VA = "0x10B88C00", Slot = "10")]
		public override int GetByteCount(string s)
		{
			return 0;
		}

		// Token: 0x06001104 RID: 4356 RVA: 0x0000D740 File Offset: 0x0000B940
		[Token(Token = "0x6001104")]
		[Address(RVA = "0xB88B30", Offset = "0xB87F30", VA = "0x10B88B30", Slot = "12")]
		public unsafe override int GetByteCount(char* chars, int count)
		{
			return 0;
		}

		// Token: 0x06001105 RID: 4357 RVA: 0x0000D758 File Offset: 0x0000B958
		[Token(Token = "0x6001105")]
		[Address(RVA = "0xB89050", Offset = "0xB88450", VA = "0x10B89050", Slot = "18")]
		public override int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex)
		{
			return 0;
		}

		// Token: 0x06001106 RID: 4358 RVA: 0x0000D770 File Offset: 0x0000B970
		[Token(Token = "0x6001106")]
		[Address(RVA = "0xB88D90", Offset = "0xB88190", VA = "0x10B88D90", Slot = "16")]
		public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex)
		{
			return 0;
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x0000D788 File Offset: 0x0000B988
		[Token(Token = "0x6001107")]
		[Address(RVA = "0xB88F60", Offset = "0xB88360", VA = "0x10B88F60", Slot = "20")]
		public unsafe override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount)
		{
			return 0;
		}

		// Token: 0x06001108 RID: 4360 RVA: 0x0000D7A0 File Offset: 0x0000B9A0
		[Token(Token = "0x6001108")]
		[Address(RVA = "0xB89200", Offset = "0xB88600", VA = "0x10B89200", Slot = "21")]
		public override int GetCharCount(byte[] bytes, int index, int count)
		{
			return 0;
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x0000D7B8 File Offset: 0x0000B9B8
		[Token(Token = "0x6001109")]
		[Address(RVA = "0xB89310", Offset = "0xB88710", VA = "0x10B89310", Slot = "22")]
		public unsafe override int GetCharCount(byte* bytes, int count)
		{
			return 0;
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x0000D7D0 File Offset: 0x0000B9D0
		[Token(Token = "0x600110A")]
		[Address(RVA = "0xB894D0", Offset = "0xB888D0", VA = "0x10B894D0", Slot = "26")]
		public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
		{
			return 0;
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x0000D7E8 File Offset: 0x0000B9E8
		[Token(Token = "0x600110B")]
		[Address(RVA = "0xB893E0", Offset = "0xB887E0", VA = "0x10B893E0", Slot = "27")]
		public unsafe override int GetChars(byte* bytes, int byteCount, char* chars, int charCount)
		{
			return 0;
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600110C")]
		[Address(RVA = "0xB89730", Offset = "0xB88B30", VA = "0x10B89730", Slot = "35")]
		public override string GetString(byte[] bytes, int index, int count)
		{
			return null;
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600110D")]
		[Address(RVA = "0xB89690", Offset = "0xB88A90", VA = "0x10B89690", Slot = "30")]
		public override Decoder GetDecoder()
		{
			return null;
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600110E")]
		[Address(RVA = "0xB896E0", Offset = "0xB88AE0", VA = "0x10B896E0", Slot = "31")]
		public override Encoder GetEncoder()
		{
			return null;
		}
	}
}
