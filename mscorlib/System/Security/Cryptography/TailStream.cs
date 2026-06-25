using System;
using System.IO;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	// Token: 0x020003B6 RID: 950
	[Token(Token = "0x20003B6")]
	internal sealed class TailStream : Stream
	{
		// Token: 0x06001F41 RID: 8001 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F41")]
		[Address(RVA = "0xABCCA0", Offset = "0xABC0A0", VA = "0x10ABCCA0")]
		public TailStream(int bufferSize)
		{
		}

		// Token: 0x06001F42 RID: 8002 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F42")]
		[Address(RVA = "0x7F7EE0", Offset = "0x7F72E0", VA = "0x107F7EE0")]
		public void Clear()
		{
		}

		// Token: 0x06001F43 RID: 8003 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F43")]
		[Address(RVA = "0xABC970", Offset = "0xABBD70", VA = "0x10ABC970", Slot = "16")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06001F44 RID: 8004 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000445")]
		public byte[] Buffer
		{
			[Token(Token = "0x6001F44")]
			[Address(RVA = "0xABCD10", Offset = "0xABC110", VA = "0x10ABCD10")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06001F45 RID: 8005 RVA: 0x000138F0 File Offset: 0x00011AF0
		[Token(Token = "0x17000446")]
		public override bool CanRead
		{
			[Token(Token = "0x6001F45")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06001F46 RID: 8006 RVA: 0x00013908 File Offset: 0x00011B08
		[Token(Token = "0x17000447")]
		public override bool CanSeek
		{
			[Token(Token = "0x6001F46")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06001F47 RID: 8007 RVA: 0x00013920 File Offset: 0x00011B20
		[Token(Token = "0x17000448")]
		public override bool CanWrite
		{
			[Token(Token = "0x6001F47")]
			[Address(RVA = "0x8A5E10", Offset = "0x8A5210", VA = "0x108A5E10", Slot = "9")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06001F48 RID: 8008 RVA: 0x00013938 File Offset: 0x00011B38
		[Token(Token = "0x17000449")]
		public override long Length
		{
			[Token(Token = "0x6001F48")]
			[Address(RVA = "0xABCD80", Offset = "0xABC180", VA = "0x10ABCD80", Slot = "10")]
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06001F49 RID: 8009 RVA: 0x00013950 File Offset: 0x00011B50
		// (set) Token: 0x06001F4A RID: 8010 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700044A")]
		public override long Position
		{
			[Token(Token = "0x6001F49")]
			[Address(RVA = "0xABCDE0", Offset = "0xABC1E0", VA = "0x10ABCDE0", Slot = "11")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x6001F4A")]
			[Address(RVA = "0xABCE40", Offset = "0xABC240", VA = "0x10ABCE40", Slot = "12")]
			set
			{
			}
		}

		// Token: 0x06001F4B RID: 8011 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F4B")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "17")]
		public override void Flush()
		{
		}

		// Token: 0x06001F4C RID: 8012 RVA: 0x00013968 File Offset: 0x00011B68
		[Token(Token = "0x6001F4C")]
		[Address(RVA = "0xABCAA0", Offset = "0xABBEA0", VA = "0x10ABCAA0", Slot = "25")]
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		// Token: 0x06001F4D RID: 8013 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F4D")]
		[Address(RVA = "0xABCB00", Offset = "0xABBF00", VA = "0x10ABCB00", Slot = "26")]
		public override void SetLength(long value)
		{
		}

		// Token: 0x06001F4E RID: 8014 RVA: 0x00013980 File Offset: 0x00011B80
		[Token(Token = "0x6001F4E")]
		[Address(RVA = "0xABCA40", Offset = "0xABBE40", VA = "0x10ABCA40", Slot = "27")]
		public override int Read(byte[] buffer, int offset, int count)
		{
			return 0;
		}

		// Token: 0x06001F4F RID: 8015 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F4F")]
		[Address(RVA = "0xABCB60", Offset = "0xABBF60", VA = "0x10ABCB60", Slot = "29")]
		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		// Token: 0x040011D8 RID: 4568
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40011D8")]
		private byte[] _Buffer;

		// Token: 0x040011D9 RID: 4569
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40011D9")]
		private int _BufferSize;

		// Token: 0x040011DA RID: 4570
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40011DA")]
		private int _BufferIndex;

		// Token: 0x040011DB RID: 4571
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40011DB")]
		private bool _BufferFull;
	}
}
