using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Provides a container for a collection of <see cref="T:System.Net.CookieCollection" /> objects.</summary>
	// Token: 0x020001A4 RID: 420
	[Token(Token = "0x20001A4")]
	[Serializable]
	public class CookieContainer
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.CookieContainer" /> class.</summary>
		// Token: 0x06000903 RID: 2307 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000903")]
		[Address(RVA = "0x602B50", Offset = "0x601F50", VA = "0x10602B50")]
		public CookieContainer()
		{
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000904")]
		[Address(RVA = "0x600060", Offset = "0x5FF460", VA = "0x10600060")]
		private void AddRemoveDomain(string key, PathList value)
		{
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000905")]
		[Address(RVA = "0x600180", Offset = "0x5FF580", VA = "0x10600180")]
		internal void Add(Cookie cookie, bool throwOnError)
		{
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x00005310 File Offset: 0x00003510
		[Token(Token = "0x6000906")]
		[Address(RVA = "0x6007F0", Offset = "0x5FFBF0", VA = "0x106007F0")]
		private bool AgeCookies(string domain)
		{
			return default(bool);
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x00005328 File Offset: 0x00003528
		[Token(Token = "0x6000907")]
		[Address(RVA = "0x601FF0", Offset = "0x6013F0", VA = "0x10601FF0")]
		private int ExpireCollection(CookieCollection cc)
		{
			return 0;
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x00005340 File Offset: 0x00003540
		[Token(Token = "0x6000908")]
		[Address(RVA = "0x6026C0", Offset = "0x601AC0", VA = "0x106026C0")]
		internal bool IsLocalDomain(string host)
		{
			return default(bool);
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000909")]
		[Address(RVA = "0x601AC0", Offset = "0x600EC0", VA = "0x10601AC0")]
		internal CookieCollection CookieCutter(Uri uri, string headerName, string setCookieHeader, bool isThrow)
		{
			return null;
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600090A")]
		[Address(RVA = "0x602470", Offset = "0x601870", VA = "0x10602470")]
		internal CookieCollection InternalGetCookies(Uri uri)
		{
			return null;
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600090B")]
		[Address(RVA = "0x601480", Offset = "0x600880", VA = "0x10601480")]
		private void BuildCookieCollectionFromDomainMatches(Uri uri, bool isSecure, int port, CookieCollection cookies, List<string> domainAttribute, bool matchOnlyPlainCookie)
		{
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600090C")]
		[Address(RVA = "0x602920", Offset = "0x601D20", VA = "0x10602920")]
		private void MergeUpdateCollections(CookieCollection destination, CookieCollection source, int port, bool isSecure, bool isPlainOnly)
		{
		}

		/// <summary>Gets the HTTP cookie header that contains the HTTP cookies that represent the <see cref="T:System.Net.Cookie" /> instances that are associated with a specific URI.</summary>
		/// <param name="uri">The URI of the <see cref="T:System.Net.Cookie" /> instances desired.</param>
		/// <returns>An HTTP cookie header, with strings representing <see cref="T:System.Net.Cookie" /> instances delimited by semicolons.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="uri" /> is <see langword="null" />.</exception>
		// Token: 0x0600090D RID: 2317 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600090D")]
		[Address(RVA = "0x602130", Offset = "0x601530", VA = "0x10602130")]
		public string GetCookieHeader(Uri uri)
		{
			return null;
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600090E")]
		[Address(RVA = "0x6021D0", Offset = "0x6015D0", VA = "0x106021D0")]
		internal string GetCookieHeader(Uri uri, out string optCookie2)
		{
			return null;
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600090F")]
		[Address(RVA = "0x602AC0", Offset = "0x601EC0", VA = "0x10602AC0")]
		static CookieContainer()
		{
		}

		// Token: 0x04000658 RID: 1624
		[Token(Token = "0x4000658")]
		private static readonly HeaderVariantInfo[] HeaderInfo;

		// Token: 0x04000659 RID: 1625
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000659")]
		private Hashtable m_domainTable;

		// Token: 0x0400065A RID: 1626
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400065A")]
		private int m_maxCookieSize;

		// Token: 0x0400065B RID: 1627
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400065B")]
		private int m_maxCookies;

		// Token: 0x0400065C RID: 1628
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400065C")]
		private int m_maxCookiesPerDomain;

		// Token: 0x0400065D RID: 1629
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400065D")]
		private int m_count;

		// Token: 0x0400065E RID: 1630
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400065E")]
		private string m_fqdnMyDomain;
	}
}
