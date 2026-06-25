using System;
using System.IO;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Provides an HTTP-specific implementation of the <see cref="T:System.Net.WebResponse" /> class.</summary>
	// Token: 0x020001CD RID: 461
	[Token(Token = "0x20001CD")]
	[Serializable]
	public class HttpWebResponse : WebResponse, ISerializable, IDisposable
	{
		// Token: 0x06000A81 RID: 2689 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A81")]
		[Address(RVA = "0x6163D0", Offset = "0x6157D0", VA = "0x106163D0")]
		internal HttpWebResponse(Uri uri, string method, WebConnectionData data, CookieContainer container)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.HttpWebResponse" /> class from the specified <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> instances.</summary>
		/// <param name="serializationInfo">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that contains the information required to serialize the new <see cref="T:System.Net.HttpWebRequest" />.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains the source of the serialized stream that is associated with the new <see cref="T:System.Net.HttpWebRequest" />.</param>
		// Token: 0x06000A82 RID: 2690 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A82")]
		[Address(RVA = "0x6161E0", Offset = "0x6155E0", VA = "0x106161E0")]
		[Obsolete]
		protected HttpWebResponse(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Gets the headers that are associated with this response from the server.</summary>
		/// <returns>A <see cref="T:System.Net.WebHeaderCollection" /> that contains the header information returned with the response.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The current instance has been disposed.</exception>
		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000A83 RID: 2691 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000201")]
		public override WebHeaderCollection Headers
		{
			[Token(Token = "0x6000A83")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "13")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the URI of the Internet resource that responded to the request.</summary>
		/// <returns>The URI of the Internet resource that responded to the request.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The current instance has been disposed.</exception>
		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000A84 RID: 2692 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000202")]
		public override Uri ResponseUri
		{
			[Token(Token = "0x6000A84")]
			[Address(RVA = "0x616610", Offset = "0x615A10", VA = "0x10616610", Slot = "12")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the status of the response.</summary>
		/// <returns>One of the <see cref="T:System.Net.HttpStatusCode" /> values.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The current instance has been disposed.</exception>
		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000A85 RID: 2693 RVA: 0x00005AA8 File Offset: 0x00003CA8
		[Token(Token = "0x17000203")]
		public virtual HttpStatusCode StatusCode
		{
			[Token(Token = "0x6000A85")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270", Slot = "14")]
			get
			{
				return (HttpStatusCode)0;
			}
		}

		/// <summary>Gets the status description returned with the response.</summary>
		/// <returns>A string that describes the status of the response.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The current instance has been disposed.</exception>
		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000A86 RID: 2694 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000204")]
		public virtual string StatusDescription
		{
			[Token(Token = "0x6000A86")]
			[Address(RVA = "0x616630", Offset = "0x615A30", VA = "0x10616630", Slot = "15")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A87")]
		[Address(RVA = "0x6160A0", Offset = "0x6154A0", VA = "0x106160A0")]
		internal void ReadAll()
		{
		}

		/// <summary>Gets the stream that is used to read the body of the response from the server.</summary>
		/// <returns>A <see cref="T:System.IO.Stream" /> containing the body of the response.</returns>
		/// <exception cref="T:System.Net.ProtocolViolationException">There is no response stream.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The current instance has been disposed.</exception>
		// Token: 0x06000A88 RID: 2696 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A88")]
		[Address(RVA = "0x616020", Offset = "0x615420", VA = "0x10616020", Slot = "11")]
		public override Stream GetResponseStream()
		{
			return null;
		}

		/// <summary>Serializes this instance into the specified <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object.</summary>
		/// <param name="serializationInfo">The object into which this <see cref="T:System.Net.HttpWebResponse" /> will be serialized.</param>
		/// <param name="streamingContext">The destination of the serialization.</param>
		// Token: 0x06000A89 RID: 2697 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A89")]
		[Address(RVA = "0x558310", Offset = "0x557710", VA = "0x10558310", Slot = "6")]
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the data needed to serialize the target object.</summary>
		/// <param name="serializationInfo">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to populate with data.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that specifies the destination for this serialization.</param>
		// Token: 0x06000A8A RID: 2698 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A8A")]
		[Address(RVA = "0x615F40", Offset = "0x615340", VA = "0x10615F40", Slot = "8")]
		protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Closes the response stream.</summary>
		/// <exception cref="T:System.ObjectDisposedException">.NET Core only: This <see cref="T:System.Net.HttpWebResponse" /> object has been disposed.</exception>
		// Token: 0x06000A8B RID: 2699 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A8B")]
		[Address(RVA = "0x615D00", Offset = "0x615100", VA = "0x10615D00", Slot = "9")]
		public override void Close()
		{
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A8C")]
		[Address(RVA = "0x616190", Offset = "0x615590", VA = "0x10616190", Slot = "7")]
		void IDisposable.Dispose()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Net.HttpWebResponse" />, and optionally disposes of the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to releases only unmanaged resources.</param>
		// Token: 0x06000A8D RID: 2701 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A8D")]
		[Address(RVA = "0x615D30", Offset = "0x615130", VA = "0x10615D30", Slot = "10")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A8E")]
		[Address(RVA = "0x615C90", Offset = "0x615090", VA = "0x10615C90")]
		private void CheckDisposed()
		{
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A8F")]
		[Address(RVA = "0x615D60", Offset = "0x615160", VA = "0x10615D60")]
		private void FillCookies()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.HttpWebResponse" /> class.</summary>
		// Token: 0x06000A90 RID: 2704 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A90")]
		[Address(RVA = "0x6161B0", Offset = "0x6155B0", VA = "0x106161B0")]
		[Obsolete]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x13DE0", Offset = "0x131E0")]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x13DE0", Offset = "0x131E0")]
		public HttpWebResponse()
		{
		}

		// Token: 0x0400072D RID: 1837
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400072D")]
		private Uri uri;

		// Token: 0x0400072E RID: 1838
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400072E")]
		private WebHeaderCollection webHeaders;

		// Token: 0x0400072F RID: 1839
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400072F")]
		private CookieCollection cookieCollection;

		// Token: 0x04000730 RID: 1840
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000730")]
		private string method;

		// Token: 0x04000731 RID: 1841
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000731")]
		private Version version;

		// Token: 0x04000732 RID: 1842
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000732")]
		private HttpStatusCode statusCode;

		// Token: 0x04000733 RID: 1843
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000733")]
		private string statusDescription;

		// Token: 0x04000734 RID: 1844
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000734")]
		private long contentLength;

		// Token: 0x04000735 RID: 1845
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000735")]
		private string contentType;

		// Token: 0x04000736 RID: 1846
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000736")]
		private CookieContainer cookie_container;

		// Token: 0x04000737 RID: 1847
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000737")]
		private bool disposed;

		// Token: 0x04000738 RID: 1848
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000738")]
		private Stream stream;
	}
}
