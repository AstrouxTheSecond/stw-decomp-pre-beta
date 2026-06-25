using System;
using System.IO;
using Cpp2IlInjected;

namespace System.Data.SqlTypes
{
	// Token: 0x020000B3 RID: 179
	[Token(Token = "0x20000B3")]
	internal sealed class SqlXmlStreamWrapper : Stream
	{
		// Token: 0x06000A1B RID: 2587 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A1B")]
		[Address(RVA = "0x250200", Offset = "0x24F600", VA = "0x10250200")]
		internal SqlXmlStreamWrapper(Stream stream)
		{
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000A1C RID: 2588 RVA: 0x00006704 File Offset: 0x00004904
		[Token(Token = "0x17000168")]
		public override bool CanRead
		{
			[Token(Token = "0x6000A1C")]
			[Address(RVA = "0x250270", Offset = "0x24F670", VA = "0x10250270", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x0000671C File Offset: 0x0000491C
		[Token(Token = "0x17000169")]
		public override bool CanSeek
		{
			[Token(Token = "0x6000A1D")]
			[Address(RVA = "0x2502B0", Offset = "0x24F6B0", VA = "0x102502B0", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000A1E RID: 2590 RVA: 0x00006734 File Offset: 0x00004934
		[Token(Token = "0x1700016A")]
		public override bool CanWrite
		{
			[Token(Token = "0x6000A1E")]
			[Address(RVA = "0x2502F0", Offset = "0x24F6F0", VA = "0x102502F0", Slot = "9")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000A1F RID: 2591 RVA: 0x0000674C File Offset: 0x0000494C
		[Token(Token = "0x1700016B")]
		public override long Length
		{
			[Token(Token = "0x6000A1F")]
			[Address(RVA = "0x250330", Offset = "0x24F730", VA = "0x10250330", Slot = "10")]
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000A20 RID: 2592 RVA: 0x00006764 File Offset: 0x00004964
		// (set) Token: 0x06000A21 RID: 2593 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x1700016C")]
		public override long Position
		{
			[Token(Token = "0x6000A20")]
			[Address(RVA = "0x2503A0", Offset = "0x24F7A0", VA = "0x102503A0", Slot = "11")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x6000A21")]
			[Address(RVA = "0x2503F0", Offset = "0x24F7F0", VA = "0x102503F0", Slot = "12")]
			set
			{
			}
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x0000677C File Offset: 0x0000497C
		[Token(Token = "0x6000A22")]
		[Address(RVA = "0x24FB30", Offset = "0x24EF30", VA = "0x1024FB30", Slot = "25")]
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x00006794 File Offset: 0x00004994
		[Token(Token = "0x6000A23")]
		[Address(RVA = "0x24F9C0", Offset = "0x24EDC0", VA = "0x1024F9C0", Slot = "27")]
		public override int Read(byte[] buffer, int offset, int count)
		{
			return 0;
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A24")]
		[Address(RVA = "0x250090", Offset = "0x24F490", VA = "0x10250090", Slot = "29")]
		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x000067AC File Offset: 0x000049AC
		[Token(Token = "0x6000A25")]
		[Address(RVA = "0x24F880", Offset = "0x24EC80", VA = "0x1024F880", Slot = "28")]
		public override int ReadByte()
		{
			return 0;
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A26")]
		[Address(RVA = "0x24FFB0", Offset = "0x24F3B0", VA = "0x1024FFB0", Slot = "30")]
		public override void WriteByte(byte value)
		{
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A27")]
		[Address(RVA = "0x24FD30", Offset = "0x24F130", VA = "0x1024FD30", Slot = "26")]
		public override void SetLength(long value)
		{
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A28")]
		[Address(RVA = "0x24F7D0", Offset = "0x24EBD0", VA = "0x1024F7D0", Slot = "17")]
		public override void Flush()
		{
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A29")]
		[Address(RVA = "0x24F7A0", Offset = "0x24EBA0", VA = "0x1024F7A0", Slot = "16")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A2A")]
		[Address(RVA = "0x24FE40", Offset = "0x24F240", VA = "0x1024FE40")]
		private void ThrowIfStreamCannotSeek(string method)
		{
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A2B")]
		[Address(RVA = "0x24FDC0", Offset = "0x24F1C0", VA = "0x1024FDC0")]
		private void ThrowIfStreamCannotRead(string method)
		{
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A2C")]
		[Address(RVA = "0x24FEC0", Offset = "0x24F2C0", VA = "0x1024FEC0")]
		private void ThrowIfStreamCannotWrite(string method)
		{
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A2D")]
		[Address(RVA = "0x24FF40", Offset = "0x24F340", VA = "0x1024FF40")]
		private void ThrowIfStreamClosed(string method)
		{
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x000067C4 File Offset: 0x000049C4
		[Token(Token = "0x6000A2E")]
		[Address(RVA = "0x24F800", Offset = "0x24EC00", VA = "0x1024F800")]
		private bool IsStreamClosed()
		{
			return default(bool);
		}

		// Token: 0x040003F9 RID: 1017
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40003F9")]
		private Stream _stream;

		// Token: 0x040003FA RID: 1018
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40003FA")]
		private long _lPosition;

		// Token: 0x040003FB RID: 1019
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40003FB")]
		private bool _isClosed;
	}
}
