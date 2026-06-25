using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x0200019C RID: 412
	[Token(Token = "0x200019C")]
	internal class CookieTokenizer
	{
		// Token: 0x060008D5 RID: 2261 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008D5")]
		[Address(RVA = "0x603D80", Offset = "0x603180", VA = "0x10603D80")]
		internal CookieTokenizer(string tokenStream)
		{
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060008D6 RID: 2262 RVA: 0x00005178 File Offset: 0x00003378
		// (set) Token: 0x060008D7 RID: 2263 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700018D")]
		internal bool EndOfCookie
		{
			[Token(Token = "0x60008D6")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60008D7")]
			[Address(RVA = "0x394360", Offset = "0x393760", VA = "0x10394360")]
			set
			{
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060008D8 RID: 2264 RVA: 0x00005190 File Offset: 0x00003390
		[Token(Token = "0x1700018E")]
		internal bool Eof
		{
			[Token(Token = "0x60008D8")]
			[Address(RVA = "0x603DB0", Offset = "0x6031B0", VA = "0x10603DB0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060008D9 RID: 2265 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060008DA RID: 2266 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700018F")]
		internal string Name
		{
			[Token(Token = "0x60008D9")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
			[Token(Token = "0x60008DA")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
			set
			{
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060008DB RID: 2267 RVA: 0x000051A8 File Offset: 0x000033A8
		// (set) Token: 0x060008DC RID: 2268 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000190")]
		internal bool Quoted
		{
			[Token(Token = "0x60008DB")]
			[Address(RVA = "0x1A2100", Offset = "0x1A1500", VA = "0x101A2100")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60008DC")]
			[Address(RVA = "0x498B00", Offset = "0x497F00", VA = "0x10498B00")]
			set
			{
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060008DD RID: 2269 RVA: 0x000051C0 File Offset: 0x000033C0
		// (set) Token: 0x060008DE RID: 2270 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000191")]
		internal CookieToken Token
		{
			[Token(Token = "0x60008DD")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return CookieToken.Nothing;
			}
			[Token(Token = "0x60008DE")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			set
			{
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060008DF RID: 2271 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060008E0 RID: 2272 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000192")]
		internal string Value
		{
			[Token(Token = "0x60008DF")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60008E0")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			set
			{
			}
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008E1")]
		[Address(RVA = "0x603460", Offset = "0x602860", VA = "0x10603460")]
		internal string Extract()
		{
			return null;
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x000051D8 File Offset: 0x000033D8
		[Token(Token = "0x60008E2")]
		[Address(RVA = "0x6034D0", Offset = "0x6028D0", VA = "0x106034D0")]
		internal CookieToken FindNext(bool ignoreComma, bool ignoreEquals)
		{
			return CookieToken.Nothing;
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x000051F0 File Offset: 0x000033F0
		[Token(Token = "0x60008E3")]
		[Address(RVA = "0x603740", Offset = "0x602B40", VA = "0x10603740")]
		internal CookieToken Next(bool first, bool parseResponseCookies)
		{
			return CookieToken.Nothing;
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008E4")]
		[Address(RVA = "0x603880", Offset = "0x602C80", VA = "0x10603880")]
		internal void Reset()
		{
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x00005208 File Offset: 0x00003408
		[Token(Token = "0x60008E5")]
		[Address(RVA = "0x6038E0", Offset = "0x602CE0", VA = "0x106038E0")]
		internal CookieToken TokenFromName(bool parseResponseCookies)
		{
			return CookieToken.Nothing;
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60008E6")]
		[Address(RVA = "0x603AA0", Offset = "0x602EA0", VA = "0x10603AA0")]
		static CookieTokenizer()
		{
		}

		// Token: 0x04000639 RID: 1593
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000639")]
		private bool m_eofCookie;

		// Token: 0x0400063A RID: 1594
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400063A")]
		private int m_index;

		// Token: 0x0400063B RID: 1595
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400063B")]
		private int m_length;

		// Token: 0x0400063C RID: 1596
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400063C")]
		private string m_name;

		// Token: 0x0400063D RID: 1597
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400063D")]
		private bool m_quoted;

		// Token: 0x0400063E RID: 1598
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400063E")]
		private int m_start;

		// Token: 0x0400063F RID: 1599
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400063F")]
		private CookieToken m_token;

		// Token: 0x04000640 RID: 1600
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000640")]
		private int m_tokenLength;

		// Token: 0x04000641 RID: 1601
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000641")]
		private string m_tokenStream;

		// Token: 0x04000642 RID: 1602
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000642")]
		private string m_value;

		// Token: 0x04000643 RID: 1603
		[Token(Token = "0x4000643")]
		private static CookieTokenizer.RecognizedAttribute[] RecognizedAttributes;

		// Token: 0x04000644 RID: 1604
		[Token(Token = "0x4000644")]
		private static CookieTokenizer.RecognizedAttribute[] RecognizedServerAttributes;

		// Token: 0x0200019D RID: 413
		[Token(Token = "0x200019D")]
		private struct RecognizedAttribute
		{
			// Token: 0x060008E7 RID: 2279 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60008E7")]
			[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
			internal RecognizedAttribute(string name, CookieToken token)
			{
			}

			// Token: 0x17000193 RID: 403
			// (get) Token: 0x060008E8 RID: 2280 RVA: 0x00005220 File Offset: 0x00003420
			[Token(Token = "0x17000193")]
			internal CookieToken Token
			{
				[Token(Token = "0x60008E8")]
				[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
				get
				{
					return CookieToken.Nothing;
				}
			}

			// Token: 0x060008E9 RID: 2281 RVA: 0x00005238 File Offset: 0x00003438
			[Token(Token = "0x60008E9")]
			[Address(RVA = "0x617CD0", Offset = "0x6170D0", VA = "0x10617CD0")]
			internal bool IsEqualTo(string value)
			{
				return default(bool);
			}

			// Token: 0x04000645 RID: 1605
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000645")]
			private string m_name;

			// Token: 0x04000646 RID: 1606
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000646")]
			private CookieToken m_token;
		}
	}
}
