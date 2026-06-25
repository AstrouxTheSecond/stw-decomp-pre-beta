using System;
using System.IO;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Encapsulates a File Transfer Protocol (FTP) server's response to a request.</summary>
	// Token: 0x020001C7 RID: 455
	[Token(Token = "0x20001C7")]
	public class FtpWebResponse : WebResponse
	{
		// Token: 0x06000A1E RID: 2590 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A1E")]
		[Address(RVA = "0x60F100", Offset = "0x60E500", VA = "0x1060F100")]
		internal FtpWebResponse(FtpWebRequest request, Uri uri, string method, bool keepAlive)
		{
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A1F")]
		[Address(RVA = "0x60F1B0", Offset = "0x60E5B0", VA = "0x1060F1B0")]
		internal FtpWebResponse(FtpWebRequest request, Uri uri, string method, FtpStatusCode statusCode, string statusDescription)
		{
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A20")]
		[Address(RVA = "0x60F0D0", Offset = "0x60E4D0", VA = "0x1060F0D0")]
		internal FtpWebResponse(FtpWebRequest request, Uri uri, string method, FtpStatus status)
		{
		}

		/// <summary>Gets an empty <see cref="T:System.Net.WebHeaderCollection" /> object.</summary>
		/// <returns>An empty <see cref="T:System.Net.WebHeaderCollection" /> object.</returns>
		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000A21 RID: 2593 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D7")]
		public override WebHeaderCollection Headers
		{
			[Token(Token = "0x6000A21")]
			[Address(RVA = "0x60F270", Offset = "0x60E670", VA = "0x1060F270", Slot = "13")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the URI that sent the response to the request.</summary>
		/// <returns>A <see cref="T:System.Uri" /> instance that identifies the resource associated with this response.</returns>
		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000A22 RID: 2594 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D8")]
		public override Uri ResponseUri
		{
			[Token(Token = "0x6000A22")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "12")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the date and time that a file on an FTP server was last modified.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> that contains the last modified date and time for a file.</returns>
		// Token: 0x170001D9 RID: 473
		// (set) Token: 0x06000A23 RID: 2595 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001D9")]
		internal DateTime LastModified
		{
			[Token(Token = "0x6000A23")]
			[Address(RVA = "0x368CE0", Offset = "0x3680E0", VA = "0x10368CE0")]
			set
			{
			}
		}

		/// <summary>Gets the message sent by the FTP server when a connection is established prior to logon.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the banner message sent by the server; otherwise, <see cref="F:System.String.Empty" /> if no message is sent.</returns>
		// Token: 0x170001DA RID: 474
		// (set) Token: 0x06000A24 RID: 2596 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001DA")]
		internal string BannerMessage
		{
			[Token(Token = "0x6000A24")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			set
			{
			}
		}

		/// <summary>Gets the message sent by the FTP server when authentication is complete.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the welcome message sent by the server; otherwise, <see cref="F:System.String.Empty" /> if no message is sent.</returns>
		// Token: 0x170001DB RID: 475
		// (set) Token: 0x06000A25 RID: 2597 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001DB")]
		internal string WelcomeMessage
		{
			[Token(Token = "0x6000A25")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			set
			{
			}
		}

		/// <summary>Gets the most recent status code sent from the FTP server.</summary>
		/// <returns>An <see cref="T:System.Net.FtpStatusCode" /> value that indicates the most recent status code returned with this response.</returns>
		// Token: 0x170001DC RID: 476
		// (set) Token: 0x06000A26 RID: 2598 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001DC")]
		internal FtpStatusCode StatusCode
		{
			[Token(Token = "0x6000A26")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
			set
			{
			}
		}

		/// <summary>Frees the resources held by the response.</summary>
		// Token: 0x06000A27 RID: 2599 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A27")]
		[Address(RVA = "0x60EF00", Offset = "0x60E300", VA = "0x1060EF00", Slot = "9")]
		public override void Close()
		{
		}

		/// <summary>Retrieves the stream that contains response data sent from an FTP server.</summary>
		/// <returns>A readable <see cref="T:System.IO.Stream" /> instance that contains data returned with the response; otherwise, <see cref="F:System.IO.Stream.Null" /> if no response data was returned by the server.</returns>
		/// <exception cref="T:System.InvalidOperationException">The response did not return a data stream.</exception>
		// Token: 0x06000A28 RID: 2600 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A28")]
		[Address(RVA = "0x60EFA0", Offset = "0x60E3A0", VA = "0x1060EFA0", Slot = "11")]
		public override Stream GetResponseStream()
		{
			return null;
		}

		// Token: 0x170001DD RID: 477
		// (set) Token: 0x06000A29 RID: 2601 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001DD")]
		internal Stream Stream
		{
			[Token(Token = "0x6000A29")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A2A")]
		[Address(RVA = "0x60F0B0", Offset = "0x60E4B0", VA = "0x1060F0B0")]
		internal void UpdateStatus(FtpStatus status)
		{
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A2B")]
		[Address(RVA = "0x60EE90", Offset = "0x60E290", VA = "0x1060EE90")]
		private void CheckDisposed()
		{
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x00005820 File Offset: 0x00003A20
		[Token(Token = "0x6000A2C")]
		[Address(RVA = "0x60F090", Offset = "0x60E490", VA = "0x1060F090")]
		internal bool IsFinal()
		{
			return default(bool);
		}

		// Token: 0x040006DA RID: 1754
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40006DA")]
		private Stream stream;

		// Token: 0x040006DB RID: 1755
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40006DB")]
		private Uri uri;

		// Token: 0x040006DC RID: 1756
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40006DC")]
		private FtpStatusCode statusCode;

		// Token: 0x040006DD RID: 1757
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40006DD")]
		private DateTime lastModified;

		// Token: 0x040006DE RID: 1758
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40006DE")]
		private string bannerMessage;

		// Token: 0x040006DF RID: 1759
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40006DF")]
		private string welcomeMessage;

		// Token: 0x040006E0 RID: 1760
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40006E0")]
		private string exitMessage;

		// Token: 0x040006E1 RID: 1761
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40006E1")]
		private string statusDescription;

		// Token: 0x040006E2 RID: 1762
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40006E2")]
		private string method;

		// Token: 0x040006E3 RID: 1763
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40006E3")]
		private bool disposed;

		// Token: 0x040006E4 RID: 1764
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40006E4")]
		private FtpWebRequest request;

		// Token: 0x040006E5 RID: 1765
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40006E5")]
		internal long contentLength;
	}
}
