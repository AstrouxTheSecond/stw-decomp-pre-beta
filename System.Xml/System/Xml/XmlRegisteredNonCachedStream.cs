using System;
using System.IO;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000E4 RID: 228
	[Token(Token = "0x20000E4")]
	internal class XmlRegisteredNonCachedStream : Stream
	{
		// Token: 0x06000B8E RID: 2958 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B8E")]
		[Address(RVA = "0x1F4700", Offset = "0x1F3B00", VA = "0x101F4700")]
		internal XmlRegisteredNonCachedStream(Stream stream, XmlDownloadManager downloadManager, string host)
		{
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B8F")]
		[Address(RVA = "0x1F44C0", Offset = "0x1F38C0", VA = "0x101F44C0", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B90")]
		[Address(RVA = "0x1F4320", Offset = "0x1F3720", VA = "0x101F4320", Slot = "16")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B91")]
		[Address(RVA = "0x1F42A0", Offset = "0x1F36A0", VA = "0x101F42A0", Slot = "19")]
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return null;
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B92")]
		[Address(RVA = "0x1F42E0", Offset = "0x1F36E0", VA = "0x101F42E0", Slot = "22")]
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return null;
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x00006510 File Offset: 0x00004710
		[Token(Token = "0x6000B93")]
		[Address(RVA = "0x1F4460", Offset = "0x1F3860", VA = "0x101F4460", Slot = "20")]
		public override int EndRead(IAsyncResult asyncResult)
		{
			return 0;
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B94")]
		[Address(RVA = "0x1F4490", Offset = "0x1F3890", VA = "0x101F4490", Slot = "23")]
		public override void EndWrite(IAsyncResult asyncResult)
		{
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B95")]
		[Address(RVA = "0x1F4580", Offset = "0x1F3980", VA = "0x101F4580", Slot = "17")]
		public override void Flush()
		{
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x00006528 File Offset: 0x00004728
		[Token(Token = "0x6000B96")]
		[Address(RVA = "0x1F45E0", Offset = "0x1F39E0", VA = "0x101F45E0", Slot = "27")]
		public override int Read(byte[] buffer, int offset, int count)
		{
			return 0;
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x00006540 File Offset: 0x00004740
		[Token(Token = "0x6000B97")]
		[Address(RVA = "0x1F45B0", Offset = "0x1F39B0", VA = "0x101F45B0", Slot = "28")]
		public override int ReadByte()
		{
			return 0;
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x00006558 File Offset: 0x00004758
		[Token(Token = "0x6000B98")]
		[Address(RVA = "0x1F4620", Offset = "0x1F3A20", VA = "0x101F4620", Slot = "25")]
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B99")]
		[Address(RVA = "0x1F4660", Offset = "0x1F3A60", VA = "0x101F4660", Slot = "26")]
		public override void SetLength(long value)
		{
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B9A")]
		[Address(RVA = "0x1F46C0", Offset = "0x1F3AC0", VA = "0x101F46C0", Slot = "29")]
		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B9B")]
		[Address(RVA = "0x1F4690", Offset = "0x1F3A90", VA = "0x101F4690", Slot = "30")]
		public override void WriteByte(byte value)
		{
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000B9C RID: 2972 RVA: 0x00006570 File Offset: 0x00004770
		[Token(Token = "0x17000312")]
		public override bool CanRead
		{
			[Token(Token = "0x6000B9C")]
			[Address(RVA = "0x1F4770", Offset = "0x1F3B70", VA = "0x101F4770", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000B9D RID: 2973 RVA: 0x00006588 File Offset: 0x00004788
		[Token(Token = "0x17000313")]
		public override bool CanSeek
		{
			[Token(Token = "0x6000B9D")]
			[Address(RVA = "0x1F47A0", Offset = "0x1F3BA0", VA = "0x101F47A0", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000B9E RID: 2974 RVA: 0x000065A0 File Offset: 0x000047A0
		[Token(Token = "0x17000314")]
		public override bool CanWrite
		{
			[Token(Token = "0x6000B9E")]
			[Address(RVA = "0x1F47D0", Offset = "0x1F3BD0", VA = "0x101F47D0", Slot = "9")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000B9F RID: 2975 RVA: 0x000065B8 File Offset: 0x000047B8
		[Token(Token = "0x17000315")]
		public override long Length
		{
			[Token(Token = "0x6000B9F")]
			[Address(RVA = "0x1F4800", Offset = "0x1F3C00", VA = "0x101F4800", Slot = "10")]
			get
			{
				return 0L;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000BA0 RID: 2976 RVA: 0x000065D0 File Offset: 0x000047D0
		// (set) Token: 0x06000BA1 RID: 2977 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000316")]
		public override long Position
		{
			[Token(Token = "0x6000BA0")]
			[Address(RVA = "0x1F4830", Offset = "0x1F3C30", VA = "0x101F4830", Slot = "11")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x6000BA1")]
			[Address(RVA = "0x1F4860", Offset = "0x1F3C60", VA = "0x101F4860", Slot = "12")]
			set
			{
			}
		}

		// Token: 0x0400061D RID: 1565
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400061D")]
		protected Stream stream;

		// Token: 0x0400061E RID: 1566
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400061E")]
		private XmlDownloadManager downloadManager;

		// Token: 0x0400061F RID: 1567
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400061F")]
		private string host;
	}
}
