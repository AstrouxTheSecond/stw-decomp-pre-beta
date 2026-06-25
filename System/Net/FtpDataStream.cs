using System;
using System.IO;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001C0 RID: 448
	[Token(Token = "0x20001C0")]
	internal class FtpDataStream : Stream, IDisposable
	{
		// Token: 0x060009BD RID: 2493 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009BD")]
		[Address(RVA = "0x60A070", Offset = "0x609470", VA = "0x1060A070")]
		internal FtpDataStream(FtpWebRequest request, Stream stream, bool isRead)
		{
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x00005640 File Offset: 0x00003840
		[Token(Token = "0x170001C4")]
		public override bool CanRead
		{
			[Token(Token = "0x60009BE")]
			[Address(RVA = "0x5E51F0", Offset = "0x5E45F0", VA = "0x105E51F0", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060009BF RID: 2495 RVA: 0x00005658 File Offset: 0x00003858
		[Token(Token = "0x170001C5")]
		public override bool CanWrite
		{
			[Token(Token = "0x60009BF")]
			[Address(RVA = "0x60A110", Offset = "0x609510", VA = "0x1060A110", Slot = "9")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x00005670 File Offset: 0x00003870
		[Token(Token = "0x170001C6")]
		public override bool CanSeek
		{
			[Token(Token = "0x60009C0")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060009C1 RID: 2497 RVA: 0x00005688 File Offset: 0x00003888
		[Token(Token = "0x170001C7")]
		public override long Length
		{
			[Token(Token = "0x60009C1")]
			[Address(RVA = "0x60A120", Offset = "0x609520", VA = "0x1060A120", Slot = "10")]
			get
			{
				return 0L;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x000056A0 File Offset: 0x000038A0
		// (set) Token: 0x060009C3 RID: 2499 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001C8")]
		public override long Position
		{
			[Token(Token = "0x60009C2")]
			[Address(RVA = "0x60A170", Offset = "0x609570", VA = "0x1060A170", Slot = "11")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x60009C3")]
			[Address(RVA = "0x60A1C0", Offset = "0x6095C0", VA = "0x1060A1C0", Slot = "12")]
			set
			{
			}
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009C4")]
		[Address(RVA = "0x6097C0", Offset = "0x608BC0", VA = "0x106097C0", Slot = "15")]
		public override void Close()
		{
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009C5")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "17")]
		public override void Flush()
		{
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x000056B8 File Offset: 0x000038B8
		[Token(Token = "0x60009C6")]
		[Address(RVA = "0x609D50", Offset = "0x609150", VA = "0x10609D50", Slot = "25")]
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009C7")]
		[Address(RVA = "0x609DA0", Offset = "0x6091A0", VA = "0x10609DA0", Slot = "26")]
		public override void SetLength(long value)
		{
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x000056D0 File Offset: 0x000038D0
		[Token(Token = "0x60009C8")]
		[Address(RVA = "0x609AE0", Offset = "0x608EE0", VA = "0x10609AE0")]
		private int ReadInternal(byte[] buffer, int offset, int size)
		{
			return 0;
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009C9")]
		[Address(RVA = "0x609430", Offset = "0x608830", VA = "0x10609430", Slot = "19")]
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int size, AsyncCallback cb, object state)
		{
			return null;
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x000056E8 File Offset: 0x000038E8
		[Token(Token = "0x60009CA")]
		[Address(RVA = "0x609850", Offset = "0x608C50", VA = "0x10609850", Slot = "20")]
		public override int EndRead(IAsyncResult asyncResult)
		{
			return 0;
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x00005700 File Offset: 0x00003900
		[Token(Token = "0x60009CB")]
		[Address(RVA = "0x609C50", Offset = "0x609050", VA = "0x10609C50", Slot = "27")]
		public override int Read(byte[] buffer, int offset, int size)
		{
			return 0;
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009CC")]
		[Address(RVA = "0x609E60", Offset = "0x609260", VA = "0x10609E60")]
		private void WriteInternal(byte[] buffer, int offset, int size)
		{
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009CD")]
		[Address(RVA = "0x6095C0", Offset = "0x6089C0", VA = "0x106095C0", Slot = "22")]
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int size, AsyncCallback cb, object state)
		{
			return null;
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009CE")]
		[Address(RVA = "0x609950", Offset = "0x608D50", VA = "0x10609950", Slot = "23")]
		public override void EndWrite(IAsyncResult asyncResult)
		{
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009CF")]
		[Address(RVA = "0x609F70", Offset = "0x609370", VA = "0x10609F70", Slot = "29")]
		public override void Write(byte[] buffer, int offset, int size)
		{
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009D0")]
		[Address(RVA = "0x609A30", Offset = "0x608E30", VA = "0x10609A30", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009D1")]
		[Address(RVA = "0x609DF0", Offset = "0x6091F0", VA = "0x10609DF0", Slot = "6")]
		void IDisposable.Dispose()
		{
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009D2")]
		[Address(RVA = "0x6097E0", Offset = "0x608BE0", VA = "0x106097E0", Slot = "16")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009D3")]
		[Address(RVA = "0x609750", Offset = "0x608B50", VA = "0x10609750")]
		private void CheckDisposed()
		{
		}

		// Token: 0x040006AC RID: 1708
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40006AC")]
		private FtpWebRequest request;

		// Token: 0x040006AD RID: 1709
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40006AD")]
		private Stream networkStream;

		// Token: 0x040006AE RID: 1710
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40006AE")]
		private bool disposed;

		// Token: 0x040006AF RID: 1711
		[FieldOffset(Offset = "0x1D")]
		[Token(Token = "0x40006AF")]
		private bool isRead;

		// Token: 0x040006B0 RID: 1712
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40006B0")]
		private int totalRead;

		// Token: 0x020001C1 RID: 449
		// (Invoke) Token: 0x060009D5 RID: 2517
		[Token(Token = "0x20001C1")]
		private delegate void WriteDelegate(byte[] buffer, int offset, int size);

		// Token: 0x020001C2 RID: 450
		// (Invoke) Token: 0x060009D9 RID: 2521
		[Token(Token = "0x20001C2")]
		private delegate int ReadDelegate(byte[] buffer, int offset, int size);
	}
}
