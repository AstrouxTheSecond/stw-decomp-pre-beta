using System;
using System.IO;
using System.Runtime.Serialization;
using System.Threading;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Provides a file system implementation of the <see cref="T:System.Net.WebRequest" /> class.</summary>
	// Token: 0x020001A8 RID: 424
	[Token(Token = "0x20001A8")]
	[Serializable]
	public class FileWebRequest : WebRequest, ISerializable
	{
		// Token: 0x06000921 RID: 2337 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000921")]
		[Address(RVA = "0x607EC0", Offset = "0x6072C0", VA = "0x10607EC0")]
		internal FileWebRequest(Uri uri)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.FileWebRequest" /> class from the specified instances of the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> classes.</summary>
		/// <param name="serializationInfo">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that contains the information that is required to serialize the new <see cref="T:System.Net.FileWebRequest" /> object.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object that contains the source of the serialized stream that is associated with the new <see cref="T:System.Net.FileWebRequest" /> object.</param>
		// Token: 0x06000922 RID: 2338 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000922")]
		[Address(RVA = "0x607CC0", Offset = "0x6070C0", VA = "0x10607CC0")]
		[Obsolete]
		protected FileWebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the required data to serialize the <see cref="T:System.Net.FileWebRequest" />.</summary>
		/// <param name="serializationInfo">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized data for the <see cref="T:System.Net.FileWebRequest" />.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains the destination of the serialized stream that is associated with the new <see cref="T:System.Net.FileWebRequest" />.</param>
		// Token: 0x06000923 RID: 2339 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000923")]
		[Address(RVA = "0x5591C0", Offset = "0x5585C0", VA = "0x105591C0", Slot = "6")]
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the data needed to serialize the target object.</summary>
		/// <param name="serializationInfo">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to populate with data.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that specifies the destination for this serialization.</param>
		// Token: 0x06000924 RID: 2340 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000924")]
		[Address(RVA = "0x607310", Offset = "0x606710", VA = "0x10607310", Slot = "7")]
		protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000925 RID: 2341 RVA: 0x000053A0 File Offset: 0x000035A0
		[Token(Token = "0x1700019F")]
		internal bool Aborted
		{
			[Token(Token = "0x6000925")]
			[Address(RVA = "0x607FC0", Offset = "0x6073C0", VA = "0x10607FC0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the content length of the data being sent.</summary>
		/// <returns>The number of bytes of request data being sent.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <see cref="P:System.Net.FileWebRequest.ContentLength" /> is less than 0.</exception>
		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x000053B8 File Offset: 0x000035B8
		[Token(Token = "0x170001A0")]
		public override long ContentLength
		{
			[Token(Token = "0x6000926")]
			[Address(RVA = "0x1F1F50", Offset = "0x1F1350", VA = "0x101F1F50", Slot = "13")]
			get
			{
				return 0L;
			}
		}

		/// <summary>Gets or sets the credentials that are associated with this request. This property is reserved for future use.</summary>
		/// <returns>An <see cref="T:System.Net.ICredentials" /> that contains the authentication credentials that are associated with this request. The default is <see langword="null" />.</returns>
		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000928 RID: 2344 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001A1")]
		public override ICredentials Credentials
		{
			[Token(Token = "0x6000927")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130", Slot = "14")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000928")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0", Slot = "15")]
			set
			{
			}
		}

		/// <summary>Gets a collection of the name/value pairs that are associated with the request. This property is reserved for future use.</summary>
		/// <returns>A <see cref="T:System.Net.WebHeaderCollection" /> that contains header name/value pairs associated with this request.</returns>
		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000929 RID: 2345 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001A2")]
		public override WebHeaderCollection Headers
		{
			[Token(Token = "0x6000929")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970", Slot = "12")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the protocol method used for the request. This property is reserved for future use.</summary>
		/// <returns>The protocol method to use in this request.</returns>
		/// <exception cref="T:System.ArgumentException">The method is invalid.  
		/// -or-
		///  The method is not supported.  
		/// -or-
		///  Multiple methods were specified.</exception>
		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x0600092A RID: 2346 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600092B RID: 2347 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001A3")]
		public override string Method
		{
			[Token(Token = "0x600092A")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00", Slot = "9")]
			get
			{
				return null;
			}
			[Token(Token = "0x600092B")]
			[Address(RVA = "0x607FD0", Offset = "0x6073D0", VA = "0x10607FD0", Slot = "10")]
			set
			{
			}
		}

		/// <summary>Gets or sets the network proxy to use for this request. This property is reserved for future use.</summary>
		/// <returns>An <see cref="T:System.Net.IWebProxy" /> that indicates the network proxy to use for this request.</returns>
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x0600092C RID: 2348 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600092D RID: 2349 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001A4")]
		public override IWebProxy Proxy
		{
			[Token(Token = "0x600092C")]
			[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0", Slot = "16")]
			get
			{
				return null;
			}
			[Token(Token = "0x600092D")]
			[Address(RVA = "0x1DD470", Offset = "0x1DC870", VA = "0x101DD470", Slot = "17")]
			set
			{
			}
		}

		/// <summary>Gets or sets the length of time until the request times out.</summary>
		/// <returns>The time, in milliseconds, until the request times out, or the value <see cref="F:System.Threading.Timeout.Infinite" /> to indicate that the request does not time out.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified is less than or equal to zero and is not <see cref="F:System.Threading.Timeout.Infinite" />.</exception>
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600092E RID: 2350 RVA: 0x000053D0 File Offset: 0x000035D0
		[Token(Token = "0x170001A5")]
		public override int Timeout
		{
			[Token(Token = "0x600092E")]
			[Address(RVA = "0x2A2E40", Offset = "0x2A2240", VA = "0x102A2E40", Slot = "18")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the Uniform Resource Identifier (URI) of the request.</summary>
		/// <returns>A <see cref="T:System.Uri" /> that contains the URI of the request.</returns>
		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001A6")]
		public override Uri RequestUri
		{
			[Token(Token = "0x600092F")]
			[Address(RVA = "0x1DD430", Offset = "0x1DC830", VA = "0x101DD430", Slot = "11")]
			get
			{
				return null;
			}
		}

		/// <summary>Begins an asynchronous request for a file system resource.</summary>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate.</param>
		/// <param name="state">An object that contains state information for this request.</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous request.</returns>
		/// <exception cref="T:System.InvalidOperationException">The stream is already in use by a previous call to <see cref="M:System.Net.FileWebRequest.BeginGetResponse(System.AsyncCallback,System.Object)" />.</exception>
		/// <exception cref="T:System.Net.WebException">The <see cref="T:System.Net.FileWebRequest" /> was aborted.</exception>
		// Token: 0x06000930 RID: 2352 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000930")]
		[Address(RVA = "0x606E80", Offset = "0x606280", VA = "0x10606E80", Slot = "20")]
		public override IAsyncResult BeginGetResponse(AsyncCallback callback, object state)
		{
			return null;
		}

		/// <summary>Ends an asynchronous request for a file system resource.</summary>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> that references the pending request for a response.</param>
		/// <returns>A <see cref="T:System.Net.WebResponse" /> that contains the response from the file system resource.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		// Token: 0x06000931 RID: 2353 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000931")]
		[Address(RVA = "0x6070E0", Offset = "0x6064E0", VA = "0x106070E0", Slot = "21")]
		public override WebResponse EndGetResponse(IAsyncResult asyncResult)
		{
			return null;
		}

		/// <summary>Returns a response to a file system request.</summary>
		/// <returns>A <see cref="T:System.Net.WebResponse" /> that contains the response from the file system resource.</returns>
		/// <exception cref="T:System.Net.WebException">The request timed out.</exception>
		// Token: 0x06000932 RID: 2354 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000932")]
		[Address(RVA = "0x607930", Offset = "0x606D30", VA = "0x10607930", Slot = "19")]
		public override WebResponse GetResponse()
		{
			return null;
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000933")]
		[Address(RVA = "0x607470", Offset = "0x606870", VA = "0x10607470")]
		private static void GetRequestStreamCallback(object state)
		{
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000934")]
		[Address(RVA = "0x607690", Offset = "0x606A90", VA = "0x10607690")]
		private static void GetResponseCallback(object state)
		{
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000935")]
		[Address(RVA = "0x607B80", Offset = "0x606F80", VA = "0x10607B80")]
		internal void UnblockReader()
		{
		}

		/// <summary>Cancels a request to an Internet resource.</summary>
		// Token: 0x06000936 RID: 2358 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000936")]
		[Address(RVA = "0x606C30", Offset = "0x606030", VA = "0x10606C30", Slot = "22")]
		public override void Abort()
		{
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000937")]
		[Address(RVA = "0x607C40", Offset = "0x607040", VA = "0x10607C40")]
		static FileWebRequest()
		{
		}

		// Token: 0x04000661 RID: 1633
		[Token(Token = "0x4000661")]
		private static WaitCallback s_GetRequestStreamCallback;

		// Token: 0x04000662 RID: 1634
		[Token(Token = "0x4000662")]
		private static WaitCallback s_GetResponseCallback;

		// Token: 0x04000663 RID: 1635
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000663")]
		private string m_connectionGroupName;

		// Token: 0x04000664 RID: 1636
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000664")]
		private long m_contentLength;

		// Token: 0x04000665 RID: 1637
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000665")]
		private ICredentials m_credentials;

		// Token: 0x04000666 RID: 1638
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000666")]
		private FileAccess m_fileAccess;

		// Token: 0x04000667 RID: 1639
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000667")]
		private WebHeaderCollection m_headers;

		// Token: 0x04000668 RID: 1640
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000668")]
		private string m_method;

		// Token: 0x04000669 RID: 1641
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000669")]
		private IWebProxy m_proxy;

		// Token: 0x0400066A RID: 1642
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400066A")]
		private ManualResetEvent m_readerEvent;

		// Token: 0x0400066B RID: 1643
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400066B")]
		private bool m_readPending;

		// Token: 0x0400066C RID: 1644
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400066C")]
		private WebResponse m_response;

		// Token: 0x0400066D RID: 1645
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400066D")]
		private Stream m_stream;

		// Token: 0x0400066E RID: 1646
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400066E")]
		private bool m_syncHint;

		// Token: 0x0400066F RID: 1647
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400066F")]
		private int m_timeout;

		// Token: 0x04000670 RID: 1648
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000670")]
		private Uri m_uri;

		// Token: 0x04000671 RID: 1649
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000671")]
		private bool m_writePending;

		// Token: 0x04000672 RID: 1650
		[FieldOffset(Offset = "0x61")]
		[Token(Token = "0x4000672")]
		private bool m_writing;

		// Token: 0x04000673 RID: 1651
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000673")]
		private LazyAsyncResult m_WriteAResult;

		// Token: 0x04000674 RID: 1652
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000674")]
		private LazyAsyncResult m_ReadAResult;

		// Token: 0x04000675 RID: 1653
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000675")]
		private int m_Aborted;
	}
}
