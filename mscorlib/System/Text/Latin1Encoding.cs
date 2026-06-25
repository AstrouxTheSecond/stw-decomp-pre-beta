using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Text
{
	// Token: 0x020001D2 RID: 466
	[Token(Token = "0x20001D2")]
	[Serializable]
	internal class Latin1Encoding : EncodingNLS, ISerializable
	{
		// Token: 0x06001114 RID: 4372 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001114")]
		[Address(RVA = "0xB8B010", Offset = "0xB8A410", VA = "0x10B8B010")]
		public Latin1Encoding()
		{
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001115")]
		[Address(RVA = "0xB8AFE0", Offset = "0xB8A3E0", VA = "0x10B8AFE0")]
		internal Latin1Encoding(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06001116 RID: 4374 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001116")]
		[Address(RVA = "0xB8AF00", Offset = "0xB8A300", VA = "0x10B8AF00", Slot = "38")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x0000D800 File Offset: 0x0000BA00
		[Token(Token = "0x6001117")]
		[Address(RVA = "0xB8A710", Offset = "0xB89B10", VA = "0x10B8A710", Slot = "13")]
		internal unsafe override int GetByteCount(char* chars, int charCount, EncoderNLS encoder)
		{
			return 0;
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x0000D818 File Offset: 0x0000BA18
		[Token(Token = "0x6001118")]
		[Address(RVA = "0xB8A8C0", Offset = "0xB89CC0", VA = "0x10B8A8C0", Slot = "19")]
		internal unsafe override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS encoder)
		{
			return 0;
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x0000D830 File Offset: 0x0000BA30
		[Token(Token = "0x6001119")]
		[Address(RVA = "0xB8AC50", Offset = "0xB8A050", VA = "0x10B8AC50", Slot = "23")]
		internal unsafe override int GetCharCount(byte* bytes, int count, DecoderNLS decoder)
		{
			return 0;
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x0000D848 File Offset: 0x0000BA48
		[Token(Token = "0x600111A")]
		[Address(RVA = "0xB8AC60", Offset = "0xB8A060", VA = "0x10B8AC60", Slot = "28")]
		internal unsafe override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS decoder)
		{
			return 0;
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x0000D860 File Offset: 0x0000BA60
		[Token(Token = "0x600111B")]
		[Address(RVA = "0xB8ACC0", Offset = "0xB8A0C0", VA = "0x10B8ACC0", Slot = "32")]
		public override int GetMaxByteCount(int charCount)
		{
			return 0;
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x0000D878 File Offset: 0x0000BA78
		[Token(Token = "0x600111C")]
		[Address(RVA = "0xB8ADE0", Offset = "0xB8A1E0", VA = "0x10B8ADE0", Slot = "33")]
		public override int GetMaxCharCount(int byteCount)
		{
			return 0;
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600111D")]
		[Address(RVA = "0xB8A6C0", Offset = "0xB89AC0", VA = "0x10B8A6C0", Slot = "36")]
		internal override char[] GetBestFitUnicodeToBytesData()
		{
			return null;
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600111E")]
		[Address(RVA = "0xB8AF90", Offset = "0xB8A390", VA = "0x10B8AF90")]
		static Latin1Encoding()
		{
		}

		// Token: 0x04000944 RID: 2372
		[Token(Token = "0x4000944")]
		private static readonly char[] arrayCharBestFit;
	}
}
