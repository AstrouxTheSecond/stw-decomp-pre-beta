using System;
using System.Collections;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Provides a set of properties and methods that are used to manage cookies. This class cannot be inherited.</summary>
	// Token: 0x0200019A RID: 410
	[Token(Token = "0x200019A")]
	[Serializable]
	public sealed class Cookie
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Cookie" /> class.</summary>
		// Token: 0x060008B0 RID: 2224 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008B0")]
		[Address(RVA = "0x844DF0", Offset = "0x8441F0", VA = "0x10844DF0")]
		public Cookie()
		{
		}

		/// <summary>Gets or sets a comment that the server can add to a <see cref="T:System.Net.Cookie" />.</summary>
		/// <returns>An optional comment to document intended usage for this <see cref="T:System.Net.Cookie" />.</returns>
		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060008B2 RID: 2226 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000178")]
		public string Comment
		{
			[Token(Token = "0x60008B1")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60008B2")]
			[Address(RVA = "0x8451F0", Offset = "0x8445F0", VA = "0x108451F0")]
			set
			{
			}
		}

		/// <summary>Gets or sets a URI comment that the server can provide with a <see cref="T:System.Net.Cookie" />.</summary>
		/// <returns>An optional comment that represents the intended usage of the URI reference for this <see cref="T:System.Net.Cookie" />. The value must conform to URI format.</returns>
		// Token: 0x17000179 RID: 377
		// (set) Token: 0x060008B3 RID: 2227 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000179")]
		public Uri CommentUri
		{
			[Token(Token = "0x60008B3")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		/// <summary>Determines whether a page script or other active content can access this cookie.</summary>
		/// <returns>Boolean value that determines whether a page script or other active content can access this cookie.</returns>
		// Token: 0x1700017A RID: 378
		// (set) Token: 0x060008B4 RID: 2228 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700017A")]
		public bool HttpOnly
		{
			[Token(Token = "0x60008B4")]
			[Address(RVA = "0x8452B0", Offset = "0x8446B0", VA = "0x108452B0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the discard flag set by the server.</summary>
		/// <returns>
		///   <see langword="true" /> if the client is to discard the <see cref="T:System.Net.Cookie" /> at the end of the current session; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700017B RID: 379
		// (set) Token: 0x060008B5 RID: 2229 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700017B")]
		public bool Discard
		{
			[Token(Token = "0x60008B5")]
			[Address(RVA = "0x366740", Offset = "0x365B40", VA = "0x10366740")]
			set
			{
			}
		}

		/// <summary>Gets or sets the URI for which the <see cref="T:System.Net.Cookie" /> is valid.</summary>
		/// <returns>The URI for which the <see cref="T:System.Net.Cookie" /> is valid.</returns>
		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060008B6 RID: 2230 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060008B7 RID: 2231 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700017C")]
		public string Domain
		{
			[Token(Token = "0x60008B6")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
			[Token(Token = "0x60008B7")]
			[Address(RVA = "0x845230", Offset = "0x844630", VA = "0x10845230")]
			set
			{
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060008B8 RID: 2232 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700017D")]
		private string _Domain
		{
			[Token(Token = "0x60008B8")]
			[Address(RVA = "0x844FC0", Offset = "0x8443C0", VA = "0x10844FC0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the current state of the <see cref="T:System.Net.Cookie" />.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Net.Cookie" /> has expired; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060008B9 RID: 2233 RVA: 0x00005070 File Offset: 0x00003270
		[Token(Token = "0x1700017E")]
		public bool Expired
		{
			[Token(Token = "0x60008B9")]
			[Address(RVA = "0x844EF0", Offset = "0x8442F0", VA = "0x10844EF0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the expiration date and time for the <see cref="T:System.Net.Cookie" /> as a <see cref="T:System.DateTime" />.</summary>
		/// <returns>The expiration date and time for the <see cref="T:System.Net.Cookie" /> as a <see cref="T:System.DateTime" /> instance.</returns>
		// Token: 0x1700017F RID: 383
		// (set) Token: 0x060008BA RID: 2234 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700017F")]
		public DateTime Expires
		{
			[Token(Token = "0x60008BA")]
			[Address(RVA = "0x845290", Offset = "0x844690", VA = "0x10845290")]
			set
			{
			}
		}

		/// <summary>Gets or sets the name for the <see cref="T:System.Net.Cookie" />.</summary>
		/// <returns>The name for the <see cref="T:System.Net.Cookie" />.</returns>
		/// <exception cref="T:System.Net.CookieException">The value specified for a set operation is <see langword="null" /> or the empty string  
		/// -or-
		///  The value specified for a set operation contained an illegal character. The following characters must not be used inside the <see cref="P:System.Net.Cookie.Name" /> property: equal sign, semicolon, comma, newline (\n), return (\r), tab (\t), and space character. The dollar sign character ("$") cannot be the first character.</exception>
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060008BB RID: 2235 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000180")]
		public string Name
		{
			[Token(Token = "0x60008BB")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return null;
			}
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x00005088 File Offset: 0x00003288
		[Token(Token = "0x60008BC")]
		[Address(RVA = "0x843CA0", Offset = "0x8430A0", VA = "0x10843CA0")]
		internal bool InternalSetName(string value)
		{
			return default(bool);
		}

		/// <summary>Gets or sets the URIs to which the <see cref="T:System.Net.Cookie" /> applies.</summary>
		/// <returns>The URIs to which the <see cref="T:System.Net.Cookie" /> applies.</returns>
		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060008BD RID: 2237 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060008BE RID: 2238 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000181")]
		public string Path
		{
			[Token(Token = "0x60008BD")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60008BE")]
			[Address(RVA = "0x8452C0", Offset = "0x8446C0", VA = "0x108452C0")]
			set
			{
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000182")]
		private string _Path
		{
			[Token(Token = "0x60008BF")]
			[Address(RVA = "0x845050", Offset = "0x844450", VA = "0x10845050")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060008C0 RID: 2240 RVA: 0x000050A0 File Offset: 0x000032A0
		[Token(Token = "0x17000183")]
		internal bool Plain
		{
			[Token(Token = "0x60008C0")]
			[Address(RVA = "0x844FB0", Offset = "0x8443B0", VA = "0x10844FB0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x000050B8 File Offset: 0x000032B8
		[Token(Token = "0x60008C1")]
		[Address(RVA = "0x843D70", Offset = "0x843170", VA = "0x10843D70")]
		private static bool IsDomainEqualToHost(string domain, string host)
		{
			return default(bool);
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x000050D0 File Offset: 0x000032D0
		[Token(Token = "0x60008C2")]
		[Address(RVA = "0x8442E0", Offset = "0x8436E0", VA = "0x108442E0")]
		internal bool VerifySetDefaults(CookieVariant variant, Uri uri, bool isLocalDomain, string localDomain, bool set_default, bool isThrow)
		{
			return default(bool);
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x000050E8 File Offset: 0x000032E8
		[Token(Token = "0x60008C3")]
		[Address(RVA = "0x843800", Offset = "0x842C00", VA = "0x10843800")]
		private static bool DomainCharsTest(string name)
		{
			return default(bool);
		}

		/// <summary>Gets or sets a list of TCP ports that the <see cref="T:System.Net.Cookie" /> applies to.</summary>
		/// <returns>The list of TCP ports that the <see cref="T:System.Net.Cookie" /> applies to.</returns>
		/// <exception cref="T:System.Net.CookieException">The value specified for a set operation could not be parsed or is not enclosed in double quotes.</exception>
		// Token: 0x17000184 RID: 388
		// (set) Token: 0x060008C4 RID: 2244 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000184")]
		public string Port
		{
			[Token(Token = "0x60008C4")]
			[Address(RVA = "0x845310", Offset = "0x844710", VA = "0x10845310")]
			set
			{
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060008C5 RID: 2245 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000185")]
		internal int[] PortList
		{
			[Token(Token = "0x60008C5")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060008C6 RID: 2246 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000186")]
		private string _Port
		{
			[Token(Token = "0x60008C6")]
			[Address(RVA = "0x8450C0", Offset = "0x8444C0", VA = "0x108450C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the security level of a <see cref="T:System.Net.Cookie" />.</summary>
		/// <returns>
		///   <see langword="true" /> if the client is only to return the cookie in subsequent requests if those requests use Secure Hypertext Transfer Protocol (HTTPS); otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x00005100 File Offset: 0x00003300
		// (set) Token: 0x060008C8 RID: 2248 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000187")]
		public bool Secure
		{
			[Token(Token = "0x60008C7")]
			[Address(RVA = "0x4A2000", Offset = "0x4A1400", VA = "0x104A2000")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60008C8")]
			[Address(RVA = "0x4A2010", Offset = "0x4A1410", VA = "0x104A2010")]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see cref="P:System.Net.Cookie.Value" /> for the <see cref="T:System.Net.Cookie" />.</summary>
		/// <returns>The <see cref="P:System.Net.Cookie.Value" /> for the <see cref="T:System.Net.Cookie" />.</returns>
		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060008C9 RID: 2249 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060008CA RID: 2250 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000188")]
		public string Value
		{
			[Token(Token = "0x60008C9")]
			[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370")]
			get
			{
				return null;
			}
			[Token(Token = "0x60008CA")]
			[Address(RVA = "0x8455A0", Offset = "0x8449A0", VA = "0x108455A0")]
			set
			{
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060008CB RID: 2251 RVA: 0x00005118 File Offset: 0x00003318
		[Token(Token = "0x17000189")]
		internal CookieVariant Variant
		{
			[Token(Token = "0x60008CB")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return CookieVariant.Unknown;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060008CC RID: 2252 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700018A")]
		internal string DomainKey
		{
			[Token(Token = "0x60008CC")]
			[Address(RVA = "0x844ED0", Offset = "0x8442D0", VA = "0x10844ED0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the version of HTTP state maintenance to which the cookie conforms.</summary>
		/// <returns>The version of HTTP state maintenance to which the cookie conforms.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified for a version is not allowed.</exception>
		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060008CD RID: 2253 RVA: 0x00005130 File Offset: 0x00003330
		// (set) Token: 0x060008CE RID: 2254 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700018B")]
		public int Version
		{
			[Token(Token = "0x60008CD")]
			[Address(RVA = "0x1DD420", Offset = "0x1DC820", VA = "0x101DD420")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60008CE")]
			[Address(RVA = "0x8455F0", Offset = "0x8449F0", VA = "0x108455F0")]
			set
			{
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700018C")]
		private string _Version
		{
			[Token(Token = "0x60008CF")]
			[Address(RVA = "0x845150", Offset = "0x844550", VA = "0x10845150")]
			get
			{
				return null;
			}
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008D0")]
		[Address(RVA = "0x843930", Offset = "0x842D30", VA = "0x10843930")]
		internal static IComparer GetComparer()
		{
			return null;
		}

		/// <summary>Overrides the <see cref="M:System.Object.Equals(System.Object)" /> method.</summary>
		/// <param name="comparand">A reference to a <see cref="T:System.Net.Cookie" />.</param>
		/// <returns>Returns <see langword="true" /> if the <see cref="T:System.Net.Cookie" /> is equal to <paramref name="comparand" />. Two <see cref="T:System.Net.Cookie" /> instances are equal if their <see cref="P:System.Net.Cookie.Name" />, <see cref="P:System.Net.Cookie.Value" />, <see cref="P:System.Net.Cookie.Path" />, <see cref="P:System.Net.Cookie.Domain" />, and <see cref="P:System.Net.Cookie.Version" /> properties are equal. <see cref="P:System.Net.Cookie.Name" /> and <see cref="P:System.Net.Cookie.Domain" /> string comparisons are case-insensitive.</returns>
		// Token: 0x060008D1 RID: 2257 RVA: 0x00005148 File Offset: 0x00003348
		[Token(Token = "0x60008D1")]
		[Address(RVA = "0x843870", Offset = "0x842C70", VA = "0x10843870", Slot = "0")]
		public override bool Equals(object comparand)
		{
			return default(bool);
		}

		/// <summary>Overrides the <see cref="M:System.Object.GetHashCode" /> method.</summary>
		/// <returns>The 32-bit signed integer hash code for this instance.</returns>
		// Token: 0x060008D2 RID: 2258 RVA: 0x00005160 File Offset: 0x00003360
		[Token(Token = "0x60008D2")]
		[Address(RVA = "0x843980", Offset = "0x842D80", VA = "0x10843980", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Overrides the <see cref="M:System.Object.ToString" /> method.</summary>
		/// <returns>Returns a string representation of this <see cref="T:System.Net.Cookie" /> object that is suitable for including in a HTTP Cookie: request header.</returns>
		// Token: 0x060008D3 RID: 2259 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008D3")]
		[Address(RVA = "0x843DE0", Offset = "0x8431E0", VA = "0x10843DE0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60008D4")]
		[Address(RVA = "0x844CF0", Offset = "0x8440F0", VA = "0x10844CF0")]
		static Cookie()
		{
		}

		// Token: 0x0400060B RID: 1547
		[Token(Token = "0x400060B")]
		internal static readonly char[] PortSplitDelimiters;

		// Token: 0x0400060C RID: 1548
		[Token(Token = "0x400060C")]
		internal static readonly char[] Reserved2Name;

		// Token: 0x0400060D RID: 1549
		[Token(Token = "0x400060D")]
		internal static readonly char[] Reserved2Value;

		// Token: 0x0400060E RID: 1550
		[Token(Token = "0x400060E")]
		private static Comparer staticComparer;

		// Token: 0x0400060F RID: 1551
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400060F")]
		private string m_comment;

		// Token: 0x04000610 RID: 1552
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000610")]
		private Uri m_commentUri;

		// Token: 0x04000611 RID: 1553
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000611")]
		private CookieVariant m_cookieVariant;

		// Token: 0x04000612 RID: 1554
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000612")]
		private bool m_discard;

		// Token: 0x04000613 RID: 1555
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000613")]
		private string m_domain;

		// Token: 0x04000614 RID: 1556
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000614")]
		private bool m_domain_implicit;

		// Token: 0x04000615 RID: 1557
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000615")]
		private DateTime m_expires;

		// Token: 0x04000616 RID: 1558
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000616")]
		private string m_name;

		// Token: 0x04000617 RID: 1559
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000617")]
		private string m_path;

		// Token: 0x04000618 RID: 1560
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000618")]
		private bool m_path_implicit;

		// Token: 0x04000619 RID: 1561
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000619")]
		private string m_port;

		// Token: 0x0400061A RID: 1562
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400061A")]
		private bool m_port_implicit;

		// Token: 0x0400061B RID: 1563
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400061B")]
		private int[] m_port_list;

		// Token: 0x0400061C RID: 1564
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400061C")]
		private bool m_secure;

		// Token: 0x0400061D RID: 1565
		[FieldOffset(Offset = "0x41")]
		[Token(Token = "0x400061D")]
		[OptionalField]
		private bool m_httpOnly;

		// Token: 0x0400061E RID: 1566
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400061E")]
		private DateTime m_timeStamp;

		// Token: 0x0400061F RID: 1567
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400061F")]
		private string m_value;

		// Token: 0x04000620 RID: 1568
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000620")]
		private int m_version;

		// Token: 0x04000621 RID: 1569
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000621")]
		private string m_domainKey;

		// Token: 0x04000622 RID: 1570
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000622")]
		internal bool IsQuotedVersion;

		// Token: 0x04000623 RID: 1571
		[FieldOffset(Offset = "0x5D")]
		[Token(Token = "0x4000623")]
		internal bool IsQuotedDomain;
	}
}
