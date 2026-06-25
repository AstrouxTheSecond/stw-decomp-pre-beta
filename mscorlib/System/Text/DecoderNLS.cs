using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Text
{
	// Token: 0x020001BD RID: 445
	[Token(Token = "0x20001BD")]
	[Serializable]
	internal class DecoderNLS : Decoder, ISerializable
	{
		// Token: 0x06001023 RID: 4131 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001023")]
		[Address(RVA = "0xA359B0", Offset = "0xA34DB0", VA = "0x10A359B0")]
		internal DecoderNLS(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06001024 RID: 4132 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001024")]
		[Address(RVA = "0xA35880", Offset = "0xA34C80", VA = "0x10A35880", Slot = "13")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06001025 RID: 4133 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001025")]
		[Address(RVA = "0xA35940", Offset = "0xA34D40", VA = "0x10A35940")]
		internal DecoderNLS(Encoding encoding)
		{
		}

		// Token: 0x06001026 RID: 4134 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001026")]
		[Address(RVA = "0xA35980", Offset = "0xA34D80", VA = "0x10A35980")]
		internal DecoderNLS()
		{
		}

		// Token: 0x06001027 RID: 4135 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001027")]
		[Address(RVA = "0xA35850", Offset = "0xA34C50", VA = "0x10A35850", Slot = "4")]
		public override void Reset()
		{
		}

		// Token: 0x06001028 RID: 4136 RVA: 0x0000CE88 File Offset: 0x0000B088
		[Token(Token = "0x6001028")]
		[Address(RVA = "0x37BFF0", Offset = "0x37B3F0", VA = "0x1037BFF0", Slot = "5")]
		public override int GetCharCount(byte[] bytes, int index, int count)
		{
			return 0;
		}

		// Token: 0x06001029 RID: 4137 RVA: 0x0000CEA0 File Offset: 0x0000B0A0
		[Token(Token = "0x6001029")]
		[Address(RVA = "0xA35410", Offset = "0xA34810", VA = "0x10A35410", Slot = "6")]
		public override int GetCharCount(byte[] bytes, int index, int count, bool flush)
		{
			return 0;
		}

		// Token: 0x0600102A RID: 4138 RVA: 0x0000CEB8 File Offset: 0x0000B0B8
		[Token(Token = "0x600102A")]
		[Address(RVA = "0xA35330", Offset = "0xA34730", VA = "0x10A35330", Slot = "7")]
		public unsafe override int GetCharCount(byte* bytes, int count, bool flush)
		{
			return 0;
		}

		// Token: 0x0600102B RID: 4139 RVA: 0x0000CED0 File Offset: 0x0000B0D0
		[Token(Token = "0x600102B")]
		[Address(RVA = "0xA35820", Offset = "0xA34C20", VA = "0x10A35820", Slot = "8")]
		public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
		{
			return 0;
		}

		// Token: 0x0600102C RID: 4140 RVA: 0x0000CEE8 File Offset: 0x0000B0E8
		[Token(Token = "0x600102C")]
		[Address(RVA = "0xA35550", Offset = "0xA34950", VA = "0x10A35550", Slot = "9")]
		public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, bool flush)
		{
			return 0;
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x0000CF00 File Offset: 0x0000B100
		[Token(Token = "0x600102D")]
		[Address(RVA = "0xA35720", Offset = "0xA34B20", VA = "0x10A35720", Slot = "10")]
		public unsafe override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, bool flush)
		{
			return 0;
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600102E")]
		[Address(RVA = "0xA35130", Offset = "0xA34530", VA = "0x10A35130", Slot = "11")]
		public override void Convert(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed)
		{
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600102F")]
		[Address(RVA = "0xA34FC0", Offset = "0xA343C0", VA = "0x10A34FC0", Slot = "12")]
		public unsafe override void Convert(byte* bytes, int byteCount, char* chars, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed)
		{
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06001030 RID: 4144 RVA: 0x0000CF18 File Offset: 0x0000B118
		[Token(Token = "0x17000189")]
		public bool MustFlush
		{
			[Token(Token = "0x6001030")]
			[Address(RVA = "0x29FC70", Offset = "0x29F070", VA = "0x1029FC70")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06001031 RID: 4145 RVA: 0x0000CF30 File Offset: 0x0000B130
		[Token(Token = "0x1700018A")]
		internal virtual bool HasState
		{
			[Token(Token = "0x6001031")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "14")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001032")]
		[Address(RVA = "0xA34FB0", Offset = "0xA343B0", VA = "0x10A34FB0")]
		internal void ClearMustFlush()
		{
		}

		// Token: 0x040008C2 RID: 2242
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008C2")]
		protected Encoding m_encoding;

		// Token: 0x040008C3 RID: 2243
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40008C3")]
		[NonSerialized]
		protected bool m_mustFlush;

		// Token: 0x040008C4 RID: 2244
		[FieldOffset(Offset = "0x15")]
		[Token(Token = "0x40008C4")]
		[NonSerialized]
		internal bool m_throwOnOverflow;

		// Token: 0x040008C5 RID: 2245
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008C5")]
		[NonSerialized]
		internal int m_bytesUsed;
	}
}
