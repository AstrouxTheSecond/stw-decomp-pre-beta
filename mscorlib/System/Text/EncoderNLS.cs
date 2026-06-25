using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Text
{
	// Token: 0x020001C8 RID: 456
	[Token(Token = "0x20001C8")]
	[Serializable]
	internal class EncoderNLS : Encoder, ISerializable
	{
		// Token: 0x0600107B RID: 4219 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600107B")]
		[Address(RVA = "0xA37CB0", Offset = "0xA370B0", VA = "0x10A37CB0")]
		internal EncoderNLS(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600107C")]
		[Address(RVA = "0xA37BA0", Offset = "0xA36FA0", VA = "0x10A37BA0", Slot = "11")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x0600107D RID: 4221 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600107D")]
		[Address(RVA = "0xA37C70", Offset = "0xA37070", VA = "0x10A37C70")]
		internal EncoderNLS(Encoding encoding)
		{
		}

		// Token: 0x0600107E RID: 4222 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600107E")]
		[Address(RVA = "0xA37D60", Offset = "0xA37160", VA = "0x10A37D60")]
		internal EncoderNLS()
		{
		}

		// Token: 0x0600107F RID: 4223 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600107F")]
		[Address(RVA = "0xA37B70", Offset = "0xA36F70", VA = "0x10A37B70", Slot = "4")]
		public override void Reset()
		{
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x0000D200 File Offset: 0x0000B400
		[Token(Token = "0x6001080")]
		[Address(RVA = "0xA37680", Offset = "0xA36A80", VA = "0x10A37680", Slot = "5")]
		public override int GetByteCount(char[] chars, int index, int count, bool flush)
		{
			return 0;
		}

		// Token: 0x06001081 RID: 4225 RVA: 0x0000D218 File Offset: 0x0000B418
		[Token(Token = "0x6001081")]
		[Address(RVA = "0xA377C0", Offset = "0xA36BC0", VA = "0x10A377C0", Slot = "6")]
		public unsafe override int GetByteCount(char* chars, int count, bool flush)
		{
			return 0;
		}

		// Token: 0x06001082 RID: 4226 RVA: 0x0000D230 File Offset: 0x0000B430
		[Token(Token = "0x6001082")]
		[Address(RVA = "0xA378A0", Offset = "0xA36CA0", VA = "0x10A378A0", Slot = "7")]
		public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex, bool flush)
		{
			return 0;
		}

		// Token: 0x06001083 RID: 4227 RVA: 0x0000D248 File Offset: 0x0000B448
		[Token(Token = "0x6001083")]
		[Address(RVA = "0xA37A70", Offset = "0xA36E70", VA = "0x10A37A70", Slot = "8")]
		public unsafe override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, bool flush)
		{
			return 0;
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001084")]
		[Address(RVA = "0xA37310", Offset = "0xA36710", VA = "0x10A37310", Slot = "9")]
		public override void Convert(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex, int byteCount, bool flush, out int charsUsed, out int bytesUsed, out bool completed)
		{
		}

		// Token: 0x06001085 RID: 4229 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001085")]
		[Address(RVA = "0xA37510", Offset = "0xA36910", VA = "0x10A37510", Slot = "10")]
		public unsafe override void Convert(char* chars, int charCount, byte* bytes, int byteCount, bool flush, out int charsUsed, out int bytesUsed, out bool completed)
		{
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06001086 RID: 4230 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700019B")]
		public Encoding Encoding
		{
			[Token(Token = "0x6001086")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06001087 RID: 4231 RVA: 0x0000D260 File Offset: 0x0000B460
		[Token(Token = "0x1700019C")]
		public bool MustFlush
		{
			[Token(Token = "0x6001087")]
			[Address(RVA = "0x1A2100", Offset = "0x1A1500", VA = "0x101A2100")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06001088 RID: 4232 RVA: 0x0000D278 File Offset: 0x0000B478
		[Token(Token = "0x1700019D")]
		internal virtual bool HasState
		{
			[Token(Token = "0x6001088")]
			[Address(RVA = "0xA37D90", Offset = "0xA37190", VA = "0x10A37D90", Slot = "12")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001089")]
		[Address(RVA = "0x3D1C70", Offset = "0x3D1070", VA = "0x103D1C70")]
		internal void ClearMustFlush()
		{
		}

		// Token: 0x040008E2 RID: 2274
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008E2")]
		internal char charLeftOver;

		// Token: 0x040008E3 RID: 2275
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40008E3")]
		protected Encoding m_encoding;

		// Token: 0x040008E4 RID: 2276
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008E4")]
		[NonSerialized]
		protected bool m_mustFlush;

		// Token: 0x040008E5 RID: 2277
		[FieldOffset(Offset = "0x19")]
		[Token(Token = "0x40008E5")]
		[NonSerialized]
		internal bool m_throwOnOverflow;

		// Token: 0x040008E6 RID: 2278
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40008E6")]
		[NonSerialized]
		internal int m_charsUsed;
	}
}
