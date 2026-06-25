using System;
using System.ComponentModel;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Provides an object representation of a uniform resource identifier (URI) and easy access to the parts of the URI.</summary>
	// Token: 0x02000074 RID: 116
	[Token(Token = "0x2000074")]
	[TypeConverter]
	[Serializable]
	public class Uri : ISerializable
	{
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060001EF RID: 495 RVA: 0x00002850 File Offset: 0x00000A50
		[Token(Token = "0x17000044")]
		private bool IsImplicitFile
		{
			[Token(Token = "0x60001EF")]
			[Address(RVA = "0xD558F0", Offset = "0xD54CF0", VA = "0x10D558F0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x00002868 File Offset: 0x00000A68
		[Token(Token = "0x17000045")]
		private bool IsUncOrDosPath
		{
			[Token(Token = "0x60001F0")]
			[Address(RVA = "0xD559C0", Offset = "0xD54DC0", VA = "0x10D559C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x00002880 File Offset: 0x00000A80
		[Token(Token = "0x17000046")]
		private bool IsDosPath
		{
			[Token(Token = "0x60001F1")]
			[Address(RVA = "0xD55830", Offset = "0xD54C30", VA = "0x10D55830")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x00002898 File Offset: 0x00000A98
		[Token(Token = "0x17000047")]
		private bool IsUncPath
		{
			[Token(Token = "0x60001F2")]
			[Address(RVA = "0xD559E0", Offset = "0xD54DE0", VA = "0x10D559E0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x000028B0 File Offset: 0x00000AB0
		[Token(Token = "0x17000048")]
		private Uri.Flags HostType
		{
			[Token(Token = "0x60001F3")]
			[Address(RVA = "0xD555E0", Offset = "0xD549E0", VA = "0x10D555E0")]
			get
			{
				return Uri.Flags.Zero;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000049")]
		private UriParser Syntax
		{
			[Token(Token = "0x60001F4")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x000028C8 File Offset: 0x00000AC8
		[Token(Token = "0x1700004A")]
		private bool IsNotAbsoluteUri
		{
			[Token(Token = "0x60001F5")]
			[Address(RVA = "0x3EA560", Offset = "0x3E9960", VA = "0x103EA560")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x000028E0 File Offset: 0x00000AE0
		[Token(Token = "0x60001F6")]
		[Address(RVA = "0xD50CC0", Offset = "0xD500C0", VA = "0x10D50CC0")]
		internal static bool IriParsingStatic(UriParser syntax)
		{
			return default(bool);
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x000028F8 File Offset: 0x00000AF8
		[Token(Token = "0x1700004B")]
		private bool AllowIdn
		{
			[Token(Token = "0x60001F7")]
			[Address(RVA = "0xD55030", Offset = "0xD54430", VA = "0x10D55030")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00002910 File Offset: 0x00000B10
		[Token(Token = "0x60001F8")]
		[Address(RVA = "0xD48620", Offset = "0xD47A20", VA = "0x10D48620")]
		private bool AllowIdnStatic(UriParser syntax, Uri.Flags flags)
		{
			return default(bool);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00002928 File Offset: 0x00000B28
		[Token(Token = "0x60001F9")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		private bool IsIntranet(string schemeHost)
		{
			return default(bool);
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001FA RID: 506 RVA: 0x00002940 File Offset: 0x00000B40
		[Token(Token = "0x1700004C")]
		internal bool UserDrivenParsing
		{
			[Token(Token = "0x60001FA")]
			[Address(RVA = "0xD55FB0", Offset = "0xD553B0", VA = "0x10D55FB0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001FB")]
		[Address(RVA = "0xD54010", Offset = "0xD53410", VA = "0x10D54010")]
		private void SetUserDrivenParsing()
		{
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001FC RID: 508 RVA: 0x00002958 File Offset: 0x00000B58
		[Token(Token = "0x1700004D")]
		private ushort SecuredPathIndex
		{
			[Token(Token = "0x60001FC")]
			[Address(RVA = "0xD55F50", Offset = "0xD55350", VA = "0x10D55F50")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00002970 File Offset: 0x00000B70
		[Token(Token = "0x60001FD")]
		[Address(RVA = "0xD50F00", Offset = "0xD50300", VA = "0x10D50F00")]
		private bool NotAny(Uri.Flags flags)
		{
			return default(bool);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00002988 File Offset: 0x00000B88
		[Token(Token = "0x60001FE")]
		[Address(RVA = "0xD4FEF0", Offset = "0xD4F2F0", VA = "0x10D4FEF0")]
		private bool InFact(Uri.Flags flags)
		{
			return default(bool);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x000029A0 File Offset: 0x00000BA0
		[Token(Token = "0x60001FF")]
		[Address(RVA = "0xD54070", Offset = "0xD53470", VA = "0x10D54070")]
		private static bool StaticNotAny(Uri.Flags allFlags, Uri.Flags checkFlags)
		{
			return default(bool);
		}

		// Token: 0x06000200 RID: 512 RVA: 0x000029B8 File Offset: 0x00000BB8
		[Token(Token = "0x6000200")]
		[Address(RVA = "0xD54030", Offset = "0xD53430", VA = "0x10D54030")]
		private static bool StaticInFact(Uri.Flags allFlags, Uri.Flags checkFlags)
		{
			return default(bool);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000201")]
		[Address(RVA = "0xD4CD50", Offset = "0xD4C150", VA = "0x10D4CD50")]
		private Uri.UriInfo EnsureUriInfo()
		{
			return null;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000202")]
		[Address(RVA = "0xD4CD20", Offset = "0xD4C120", VA = "0x10D4CD20")]
		private void EnsureParseRemaining()
		{
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000203")]
		[Address(RVA = "0xD4CCC0", Offset = "0xD4C0C0", VA = "0x10D4CCC0")]
		private void EnsureHostString(bool allowDnsOptimization)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Uri" /> class with the specified URI.</summary>
		/// <param name="uriString">A string that identifies the resource to be represented by the <see cref="T:System.Uri" /> instance. Note that an IPv6 address in string form must be enclosed within brackets. For example, "http://[2607:f8b0:400d:c06::69]".</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="uriString" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.UriFormatException">In the .NET for Windows Store apps or the Portable Class Library, catch the base class exception, <see cref="T:System.FormatException" />, instead.
		///
		///    <paramref name="uriString" /> is empty.  
		/// -or-  
		/// The scheme specified in <paramref name="uriString" /> is not correctly formed. See <see cref="M:System.Uri.CheckSchemeName(System.String)" />.  
		/// -or-  
		/// <paramref name="uriString" /> contains too many slashes.  
		/// -or-  
		/// The password specified in <paramref name="uriString" /> is not valid.  
		/// -or-  
		/// The host name specified in <paramref name="uriString" /> is not valid.  
		/// -or-  
		/// The file name specified in <paramref name="uriString" /> is not valid.  
		/// -or-  
		/// The user name specified in <paramref name="uriString" /> is not valid.  
		/// -or-  
		/// The host or authority name specified in <paramref name="uriString" /> cannot be terminated by backslashes.  
		/// -or-  
		/// The port number specified in <paramref name="uriString" /> is not valid or cannot be parsed.  
		/// -or-  
		/// The length of <paramref name="uriString" /> exceeds 65519 characters.  
		/// -or-  
		/// The length of the scheme specified in <paramref name="uriString" /> exceeds 1023 characters.  
		/// -or-  
		/// There is an invalid character sequence in <paramref name="uriString" />.  
		/// -or-  
		/// The MS-DOS path specified in <paramref name="uriString" /> must start with c:\\.</exception>
		// Token: 0x06000204 RID: 516 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000204")]
		[Address(RVA = "0xD54D20", Offset = "0xD54120", VA = "0x10D54D20")]
		public Uri(string uriString)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Uri" /> class with the specified URI. This constructor allows you to specify if the URI string is a relative URI, absolute URI, or is indeterminate.</summary>
		/// <param name="uriString">A string that identifies the resource to be represented by the <see cref="T:System.Uri" /> instance. Note that an IPv6 address in string form must be enclosed within brackets. For example, "http://[2607:f8b0:400d:c06::69]".</param>
		/// <param name="uriKind">Specifies whether the URI string is a relative URI, absolute URI, or is indeterminate.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="uriKind" /> is invalid.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="uriString" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.UriFormatException">In the .NET for Windows Store apps or the Portable Class Library, catch the base class exception, <see cref="T:System.FormatException" />, instead.
		///
		///    <paramref name="uriString" /> contains a relative URI and <paramref name="uriKind" /> is <see cref="F:System.UriKind.Absolute" />.  
		/// or  
		/// <paramref name="uriString" /> contains an absolute URI and <paramref name="uriKind" /> is <see cref="F:System.UriKind.Relative" />.  
		/// or  
		/// <paramref name="uriString" /> is empty.  
		/// -or-  
		/// The scheme specified in <paramref name="uriString" /> is not correctly formed. See <see cref="M:System.Uri.CheckSchemeName(System.String)" />.  
		/// -or-  
		/// <paramref name="uriString" /> contains too many slashes.  
		/// -or-  
		/// The password specified in <paramref name="uriString" /> is not valid.  
		/// -or-  
		/// The host name specified in <paramref name="uriString" /> is not valid.  
		/// -or-  
		/// The file name specified in <paramref name="uriString" /> is not valid.  
		/// -or-  
		/// The user name specified in <paramref name="uriString" /> is not valid.  
		/// -or-  
		/// The host or authority name specified in <paramref name="uriString" /> cannot be terminated by backslashes.  
		/// -or-  
		/// The port number specified in <paramref name="uriString" /> is not valid or cannot be parsed.  
		/// -or-  
		/// The length of <paramref name="uriString" /> exceeds 65519 characters.  
		/// -or-  
		/// The length of the scheme specified in <paramref name="uriString" /> exceeds 1023 characters.  
		/// -or-  
		/// There is an invalid character sequence in <paramref name="uriString" />.  
		/// -or-  
		/// The MS-DOS path specified in <paramref name="uriString" /> must start with c:\\.</exception>
		// Token: 0x06000205 RID: 517 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000205")]
		[Address(RVA = "0xD54CA0", Offset = "0xD540A0", VA = "0x10D54CA0")]
		public Uri(string uriString, UriKind uriKind)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Uri" /> class based on the specified base URI and relative URI string.</summary>
		/// <param name="baseUri">The base URI.</param>
		/// <param name="relativeUri">The relative URI to add to the base URI.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="baseUri" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="baseUri" /> is not an absolute <see cref="T:System.Uri" /> instance.</exception>
		/// <exception cref="T:System.UriFormatException">In the .NET for Windows Store apps or the Portable Class Library, catch the base class exception, <see cref="T:System.FormatException" />, instead.
		///
		/// The URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" /> is empty or contains only spaces.  
		/// -or-  
		/// The scheme specified in the URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" /> is not valid.  
		/// -or-  
		/// The URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" /> contains too many slashes.  
		/// -or-  
		/// The password specified in the URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" /> is not valid.  
		/// -or-  
		/// The host name specified in the URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" /> is not valid.  
		/// -or-  
		/// The file name specified in the URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" /> is not valid.  
		/// -or-  
		/// The user name specified in the URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" /> is not valid.  
		/// -or-  
		/// The host or authority name specified in the URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" /> cannot be terminated by backslashes.  
		/// -or-  
		/// The port number specified in the URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" /> is not valid or cannot be parsed.  
		/// -or-  
		/// The length of the URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" /> exceeds 65519 characters.  
		/// -or-  
		/// The length of the scheme specified in the URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" /> exceeds 1023 characters.  
		/// -or-  
		/// There is an invalid character sequence in the URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" />.  
		/// -or-  
		/// The MS-DOS path specified in <paramref name="uriString" /> must start with c:\\.</exception>
		// Token: 0x06000206 RID: 518 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000206")]
		[Address(RVA = "0xD549E0", Offset = "0xD53DE0", VA = "0x10D549E0")]
		public Uri(Uri baseUri, string relativeUri)
		{
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000207")]
		[Address(RVA = "0xD4CAC0", Offset = "0xD4BEC0", VA = "0x10D4CAC0")]
		private void CreateUri(Uri baseUri, string relativeUri, bool dontEscape)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Uri" /> class based on the combination of a specified base <see cref="T:System.Uri" /> instance and a relative <see cref="T:System.Uri" /> instance.</summary>
		/// <param name="baseUri">An absolute <see cref="T:System.Uri" /> that is the base for the new <see cref="T:System.Uri" /> instance.</param>
		/// <param name="relativeUri">A relative <see cref="T:System.Uri" /> instance that is combined with <paramref name="baseUri" />.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="baseUri" /> is not an absolute <see cref="T:System.Uri" /> instance.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="baseUri" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="baseUri" /> is not an absolute <see cref="T:System.Uri" /> instance.</exception>
		/// <exception cref="T:System.UriFormatException">In the .NET for Windows Store apps or the Portable Class Library, catch the base class exception, <see cref="T:System.FormatException" />, instead.
		///
		///    The URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" /> is empty or contains only spaces.  
		/// -or-  
		/// The scheme specified in the URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" /> is not valid.  
		/// -or-  
		/// The URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" /> contains too many slashes.  
		/// -or-  
		/// The password specified in the URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" /> is not valid.  
		/// -or-  
		/// The host name specified in the URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" /> is not valid.  
		/// -or-  
		/// The file name specified in the URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" /> is not valid.  
		/// -or-  
		/// The user name specified in the URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" /> is not valid.  
		/// -or-  
		/// The host or authority name specified in the URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" /> cannot be terminated by backslashes.  
		/// -or-  
		/// The port number specified in the URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" /> is not valid or cannot be parsed.  
		/// -or-  
		/// The length of the URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" /> exceeds 65519 characters.  
		/// -or-  
		/// The length of the scheme specified in the URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" /> exceeds 1023 characters.  
		/// -or-  
		/// There is an invalid character sequence in the URI formed by combining <paramref name="baseUri" /> and <paramref name="relativeUri" />.  
		/// -or-  
		/// The MS-DOS path specified in <paramref name="uriString" /> must start with c:\\.</exception>
		// Token: 0x06000208 RID: 520 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000208")]
		[Address(RVA = "0xD54A90", Offset = "0xD53E90", VA = "0x10D54A90")]
		public Uri(Uri baseUri, Uri relativeUri)
		{
		}

		// Token: 0x06000209 RID: 521 RVA: 0x000029D0 File Offset: 0x00000BD0
		[Token(Token = "0x6000209")]
		[Address(RVA = "0xD4DD00", Offset = "0xD4D100", VA = "0x10D4DD00")]
		private static ParsingError GetCombinedString(Uri baseUri, string relativeStr, bool dontEscape, ref string result)
		{
			return ParsingError.None;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020A")]
		[Address(RVA = "0xD4E430", Offset = "0xD4D830", VA = "0x10D4E430")]
		private static UriFormatException GetException(ParsingError err)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Uri" /> class from the specified instances of the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> classes.</summary>
		/// <param name="serializationInfo">An instance of the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> class containing the information required to serialize the new <see cref="T:System.Uri" /> instance.</param>
		/// <param name="streamingContext">An instance of the <see cref="T:System.Runtime.Serialization.StreamingContext" /> class containing the source of the serialized stream associated with the new <see cref="T:System.Uri" /> instance.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="serializationInfo" /> parameter contains a <see langword="null" /> URI.</exception>
		/// <exception cref="T:System.UriFormatException">The <paramref name="serializationInfo" /> parameter contains a URI that is empty.  
		///  -or-  
		///  The scheme specified is not correctly formed. See <see cref="M:System.Uri.CheckSchemeName(System.String)" />.  
		///  -or-  
		///  The URI contains too many slashes.  
		///  -or-  
		///  The password specified in the URI is not valid.  
		///  -or-  
		///  The host name specified in URI is not valid.  
		///  -or-  
		///  The file name specified in the URI is not valid.  
		///  -or-  
		///  The user name specified in the URI is not valid.  
		///  -or-  
		///  The host or authority name specified in the URI cannot be terminated by backslashes.  
		///  -or-  
		///  The port number specified in the URI is not valid or cannot be parsed.  
		///  -or-  
		///  The length of URI exceeds 65519 characters.  
		///  -or-  
		///  The length of the scheme specified in the URI exceeds 1023 characters.  
		///  -or-  
		///  There is an invalid character sequence in the URI.  
		///  -or-  
		///  The MS-DOS path specified in the URI must start with c:\\.</exception>
		// Token: 0x0600020B RID: 523 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600020B")]
		[Address(RVA = "0xD548A0", Offset = "0xD53CA0", VA = "0x10D548A0")]
		protected Uri(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Returns the data needed to serialize the current instance.</summary>
		/// <param name="serializationInfo">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object containing the information required to serialize the <see cref="T:System.Uri" />.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object containing the source and destination of the serialized stream associated with the <see cref="T:System.Uri" />.</param>
		// Token: 0x0600020C RID: 524 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600020C")]
		[Address(RVA = "0xD4F2C0", Offset = "0xD4E6C0", VA = "0x10D4F2C0", Slot = "4")]
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Returns the data needed to serialize the current instance.</summary>
		/// <param name="serializationInfo">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object containing the information required to serialize the <see cref="T:System.Uri" />.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object containing the source and destination of the serialized stream associated with the <see cref="T:System.Uri" />.</param>
		// Token: 0x0600020D RID: 525 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600020D")]
		[Address(RVA = "0xD4F2C0", Offset = "0xD4E6C0", VA = "0x10D4F2C0")]
		protected void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Gets the absolute path of the URI.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the absolute path to the resource.</returns>
		/// <exception cref="T:System.InvalidOperationException">This instance represents a relative URI, and this property is valid only for absolute URIs.</exception>
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600020E RID: 526 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700004E")]
		public string AbsolutePath
		{
			[Token(Token = "0x600020E")]
			[Address(RVA = "0xD54E10", Offset = "0xD54210", VA = "0x10D54E10")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600020F RID: 527 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700004F")]
		private string PrivateAbsolutePath
		{
			[Token(Token = "0x600020F")]
			[Address(RVA = "0xD55D60", Offset = "0xD55160", VA = "0x10D55D60")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the absolute URI.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the entire URI.</returns>
		/// <exception cref="T:System.InvalidOperationException">This instance represents a relative URI, and this property is valid only for absolute URIs.</exception>
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000210 RID: 528 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000050")]
		public string AbsoluteUri
		{
			[Token(Token = "0x6000210")]
			[Address(RVA = "0xD54F50", Offset = "0xD54350", VA = "0x10D54F50")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a local operating-system representation of a file name.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the local operating-system representation of a file name.</returns>
		/// <exception cref="T:System.InvalidOperationException">This instance represents a relative URI, and this property is valid only for absolute URIs.</exception>
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000211 RID: 529 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000051")]
		public string LocalPath
		{
			[Token(Token = "0x6000211")]
			[Address(RVA = "0xD55A80", Offset = "0xD54E80", VA = "0x10D55A80")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the Domain Name System (DNS) host name or IP address and the port number for a server.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the authority component of the URI represented by this instance.</returns>
		/// <exception cref="T:System.InvalidOperationException">This instance represents a relative URI, and this property is valid only for absolute URIs.</exception>
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000212 RID: 530 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000052")]
		public string Authority
		{
			[Token(Token = "0x6000212")]
			[Address(RVA = "0xD550F0", Offset = "0xD544F0", VA = "0x10D550F0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the type of the host name specified in the URI.</summary>
		/// <returns>A member of the <see cref="T:System.UriHostNameType" /> enumeration.</returns>
		/// <exception cref="T:System.InvalidOperationException">This instance represents a relative URI, and this property is valid only for absolute URIs.</exception>
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000213 RID: 531 RVA: 0x000029E8 File Offset: 0x00000BE8
		[Token(Token = "0x17000053")]
		public UriHostNameType HostNameType
		{
			[Token(Token = "0x6000213")]
			[Address(RVA = "0xD554C0", Offset = "0xD548C0", VA = "0x10D554C0")]
			get
			{
				return UriHostNameType.Unknown;
			}
		}

		/// <summary>Gets whether the port value of the URI is the default for this scheme.</summary>
		/// <returns>A <see cref="T:System.Boolean" /> value that is <see langword="true" /> if the value in the <see cref="P:System.Uri.Port" /> property is the default port for this scheme; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">This instance represents a relative URI, and this property is valid only for absolute URIs.</exception>
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000214 RID: 532 RVA: 0x00002A00 File Offset: 0x00000C00
		[Token(Token = "0x17000054")]
		public bool IsDefaultPort
		{
			[Token(Token = "0x6000214")]
			[Address(RVA = "0xD55750", Offset = "0xD54B50", VA = "0x10D55750")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the specified <see cref="T:System.Uri" /> is a file URI.</summary>
		/// <returns>A <see cref="T:System.Boolean" /> value that is <see langword="true" /> if the <see cref="T:System.Uri" /> is a file URI; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">This instance represents a relative URI, and this property is valid only for absolute URIs.</exception>
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000215 RID: 533 RVA: 0x00002A18 File Offset: 0x00000C18
		[Token(Token = "0x17000055")]
		public bool IsFile
		{
			[Token(Token = "0x6000215")]
			[Address(RVA = "0xD55850", Offset = "0xD54C50", VA = "0x10D55850")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets whether the specified <see cref="T:System.Uri" /> references the local host.</summary>
		/// <returns>A <see cref="T:System.Boolean" /> value that is <see langword="true" /> if this <see cref="T:System.Uri" /> references the local host; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">This instance represents a relative URI, and this property is valid only for absolute URIs.</exception>
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000216 RID: 534 RVA: 0x00002A30 File Offset: 0x00000C30
		[Token(Token = "0x17000056")]
		public bool IsLoopback
		{
			[Token(Token = "0x6000216")]
			[Address(RVA = "0xD55910", Offset = "0xD54D10", VA = "0x10D55910")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the <see cref="P:System.Uri.AbsolutePath" /> and <see cref="P:System.Uri.Query" /> properties separated by a question mark (?).</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the <see cref="P:System.Uri.AbsolutePath" /> and <see cref="P:System.Uri.Query" /> properties separated by a question mark (?).</returns>
		/// <exception cref="T:System.InvalidOperationException">This instance represents a relative URI, and this property is valid only for absolute URIs.</exception>
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000217 RID: 535 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000057")]
		public string PathAndQuery
		{
			[Token(Token = "0x6000217")]
			[Address(RVA = "0xD55BC0", Offset = "0xD54FC0", VA = "0x10D55BC0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets whether the specified <see cref="T:System.Uri" /> is a universal naming convention (UNC) path.</summary>
		/// <returns>A <see cref="T:System.Boolean" /> value that is <see langword="true" /> if the <see cref="T:System.Uri" /> is a UNC path; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">This instance represents a relative URI, and this property is valid only for absolute URIs.</exception>
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000218 RID: 536 RVA: 0x00002A48 File Offset: 0x00000C48
		[Token(Token = "0x17000058")]
		public bool IsUnc
		{
			[Token(Token = "0x6000218")]
			[Address(RVA = "0xD55A00", Offset = "0xD54E00", VA = "0x10D55A00")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the host component of this instance.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the host name. This is usually the DNS host name or IP address of the server.</returns>
		/// <exception cref="T:System.InvalidOperationException">This instance represents a relative URI, and this property is valid only for absolute URIs.</exception>
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000219 RID: 537 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000059")]
		public string Host
		{
			[Token(Token = "0x6000219")]
			[Address(RVA = "0xD55600", Offset = "0xD54A00", VA = "0x10D55600")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00002A60 File Offset: 0x00000C60
		[Token(Token = "0x600021A")]
		[Address(RVA = "0xD54050", Offset = "0xD53450", VA = "0x10D54050")]
		private static bool StaticIsFile(UriParser syntax)
		{
			return default(bool);
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600021B RID: 539 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005A")]
		private static object InitializeLock
		{
			[Token(Token = "0x600021B")]
			[Address(RVA = "0xD55680", Offset = "0xD54A80", VA = "0x10D55680")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600021C")]
		[Address(RVA = "0xD4FF20", Offset = "0xD4F320", VA = "0x10D4FF20")]
		private static void InitializeUriConfig()
		{
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600021D")]
		[Address(RVA = "0xD4EAA0", Offset = "0xD4DEA0", VA = "0x10D4EAA0")]
		private string GetLocalPath()
		{
			return null;
		}

		/// <summary>Gets the port number of this URI.</summary>
		/// <returns>An <see cref="T:System.Int32" /> value that contains the port number for this URI.</returns>
		/// <exception cref="T:System.InvalidOperationException">This instance represents a relative URI, and this property is valid only for absolute URIs.</exception>
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600021E RID: 542 RVA: 0x00002A78 File Offset: 0x00000C78
		[Token(Token = "0x1700005B")]
		public int Port
		{
			[Token(Token = "0x600021E")]
			[Address(RVA = "0xD55C70", Offset = "0xD55070", VA = "0x10D55C70")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets any query information included in the specified URI.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains any query information included in the specified URI.</returns>
		/// <exception cref="T:System.InvalidOperationException">This instance represents a relative URI, and this property is valid only for absolute URIs.</exception>
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600021F RID: 543 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005C")]
		public string Query
		{
			[Token(Token = "0x600021F")]
			[Address(RVA = "0xD55E00", Offset = "0xD55200", VA = "0x10D55E00")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the escaped URI fragment.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains any URI fragment information.</returns>
		/// <exception cref="T:System.InvalidOperationException">This instance represents a relative URI, and this property is valid only for absolute URIs.</exception>
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000220 RID: 544 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005D")]
		public string Fragment
		{
			[Token(Token = "0x6000220")]
			[Address(RVA = "0xD553C0", Offset = "0xD547C0", VA = "0x10D553C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the scheme name for this URI.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the scheme for this URI, converted to lowercase.</returns>
		/// <exception cref="T:System.InvalidOperationException">This instance represents a relative URI, and this property is valid only for absolute URIs.</exception>
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000221 RID: 545 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005E")]
		public string Scheme
		{
			[Token(Token = "0x6000221")]
			[Address(RVA = "0xD55EE0", Offset = "0xD552E0", VA = "0x10D55EE0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000222 RID: 546 RVA: 0x00002A90 File Offset: 0x00000C90
		[Token(Token = "0x1700005F")]
		private bool OriginalStringSwitched
		{
			[Token(Token = "0x6000222")]
			[Address(RVA = "0xD55B00", Offset = "0xD54F00", VA = "0x10D55B00")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the original URI string that was passed to the <see cref="T:System.Uri" /> constructor.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the exact URI specified when this instance was constructed; otherwise, <see cref="F:System.String.Empty" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">This instance represents a relative URI, and this property is valid only for absolute URIs.</exception>
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000223 RID: 547 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000060")]
		public string OriginalString
		{
			[Token(Token = "0x6000223")]
			[Address(RVA = "0xD55B60", Offset = "0xD54F60", VA = "0x10D55B60")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a host name that, after being unescaped if necessary, is safe to use for DNS resolution.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the host part of the URI in a format suitable for DNS resolution; or the original host string, if it is already suitable for resolution.</returns>
		/// <exception cref="T:System.InvalidOperationException">This instance represents a relative URI, and this property is valid only for absolute URIs.</exception>
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000224 RID: 548 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000061")]
		public string DnsSafeHost
		{
			[Token(Token = "0x6000224")]
			[Address(RVA = "0xD55170", Offset = "0xD54570", VA = "0x10D55170")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets whether the <see cref="T:System.Uri" /> instance is absolute.</summary>
		/// <returns>A <see cref="T:System.Boolean" /> value that is <see langword="true" /> if the <see cref="T:System.Uri" /> instance is absolute; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000225 RID: 549 RVA: 0x00002AA8 File Offset: 0x00000CA8
		[Token(Token = "0x17000062")]
		public bool IsAbsoluteUri
		{
			[Token(Token = "0x6000225")]
			[Address(RVA = "0x609360", Offset = "0x608760", VA = "0x10609360")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Indicates that the URI string was completely escaped before the <see cref="T:System.Uri" /> instance was created.</summary>
		/// <returns>A <see cref="T:System.Boolean" /> value that is <see langword="true" /> if the <paramref name="dontEscape" /> parameter was set to <see langword="true" /> when the <see cref="T:System.Uri" /> instance was created; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000226 RID: 550 RVA: 0x00002AC0 File Offset: 0x00000CC0
		[Token(Token = "0x17000063")]
		public bool UserEscaped
		{
			[Token(Token = "0x6000226")]
			[Address(RVA = "0xD55FD0", Offset = "0xD553D0", VA = "0x10D55FD0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the user name, password, or other user-specific information associated with the specified URI.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the user information associated with the URI. The returned value does not include the '@' character reserved for delimiting the user information part of the URI.</returns>
		/// <exception cref="T:System.InvalidOperationException">This instance represents a relative URI, and this property is valid only for absolute URIs.</exception>
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000227 RID: 551 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000064")]
		public string UserInfo
		{
			[Token(Token = "0x6000227")]
			[Address(RVA = "0xD55FF0", Offset = "0xD553F0", VA = "0x10D55FF0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00002AD8 File Offset: 0x00000CD8
		[Token(Token = "0x6000228")]
		[Address(RVA = "0xD50E50", Offset = "0xD50250", VA = "0x10D50E50")]
		internal static bool IsGenDelim(char ch)
		{
			return default(bool);
		}

		/// <summary>Determines whether the specified scheme name is valid.</summary>
		/// <param name="schemeName">The scheme name to validate.</param>
		/// <returns>A <see cref="T:System.Boolean" /> value that is <see langword="true" /> if the scheme name is valid; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000229 RID: 553 RVA: 0x00002AF0 File Offset: 0x00000CF0
		[Token(Token = "0x6000229")]
		[Address(RVA = "0xD4A8F0", Offset = "0xD49CF0", VA = "0x10D4A8F0")]
		public static bool CheckSchemeName(string schemeName)
		{
			return default(bool);
		}

		/// <summary>Determines whether a specified character is a valid hexadecimal digit.</summary>
		/// <param name="character">The character to validate.</param>
		/// <returns>
		///   <see langword="true" /> if the character is a valid hexadecimal digit; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600022A RID: 554 RVA: 0x00002B08 File Offset: 0x00000D08
		[Token(Token = "0x600022A")]
		[Address(RVA = "0xD50E90", Offset = "0xD50290", VA = "0x10D50E90")]
		public static bool IsHexDigit(char character)
		{
			return default(bool);
		}

		/// <summary>Gets the decimal value of a hexadecimal digit.</summary>
		/// <param name="digit">The hexadecimal digit (0-9, a-f, A-F) to convert.</param>
		/// <returns>An <see cref="T:System.Int32" /> value that contains a number from 0 to 15 that corresponds to the specified hexadecimal digit.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="digit" /> is not a valid hexadecimal digit (0-9, a-f, A-F).</exception>
		// Token: 0x0600022B RID: 555 RVA: 0x00002B20 File Offset: 0x00000D20
		[Token(Token = "0x600022B")]
		[Address(RVA = "0xD4D460", Offset = "0xD4C860", VA = "0x10D4D460")]
		public static int FromHex(char digit)
		{
			return 0;
		}

		/// <summary>Gets the hash code for the URI.</summary>
		/// <returns>An <see cref="T:System.Int32" /> containing the hash value generated for this URI.</returns>
		// Token: 0x0600022C RID: 556 RVA: 0x00002B38 File Offset: 0x00000D38
		[Token(Token = "0x600022C")]
		[Address(RVA = "0xD4E530", Offset = "0xD4D930", VA = "0x10D4E530", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Gets a canonical string representation for the specified <see cref="T:System.Uri" /> instance.</summary>
		/// <returns>A <see cref="T:System.String" /> instance that contains the unescaped canonical representation of the <see cref="T:System.Uri" /> instance. All characters are unescaped except #, ?, and %.</returns>
		// Token: 0x0600022D RID: 557 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600022D")]
		[Address(RVA = "0xD54190", Offset = "0xD53590", VA = "0x10D54190", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Determines whether two <see cref="T:System.Uri" /> instances have the same value.</summary>
		/// <param name="uri1">A <see cref="T:System.Uri" /> instance to compare with <paramref name="uri2" />.</param>
		/// <param name="uri2">A <see cref="T:System.Uri" /> instance to compare with <paramref name="uri1" />.</param>
		/// <returns>A <see cref="T:System.Boolean" /> value that is <see langword="true" /> if the <see cref="T:System.Uri" /> instances are equivalent; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600022E RID: 558 RVA: 0x00002B50 File Offset: 0x00000D50
		[Token(Token = "0x600022E")]
		[Address(RVA = "0xD56070", Offset = "0xD55470", VA = "0x10D56070")]
		public static bool operator ==(Uri uri1, Uri uri2)
		{
			return default(bool);
		}

		/// <summary>Determines whether two <see cref="T:System.Uri" /> instances do not have the same value.</summary>
		/// <param name="uri1">A <see cref="T:System.Uri" /> instance to compare with <paramref name="uri2" />.</param>
		/// <param name="uri2">A <see cref="T:System.Uri" /> instance to compare with <paramref name="uri1" />.</param>
		/// <returns>A <see cref="T:System.Boolean" /> value that is <see langword="true" /> if the two <see cref="T:System.Uri" /> instances are not equal; otherwise, <see langword="false" />. If either parameter is <see langword="null" />, this method returns <see langword="true" />.</returns>
		// Token: 0x0600022F RID: 559 RVA: 0x00002B68 File Offset: 0x00000D68
		[Token(Token = "0x600022F")]
		[Address(RVA = "0xD560B0", Offset = "0xD554B0", VA = "0x10D560B0")]
		public static bool operator !=(Uri uri1, Uri uri2)
		{
			return default(bool);
		}

		/// <summary>Compares two <see cref="T:System.Uri" /> instances for equality.</summary>
		/// <param name="comparand">The <see cref="T:System.Uri" /> instance or a URI identifier to compare with the current instance.</param>
		/// <returns>A <see cref="T:System.Boolean" /> value that is <see langword="true" /> if the two instances represent the same URI; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000230 RID: 560 RVA: 0x00002B80 File Offset: 0x00000D80
		[Token(Token = "0x6000230")]
		[Address(RVA = "0xD4CD80", Offset = "0xD4C180", VA = "0x10D4CD80", Slot = "0")]
		public override bool Equals(object comparand)
		{
			return default(bool);
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000231")]
		[Address(RVA = "0xD50C20", Offset = "0xD50020", VA = "0x10D50C20")]
		internal static string InternalEscapeString(string rawString)
		{
			return null;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00002B98 File Offset: 0x00000D98
		[Token(Token = "0x6000232")]
		[Address(RVA = "0xD52220", Offset = "0xD51620", VA = "0x10D52220")]
		private static ParsingError ParseScheme(string uriString, ref Uri.Flags flags, ref UriParser syntax)
		{
			return ParsingError.None;
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000233")]
		[Address(RVA = "0xD50F20", Offset = "0xD50320", VA = "0x10D50F20")]
		internal UriFormatException ParseMinimal()
		{
			return null;
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00002BB0 File Offset: 0x00000DB0
		[Token(Token = "0x6000234")]
		[Address(RVA = "0xD523B0", Offset = "0xD517B0", VA = "0x10D523B0")]
		private ParsingError PrivateParseMinimal()
		{
			return ParsingError.None;
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000235")]
		[Address(RVA = "0xD522E0", Offset = "0xD516E0", VA = "0x10D522E0")]
		private void PrivateParseMinimalIri(string newHost, ushort idx)
		{
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000236")]
		[Address(RVA = "0xD4C470", Offset = "0xD4B870", VA = "0x10D4C470")]
		private void CreateUriInfo(Uri.Flags cF)
		{
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000237")]
		[Address(RVA = "0xD4BD40", Offset = "0xD4B140", VA = "0x10D4BD40")]
		private void CreateHostString()
		{
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000238")]
		[Address(RVA = "0xD4BBA0", Offset = "0xD4AFA0", VA = "0x10D4BBA0")]
		private static string CreateHostStringHelper(string str, ushort idx, ushort end, ref Uri.Flags flags, ref string scopeId)
		{
			return null;
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000239")]
		[Address(RVA = "0xD4E690", Offset = "0xD4DA90", VA = "0x10D4E690")]
		private void GetHostViaCustomSyntax()
		{
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023A")]
		[Address(RVA = "0xD4E1E0", Offset = "0xD4D5E0", VA = "0x10D4E1E0")]
		internal string GetParts(UriComponents uriParts, UriFormat formatAs)
		{
			return null;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023B")]
		[Address(RVA = "0xD4E330", Offset = "0xD4D730", VA = "0x10D4E330")]
		private string GetEscapedParts(UriComponents uriParts)
		{
			return null;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023C")]
		[Address(RVA = "0xD4F640", Offset = "0xD4EA40", VA = "0x10D4F640")]
		private string GetUnescapedParts(UriComponents uriParts, UriFormat formatAs)
		{
			return null;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023D")]
		[Address(RVA = "0xD52B20", Offset = "0xD51F20", VA = "0x10D52B20")]
		private string ReCreateParts(UriComponents parts, ushort nonCanonical, UriFormat formatAs)
		{
			return null;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023E")]
		[Address(RVA = "0xD4F700", Offset = "0xD4EB00", VA = "0x10D4F700")]
		private string GetUriPartsFromUserString(UriComponents uriParts)
		{
			return null;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600023F")]
		[Address(RVA = "0xD50FA0", Offset = "0xD503A0", VA = "0x10D50FA0")]
		private void ParseRemaining()
		{
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00002BC8 File Offset: 0x00000DC8
		[Token(Token = "0x6000240")]
		[Address(RVA = "0xD51D70", Offset = "0xD51170", VA = "0x10D51D70")]
		private unsafe static ushort ParseSchemeCheckImplicitFile(char* uriString, ushort length, ref ParsingError err, ref Uri.Flags flags, ref UriParser syntax)
		{
			return 0;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00002BE0 File Offset: 0x00000DE0
		[Token(Token = "0x6000241")]
		[Address(RVA = "0xD4A350", Offset = "0xD49750", VA = "0x10D4A350")]
		private unsafe static bool CheckKnownSchemes(long* lptr, ushort nChars, ref UriParser syntax)
		{
			return default(bool);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00002BF8 File Offset: 0x00000DF8
		[Token(Token = "0x6000242")]
		[Address(RVA = "0xD4AA10", Offset = "0xD49E10", VA = "0x10D4AA10")]
		private unsafe static ParsingError CheckSchemeSyntax(char* ptr, ushort length, ref UriParser syntax)
		{
			return ParsingError.None;
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00002C10 File Offset: 0x00000E10
		[Token(Token = "0x6000243")]
		[Address(RVA = "0xD48E40", Offset = "0xD48240", VA = "0x10D48E40")]
		private unsafe ushort CheckAuthorityHelper(char* pString, ushort idx, ushort length, ref ParsingError err, ref Uri.Flags flags, UriParser syntax, ref string newHost)
		{
			return 0;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000244")]
		[Address(RVA = "0xD48A10", Offset = "0xD47E10", VA = "0x10D48A10")]
		private unsafe void CheckAuthorityHelperHandleDnsIri(char* pString, ushort start, int end, int startInput, bool iriParsing, bool hasUnicode, UriParser syntax, string userInfoString, ref Uri.Flags flags, ref bool justNormalized, ref string newHost, ref ParsingError err)
		{
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000245")]
		[Address(RVA = "0xD487B0", Offset = "0xD47BB0", VA = "0x10D487B0")]
		private unsafe void CheckAuthorityHelperHandleAnyHostIri(char* pString, int startInput, int end, bool iriParsing, bool hasUnicode, UriParser syntax, ref Uri.Flags flags, ref string newHost, ref ParsingError err)
		{
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000246")]
		[Address(RVA = "0xD4D3F0", Offset = "0xD4C7F0", VA = "0x10D4D3F0")]
		private void FindEndOfComponent(string input, ref ushort idx, ushort end, char delim)
		{
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000247")]
		[Address(RVA = "0xD4D390", Offset = "0xD4C790", VA = "0x10D4D390")]
		private unsafe void FindEndOfComponent(char* str, ref ushort idx, ushort end, char delim)
		{
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00002C28 File Offset: 0x00000E28
		[Token(Token = "0x6000248")]
		[Address(RVA = "0xD49C60", Offset = "0xD49060", VA = "0x10D49C60")]
		private unsafe Uri.Check CheckCanonical(char* str, ref ushort idx, ushort end, char delim)
		{
			return Uri.Check.None;
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000249")]
		[Address(RVA = "0xD4D500", Offset = "0xD4C900", VA = "0x10D4D500")]
		private char[] GetCanonicalPath(char[] dest, ref int pos, UriFormat formatAs)
		{
			return null;
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600024A")]
		[Address(RVA = "0xD54410", Offset = "0xD53810", VA = "0x10D54410")]
		private unsafe static void UnescapeOnly(char* pch, int start, ref int end, char ch1, char ch2, char ch3)
		{
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024B")]
		[Address(RVA = "0xD4B510", Offset = "0xD4A910", VA = "0x10D4B510")]
		private static char[] Compress(char[] dest, ushort start, ref int destLength, UriParser syntax)
		{
			return null;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00002C40 File Offset: 0x00000E40
		[Token(Token = "0x600024C")]
		[Address(RVA = "0xD48700", Offset = "0xD47B00", VA = "0x10D48700")]
		internal static int CalculateCaseInsensitiveHashCode(string text)
		{
			return 0;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024D")]
		[Address(RVA = "0xD4AB10", Offset = "0xD49F10", VA = "0x10D4AB10")]
		private static string CombineUri(Uri basePart, string relativePart, UriFormat uriFormat)
		{
			return null;
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600024E RID: 590 RVA: 0x00002C58 File Offset: 0x00000E58
		[Token(Token = "0x17000065")]
		internal bool HasAuthority
		{
			[Token(Token = "0x600024E")]
			[Address(RVA = "0xD554A0", Offset = "0xD548A0", VA = "0x10D554A0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00002C70 File Offset: 0x00000E70
		[Token(Token = "0x600024F")]
		[Address(RVA = "0xD50ED0", Offset = "0xD502D0", VA = "0x10D50ED0")]
		private static bool IsLWS(char ch)
		{
			return default(bool);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00002C88 File Offset: 0x00000E88
		[Token(Token = "0x6000250")]
		[Address(RVA = "0xD50DC0", Offset = "0xD501C0", VA = "0x10D50DC0")]
		private static bool IsAsciiLetter(char character)
		{
			return default(bool);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00002CA0 File Offset: 0x00000EA0
		[Token(Token = "0x6000251")]
		[Address(RVA = "0xD50D40", Offset = "0xD50140", VA = "0x10D50D40")]
		internal static bool IsAsciiLetterOrDigit(char character)
		{
			return default(bool);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00002CB8 File Offset: 0x00000EB8
		[Token(Token = "0x6000252")]
		[Address(RVA = "0xD50DF0", Offset = "0xD501F0", VA = "0x10D50DF0")]
		internal static bool IsBidiControlCharacter(char ch)
		{
			return default(bool);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000253")]
		[Address(RVA = "0xD54090", Offset = "0xD53490", VA = "0x10D54090")]
		internal unsafe static string StripBidiControlCharacter(char* strToClean, int start, int length)
		{
			return null;
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000254")]
		[Address(RVA = "0xD4C320", Offset = "0xD4B720", VA = "0x10D4C320")]
		private void CreateThis(string uri, bool dontEscape, UriKind uriKind)
		{
		}

		// Token: 0x06000255 RID: 597 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000255")]
		[Address(RVA = "0xD501A0", Offset = "0xD4F5A0", VA = "0x10D501A0")]
		private void InitializeUri(ParsingError err, UriKind uriKind, out UriFormatException e)
		{
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00002CD0 File Offset: 0x00000ED0
		[Token(Token = "0x6000256")]
		[Address(RVA = "0xD49FE0", Offset = "0xD493E0", VA = "0x10D49FE0")]
		private bool CheckForConfigLoad(string data)
		{
			return default(bool);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00002CE8 File Offset: 0x00000EE8
		[Token(Token = "0x6000257")]
		[Address(RVA = "0xD4A220", Offset = "0xD49620", VA = "0x10D4A220")]
		private bool CheckForUnicode(string data)
		{
			return default(bool);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00002D00 File Offset: 0x00000F00
		[Token(Token = "0x6000258")]
		[Address(RVA = "0xD4A060", Offset = "0xD49460", VA = "0x10D4A060")]
		private bool CheckForEscapedUnreserved(string data)
		{
			return default(bool);
		}

		/// <summary>Creates a new <see cref="T:System.Uri" /> using the specified <see cref="T:System.String" /> instance and a <see cref="T:System.UriKind" />.</summary>
		/// <param name="uriString">The <see cref="T:System.String" /> representing the <see cref="T:System.Uri" />.</param>
		/// <param name="uriKind">The type of the Uri.</param>
		/// <param name="result">When this method returns, contains the constructed <see cref="T:System.Uri" />.</param>
		/// <returns>A <see cref="T:System.Boolean" /> value that is <see langword="true" /> if the <see cref="T:System.Uri" /> was successfully created; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000259 RID: 601 RVA: 0x00002D18 File Offset: 0x00000F18
		[Token(Token = "0x6000259")]
		[Address(RVA = "0xD54240", Offset = "0xD53640", VA = "0x10D54240")]
		public static bool TryCreate(string uriString, UriKind uriKind, out Uri result)
		{
			return default(bool);
		}

		/// <summary>Gets the specified components of the current instance using the specified escaping for special characters.</summary>
		/// <param name="components">A bitwise combination of the <see cref="T:System.UriComponents" /> values that specifies which parts of the current instance to return to the caller.</param>
		/// <param name="format">One of the <see cref="T:System.UriFormat" /> values that controls how special characters are escaped.</param>
		/// <returns>A <see cref="T:System.String" /> that contains the components.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="components" /> is not a combination of valid <see cref="T:System.UriComponents" /> values.</exception>
		/// <exception cref="T:System.InvalidOperationException">The current <see cref="T:System.Uri" /> is not an absolute URI. Relative URIs cannot be used with this method.</exception>
		// Token: 0x0600025A RID: 602 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600025A")]
		[Address(RVA = "0xD4E1E0", Offset = "0xD4D5E0", VA = "0x10D4E1E0")]
		public string GetComponents(UriComponents components, UriFormat format)
		{
			return null;
		}

		/// <summary>Converts a string to its unescaped representation.</summary>
		/// <param name="stringToUnescape">The string to unescape.</param>
		/// <returns>A <see cref="T:System.String" /> that contains the unescaped representation of <paramref name="stringToUnescape" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="stringToUnescape" /> is <see langword="null" />.</exception>
		// Token: 0x0600025B RID: 603 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600025B")]
		[Address(RVA = "0xD542F0", Offset = "0xD536F0", VA = "0x10D542F0")]
		public static string UnescapeDataString(string stringToUnescape)
		{
			return null;
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600025C")]
		[Address(RVA = "0xD4D360", Offset = "0xD4C760", VA = "0x10D4D360")]
		internal string EscapeUnescapeIri(string input, int start, int end, UriComponents component)
		{
			return null;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600025D")]
		[Address(RVA = "0xD54C70", Offset = "0xD54070", VA = "0x10D54C70")]
		private Uri(Uri.Flags flags, UriParser uriParser, string uri)
		{
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600025E")]
		[Address(RVA = "0xD4B960", Offset = "0xD4AD60", VA = "0x10D4B960")]
		internal static Uri CreateHelper(string uriString, bool dontEscape, UriKind uriKind, ref UriFormatException e)
		{
			return null;
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600025F")]
		[Address(RVA = "0xD53B90", Offset = "0xD52F90", VA = "0x10D53B90")]
		internal static Uri ResolveHelper(Uri baseUri, Uri relativeUri, ref string newUriString, ref bool userEscaped, out UriFormatException e)
		{
			return null;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000260")]
		[Address(RVA = "0xD4F370", Offset = "0xD4E770", VA = "0x10D4F370")]
		private string GetRelativeSerializationString(UriFormat format)
		{
			return null;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000261")]
		[Address(RVA = "0xD4DEF0", Offset = "0xD4D2F0", VA = "0x10D4DEF0")]
		internal string GetComponentsHelper(UriComponents uriComponents, UriFormat uriFormat)
		{
			return null;
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000262")]
		[Address(RVA = "0xD4C1C0", Offset = "0xD4B5C0", VA = "0x10D4C1C0")]
		private void CreateThisFromUri(Uri otherUri)
		{
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000263")]
		[Address(RVA = "0xD545C0", Offset = "0xD539C0", VA = "0x10D545C0")]
		static Uri()
		{
		}

		/// <summary>Specifies that the URI is a pointer to a file. This field is read-only.</summary>
		// Token: 0x04000133 RID: 307
		[Token(Token = "0x4000133")]
		public static readonly string UriSchemeFile;

		/// <summary>Specifies that the URI is accessed through the File Transfer Protocol (FTP). This field is read-only.</summary>
		// Token: 0x04000134 RID: 308
		[Token(Token = "0x4000134")]
		public static readonly string UriSchemeFtp;

		/// <summary>Specifies that the URI is accessed through the Gopher protocol. This field is read-only.</summary>
		// Token: 0x04000135 RID: 309
		[Token(Token = "0x4000135")]
		public static readonly string UriSchemeGopher;

		/// <summary>Specifies that the URI is accessed through the Hypertext Transfer Protocol (HTTP). This field is read-only.</summary>
		// Token: 0x04000136 RID: 310
		[Token(Token = "0x4000136")]
		public static readonly string UriSchemeHttp;

		/// <summary>Specifies that the URI is accessed through the Secure Hypertext Transfer Protocol (HTTPS). This field is read-only.</summary>
		// Token: 0x04000137 RID: 311
		[Token(Token = "0x4000137")]
		public static readonly string UriSchemeHttps;

		// Token: 0x04000138 RID: 312
		[Token(Token = "0x4000138")]
		internal static readonly string UriSchemeWs;

		// Token: 0x04000139 RID: 313
		[Token(Token = "0x4000139")]
		internal static readonly string UriSchemeWss;

		/// <summary>Specifies that the URI is an email address and is accessed through the Simple Mail Transport Protocol (SMTP). This field is read-only.</summary>
		// Token: 0x0400013A RID: 314
		[Token(Token = "0x400013A")]
		public static readonly string UriSchemeMailto;

		/// <summary>Specifies that the URI is an Internet news group and is accessed through the Network News Transport Protocol (NNTP). This field is read-only.</summary>
		// Token: 0x0400013B RID: 315
		[Token(Token = "0x400013B")]
		public static readonly string UriSchemeNews;

		/// <summary>Specifies that the URI is an Internet news group and is accessed through the Network News Transport Protocol (NNTP). This field is read-only.</summary>
		// Token: 0x0400013C RID: 316
		[Token(Token = "0x400013C")]
		public static readonly string UriSchemeNntp;

		/// <summary>Specifies that the URI is accessed through the NetTcp scheme used by Windows Communication Foundation (WCF). This field is read-only.</summary>
		// Token: 0x0400013D RID: 317
		[Token(Token = "0x400013D")]
		public static readonly string UriSchemeNetTcp;

		/// <summary>Specifies that the URI is accessed through the NetPipe scheme used by Windows Communication Foundation (WCF). This field is read-only.</summary>
		// Token: 0x0400013E RID: 318
		[Token(Token = "0x400013E")]
		public static readonly string UriSchemeNetPipe;

		/// <summary>Specifies the characters that separate the communication protocol scheme from the address portion of the URI. This field is read-only.</summary>
		// Token: 0x0400013F RID: 319
		[Token(Token = "0x400013F")]
		public static readonly string SchemeDelimiter;

		// Token: 0x04000140 RID: 320
		[Token(Token = "0x4000140")]
		private const int c_Max16BitUtf8SequenceLength = 12;

		// Token: 0x04000141 RID: 321
		[Token(Token = "0x4000141")]
		internal const int c_MaxUriBufferSize = 65520;

		// Token: 0x04000142 RID: 322
		[Token(Token = "0x4000142")]
		private const int c_MaxUriSchemeName = 1024;

		// Token: 0x04000143 RID: 323
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000143")]
		private string m_String;

		// Token: 0x04000144 RID: 324
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000144")]
		private string m_originalUnicodeString;

		// Token: 0x04000145 RID: 325
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000145")]
		private UriParser m_Syntax;

		// Token: 0x04000146 RID: 326
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000146")]
		private string m_DnsSafeHost;

		// Token: 0x04000147 RID: 327
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000147")]
		private Uri.Flags m_Flags;

		// Token: 0x04000148 RID: 328
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000148")]
		private Uri.UriInfo m_Info;

		// Token: 0x04000149 RID: 329
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000149")]
		private bool m_iriParsing;

		// Token: 0x0400014A RID: 330
		[Token(Token = "0x400014A")]
		private static bool s_ConfigInitialized;

		// Token: 0x0400014B RID: 331
		[Token(Token = "0x400014B")]
		private static bool s_ConfigInitializing;

		// Token: 0x0400014C RID: 332
		[Token(Token = "0x400014C")]
		private static UriIdnScope s_IdnScope;

		// Token: 0x0400014D RID: 333
		[Token(Token = "0x400014D")]
		private static bool s_IriParsing;

		// Token: 0x0400014E RID: 334
		[Token(Token = "0x400014E")]
		private static bool useDotNetRelativeOrAbsolute;

		// Token: 0x0400014F RID: 335
		[Token(Token = "0x400014F")]
		private const UriKind DotNetRelativeOrAbsolute = (UriKind)300;

		// Token: 0x04000150 RID: 336
		[Token(Token = "0x4000150")]
		internal static readonly bool IsWindowsFileSystem;

		// Token: 0x04000151 RID: 337
		[Token(Token = "0x4000151")]
		private static object s_initLock;

		// Token: 0x04000152 RID: 338
		[Token(Token = "0x4000152")]
		private const UriFormat V1ToStringUnescape = (UriFormat)32767;

		// Token: 0x04000153 RID: 339
		[Token(Token = "0x4000153")]
		internal const char c_DummyChar = '￿';

		// Token: 0x04000154 RID: 340
		[Token(Token = "0x4000154")]
		internal const char c_EOL = '￾';

		// Token: 0x04000155 RID: 341
		[Token(Token = "0x4000155")]
		internal static readonly char[] HexLowerChars;

		// Token: 0x04000156 RID: 342
		[Token(Token = "0x4000156")]
		private static readonly char[] _WSchars;

		// Token: 0x02000075 RID: 117
		[Token(Token = "0x2000075")]
		[Flags]
		private enum Flags : ulong
		{
			// Token: 0x04000158 RID: 344
			[Token(Token = "0x4000158")]
			Zero = 0UL,
			// Token: 0x04000159 RID: 345
			[Token(Token = "0x4000159")]
			SchemeNotCanonical = 1UL,
			// Token: 0x0400015A RID: 346
			[Token(Token = "0x400015A")]
			UserNotCanonical = 2UL,
			// Token: 0x0400015B RID: 347
			[Token(Token = "0x400015B")]
			HostNotCanonical = 4UL,
			// Token: 0x0400015C RID: 348
			[Token(Token = "0x400015C")]
			PortNotCanonical = 8UL,
			// Token: 0x0400015D RID: 349
			[Token(Token = "0x400015D")]
			PathNotCanonical = 16UL,
			// Token: 0x0400015E RID: 350
			[Token(Token = "0x400015E")]
			QueryNotCanonical = 32UL,
			// Token: 0x0400015F RID: 351
			[Token(Token = "0x400015F")]
			FragmentNotCanonical = 64UL,
			// Token: 0x04000160 RID: 352
			[Token(Token = "0x4000160")]
			CannotDisplayCanonical = 127UL,
			// Token: 0x04000161 RID: 353
			[Token(Token = "0x4000161")]
			E_UserNotCanonical = 128UL,
			// Token: 0x04000162 RID: 354
			[Token(Token = "0x4000162")]
			E_HostNotCanonical = 256UL,
			// Token: 0x04000163 RID: 355
			[Token(Token = "0x4000163")]
			E_PortNotCanonical = 512UL,
			// Token: 0x04000164 RID: 356
			[Token(Token = "0x4000164")]
			E_PathNotCanonical = 1024UL,
			// Token: 0x04000165 RID: 357
			[Token(Token = "0x4000165")]
			E_QueryNotCanonical = 2048UL,
			// Token: 0x04000166 RID: 358
			[Token(Token = "0x4000166")]
			E_FragmentNotCanonical = 4096UL,
			// Token: 0x04000167 RID: 359
			[Token(Token = "0x4000167")]
			E_CannotDisplayCanonical = 8064UL,
			// Token: 0x04000168 RID: 360
			[Token(Token = "0x4000168")]
			ShouldBeCompressed = 8192UL,
			// Token: 0x04000169 RID: 361
			[Token(Token = "0x4000169")]
			FirstSlashAbsent = 16384UL,
			// Token: 0x0400016A RID: 362
			[Token(Token = "0x400016A")]
			BackslashInPath = 32768UL,
			// Token: 0x0400016B RID: 363
			[Token(Token = "0x400016B")]
			IndexMask = 65535UL,
			// Token: 0x0400016C RID: 364
			[Token(Token = "0x400016C")]
			HostTypeMask = 458752UL,
			// Token: 0x0400016D RID: 365
			[Token(Token = "0x400016D")]
			HostNotParsed = 0UL,
			// Token: 0x0400016E RID: 366
			[Token(Token = "0x400016E")]
			IPv6HostType = 65536UL,
			// Token: 0x0400016F RID: 367
			[Token(Token = "0x400016F")]
			IPv4HostType = 131072UL,
			// Token: 0x04000170 RID: 368
			[Token(Token = "0x4000170")]
			DnsHostType = 196608UL,
			// Token: 0x04000171 RID: 369
			[Token(Token = "0x4000171")]
			UncHostType = 262144UL,
			// Token: 0x04000172 RID: 370
			[Token(Token = "0x4000172")]
			BasicHostType = 327680UL,
			// Token: 0x04000173 RID: 371
			[Token(Token = "0x4000173")]
			UnusedHostType = 393216UL,
			// Token: 0x04000174 RID: 372
			[Token(Token = "0x4000174")]
			UnknownHostType = 458752UL,
			// Token: 0x04000175 RID: 373
			[Token(Token = "0x4000175")]
			UserEscaped = 524288UL,
			// Token: 0x04000176 RID: 374
			[Token(Token = "0x4000176")]
			AuthorityFound = 1048576UL,
			// Token: 0x04000177 RID: 375
			[Token(Token = "0x4000177")]
			HasUserInfo = 2097152UL,
			// Token: 0x04000178 RID: 376
			[Token(Token = "0x4000178")]
			LoopbackHost = 4194304UL,
			// Token: 0x04000179 RID: 377
			[Token(Token = "0x4000179")]
			NotDefaultPort = 8388608UL,
			// Token: 0x0400017A RID: 378
			[Token(Token = "0x400017A")]
			UserDrivenParsing = 16777216UL,
			// Token: 0x0400017B RID: 379
			[Token(Token = "0x400017B")]
			CanonicalDnsHost = 33554432UL,
			// Token: 0x0400017C RID: 380
			[Token(Token = "0x400017C")]
			ErrorOrParsingRecursion = 67108864UL,
			// Token: 0x0400017D RID: 381
			[Token(Token = "0x400017D")]
			DosPath = 134217728UL,
			// Token: 0x0400017E RID: 382
			[Token(Token = "0x400017E")]
			UncPath = 268435456UL,
			// Token: 0x0400017F RID: 383
			[Token(Token = "0x400017F")]
			ImplicitFile = 536870912UL,
			// Token: 0x04000180 RID: 384
			[Token(Token = "0x4000180")]
			MinimalUriInfoSet = 1073741824UL,
			// Token: 0x04000181 RID: 385
			[Token(Token = "0x4000181")]
			AllUriInfoSet = 2147483648UL,
			// Token: 0x04000182 RID: 386
			[Token(Token = "0x4000182")]
			IdnHost = 4294967296UL,
			// Token: 0x04000183 RID: 387
			[Token(Token = "0x4000183")]
			HasUnicode = 8589934592UL,
			// Token: 0x04000184 RID: 388
			[Token(Token = "0x4000184")]
			HostUnicodeNormalized = 17179869184UL,
			// Token: 0x04000185 RID: 389
			[Token(Token = "0x4000185")]
			RestUnicodeNormalized = 34359738368UL,
			// Token: 0x04000186 RID: 390
			[Token(Token = "0x4000186")]
			UnicodeHost = 68719476736UL,
			// Token: 0x04000187 RID: 391
			[Token(Token = "0x4000187")]
			IntranetUri = 137438953472UL,
			// Token: 0x04000188 RID: 392
			[Token(Token = "0x4000188")]
			UseOrigUncdStrOffset = 274877906944UL,
			// Token: 0x04000189 RID: 393
			[Token(Token = "0x4000189")]
			UserIriCanonical = 549755813888UL,
			// Token: 0x0400018A RID: 394
			[Token(Token = "0x400018A")]
			PathIriCanonical = 1099511627776UL,
			// Token: 0x0400018B RID: 395
			[Token(Token = "0x400018B")]
			QueryIriCanonical = 2199023255552UL,
			// Token: 0x0400018C RID: 396
			[Token(Token = "0x400018C")]
			FragmentIriCanonical = 4398046511104UL,
			// Token: 0x0400018D RID: 397
			[Token(Token = "0x400018D")]
			IriCanonical = 8246337208320UL,
			// Token: 0x0400018E RID: 398
			[Token(Token = "0x400018E")]
			CompressedSlashes = 17592186044416UL
		}

		// Token: 0x02000076 RID: 118
		[Token(Token = "0x2000076")]
		private class UriInfo
		{
			// Token: 0x06000264 RID: 612 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000264")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public UriInfo()
			{
			}

			// Token: 0x0400018F RID: 399
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400018F")]
			public string Host;

			// Token: 0x04000190 RID: 400
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000190")]
			public string ScopeId;

			// Token: 0x04000191 RID: 401
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000191")]
			public string String;

			// Token: 0x04000192 RID: 402
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000192")]
			public Uri.Offset Offset;

			// Token: 0x04000193 RID: 403
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4000193")]
			public string DnsSafeHost;

			// Token: 0x04000194 RID: 404
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000194")]
			public Uri.MoreInfo MoreInfo;
		}

		// Token: 0x02000077 RID: 119
		[Token(Token = "0x2000077")]
		private struct Offset
		{
			// Token: 0x04000195 RID: 405
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000195")]
			public ushort Scheme;

			// Token: 0x04000196 RID: 406
			[FieldOffset(Offset = "0x2")]
			[Token(Token = "0x4000196")]
			public ushort User;

			// Token: 0x04000197 RID: 407
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000197")]
			public ushort Host;

			// Token: 0x04000198 RID: 408
			[FieldOffset(Offset = "0x6")]
			[Token(Token = "0x4000198")]
			public ushort PortValue;

			// Token: 0x04000199 RID: 409
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000199")]
			public ushort Path;

			// Token: 0x0400019A RID: 410
			[FieldOffset(Offset = "0xA")]
			[Token(Token = "0x400019A")]
			public ushort Query;

			// Token: 0x0400019B RID: 411
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400019B")]
			public ushort Fragment;

			// Token: 0x0400019C RID: 412
			[FieldOffset(Offset = "0xE")]
			[Token(Token = "0x400019C")]
			public ushort End;
		}

		// Token: 0x02000078 RID: 120
		[Token(Token = "0x2000078")]
		private class MoreInfo
		{
			// Token: 0x06000265 RID: 613 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000265")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public MoreInfo()
			{
			}

			// Token: 0x0400019D RID: 413
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400019D")]
			public string Path;

			// Token: 0x0400019E RID: 414
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400019E")]
			public string Query;

			// Token: 0x0400019F RID: 415
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400019F")]
			public string Fragment;

			// Token: 0x040001A0 RID: 416
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40001A0")]
			public string AbsoluteUri;

			// Token: 0x040001A1 RID: 417
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40001A1")]
			public int Hash;

			// Token: 0x040001A2 RID: 418
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40001A2")]
			public string RemoteUrl;
		}

		// Token: 0x02000079 RID: 121
		[Token(Token = "0x2000079")]
		[Flags]
		private enum Check
		{
			// Token: 0x040001A4 RID: 420
			[Token(Token = "0x40001A4")]
			None = 0,
			// Token: 0x040001A5 RID: 421
			[Token(Token = "0x40001A5")]
			EscapedCanonical = 1,
			// Token: 0x040001A6 RID: 422
			[Token(Token = "0x40001A6")]
			DisplayCanonical = 2,
			// Token: 0x040001A7 RID: 423
			[Token(Token = "0x40001A7")]
			DotSlashAttn = 4,
			// Token: 0x040001A8 RID: 424
			[Token(Token = "0x40001A8")]
			DotSlashEscaped = 128,
			// Token: 0x040001A9 RID: 425
			[Token(Token = "0x40001A9")]
			BackslashInPath = 16,
			// Token: 0x040001AA RID: 426
			[Token(Token = "0x40001AA")]
			ReservedFound = 32,
			// Token: 0x040001AB RID: 427
			[Token(Token = "0x40001AB")]
			NotIriCanonical = 64,
			// Token: 0x040001AC RID: 428
			[Token(Token = "0x40001AC")]
			FoundNonAscii = 8
		}
	}
}
