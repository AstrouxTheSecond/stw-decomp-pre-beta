using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;
using Cpp2IlInjected;
using Mono.Security.Interface;

namespace System.Net
{
	/// <summary>Provides an HTTP-specific implementation of the <see cref="T:System.Net.WebRequest" /> class.</summary>
	// Token: 0x020001C9 RID: 457
	[Token(Token = "0x20001C9")]
	[Serializable]
	public class HttpWebRequest : WebRequest, ISerializable
	{
		// Token: 0x06000A2F RID: 2607 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A2F")]
		[Address(RVA = "0x6151C0", Offset = "0x6145C0", VA = "0x106151C0")]
		static HttpWebRequest()
		{
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A30")]
		[Address(RVA = "0x615220", Offset = "0x614620", VA = "0x10615220")]
		public HttpWebRequest(Uri uri)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.HttpWebRequest" /> class from the specified instances of the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> classes. This constructor is obsolete.</summary>
		/// <param name="serializationInfo">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that contains the information required to serialize the new <see cref="T:System.Net.HttpWebRequest" /> object.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object that contains the source and destination of the serialized stream associated with the new <see cref="T:System.Net.HttpWebRequest" /> object.</param>
		// Token: 0x06000A31 RID: 2609 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A31")]
		[Address(RVA = "0x615380", Offset = "0x614780", VA = "0x10615380")]
		[Obsolete]
		protected HttpWebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A32")]
		[Address(RVA = "0x614090", Offset = "0x613490", VA = "0x10614090")]
		private void ResetAuthorization()
		{
		}

		/// <summary>Gets the Uniform Resource Identifier (URI) of the Internet resource that actually responds to the request.</summary>
		/// <returns>A <see cref="T:System.Uri" /> that identifies the Internet resource that actually responds to the request. The default is the URI used by the <see cref="M:System.Net.WebRequest.Create(System.String)" /> method to initialize the request.</returns>
		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000A34 RID: 2612 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001DE")]
		public Uri Address
		{
			[Token(Token = "0x6000A33")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000A34")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			internal set
			{
			}
		}

		/// <summary>Gets or sets a value that indicates whether to buffer the data sent to the Internet resource.</summary>
		/// <returns>
		///   <see langword="true" /> to enable buffering of the data sent to the Internet resource; <see langword="false" /> to disable buffering. The default is <see langword="true" />.</returns>
		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x00005838 File Offset: 0x00003A38
		[Token(Token = "0x170001DF")]
		public virtual bool AllowWriteStreamBuffering
		{
			[Token(Token = "0x6000A35")]
			[Address(RVA = "0x615810", Offset = "0x614C10", VA = "0x10615810", Slot = "23")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the type of decompression that is used.</summary>
		/// <returns>A <see cref="T:System.Net.DecompressionMethods" /> object that indicates the type of decompression that is used.</returns>
		/// <exception cref="T:System.InvalidOperationException">The object's current state does not allow this property to be set.</exception>
		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000A36 RID: 2614 RVA: 0x00005850 File Offset: 0x00003A50
		[Token(Token = "0x170001E0")]
		public DecompressionMethods AutomaticDecompression
		{
			[Token(Token = "0x6000A36")]
			[Address(RVA = "0x2A32C0", Offset = "0x2A26C0", VA = "0x102A32C0")]
			get
			{
				return DecompressionMethods.None;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x00005868 File Offset: 0x00003A68
		[Token(Token = "0x170001E1")]
		internal bool InternalAllowBuffering
		{
			[Token(Token = "0x6000A37")]
			[Address(RVA = "0x6158C0", Offset = "0x614CC0", VA = "0x106158C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000A38 RID: 2616 RVA: 0x00005880 File Offset: 0x00003A80
		[Token(Token = "0x170001E2")]
		private bool MethodWithBuffer
		{
			[Token(Token = "0x6000A38")]
			[Address(RVA = "0x6158E0", Offset = "0x614CE0", VA = "0x106158E0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001E3")]
		internal MonoTlsProvider TlsProvider
		{
			[Token(Token = "0x6000A39")]
			[Address(RVA = "0x2A3170", Offset = "0x2A2570", VA = "0x102A3170")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000A3A RID: 2618 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001E4")]
		internal MonoTlsSettings TlsSettings
		{
			[Token(Token = "0x6000A3A")]
			[Address(RVA = "0x210A90", Offset = "0x20FE90", VA = "0x10210A90")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the collection of security certificates that are associated with this request.</summary>
		/// <returns>The <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" /> that contains the security certificates associated with this request.</returns>
		/// <exception cref="T:System.ArgumentNullException">The value specified for a set operation is <see langword="null" />.</exception>
		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001E5")]
		public X509CertificateCollection ClientCertificates
		{
			[Token(Token = "0x6000A3B")]
			[Address(RVA = "0x615820", Offset = "0x614C20", VA = "0x10615820")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the <see langword="Content-length" /> HTTP header.</summary>
		/// <returns>The number of bytes of data to send to the Internet resource. The default is -1, which indicates the property has not been set and that there is no request data to send.</returns>
		/// <exception cref="T:System.InvalidOperationException">The request has been started by calling the <see cref="M:System.Net.HttpWebRequest.GetRequestStream" />, <see cref="M:System.Net.HttpWebRequest.BeginGetRequestStream(System.AsyncCallback,System.Object)" />, <see cref="M:System.Net.HttpWebRequest.GetResponse" />, or <see cref="M:System.Net.HttpWebRequest.BeginGetResponse(System.AsyncCallback,System.Object)" /> method.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The new <see cref="P:System.Net.HttpWebRequest.ContentLength" /> value is less than 0.</exception>
		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000A3C RID: 2620 RVA: 0x00005898 File Offset: 0x00003A98
		[Token(Token = "0x170001E6")]
		public override long ContentLength
		{
			[Token(Token = "0x6000A3C")]
			[Address(RVA = "0x615870", Offset = "0x614C70", VA = "0x10615870", Slot = "13")]
			get
			{
				return 0L;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (set) Token: 0x06000A3D RID: 2621 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001E7")]
		internal long InternalContentLength
		{
			[Token(Token = "0x6000A3D")]
			[Address(RVA = "0x615A60", Offset = "0x614E60", VA = "0x10615A60")]
			set
			{
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000A3E RID: 2622 RVA: 0x000058B0 File Offset: 0x00003AB0
		// (set) Token: 0x06000A3F RID: 2623 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001E8")]
		internal bool ThrowOnError
		{
			[Token(Token = "0x6000A3E")]
			[Address(RVA = "0x6159D0", Offset = "0x614DD0", VA = "0x106159D0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000A3F")]
			[Address(RVA = "0x615C70", Offset = "0x615070", VA = "0x10615C70")]
			[CompilerGenerated]
			set
			{
			}
		}

		/// <summary>Gets or sets authentication information for the request.</summary>
		/// <returns>An <see cref="T:System.Net.ICredentials" /> that contains the authentication credentials associated with the request. The default is <see langword="null" />.</returns>
		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000A40 RID: 2624 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000A41 RID: 2625 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001E9")]
		public override ICredentials Credentials
		{
			[Token(Token = "0x6000A40")]
			[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0", Slot = "14")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000A41")]
			[Address(RVA = "0x1DBE50", Offset = "0x1DB250", VA = "0x101DBE50", Slot = "15")]
			set
			{
			}
		}

		/// <summary>Specifies a collection of the name/value pairs that make up the HTTP headers.</summary>
		/// <returns>A <see cref="T:System.Net.WebHeaderCollection" /> that contains the name/value pairs that make up the headers for the HTTP request.</returns>
		/// <exception cref="T:System.InvalidOperationException">The request has been started by calling the <see cref="M:System.Net.HttpWebRequest.GetRequestStream" />, <see cref="M:System.Net.HttpWebRequest.BeginGetRequestStream(System.AsyncCallback,System.Object)" />, <see cref="M:System.Net.HttpWebRequest.GetResponse" />, or <see cref="M:System.Net.HttpWebRequest.BeginGetResponse(System.AsyncCallback,System.Object)" /> method.</exception>
		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000A42 RID: 2626 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001EA")]
		public override WebHeaderCollection Headers
		{
			[Token(Token = "0x6000A42")]
			[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370", Slot = "12")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the Host header value to use in an HTTP request independent from the request URI.</summary>
		/// <returns>The Host header value in the HTTP request.</returns>
		/// <exception cref="T:System.ArgumentNullException">The Host header cannot be set to <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The Host header cannot be set to an invalid value.</exception>
		/// <exception cref="T:System.InvalidOperationException">The Host header cannot be set after the <see cref="T:System.Net.HttpWebRequest" /> has already started to be sent.</exception>
		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001EB")]
		public string Host
		{
			[Token(Token = "0x6000A43")]
			[Address(RVA = "0x615890", Offset = "0x614C90", VA = "0x10615890")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets a value that indicates whether to make a persistent connection to the Internet resource.</summary>
		/// <returns>
		///   <see langword="true" /> if the request to the Internet resource should contain a <see langword="Connection" /> HTTP header with the value Keep-alive; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x000058C8 File Offset: 0x00003AC8
		[Token(Token = "0x170001EC")]
		public bool KeepAlive
		{
			[Token(Token = "0x6000A44")]
			[Address(RVA = "0x4A7280", Offset = "0x4A6680", VA = "0x104A7280")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets a time-out in milliseconds when writing to or reading from a stream.</summary>
		/// <returns>The number of milliseconds before the writing or reading times out. The default value is 300,000 milliseconds (5 minutes).</returns>
		/// <exception cref="T:System.InvalidOperationException">The request has already been sent.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified for a set operation is less than or equal to zero and is not equal to <see cref="F:System.Threading.Timeout.Infinite" /></exception>
		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000A45 RID: 2629 RVA: 0x000058E0 File Offset: 0x00003AE0
		[Token(Token = "0x170001ED")]
		public int ReadWriteTimeout
		{
			[Token(Token = "0x6000A45")]
			[Address(RVA = "0x2A32B0", Offset = "0x2A26B0", VA = "0x102A32B0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets the method for the request.</summary>
		/// <returns>The request method to use to contact the Internet resource. The default value is GET.</returns>
		/// <exception cref="T:System.ArgumentException">No method is supplied.  
		///  -or-  
		///  The method string contains invalid characters.</exception>
		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000A47 RID: 2631 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001EE")]
		public override string Method
		{
			[Token(Token = "0x6000A46")]
			[Address(RVA = "0x2A2E60", Offset = "0x2A2260", VA = "0x102A2E60", Slot = "9")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000A47")]
			[Address(RVA = "0x615A80", Offset = "0x614E80", VA = "0x10615A80", Slot = "10")]
			set
			{
			}
		}

		/// <summary>Gets or sets proxy information for the request.</summary>
		/// <returns>The <see cref="T:System.Net.IWebProxy" /> object to use to proxy the request. The default value is set by calling the <see cref="P:System.Net.GlobalProxySelection.Select" /> property.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <see cref="P:System.Net.HttpWebRequest.Proxy" /> is set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The request has been started by calling <see cref="M:System.Net.HttpWebRequest.GetRequestStream" />, <see cref="M:System.Net.HttpWebRequest.BeginGetRequestStream(System.AsyncCallback,System.Object)" />, <see cref="M:System.Net.HttpWebRequest.GetResponse" />, or <see cref="M:System.Net.HttpWebRequest.BeginGetResponse(System.AsyncCallback,System.Object)" />.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have permission for the requested operation.</exception>
		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000A49 RID: 2633 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001EF")]
		public override IWebProxy Proxy
		{
			[Token(Token = "0x6000A48")]
			[Address(RVA = "0x1C6F00", Offset = "0x1C6300", VA = "0x101C6F00", Slot = "16")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000A49")]
			[Address(RVA = "0x615BD0", Offset = "0x614FD0", VA = "0x10615BD0", Slot = "17")]
			set
			{
			}
		}

		/// <summary>Gets the original Uniform Resource Identifier (URI) of the request.</summary>
		/// <returns>A <see cref="T:System.Uri" /> that contains the URI of the Internet resource passed to the <see cref="M:System.Net.WebRequest.Create(System.String)" /> method.</returns>
		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000A4A RID: 2634 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001F0")]
		public override Uri RequestUri
		{
			[Token(Token = "0x6000A4A")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270", Slot = "11")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets a value that indicates whether to send data in segments to the Internet resource.</summary>
		/// <returns>
		///   <see langword="true" /> to send data to the Internet resource in segments; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The request has been started by calling the <see cref="M:System.Net.HttpWebRequest.GetRequestStream" />, <see cref="M:System.Net.HttpWebRequest.BeginGetRequestStream(System.AsyncCallback,System.Object)" />, <see cref="M:System.Net.HttpWebRequest.GetResponse" />, or <see cref="M:System.Net.HttpWebRequest.BeginGetResponse(System.AsyncCallback,System.Object)" /> method.</exception>
		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000A4B RID: 2635 RVA: 0x000058F8 File Offset: 0x00003AF8
		[Token(Token = "0x170001F1")]
		public bool SendChunked
		{
			[Token(Token = "0x6000A4B")]
			[Address(RVA = "0x1C6740", Offset = "0x1C5B40", VA = "0x101C6740")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the service point to use for the request.</summary>
		/// <returns>A <see cref="T:System.Net.ServicePoint" /> that represents the network connection to the Internet resource.</returns>
		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001F2")]
		public ServicePoint ServicePoint
		{
			[Token(Token = "0x6000A4C")]
			[Address(RVA = "0x6159C0", Offset = "0x614DC0", VA = "0x106159C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000A4D RID: 2637 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001F3")]
		internal ServicePoint ServicePointNoLock
		{
			[Token(Token = "0x6000A4D")]
			[Address(RVA = "0x1AAB30", Offset = "0x1A9F30", VA = "0x101AAB30")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the time-out value in milliseconds for the <see cref="M:System.Net.HttpWebRequest.GetResponse" /> and <see cref="M:System.Net.HttpWebRequest.GetRequestStream" /> methods.</summary>
		/// <returns>The number of milliseconds to wait before the request times out. The default value is 100,000 milliseconds (100 seconds).</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified is less than zero and is not <see cref="F:System.Threading.Timeout.Infinite" />.</exception>
		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000A4E RID: 2638 RVA: 0x00005910 File Offset: 0x00003B10
		[Token(Token = "0x170001F4")]
		public override int Timeout
		{
			[Token(Token = "0x6000A4E")]
			[Address(RVA = "0x1A90C0", Offset = "0x1A84C0", VA = "0x101A90C0", Slot = "18")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets the value of the <see langword="Transfer-encoding" /> HTTP header.</summary>
		/// <returns>The value of the <see langword="Transfer-encoding" /> HTTP header. The default value is <see langword="null" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="P:System.Net.HttpWebRequest.TransferEncoding" /> is set when <see cref="P:System.Net.HttpWebRequest.SendChunked" /> is <see langword="false" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <see cref="P:System.Net.HttpWebRequest.TransferEncoding" /> is set to the value "Chunked".</exception>
		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000A4F RID: 2639 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001F5")]
		public string TransferEncoding
		{
			[Token(Token = "0x6000A4F")]
			[Address(RVA = "0x6159E0", Offset = "0x614DE0", VA = "0x106159E0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets a value that indicates whether to allow high-speed NTLM-authenticated connection sharing.</summary>
		/// <returns>
		///   <see langword="true" /> to keep the authenticated connection open; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000A50 RID: 2640 RVA: 0x00005928 File Offset: 0x00003B28
		[Token(Token = "0x170001F6")]
		public bool UnsafeAuthenticatedConnectionSharing
		{
			[Token(Token = "0x6000A50")]
			[Address(RVA = "0x615A30", Offset = "0x614E30", VA = "0x10615A30")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000A51 RID: 2641 RVA: 0x00005940 File Offset: 0x00003B40
		// (set) Token: 0x06000A52 RID: 2642 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001F7")]
		internal bool ExpectContinue
		{
			[Token(Token = "0x6000A51")]
			[Address(RVA = "0x1A24D0", Offset = "0x1A18D0", VA = "0x101A24D0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000A52")]
			[Address(RVA = "0x49BEE0", Offset = "0x49B2E0", VA = "0x1049BEE0")]
			set
			{
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000A53 RID: 2643 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001F8")]
		internal Uri AuthUri
		{
			[Token(Token = "0x6000A53")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000A54 RID: 2644 RVA: 0x00005958 File Offset: 0x00003B58
		[Token(Token = "0x170001F9")]
		internal bool ProxyQuery
		{
			[Token(Token = "0x6000A54")]
			[Address(RVA = "0x615980", Offset = "0x614D80", VA = "0x10615980")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001FA")]
		internal ServerCertValidationCallback ServerCertValidationCallback
		{
			[Token(Token = "0x6000A55")]
			[Address(RVA = "0x3425B0", Offset = "0x3419B0", VA = "0x103425B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A56")]
		[Address(RVA = "0x6139E0", Offset = "0x612DE0", VA = "0x106139E0")]
		internal ServicePoint GetServicePoint()
		{
			return null;
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x00005970 File Offset: 0x00003B70
		[Token(Token = "0x6000A57")]
		[Address(RVA = "0x612720", Offset = "0x611B20", VA = "0x10612720")]
		private bool CheckIfForceWrite(SimpleAsyncResult result)
		{
			return default(bool);
		}

		/// <summary>Begins an asynchronous request to an Internet resource.</summary>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate</param>
		/// <param name="state">The state object for this request.</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous request for a response.</returns>
		/// <exception cref="T:System.InvalidOperationException">The stream is already in use by a previous call to <see cref="M:System.Net.HttpWebRequest.BeginGetResponse(System.AsyncCallback,System.Object)" />  
		///  -or-  
		///  <see cref="P:System.Net.HttpWebRequest.TransferEncoding" /> is set to a value and <see cref="P:System.Net.HttpWebRequest.SendChunked" /> is <see langword="false" />.  
		///  -or-  
		///  The thread pool is running out of threads.</exception>
		/// <exception cref="T:System.Net.ProtocolViolationException">
		///   <see cref="P:System.Net.HttpWebRequest.Method" /> is GET or HEAD, and either <see cref="P:System.Net.HttpWebRequest.ContentLength" /> is greater than zero or <see cref="P:System.Net.HttpWebRequest.SendChunked" /> is <see langword="true" />.  
		/// -or-  
		/// <see cref="P:System.Net.HttpWebRequest.KeepAlive" /> is <see langword="true" />, <see cref="P:System.Net.HttpWebRequest.AllowWriteStreamBuffering" /> is <see langword="false" />, and either <see cref="P:System.Net.HttpWebRequest.ContentLength" /> is -1, <see cref="P:System.Net.HttpWebRequest.SendChunked" /> is <see langword="false" /> and <see cref="P:System.Net.HttpWebRequest.Method" /> is POST or PUT.  
		/// -or-  
		/// The <see cref="T:System.Net.HttpWebRequest" /> has an entity body but the <see cref="M:System.Net.HttpWebRequest.BeginGetResponse(System.AsyncCallback,System.Object)" /> method is called without calling the <see cref="M:System.Net.HttpWebRequest.BeginGetRequestStream(System.AsyncCallback,System.Object)" /> method.  
		/// -or-  
		/// The <see cref="P:System.Net.HttpWebRequest.ContentLength" /> is greater than zero, but the application does not write all of the promised data.</exception>
		/// <exception cref="T:System.Net.WebException">
		///   <see cref="M:System.Net.HttpWebRequest.Abort" /> was previously called.</exception>
		// Token: 0x06000A58 RID: 2648 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A58")]
		[Address(RVA = "0x611DF0", Offset = "0x6111F0", VA = "0x10611DF0", Slot = "20")]
		public override IAsyncResult BeginGetResponse(AsyncCallback callback, object state)
		{
			return null;
		}

		/// <summary>Ends an asynchronous request to an Internet resource.</summary>
		/// <param name="asyncResult">The pending request for a response.</param>
		/// <returns>A <see cref="T:System.Net.WebResponse" /> that contains the response from the Internet resource.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">This method was called previously using <paramref name="asyncResult." />  
		///  -or-  
		///  The <see cref="P:System.Net.HttpWebRequest.ContentLength" /> property is greater than 0 but the data has not been written to the request stream.</exception>
		/// <exception cref="T:System.Net.WebException">
		///   <see cref="M:System.Net.HttpWebRequest.Abort" /> was previously called.  
		/// -or-  
		/// An error occurred while processing the request.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="asyncResult" /> was not returned by the current instance from a call to <see cref="M:System.Net.HttpWebRequest.BeginGetResponse(System.AsyncCallback,System.Object)" />.</exception>
		// Token: 0x06000A59 RID: 2649 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A59")]
		[Address(RVA = "0x612B00", Offset = "0x611F00", VA = "0x10612B00", Slot = "21")]
		public override WebResponse EndGetResponse(IAsyncResult asyncResult)
		{
			return null;
		}

		/// <summary>Returns a response from an Internet resource.</summary>
		/// <returns>A <see cref="T:System.Net.WebResponse" /> that contains the response from the Internet resource.</returns>
		/// <exception cref="T:System.InvalidOperationException">The stream is already in use by a previous call to <see cref="M:System.Net.HttpWebRequest.BeginGetResponse(System.AsyncCallback,System.Object)" />.  
		///  -or-  
		///  <see cref="P:System.Net.HttpWebRequest.TransferEncoding" /> is set to a value and <see cref="P:System.Net.HttpWebRequest.SendChunked" /> is <see langword="false" />.</exception>
		/// <exception cref="T:System.Net.ProtocolViolationException">
		///   <see cref="P:System.Net.HttpWebRequest.Method" /> is GET or HEAD, and either <see cref="P:System.Net.HttpWebRequest.ContentLength" /> is greater or equal to zero or <see cref="P:System.Net.HttpWebRequest.SendChunked" /> is <see langword="true" />.  
		/// -or-  
		/// <see cref="P:System.Net.HttpWebRequest.KeepAlive" /> is <see langword="true" />, <see cref="P:System.Net.HttpWebRequest.AllowWriteStreamBuffering" /> is <see langword="false" />, <see cref="P:System.Net.HttpWebRequest.ContentLength" /> is -1, <see cref="P:System.Net.HttpWebRequest.SendChunked" /> is <see langword="false" />, and <see cref="P:System.Net.HttpWebRequest.Method" /> is POST or PUT.  
		/// -or-  
		/// The <see cref="T:System.Net.HttpWebRequest" /> has an entity body but the <see cref="M:System.Net.HttpWebRequest.GetResponse" /> method is called without calling the <see cref="M:System.Net.HttpWebRequest.GetRequestStream" /> method.  
		/// -or-  
		/// The <see cref="P:System.Net.HttpWebRequest.ContentLength" /> is greater than zero, but the application does not write all of the promised data.</exception>
		/// <exception cref="T:System.NotSupportedException">The request cache validator indicated that the response for this request can be served from the cache; however, this request includes data to be sent to the server. Requests that send data must not use the cache. This exception can occur if you are using a custom cache validator that is incorrectly implemented.</exception>
		/// <exception cref="T:System.Net.WebException">
		///   <see cref="M:System.Net.HttpWebRequest.Abort" /> was previously called.  
		/// -or-  
		/// The time-out period for the request expired.  
		/// -or-  
		/// An error occurred while processing the request.</exception>
		// Token: 0x06000A5A RID: 2650 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A5A")]
		[Address(RVA = "0x613950", Offset = "0x612D50", VA = "0x10613950", Slot = "19")]
		public override WebResponse GetResponse()
		{
			return null;
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000A5B RID: 2651 RVA: 0x00005988 File Offset: 0x00003B88
		// (set) Token: 0x06000A5C RID: 2652 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001FB")]
		internal bool FinishedReading
		{
			[Token(Token = "0x6000A5B")]
			[Address(RVA = "0x615880", Offset = "0x614C80", VA = "0x10615880")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000A5C")]
			[Address(RVA = "0x615A40", Offset = "0x614E40", VA = "0x10615A40")]
			set
			{
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000A5D RID: 2653 RVA: 0x000059A0 File Offset: 0x00003BA0
		[Token(Token = "0x170001FC")]
		internal bool Aborted
		{
			[Token(Token = "0x6000A5D")]
			[Address(RVA = "0x6157E0", Offset = "0x614BE0", VA = "0x106157E0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Cancels a request to an Internet resource.</summary>
		// Token: 0x06000A5E RID: 2654 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A5E")]
		[Address(RVA = "0x611A30", Offset = "0x610E30", VA = "0x10611A30", Slot = "22")]
		public override void Abort()
		{
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the data needed to serialize the target object.</summary>
		/// <param name="serializationInfo">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to populate with data.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that specifies the destination for this serialization.</param>
		// Token: 0x06000A5F RID: 2655 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A5F")]
		[Address(RVA = "0x5591C0", Offset = "0x5585C0", VA = "0x105591C0", Slot = "6")]
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the data required to serialize the target object.</summary>
		/// <param name="serializationInfo">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to populate with data.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that specifies the destination for this serialization.</param>
		// Token: 0x06000A60 RID: 2656 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A60")]
		[Address(RVA = "0x613380", Offset = "0x612780", VA = "0x10613380", Slot = "7")]
		protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A61")]
		[Address(RVA = "0x612870", Offset = "0x611C70", VA = "0x10612870")]
		private void CheckRequestStarted()
		{
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A62")]
		[Address(RVA = "0x6129C0", Offset = "0x611DC0", VA = "0x106129C0")]
		internal void DoContinueDelegate(int statusCode, WebHeaderCollection headers)
		{
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A63")]
		[Address(RVA = "0x6140E0", Offset = "0x6134E0", VA = "0x106140E0")]
		private void RewriteRedirectToGet()
		{
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x000059B8 File Offset: 0x00003BB8
		[Token(Token = "0x6000A64")]
		[Address(RVA = "0x613C70", Offset = "0x613070", VA = "0x10613C70")]
		private bool Redirect(WebAsyncResult result, HttpStatusCode code, WebResponse response)
		{
			return default(bool);
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A65")]
		[Address(RVA = "0x612C30", Offset = "0x612030", VA = "0x10612C30")]
		private string GetHeaders()
		{
			return null;
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A66")]
		[Address(RVA = "0x6129E0", Offset = "0x611DE0", VA = "0x106129E0")]
		private void DoPreAuthenticate()
		{
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A67")]
		[Address(RVA = "0x614C30", Offset = "0x614030", VA = "0x10614C30")]
		internal void SetWriteStreamError(WebExceptionStatus status, Exception exc)
		{
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A68")]
		[Address(RVA = "0x6135C0", Offset = "0x6129C0", VA = "0x106135C0")]
		internal byte[] GetRequestHeaders()
		{
			return null;
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A69")]
		[Address(RVA = "0x614DF0", Offset = "0x6141F0", VA = "0x10614DF0")]
		internal void SetWriteStream(WebConnectionStream stream)
		{
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A6A")]
		[Address(RVA = "0x614D90", Offset = "0x614190", VA = "0x10614D90")]
		private void SetWriteStreamInner(SimpleAsyncCallback callback)
		{
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A6B")]
		[Address(RVA = "0x614BB0", Offset = "0x613FB0", VA = "0x10614BB0")]
		private void SetWriteStreamError(Exception exc)
		{
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A6C")]
		[Address(RVA = "0x614990", Offset = "0x613D90", VA = "0x10614990")]
		internal void SetResponseError(WebExceptionStatus status, Exception e, string where)
		{
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A6D")]
		[Address(RVA = "0x6128D0", Offset = "0x611CD0", VA = "0x106128D0")]
		private void CheckSendError(WebConnectionData data)
		{
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x000059D0 File Offset: 0x00003BD0
		[Token(Token = "0x6000A6E")]
		[Address(RVA = "0x613B10", Offset = "0x612F10", VA = "0x10613B10")]
		private bool HandleNtlmAuth(WebAsyncResult r)
		{
			return default(bool);
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A6F")]
		[Address(RVA = "0x614140", Offset = "0x613540", VA = "0x10614140")]
		internal void SetResponseData(WebConnectionData data)
		{
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x000059E8 File Offset: 0x00003BE8
		[Token(Token = "0x6000A70")]
		[Address(RVA = "0x612030", Offset = "0x611430", VA = "0x10612030")]
		private bool CheckAuthorization(WebResponse response, HttpStatusCode code)
		{
			return default(bool);
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x00005A00 File Offset: 0x00003C00
		[Token(Token = "0x6000A71")]
		[Address(RVA = "0x612070", Offset = "0x611470", VA = "0x10612070")]
		private bool CheckFinalStatus(WebAsyncResult result)
		{
			return default(bool);
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x00005A18 File Offset: 0x00003C18
		// (set) Token: 0x06000A73 RID: 2675 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001FD")]
		internal bool ReuseConnection
		{
			[Token(Token = "0x6000A72")]
			[Address(RVA = "0x6159B0", Offset = "0x614DB0", VA = "0x106159B0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000A73")]
			[Address(RVA = "0x615C50", Offset = "0x615050", VA = "0x10615C50")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A74")]
		[Address(RVA = "0x614FA0", Offset = "0x6143A0", VA = "0x10614FA0")]
		[CompilerGenerated]
		private void <SetWriteStream>b__258_0(SimpleAsyncResult result)
		{
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A75")]
		[Address(RVA = "0x6150D0", Offset = "0x6144D0", VA = "0x106150D0")]
		[CompilerGenerated]
		private void <SetWriteStream>b__258_1(SimpleAsyncResult inner)
		{
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x00005A30 File Offset: 0x00003C30
		[Token(Token = "0x6000A76")]
		[Address(RVA = "0x614EC0", Offset = "0x6142C0", VA = "0x10614EC0")]
		[CompilerGenerated]
		private bool <SetWriteStreamInner>b__259_0(SimpleAsyncResult result)
		{
			return default(bool);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.HttpWebRequest" /> class. This constructor is obsolete.</summary>
		// Token: 0x06000A77 RID: 2679 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A77")]
		[Address(RVA = "0x6151F0", Offset = "0x6145F0", VA = "0x106151F0")]
		[Obsolete]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x13CB0", Offset = "0x130B0")]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x13CB0", Offset = "0x130B0")]
		public HttpWebRequest()
		{
		}

		// Token: 0x040006E6 RID: 1766
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40006E6")]
		private Uri requestUri;

		// Token: 0x040006E7 RID: 1767
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40006E7")]
		private Uri actualUri;

		// Token: 0x040006E8 RID: 1768
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40006E8")]
		private bool hostChanged;

		// Token: 0x040006E9 RID: 1769
		[FieldOffset(Offset = "0x29")]
		[Token(Token = "0x40006E9")]
		private bool allowAutoRedirect;

		// Token: 0x040006EA RID: 1770
		[FieldOffset(Offset = "0x2A")]
		[Token(Token = "0x40006EA")]
		private bool allowBuffering;

		// Token: 0x040006EB RID: 1771
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40006EB")]
		private X509CertificateCollection certificates;

		// Token: 0x040006EC RID: 1772
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40006EC")]
		private string connectionGroup;

		// Token: 0x040006ED RID: 1773
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40006ED")]
		private bool haveContentLength;

		// Token: 0x040006EE RID: 1774
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40006EE")]
		private long contentLength;

		// Token: 0x040006EF RID: 1775
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40006EF")]
		private HttpContinueDelegate continueDelegate;

		// Token: 0x040006F0 RID: 1776
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40006F0")]
		private CookieContainer cookieContainer;

		// Token: 0x040006F1 RID: 1777
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40006F1")]
		private ICredentials credentials;

		// Token: 0x040006F2 RID: 1778
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40006F2")]
		private bool haveResponse;

		// Token: 0x040006F3 RID: 1779
		[FieldOffset(Offset = "0x4D")]
		[Token(Token = "0x40006F3")]
		private bool haveRequest;

		// Token: 0x040006F4 RID: 1780
		[FieldOffset(Offset = "0x4E")]
		[Token(Token = "0x40006F4")]
		private bool requestSent;

		// Token: 0x040006F5 RID: 1781
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40006F5")]
		private WebHeaderCollection webHeaders;

		// Token: 0x040006F6 RID: 1782
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40006F6")]
		private bool keepAlive;

		// Token: 0x040006F7 RID: 1783
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40006F7")]
		private int maxAutoRedirect;

		// Token: 0x040006F8 RID: 1784
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40006F8")]
		private string mediaType;

		// Token: 0x040006F9 RID: 1785
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40006F9")]
		private string method;

		// Token: 0x040006FA RID: 1786
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40006FA")]
		private string initialMethod;

		// Token: 0x040006FB RID: 1787
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40006FB")]
		private bool pipelined;

		// Token: 0x040006FC RID: 1788
		[FieldOffset(Offset = "0x69")]
		[Token(Token = "0x40006FC")]
		private bool preAuthenticate;

		// Token: 0x040006FD RID: 1789
		[FieldOffset(Offset = "0x6A")]
		[Token(Token = "0x40006FD")]
		private bool usedPreAuth;

		// Token: 0x040006FE RID: 1790
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40006FE")]
		private Version version;

		// Token: 0x040006FF RID: 1791
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40006FF")]
		private bool force_version;

		// Token: 0x04000700 RID: 1792
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000700")]
		private Version actualVersion;

		// Token: 0x04000701 RID: 1793
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000701")]
		private IWebProxy proxy;

		// Token: 0x04000702 RID: 1794
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000702")]
		private bool sendChunked;

		// Token: 0x04000703 RID: 1795
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000703")]
		private ServicePoint servicePoint;

		// Token: 0x04000704 RID: 1796
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x4000704")]
		private int timeout;

		// Token: 0x04000705 RID: 1797
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000705")]
		private WebConnectionStream writeStream;

		// Token: 0x04000706 RID: 1798
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x4000706")]
		private HttpWebResponse webResponse;

		// Token: 0x04000707 RID: 1799
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000707")]
		private WebAsyncResult asyncWrite;

		// Token: 0x04000708 RID: 1800
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x4000708")]
		private WebAsyncResult asyncRead;

		// Token: 0x04000709 RID: 1801
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000709")]
		private EventHandler abortHandler;

		// Token: 0x0400070A RID: 1802
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x400070A")]
		private int aborted;

		// Token: 0x0400070B RID: 1803
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x400070B")]
		private bool gotRequestStream;

		// Token: 0x0400070C RID: 1804
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x400070C")]
		private int redirects;

		// Token: 0x0400070D RID: 1805
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x400070D")]
		private bool expectContinue;

		// Token: 0x0400070E RID: 1806
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x400070E")]
		private byte[] bodyBuffer;

		// Token: 0x0400070F RID: 1807
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x400070F")]
		private int bodyBufferLength;

		// Token: 0x04000710 RID: 1808
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x4000710")]
		private bool getResponseCalled;

		// Token: 0x04000711 RID: 1809
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x4000711")]
		private Exception saved_exc;

		// Token: 0x04000712 RID: 1810
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x4000712")]
		private object locker;

		// Token: 0x04000713 RID: 1811
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x4000713")]
		private bool finished_reading;

		// Token: 0x04000714 RID: 1812
		[FieldOffset(Offset = "0xC4")]
		[Token(Token = "0x4000714")]
		internal WebConnection WebConnection;

		// Token: 0x04000715 RID: 1813
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x4000715")]
		private DecompressionMethods auto_decomp;

		// Token: 0x04000716 RID: 1814
		[Token(Token = "0x4000716")]
		private static int defaultMaxResponseHeadersLength;

		// Token: 0x04000717 RID: 1815
		[FieldOffset(Offset = "0xCC")]
		[Token(Token = "0x4000717")]
		private int readWriteTimeout;

		// Token: 0x04000718 RID: 1816
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x4000718")]
		private MonoTlsProvider tlsProvider;

		// Token: 0x04000719 RID: 1817
		[FieldOffset(Offset = "0xD4")]
		[Token(Token = "0x4000719")]
		private MonoTlsSettings tlsSettings;

		// Token: 0x0400071A RID: 1818
		[FieldOffset(Offset = "0xD8")]
		[Token(Token = "0x400071A")]
		private ServerCertValidationCallback certValidationCallback;

		// Token: 0x0400071B RID: 1819
		[FieldOffset(Offset = "0xDC")]
		[Token(Token = "0x400071B")]
		private HttpWebRequest.AuthorizationState auth_state;

		// Token: 0x0400071C RID: 1820
		[FieldOffset(Offset = "0xE8")]
		[Token(Token = "0x400071C")]
		private HttpWebRequest.AuthorizationState proxy_auth_state;

		// Token: 0x0400071D RID: 1821
		[FieldOffset(Offset = "0xF4")]
		[Token(Token = "0x400071D")]
		private string host;

		// Token: 0x0400071E RID: 1822
		[FieldOffset(Offset = "0xF8")]
		[Token(Token = "0x400071E")]
		[NonSerialized]
		internal Action<Stream> ResendContentFactory;

		// Token: 0x0400071F RID: 1823
		[FieldOffset(Offset = "0xFC")]
		[Token(Token = "0x400071F")]
		[CompilerGenerated]
		private bool <ThrowOnError>k__BackingField;

		// Token: 0x04000720 RID: 1824
		[FieldOffset(Offset = "0xFD")]
		[Token(Token = "0x4000720")]
		private bool unsafe_auth_blah;

		// Token: 0x04000721 RID: 1825
		[FieldOffset(Offset = "0xFE")]
		[Token(Token = "0x4000721")]
		[CompilerGenerated]
		private bool <ReuseConnection>k__BackingField;

		// Token: 0x04000722 RID: 1826
		[FieldOffset(Offset = "0x100")]
		[Token(Token = "0x4000722")]
		internal WebConnection StoredConnection;

		// Token: 0x020001CA RID: 458
		[Token(Token = "0x20001CA")]
		private enum NtlmAuthState
		{
			// Token: 0x04000724 RID: 1828
			[Token(Token = "0x4000724")]
			None,
			// Token: 0x04000725 RID: 1829
			[Token(Token = "0x4000725")]
			Challenge,
			// Token: 0x04000726 RID: 1830
			[Token(Token = "0x4000726")]
			Response
		}

		// Token: 0x020001CB RID: 459
		[Token(Token = "0x20001CB")]
		private struct AuthorizationState
		{
			// Token: 0x170001FE RID: 510
			// (get) Token: 0x06000A78 RID: 2680 RVA: 0x00005A48 File Offset: 0x00003C48
			[Token(Token = "0x170001FE")]
			public bool IsCompleted
			{
				[Token(Token = "0x6000A78")]
				[Address(RVA = "0x4267D0", Offset = "0x425BD0", VA = "0x104267D0")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x170001FF RID: 511
			// (get) Token: 0x06000A79 RID: 2681 RVA: 0x00005A60 File Offset: 0x00003C60
			[Token(Token = "0x170001FF")]
			public HttpWebRequest.NtlmAuthState NtlmAuthState
			{
				[Token(Token = "0x6000A79")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
				get
				{
					return HttpWebRequest.NtlmAuthState.None;
				}
			}

			// Token: 0x17000200 RID: 512
			// (get) Token: 0x06000A7A RID: 2682 RVA: 0x00005A78 File Offset: 0x00003C78
			[Token(Token = "0x17000200")]
			public bool IsNtlmAuthenticated
			{
				[Token(Token = "0x6000A7A")]
				[Address(RVA = "0x5FF320", Offset = "0x5FE720", VA = "0x105FF320")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x06000A7B RID: 2683 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A7B")]
			[Address(RVA = "0x5FF300", Offset = "0x5FE700", VA = "0x105FF300")]
			public AuthorizationState(HttpWebRequest request, bool isProxy)
			{
			}

			// Token: 0x06000A7C RID: 2684 RVA: 0x00005A90 File Offset: 0x00003C90
			[Token(Token = "0x6000A7C")]
			[Address(RVA = "0x5FEFF0", Offset = "0x5FE3F0", VA = "0x105FEFF0")]
			public bool CheckAuthorization(WebResponse response, HttpStatusCode code)
			{
				return default(bool);
			}

			// Token: 0x06000A7D RID: 2685 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A7D")]
			[Address(RVA = "0x5FF210", Offset = "0x5FE610", VA = "0x105FF210")]
			public void Reset()
			{
			}

			// Token: 0x06000A7E RID: 2686 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000A7E")]
			[Address(RVA = "0x5FF270", Offset = "0x5FE670", VA = "0x105FF270", Slot = "3")]
			public override string ToString()
			{
				return null;
			}

			// Token: 0x04000727 RID: 1831
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000727")]
			private readonly HttpWebRequest request;

			// Token: 0x04000728 RID: 1832
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000728")]
			private readonly bool isProxy;

			// Token: 0x04000729 RID: 1833
			[FieldOffset(Offset = "0x5")]
			[Token(Token = "0x4000729")]
			private bool isCompleted;

			// Token: 0x0400072A RID: 1834
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400072A")]
			private HttpWebRequest.NtlmAuthState ntlm_auth_state;
		}

		// Token: 0x020001CC RID: 460
		[Token(Token = "0x20001CC")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass238_0
		{
			// Token: 0x06000A7F RID: 2687 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A7F")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass238_0()
			{
			}

			// Token: 0x06000A80 RID: 2688 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A80")]
			[Address(RVA = "0x617CF0", Offset = "0x6170F0", VA = "0x10617CF0")]
			internal void <BeginGetResponse>b__0(SimpleAsyncResult inner)
			{
			}

			// Token: 0x0400072B RID: 1835
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400072B")]
			public WebAsyncResult aread;

			// Token: 0x0400072C RID: 1836
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400072C")]
			public HttpWebRequest <>4__this;
		}
	}
}
