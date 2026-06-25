using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Parses a new URI scheme. This is an abstract class.</summary>
	// Token: 0x02000083 RID: 131
	[Token(Token = "0x2000083")]
	public abstract class UriParser
	{
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000276 RID: 630 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000066")]
		internal string SchemeName
		{
			[Token(Token = "0x6000276")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000277 RID: 631 RVA: 0x00002DA8 File Offset: 0x00000FA8
		[Token(Token = "0x17000067")]
		internal int DefaultPort
		{
			[Token(Token = "0x6000277")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return 0;
			}
		}

		/// <summary>Invoked by a <see cref="T:System.Uri" /> constructor to get a <see cref="T:System.UriParser" /> instance</summary>
		/// <returns>A <see cref="T:System.UriParser" /> for the constructed <see cref="T:System.Uri" />.</returns>
		// Token: 0x06000278 RID: 632 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000278")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "4")]
		protected virtual UriParser OnNewUri()
		{
			return null;
		}

		/// <summary>Initialize the state of the parser and validate the URI.</summary>
		/// <param name="uri">The T:System.Uri to validate.</param>
		/// <param name="parsingError">Validation errors, if any.</param>
		// Token: 0x06000279 RID: 633 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000279")]
		[Address(RVA = "0xD47A20", Offset = "0xD46E20", VA = "0x10D47A20", Slot = "5")]
		protected virtual void InitializeAndValidate(Uri uri, out UriFormatException parsingError)
		{
		}

		/// <summary>Called by <see cref="T:System.Uri" /> constructors and <see cref="Overload:System.Uri.TryCreate" /> to resolve a relative URI.</summary>
		/// <param name="baseUri">A base URI.</param>
		/// <param name="relativeUri">A relative URI.</param>
		/// <param name="parsingError">Errors during the resolve process, if any.</param>
		/// <returns>The string of the resolved relative <see cref="T:System.Uri" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="baseUri" /> parameter is not an absolute <see cref="T:System.Uri" />  
		/// -or-
		///  <paramref name="baseUri" /> parameter requires user-driven parsing.</exception>
		// Token: 0x0600027A RID: 634 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600027A")]
		[Address(RVA = "0xD47C50", Offset = "0xD47050", VA = "0x10D47C50", Slot = "6")]
		protected virtual string Resolve(Uri baseUri, Uri relativeUri, out UriFormatException parsingError)
		{
			return null;
		}

		/// <summary>Gets the components from a URI.</summary>
		/// <param name="uri">The URI to parse.</param>
		/// <param name="components">The <see cref="T:System.UriComponents" /> to retrieve from <paramref name="uri" />.</param>
		/// <param name="format">One of the <see cref="T:System.UriFormat" /> values that controls how special characters are escaped.</param>
		/// <returns>A string that contains the components.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="uriFormat" /> is invalid.  
		/// -or-
		///  <paramref name="uriComponents" /> is not a combination of valid <see cref="T:System.UriComponents" /> values.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="uri" /> requires user-driven parsing  
		/// -or-
		///  <paramref name="uri" /> is not an absolute URI. Relative URIs cannot be used with this method.</exception>
		// Token: 0x0600027B RID: 635 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600027B")]
		[Address(RVA = "0xD47770", Offset = "0xD46B70", VA = "0x10D47770", Slot = "7")]
		protected virtual string GetComponents(Uri uri, UriComponents components, UriFormat format)
		{
			return null;
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600027C RID: 636 RVA: 0x00002DC0 File Offset: 0x00000FC0
		[Token(Token = "0x17000068")]
		internal static bool ShouldUseLegacyV2Quirks
		{
			[Token(Token = "0x600027C")]
			[Address(RVA = "0xD485D0", Offset = "0xD479D0", VA = "0x10D485D0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600027D")]
		[Address(RVA = "0xD47DE0", Offset = "0xD471E0", VA = "0x10D47DE0")]
		static UriParser()
		{
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600027E RID: 638 RVA: 0x00002DD8 File Offset: 0x00000FD8
		[Token(Token = "0x17000069")]
		internal UriSyntaxFlags Flags
		{
			[Token(Token = "0x600027E")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return UriSyntaxFlags.None;
			}
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00002DF0 File Offset: 0x00000FF0
		[Token(Token = "0x600027F")]
		[Address(RVA = "0xD47C00", Offset = "0xD47000", VA = "0x10D47C00")]
		internal bool NotAny(UriSyntaxFlags flags)
		{
			return default(bool);
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00002E08 File Offset: 0x00001008
		[Token(Token = "0x6000280")]
		[Address(RVA = "0xD479D0", Offset = "0xD46DD0", VA = "0x10D479D0")]
		internal bool InFact(UriSyntaxFlags flags)
		{
			return default(bool);
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00002E20 File Offset: 0x00001020
		[Token(Token = "0x6000281")]
		[Address(RVA = "0xD47B60", Offset = "0xD46F60", VA = "0x10D47B60")]
		internal bool IsAllSet(UriSyntaxFlags flags)
		{
			return default(bool);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x00002E38 File Offset: 0x00001038
		[Token(Token = "0x6000282")]
		[Address(RVA = "0xD47BB0", Offset = "0xD46FB0", VA = "0x10D47BB0")]
		private bool IsFullMatch(UriSyntaxFlags flags, UriSyntaxFlags expected)
		{
			return default(bool);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000283")]
		[Address(RVA = "0xD48570", Offset = "0xD47970", VA = "0x10D48570")]
		internal UriParser(UriSyntaxFlags flags)
		{
		}

		// Token: 0x06000284 RID: 644 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000284")]
		[Address(RVA = "0xD474D0", Offset = "0xD468D0", VA = "0x10D474D0")]
		internal static UriParser FindOrFetchAsUnknownV1Syntax(string lwrCaseScheme)
		{
			return null;
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000285")]
		[Address(RVA = "0xD47910", Offset = "0xD46D10", VA = "0x10D47910")]
		internal static UriParser GetSyntax(string lwrCaseScheme)
		{
			return null;
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000286 RID: 646 RVA: 0x00002E50 File Offset: 0x00001050
		[Token(Token = "0x1700006A")]
		internal bool IsSimple
		{
			[Token(Token = "0x6000286")]
			[Address(RVA = "0xD485C0", Offset = "0xD479C0", VA = "0x10D485C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000287")]
		[Address(RVA = "0xD47AB0", Offset = "0xD46EB0", VA = "0x10D47AB0")]
		internal UriParser InternalOnNewUri()
		{
			return null;
		}

		// Token: 0x06000288 RID: 648 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000288")]
		[Address(RVA = "0xD47B30", Offset = "0xD46F30", VA = "0x10D47B30")]
		internal void InternalValidate(Uri thisUri, out UriFormatException parsingError)
		{
		}

		// Token: 0x06000289 RID: 649 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000289")]
		[Address(RVA = "0xD47B00", Offset = "0xD46F00", VA = "0x10D47B00")]
		internal string InternalResolve(Uri thisBaseUri, Uri uriLink, out UriFormatException parsingError)
		{
			return null;
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600028A")]
		[Address(RVA = "0x5591C0", Offset = "0x5585C0", VA = "0x105591C0")]
		internal string InternalGetComponents(Uri thisUri, UriComponents uriComponents, UriFormat uriFormat)
		{
			return null;
		}

		// Token: 0x040001E9 RID: 489
		[Token(Token = "0x40001E9")]
		private const UriSyntaxFlags SchemeOnlyFlags = UriSyntaxFlags.MayHavePath;

		// Token: 0x040001EA RID: 490
		[Token(Token = "0x40001EA")]
		private static readonly Dictionary<string, UriParser> m_Table;

		// Token: 0x040001EB RID: 491
		[Token(Token = "0x40001EB")]
		private static Dictionary<string, UriParser> m_TempTable;

		// Token: 0x040001EC RID: 492
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001EC")]
		private UriSyntaxFlags m_Flags;

		// Token: 0x040001ED RID: 493
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001ED")]
		private UriSyntaxFlags m_UpdatableFlags;

		// Token: 0x040001EE RID: 494
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001EE")]
		private bool m_UpdatableFlagsUsed;

		// Token: 0x040001EF RID: 495
		[Token(Token = "0x40001EF")]
		private const UriSyntaxFlags c_UpdatableFlags = UriSyntaxFlags.UnEscapeDotsAndSlashes;

		// Token: 0x040001F0 RID: 496
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001F0")]
		private int m_Port;

		// Token: 0x040001F1 RID: 497
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001F1")]
		private string m_Scheme;

		// Token: 0x040001F2 RID: 498
		[Token(Token = "0x40001F2")]
		internal const int NoDefaultPort = -1;

		// Token: 0x040001F3 RID: 499
		[Token(Token = "0x40001F3")]
		private const int c_InitialTableSize = 25;

		// Token: 0x040001F4 RID: 500
		[Token(Token = "0x40001F4")]
		internal static UriParser HttpUri;

		// Token: 0x040001F5 RID: 501
		[Token(Token = "0x40001F5")]
		internal static UriParser HttpsUri;

		// Token: 0x040001F6 RID: 502
		[Token(Token = "0x40001F6")]
		internal static UriParser WsUri;

		// Token: 0x040001F7 RID: 503
		[Token(Token = "0x40001F7")]
		internal static UriParser WssUri;

		// Token: 0x040001F8 RID: 504
		[Token(Token = "0x40001F8")]
		internal static UriParser FtpUri;

		// Token: 0x040001F9 RID: 505
		[Token(Token = "0x40001F9")]
		internal static UriParser FileUri;

		// Token: 0x040001FA RID: 506
		[Token(Token = "0x40001FA")]
		internal static UriParser GopherUri;

		// Token: 0x040001FB RID: 507
		[Token(Token = "0x40001FB")]
		internal static UriParser NntpUri;

		// Token: 0x040001FC RID: 508
		[Token(Token = "0x40001FC")]
		internal static UriParser NewsUri;

		// Token: 0x040001FD RID: 509
		[Token(Token = "0x40001FD")]
		internal static UriParser MailToUri;

		// Token: 0x040001FE RID: 510
		[Token(Token = "0x40001FE")]
		internal static UriParser UuidUri;

		// Token: 0x040001FF RID: 511
		[Token(Token = "0x40001FF")]
		internal static UriParser TelnetUri;

		// Token: 0x04000200 RID: 512
		[Token(Token = "0x4000200")]
		internal static UriParser LdapUri;

		// Token: 0x04000201 RID: 513
		[Token(Token = "0x4000201")]
		internal static UriParser NetTcpUri;

		// Token: 0x04000202 RID: 514
		[Token(Token = "0x4000202")]
		internal static UriParser NetPipeUri;

		// Token: 0x04000203 RID: 515
		[Token(Token = "0x4000203")]
		internal static UriParser VsMacrosUri;

		// Token: 0x04000204 RID: 516
		[Token(Token = "0x4000204")]
		private static readonly UriParser.UriQuirksVersion s_QuirksVersion;

		// Token: 0x04000205 RID: 517
		[Token(Token = "0x4000205")]
		private const int c_MaxCapacity = 512;

		// Token: 0x04000206 RID: 518
		[Token(Token = "0x4000206")]
		private const UriSyntaxFlags UnknownV1SyntaxFlags = UriSyntaxFlags.OptionalAuthority | UriSyntaxFlags.MayHaveUserInfo | UriSyntaxFlags.MayHavePort | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveQuery | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowEmptyHost | UriSyntaxFlags.AllowUncHost | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.V1_UnknownUri | UriSyntaxFlags.AllowDOSPath | UriSyntaxFlags.PathIsRooted | UriSyntaxFlags.ConvertPathSlashes | UriSyntaxFlags.CompressPath | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing;

		// Token: 0x04000207 RID: 519
		[Token(Token = "0x4000207")]
		private static readonly UriSyntaxFlags HttpSyntaxFlags;

		// Token: 0x04000208 RID: 520
		[Token(Token = "0x4000208")]
		private const UriSyntaxFlags FtpSyntaxFlags = UriSyntaxFlags.MustHaveAuthority | UriSyntaxFlags.MayHaveUserInfo | UriSyntaxFlags.MayHavePort | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowUncHost | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.PathIsRooted | UriSyntaxFlags.ConvertPathSlashes | UriSyntaxFlags.CompressPath | UriSyntaxFlags.CanonicalizeAsFilePath | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing;

		// Token: 0x04000209 RID: 521
		[Token(Token = "0x4000209")]
		private static readonly UriSyntaxFlags FileSyntaxFlags;

		// Token: 0x0400020A RID: 522
		[Token(Token = "0x400020A")]
		private const UriSyntaxFlags VsmacrosSyntaxFlags = UriSyntaxFlags.MustHaveAuthority | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowEmptyHost | UriSyntaxFlags.AllowUncHost | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.FileLikeUri | UriSyntaxFlags.AllowDOSPath | UriSyntaxFlags.ConvertPathSlashes | UriSyntaxFlags.CompressPath | UriSyntaxFlags.CanonicalizeAsFilePath | UriSyntaxFlags.UnEscapeDotsAndSlashes | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing;

		// Token: 0x0400020B RID: 523
		[Token(Token = "0x400020B")]
		private const UriSyntaxFlags GopherSyntaxFlags = UriSyntaxFlags.MustHaveAuthority | UriSyntaxFlags.MayHaveUserInfo | UriSyntaxFlags.MayHavePort | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowUncHost | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.PathIsRooted | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing;

		// Token: 0x0400020C RID: 524
		[Token(Token = "0x400020C")]
		private const UriSyntaxFlags NewsSyntaxFlags = UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowIriParsing;

		// Token: 0x0400020D RID: 525
		[Token(Token = "0x400020D")]
		private const UriSyntaxFlags NntpSyntaxFlags = UriSyntaxFlags.MustHaveAuthority | UriSyntaxFlags.MayHaveUserInfo | UriSyntaxFlags.MayHavePort | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowUncHost | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.PathIsRooted | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing;

		// Token: 0x0400020E RID: 526
		[Token(Token = "0x400020E")]
		private const UriSyntaxFlags TelnetSyntaxFlags = UriSyntaxFlags.MustHaveAuthority | UriSyntaxFlags.MayHaveUserInfo | UriSyntaxFlags.MayHavePort | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowUncHost | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.PathIsRooted | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing;

		// Token: 0x0400020F RID: 527
		[Token(Token = "0x400020F")]
		private const UriSyntaxFlags LdapSyntaxFlags = UriSyntaxFlags.MustHaveAuthority | UriSyntaxFlags.MayHaveUserInfo | UriSyntaxFlags.MayHavePort | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveQuery | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowEmptyHost | UriSyntaxFlags.AllowUncHost | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.PathIsRooted | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing;

		// Token: 0x04000210 RID: 528
		[Token(Token = "0x4000210")]
		private const UriSyntaxFlags MailtoSyntaxFlags = UriSyntaxFlags.MayHaveUserInfo | UriSyntaxFlags.MayHavePort | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveQuery | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowEmptyHost | UriSyntaxFlags.AllowUncHost | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.MailToLikeUri | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing;

		// Token: 0x04000211 RID: 529
		[Token(Token = "0x4000211")]
		private const UriSyntaxFlags NetPipeSyntaxFlags = UriSyntaxFlags.MustHaveAuthority | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveQuery | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.PathIsRooted | UriSyntaxFlags.ConvertPathSlashes | UriSyntaxFlags.CompressPath | UriSyntaxFlags.CanonicalizeAsFilePath | UriSyntaxFlags.UnEscapeDotsAndSlashes | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing;

		// Token: 0x04000212 RID: 530
		[Token(Token = "0x4000212")]
		private const UriSyntaxFlags NetTcpSyntaxFlags = UriSyntaxFlags.MustHaveAuthority | UriSyntaxFlags.MayHavePort | UriSyntaxFlags.MayHavePath | UriSyntaxFlags.MayHaveQuery | UriSyntaxFlags.MayHaveFragment | UriSyntaxFlags.AllowDnsHost | UriSyntaxFlags.AllowIPv4Host | UriSyntaxFlags.AllowIPv6Host | UriSyntaxFlags.PathIsRooted | UriSyntaxFlags.ConvertPathSlashes | UriSyntaxFlags.CompressPath | UriSyntaxFlags.CanonicalizeAsFilePath | UriSyntaxFlags.UnEscapeDotsAndSlashes | UriSyntaxFlags.AllowIdn | UriSyntaxFlags.AllowIriParsing;

		// Token: 0x02000084 RID: 132
		[Token(Token = "0x2000084")]
		private enum UriQuirksVersion
		{
			// Token: 0x04000214 RID: 532
			[Token(Token = "0x4000214")]
			V2 = 2,
			// Token: 0x04000215 RID: 533
			[Token(Token = "0x4000215")]
			V3
		}

		// Token: 0x02000085 RID: 133
		[Token(Token = "0x2000085")]
		private class BuiltInUriParser : UriParser
		{
			// Token: 0x0600028B RID: 651 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600028B")]
			[Address(RVA = "0x106EB70", Offset = "0x106DF70", VA = "0x1106EB70")]
			internal BuiltInUriParser(string lwrCaseScheme, int defaultPort, UriSyntaxFlags syntaxFlags)
			{
			}
		}
	}
}
