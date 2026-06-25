using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Provides a custom constructor for uniform resource identifiers (URIs) and modifies URIs for the <see cref="T:System.Uri" /> class.</summary>
	// Token: 0x02000071 RID: 113
	[Token(Token = "0x2000071")]
	public class UriBuilder
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.UriBuilder" /> class.</summary>
		// Token: 0x060001D5 RID: 469 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001D5")]
		[Address(RVA = "0xD45740", Offset = "0xD44B40", VA = "0x10D45740")]
		public UriBuilder()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.UriBuilder" /> class with the specified <see cref="T:System.Uri" /> instance.</summary>
		/// <param name="uri">An instance of the <see cref="T:System.Uri" /> class.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="uri" /> is <see langword="null" />.</exception>
		// Token: 0x060001D6 RID: 470 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001D6")]
		[Address(RVA = "0xD45530", Offset = "0xD44930", VA = "0x10D45530")]
		public UriBuilder(Uri uri)
		{
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001D7")]
		[Address(RVA = "0xD44D40", Offset = "0xD44140", VA = "0x10D44D40")]
		private void Init(Uri uri)
		{
		}

		/// <summary>Gets or sets the Domain Name System (DNS) host name or IP address of a server.</summary>
		/// <returns>The DNS host name or IP address of the server.</returns>
		// Token: 0x1700003F RID: 63
		// (set) Token: 0x060001D8 RID: 472 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700003F")]
		public string Host
		{
			[Token(Token = "0x60001D8")]
			[Address(RVA = "0xD45960", Offset = "0xD44D60", VA = "0x10D45960")]
			set
			{
			}
		}

		/// <summary>Gets or sets the path to the resource referenced by the URI.</summary>
		/// <returns>The path to the resource referenced by the URI.</returns>
		// Token: 0x17000040 RID: 64
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000040")]
		public string Path
		{
			[Token(Token = "0x60001D9")]
			[Address(RVA = "0xD45A00", Offset = "0xD44E00", VA = "0x10D45A00")]
			set
			{
			}
		}

		/// <summary>Gets or sets the port number of the URI.</summary>
		/// <returns>The port number of the URI.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The port cannot be set to a value less than -1 or greater than 65,535.</exception>
		// Token: 0x17000041 RID: 65
		// (set) Token: 0x060001DA RID: 474 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000041")]
		public int Port
		{
			[Token(Token = "0x60001DA")]
			[Address(RVA = "0xD45B20", Offset = "0xD44F20", VA = "0x10D45B20")]
			set
			{
			}
		}

		/// <summary>Gets or sets the scheme name of the URI.</summary>
		/// <returns>The scheme of the URI.</returns>
		/// <exception cref="T:System.ArgumentException">The scheme cannot be set to an invalid scheme name.</exception>
		// Token: 0x17000042 RID: 66
		// (set) Token: 0x060001DB RID: 475 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000042")]
		public string Scheme
		{
			[Token(Token = "0x60001DB")]
			[Address(RVA = "0xD45B90", Offset = "0xD44F90", VA = "0x10D45B90")]
			set
			{
			}
		}

		/// <summary>Gets the <see cref="T:System.Uri" /> instance constructed by the specified <see cref="T:System.UriBuilder" /> instance.</summary>
		/// <returns>A <see cref="T:System.Uri" /> that contains the URI constructed by the <see cref="T:System.UriBuilder" />.</returns>
		/// <exception cref="T:System.UriFormatException">In the .NET for Windows Store apps or the Portable Class Library, catch the base class exception, <see cref="T:System.FormatException" />, instead.  
		///
		///
		///
		///
		///  The URI constructed by the <see cref="T:System.UriBuilder" /> properties is invalid.</exception>
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060001DC RID: 476 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000043")]
		public Uri Uri
		{
			[Token(Token = "0x60001DC")]
			[Address(RVA = "0xD45800", Offset = "0xD44C00", VA = "0x10D45800")]
			get
			{
				return null;
			}
		}

		/// <summary>Compares an existing <see cref="T:System.Uri" /> instance with the contents of the <see cref="T:System.UriBuilder" /> for equality.</summary>
		/// <param name="rparam">The object to compare with the current instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="rparam" /> represents the same <see cref="T:System.Uri" /> as the <see cref="T:System.Uri" /> constructed by this <see cref="T:System.UriBuilder" /> instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x060001DD RID: 477 RVA: 0x000027A8 File Offset: 0x000009A8
		[Token(Token = "0x60001DD")]
		[Address(RVA = "0xD44CA0", Offset = "0xD440A0", VA = "0x10D44CA0", Slot = "0")]
		public override bool Equals(object rparam)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for the URI.</summary>
		/// <returns>The hash code generated for the URI.</returns>
		// Token: 0x060001DE RID: 478 RVA: 0x000027C0 File Offset: 0x000009C0
		[Token(Token = "0x60001DE")]
		[Address(RVA = "0xD44D00", Offset = "0xD44100", VA = "0x10D44D00", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001DF")]
		[Address(RVA = "0xD44E70", Offset = "0xD44270", VA = "0x10D44E70")]
		private void SetFieldsFromUri(Uri uri)
		{
		}

		/// <summary>Returns the display string for the specified <see cref="T:System.UriBuilder" /> instance.</summary>
		/// <returns>The string that contains the unescaped display string of the <see cref="T:System.UriBuilder" />.</returns>
		/// <exception cref="T:System.UriFormatException">In the .NET for Windows Store apps or the Portable Class Library, catch the base class exception, <see cref="T:System.FormatException" />, instead.  
		///
		///
		///
		///
		///  The <see cref="T:System.UriBuilder" /> instance has a bad password.</exception>
		// Token: 0x060001E0 RID: 480 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E0")]
		[Address(RVA = "0xD44F90", Offset = "0xD44390", VA = "0x10D44F90", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000128 RID: 296
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000128")]
		private bool _changed;

		// Token: 0x04000129 RID: 297
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000129")]
		private string _fragment;

		// Token: 0x0400012A RID: 298
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400012A")]
		private string _host;

		// Token: 0x0400012B RID: 299
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400012B")]
		private string _password;

		// Token: 0x0400012C RID: 300
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400012C")]
		private string _path;

		// Token: 0x0400012D RID: 301
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400012D")]
		private int _port;

		// Token: 0x0400012E RID: 302
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400012E")]
		private string _query;

		// Token: 0x0400012F RID: 303
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400012F")]
		private string _scheme;

		// Token: 0x04000130 RID: 304
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000130")]
		private string _schemeDelimiter;

		// Token: 0x04000131 RID: 305
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000131")]
		private Uri _uri;

		// Token: 0x04000132 RID: 306
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000132")]
		private string _username;
	}
}
