using System;
using System.IO;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001E1 RID: 481
	[Token(Token = "0x20001E1")]
	internal class WebConnectionData
	{
		// Token: 0x06000B2B RID: 2859 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B2B")]
		[Address(RVA = "0x54BD50", Offset = "0x54B150", VA = "0x1054BD50")]
		public WebConnectionData()
		{
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B2C")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public WebConnectionData(HttpWebRequest request)
		{
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000B2E RID: 2862 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700022A")]
		public HttpWebRequest request
		{
			[Token(Token = "0x6000B2D")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000B2E")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000B2F RID: 2863 RVA: 0x00005F88 File Offset: 0x00004188
		// (set) Token: 0x06000B30 RID: 2864 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700022B")]
		public ReadState ReadState
		{
			[Token(Token = "0x6000B2F")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return ReadState.None;
			}
			[Token(Token = "0x6000B30")]
			[Address(RVA = "0x54BD70", Offset = "0x54B170", VA = "0x1054BD70")]
			set
			{
			}
		}

		// Token: 0x040007AF RID: 1967
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40007AF")]
		private HttpWebRequest _request;

		// Token: 0x040007B0 RID: 1968
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40007B0")]
		public int StatusCode;

		// Token: 0x040007B1 RID: 1969
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007B1")]
		public string StatusDescription;

		// Token: 0x040007B2 RID: 1970
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40007B2")]
		public WebHeaderCollection Headers;

		// Token: 0x040007B3 RID: 1971
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40007B3")]
		public Version Version;

		// Token: 0x040007B4 RID: 1972
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40007B4")]
		public Version ProxyVersion;

		// Token: 0x040007B5 RID: 1973
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40007B5")]
		public Stream stream;

		// Token: 0x040007B6 RID: 1974
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40007B6")]
		public string[] Challenge;

		// Token: 0x040007B7 RID: 1975
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40007B7")]
		private ReadState _readState;
	}
}
