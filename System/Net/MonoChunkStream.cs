using System;
using System.Collections;
using System.Text;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001D1 RID: 465
	[Token(Token = "0x20001D1")]
	internal class MonoChunkStream
	{
		// Token: 0x06000A9A RID: 2714 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A9A")]
		[Address(RVA = "0x73F760", Offset = "0x73EB60", VA = "0x1073F760")]
		public MonoChunkStream(byte[] buffer, int offset, int size, WebHeaderCollection headers)
		{
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A9B")]
		[Address(RVA = "0x73F6E0", Offset = "0x73EAE0", VA = "0x1073F6E0")]
		public MonoChunkStream(WebHeaderCollection headers)
		{
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A9C")]
		[Address(RVA = "0x73F5D0", Offset = "0x73E9D0", VA = "0x1073F5D0")]
		public void ResetBuffer()
		{
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A9D")]
		[Address(RVA = "0x73F660", Offset = "0x73EA60", VA = "0x1073F660")]
		public void WriteAndReadBack(byte[] buffer, int offset, int size, ref int read)
		{
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x00005B20 File Offset: 0x00003D20
		[Token(Token = "0x6000A9E")]
		[Address(RVA = "0x73F580", Offset = "0x73E980", VA = "0x1073F580")]
		public int Read(byte[] buffer, int offset, int size)
		{
			return 0;
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x00005B38 File Offset: 0x00003D38
		[Token(Token = "0x6000A9F")]
		[Address(RVA = "0x73F0C0", Offset = "0x73E4C0", VA = "0x1073F0C0")]
		private int ReadFromChunks(byte[] buffer, int offset, int size)
		{
			return 0;
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AA0")]
		[Address(RVA = "0x73F6B0", Offset = "0x73EAB0", VA = "0x1073F6B0")]
		public void Write(byte[] buffer, int offset, int size)
		{
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AA1")]
		[Address(RVA = "0x73ECB0", Offset = "0x73E0B0", VA = "0x1073ECB0")]
		private void InternalWrite(byte[] buffer, ref int offset, int size)
		{
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x00005B50 File Offset: 0x00003D50
		[Token(Token = "0x17000206")]
		public bool WantMore
		{
			[Token(Token = "0x6000AA2")]
			[Address(RVA = "0x73F8F0", Offset = "0x73ECF0", VA = "0x1073F8F0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000AA3 RID: 2723 RVA: 0x00005B68 File Offset: 0x00003D68
		[Token(Token = "0x17000207")]
		public bool DataAvailable
		{
			[Token(Token = "0x6000AA3")]
			[Address(RVA = "0x73F810", Offset = "0x73EC10", VA = "0x1073F810")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x00005B80 File Offset: 0x00003D80
		[Token(Token = "0x17000208")]
		public int ChunkLeft
		{
			[Token(Token = "0x6000AA4")]
			[Address(RVA = "0x73F800", Offset = "0x73EC00", VA = "0x1073F800")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x00005B98 File Offset: 0x00003D98
		[Token(Token = "0x6000AA5")]
		[Address(RVA = "0x73EF20", Offset = "0x73E320", VA = "0x1073EF20")]
		private MonoChunkStream.State ReadBody(byte[] buffer, ref int offset, int size)
		{
			return MonoChunkStream.State.None;
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x00005BB0 File Offset: 0x00003DB0
		[Token(Token = "0x6000AA6")]
		[Address(RVA = "0x73E980", Offset = "0x73DD80", VA = "0x1073E980")]
		private MonoChunkStream.State GetChunkSize(byte[] buffer, ref int offset, int size)
		{
			return MonoChunkStream.State.None;
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AA7")]
		[Address(RVA = "0x73F590", Offset = "0x73E990", VA = "0x1073F590")]
		private static string RemoveChunkExtension(string input)
		{
			return null;
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x00005BC8 File Offset: 0x00003DC8
		[Token(Token = "0x6000AA8")]
		[Address(RVA = "0x73F000", Offset = "0x73E400", VA = "0x1073F000")]
		private MonoChunkStream.State ReadCRLF(byte[] buffer, ref int offset, int size)
		{
			return MonoChunkStream.State.None;
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x00005BE0 File Offset: 0x00003DE0
		[Token(Token = "0x6000AA9")]
		[Address(RVA = "0x73F340", Offset = "0x73E740", VA = "0x1073F340")]
		private MonoChunkStream.State ReadTrailer(byte[] buffer, ref int offset, int size)
		{
			return MonoChunkStream.State.None;
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AAA")]
		[Address(RVA = "0x73F610", Offset = "0x73EA10", VA = "0x1073F610")]
		private static void ThrowProtocolViolation(string message)
		{
		}

		// Token: 0x0400073B RID: 1851
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400073B")]
		internal WebHeaderCollection headers;

		// Token: 0x0400073C RID: 1852
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400073C")]
		private int chunkSize;

		// Token: 0x0400073D RID: 1853
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400073D")]
		private int chunkRead;

		// Token: 0x0400073E RID: 1854
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400073E")]
		private int totalWritten;

		// Token: 0x0400073F RID: 1855
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400073F")]
		private MonoChunkStream.State state;

		// Token: 0x04000740 RID: 1856
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000740")]
		private StringBuilder saved;

		// Token: 0x04000741 RID: 1857
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000741")]
		private bool sawCR;

		// Token: 0x04000742 RID: 1858
		[FieldOffset(Offset = "0x21")]
		[Token(Token = "0x4000742")]
		private bool gotit;

		// Token: 0x04000743 RID: 1859
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000743")]
		private int trailerState;

		// Token: 0x04000744 RID: 1860
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000744")]
		private ArrayList chunks;

		// Token: 0x020001D2 RID: 466
		[Token(Token = "0x20001D2")]
		private enum State
		{
			// Token: 0x04000746 RID: 1862
			[Token(Token = "0x4000746")]
			None,
			// Token: 0x04000747 RID: 1863
			[Token(Token = "0x4000747")]
			PartialSize,
			// Token: 0x04000748 RID: 1864
			[Token(Token = "0x4000748")]
			Body,
			// Token: 0x04000749 RID: 1865
			[Token(Token = "0x4000749")]
			BodyFinished,
			// Token: 0x0400074A RID: 1866
			[Token(Token = "0x400074A")]
			Trailer
		}

		// Token: 0x020001D3 RID: 467
		[Token(Token = "0x20001D3")]
		private class Chunk
		{
			// Token: 0x06000AAB RID: 2731 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000AAB")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public Chunk(byte[] chunk)
			{
			}

			// Token: 0x06000AAC RID: 2732 RVA: 0x00005BF8 File Offset: 0x00003DF8
			[Token(Token = "0x6000AAC")]
			[Address(RVA = "0x73C630", Offset = "0x73BA30", VA = "0x1073C630")]
			public int Read(byte[] buffer, int offset, int size)
			{
				return 0;
			}

			// Token: 0x0400074B RID: 1867
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400074B")]
			public byte[] Bytes;

			// Token: 0x0400074C RID: 1868
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400074C")]
			public int Offset;
		}
	}
}
