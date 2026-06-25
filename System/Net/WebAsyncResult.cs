using System;
using System.IO;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001DC RID: 476
	[Token(Token = "0x20001DC")]
	internal class WebAsyncResult : SimpleAsyncResult
	{
		// Token: 0x06000AF5 RID: 2805 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AF5")]
		[Address(RVA = "0x54BD40", Offset = "0x54B140", VA = "0x1054BD40")]
		public WebAsyncResult(AsyncCallback cb, object state)
		{
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AF6")]
		[Address(RVA = "0x54BD10", Offset = "0x54B110", VA = "0x1054BD10")]
		public WebAsyncResult(HttpWebRequest request, AsyncCallback cb, object state)
		{
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AF7")]
		[Address(RVA = "0x54BCE0", Offset = "0x54B0E0", VA = "0x1054BCE0")]
		public WebAsyncResult(AsyncCallback cb, object state, byte[] buffer, int offset, int size)
		{
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AF8")]
		[Address(RVA = "0x54BC40", Offset = "0x54B040", VA = "0x1054BC40")]
		internal void Reset()
		{
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AF9")]
		[Address(RVA = "0x54BC80", Offset = "0x54B080", VA = "0x1054BC80")]
		internal void SetCompleted(bool synch, int nbytes)
		{
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AFA")]
		[Address(RVA = "0x54BCA0", Offset = "0x54B0A0", VA = "0x1054BCA0")]
		internal void SetCompleted(bool synch, Stream writeStream)
		{
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AFB")]
		[Address(RVA = "0x54BCC0", Offset = "0x54B0C0", VA = "0x1054BCC0")]
		internal void SetCompleted(bool synch, HttpWebResponse response)
		{
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AFC")]
		[Address(RVA = "0x54BC30", Offset = "0x54B030", VA = "0x1054BC30")]
		internal void DoCallback()
		{
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000AFD RID: 2813 RVA: 0x00005DF0 File Offset: 0x00003FF0
		// (set) Token: 0x06000AFE RID: 2814 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000220")]
		internal int NBytes
		{
			[Token(Token = "0x6000AFD")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000AFE")]
			[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10")]
			set
			{
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000B00 RID: 2816 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000221")]
		internal IAsyncResult InnerAsyncResult
		{
			[Token(Token = "0x6000AFF")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000B00")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			set
			{
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000B01 RID: 2817 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000222")]
		internal HttpWebResponse Response
		{
			[Token(Token = "0x6000B01")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000B02 RID: 2818 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000223")]
		internal byte[] Buffer
		{
			[Token(Token = "0x6000B02")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000B03 RID: 2819 RVA: 0x00005E08 File Offset: 0x00004008
		[Token(Token = "0x17000224")]
		internal int Offset
		{
			[Token(Token = "0x6000B03")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000B04 RID: 2820 RVA: 0x00005E20 File Offset: 0x00004020
		[Token(Token = "0x17000225")]
		internal int Size
		{
			[Token(Token = "0x6000B04")]
			[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x04000782 RID: 1922
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000782")]
		private int nbytes;

		// Token: 0x04000783 RID: 1923
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000783")]
		private IAsyncResult innerAsyncResult;

		// Token: 0x04000784 RID: 1924
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000784")]
		private HttpWebResponse response;

		// Token: 0x04000785 RID: 1925
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000785")]
		private Stream writeStream;

		// Token: 0x04000786 RID: 1926
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000786")]
		private byte[] buffer;

		// Token: 0x04000787 RID: 1927
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000787")]
		private int offset;

		// Token: 0x04000788 RID: 1928
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000788")]
		private int size;

		// Token: 0x04000789 RID: 1929
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000789")]
		public bool EndCalled;

		// Token: 0x0400078A RID: 1930
		[FieldOffset(Offset = "0x45")]
		[Token(Token = "0x400078A")]
		public bool AsyncWriteAll;

		// Token: 0x0400078B RID: 1931
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400078B")]
		public HttpWebRequest AsyncObject;
	}
}
