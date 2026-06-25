using System;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000E8 RID: 232
	[Token(Token = "0x20000E8")]
	internal class Ucs4Encoding : Encoding
	{
		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000BAC RID: 2988 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000317")]
		public override string WebName
		{
			[Token(Token = "0x6000BAC")]
			[Address(RVA = "0x37D6F0", Offset = "0x37CAF0", VA = "0x1037D6F0", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BAD")]
		[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00", Slot = "30")]
		public override Decoder GetDecoder()
		{
			return null;
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x00006660 File Offset: 0x00004860
		[Token(Token = "0x6000BAE")]
		[Address(RVA = "0x37D310", Offset = "0x37C710", VA = "0x1037D310", Slot = "11")]
		public override int GetByteCount(char[] chars, int index, int count)
		{
			return 0;
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BAF")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "17")]
		public override byte[] GetBytes(string s)
		{
			return null;
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x00006678 File Offset: 0x00004878
		[Token(Token = "0x6000BB0")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "16")]
		public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex)
		{
			return 0;
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x00006690 File Offset: 0x00004890
		[Token(Token = "0x6000BB1")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "32")]
		public override int GetMaxByteCount(int charCount)
		{
			return 0;
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x000066A8 File Offset: 0x000048A8
		[Token(Token = "0x6000BB2")]
		[Address(RVA = "0x37D380", Offset = "0x37C780", VA = "0x1037D380", Slot = "21")]
		public override int GetCharCount(byte[] bytes, int index, int count)
		{
			return 0;
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x000066C0 File Offset: 0x000048C0
		[Token(Token = "0x6000BB3")]
		[Address(RVA = "0x37D3C0", Offset = "0x37C7C0", VA = "0x1037D3C0", Slot = "26")]
		public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
		{
			return 0;
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x000066D8 File Offset: 0x000048D8
		[Token(Token = "0x6000BB4")]
		[Address(RVA = "0x37D400", Offset = "0x37C800", VA = "0x1037D400", Slot = "33")]
		public override int GetMaxCharCount(int byteCount)
		{
			return 0;
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000BB5 RID: 2997 RVA: 0x000066F0 File Offset: 0x000048F0
		[Token(Token = "0x17000318")]
		public override int CodePage
		{
			[Token(Token = "0x6000BB5")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "29")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BB6")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "31")]
		public override Encoder GetEncoder()
		{
			return null;
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000BB7 RID: 2999 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000319")]
		internal static Encoding UCS4_Littleendian
		{
			[Token(Token = "0x6000BB7")]
			[Address(RVA = "0x37D640", Offset = "0x37CA40", VA = "0x1037D640")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000BB8 RID: 3000 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700031A")]
		internal static Encoding UCS4_Bigendian
		{
			[Token(Token = "0x6000BB8")]
			[Address(RVA = "0x37D590", Offset = "0x37C990", VA = "0x1037D590")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000BB9 RID: 3001 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700031B")]
		internal static Encoding UCS4_2143
		{
			[Token(Token = "0x6000BB9")]
			[Address(RVA = "0x37D430", Offset = "0x37C830", VA = "0x1037D430")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000BBA RID: 3002 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700031C")]
		internal static Encoding UCS4_3412
		{
			[Token(Token = "0x6000BBA")]
			[Address(RVA = "0x37D4E0", Offset = "0x37C8E0", VA = "0x1037D4E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BBB")]
		[Address(RVA = "0x37D420", Offset = "0x37C820", VA = "0x1037D420")]
		public Ucs4Encoding()
		{
		}

		// Token: 0x04000623 RID: 1571
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000623")]
		internal Ucs4Decoder ucs4Decoder;
	}
}
