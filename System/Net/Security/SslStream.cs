using System;
using System.IO;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using Cpp2IlInjected;
using Mono.Security.Interface;

namespace System.Net.Security
{
	/// <summary>Provides a stream used for client-server communication that uses the Secure Socket Layer (SSL) security protocol to authenticate the server and optionally the client.</summary>
	// Token: 0x0200020C RID: 524
	[Token(Token = "0x200020C")]
	public class SslStream : AuthenticatedStream
	{
		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000CA2 RID: 3234 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700027B")]
		internal IMonoSslStream Impl
		{
			[Token(Token = "0x6000CA2")]
			[Address(RVA = "0x74EE80", Offset = "0x74E280", VA = "0x1074EE80")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CA3")]
		[Address(RVA = "0x74E980", Offset = "0x74DD80", VA = "0x1074E980")]
		private static MonoTlsProvider GetProvider()
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Security.SslStream" /> class using the specified <see cref="T:System.IO.Stream" />, stream closure behavior and certificate validation delegate.</summary>
		/// <param name="innerStream">A <see cref="T:System.IO.Stream" /> object used by the <see cref="T:System.Net.Security.SslStream" /> for sending and receiving data.</param>
		/// <param name="leaveInnerStreamOpen">A Boolean value that indicates the closure behavior of the <see cref="T:System.IO.Stream" /> object used by the <see cref="T:System.Net.Security.SslStream" /> for sending and receiving data. This parameter indicates if the inner stream is left open.</param>
		/// <param name="userCertificateValidationCallback">A <see cref="T:System.Net.Security.RemoteCertificateValidationCallback" /> delegate responsible for validating the certificate supplied by the remote party.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="innerStream" /> is not readable.  
		/// -or-  
		/// <paramref name="innerStream" /> is not writable.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="innerStream" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="innerStream" /> is equal to <see cref="F:System.IO.Stream.Null" />.</exception>
		// Token: 0x06000CA4 RID: 3236 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CA4")]
		[Address(RVA = "0x74EC90", Offset = "0x74E090", VA = "0x1074EC90")]
		public SslStream(Stream innerStream, bool leaveInnerStreamOpen, RemoteCertificateValidationCallback userCertificateValidationCallback)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Security.SslStream" /> class using the specified <see cref="T:System.IO.Stream" />, stream closure behavior, certificate validation delegate and certificate selection delegate.</summary>
		/// <param name="innerStream">A <see cref="T:System.IO.Stream" /> object used by the <see cref="T:System.Net.Security.SslStream" /> for sending and receiving data.</param>
		/// <param name="leaveInnerStreamOpen">A Boolean value that indicates the closure behavior of the <see cref="T:System.IO.Stream" /> object used by the <see cref="T:System.Net.Security.SslStream" /> for sending and receiving data. This parameter indicates if the inner stream is left open.</param>
		/// <param name="userCertificateValidationCallback">A <see cref="T:System.Net.Security.RemoteCertificateValidationCallback" /> delegate responsible for validating the certificate supplied by the remote party.</param>
		/// <param name="userCertificateSelectionCallback">A <see cref="T:System.Net.Security.LocalCertificateSelectionCallback" /> delegate responsible for selecting the certificate used for authentication.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="innerStream" /> is not readable.  
		/// -or-  
		/// <paramref name="innerStream" /> is not writable.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="innerStream" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="innerStream" /> is equal to <see cref="F:System.IO.Stream.Null" />.</exception>
		// Token: 0x06000CA5 RID: 3237 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CA5")]
		[Address(RVA = "0x74ED10", Offset = "0x74E110", VA = "0x1074ED10")]
		public SslStream(Stream innerStream, bool leaveInnerStreamOpen, RemoteCertificateValidationCallback userCertificateValidationCallback, LocalCertificateSelectionCallback userCertificateSelectionCallback)
		{
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CA6")]
		[Address(RVA = "0x74ED90", Offset = "0x74E190", VA = "0x1074ED90")]
		internal SslStream(Stream innerStream, bool leaveInnerStreamOpen, MonoTlsProvider provider, MonoTlsSettings settings)
		{
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CA7")]
		[Address(RVA = "0x74E5C0", Offset = "0x74D9C0", VA = "0x1074E5C0")]
		internal static IMonoSslStream CreateMonoSslStream(Stream innerStream, bool leaveInnerStreamOpen, MonoTlsProvider provider, MonoTlsSettings settings)
		{
			return null;
		}

		/// <summary>Called by clients to authenticate the server and optionally the client in a client-server connection.</summary>
		/// <param name="targetHost">The name of the server that shares this <see cref="T:System.Net.Security.SslStream" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="targetHost" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.Authentication.AuthenticationException">The authentication failed and left this object in an unusable state.</exception>
		/// <exception cref="T:System.InvalidOperationException">Authentication has already occurred.  
		///  -or-  
		///  Server authentication using this <see cref="T:System.Net.Security.SslStream" /> was tried previously.  
		///  -or-  
		///  Authentication is already in progress.</exception>
		/// <exception cref="T:System.ObjectDisposedException">This object has been closed.</exception>
		// Token: 0x06000CA8 RID: 3240 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CA8")]
		[Address(RVA = "0x74E260", Offset = "0x74D660", VA = "0x1074E260", Slot = "32")]
		public virtual void AuthenticateAsClient(string targetHost)
		{
		}

		/// <summary>Called by servers to authenticate the server and optionally the client in a client-server connection using the specified certificates, requirements and security protocol.</summary>
		/// <param name="serverCertificate">The X509Certificate used to authenticate the server.</param>
		/// <param name="clientCertificateRequired">A <see cref="T:System.Boolean" /> value that specifies whether the client is asked for a certificate for authentication. Note that this is only a request -- if no certificate is provided, the server still accepts the connection request.</param>
		/// <param name="enabledSslProtocols">The <see cref="T:System.Security.Authentication.SslProtocols" /> value that represents the protocol used for authentication.</param>
		/// <param name="checkCertificateRevocation">A <see cref="T:System.Boolean" /> value that specifies whether the certificate revocation list is checked during authentication.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="serverCertificate" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="enabledSslProtocols" /> is not a valid <see cref="T:System.Security.Authentication.SslProtocols" /> value.</exception>
		/// <exception cref="T:System.Security.Authentication.AuthenticationException">The authentication failed and left this object in an unusable state.</exception>
		/// <exception cref="T:System.InvalidOperationException">Authentication has already occurred.  
		///  -or-  
		///  Client authentication using this <see cref="T:System.Net.Security.SslStream" /> was tried previously.  
		///  -or-  
		///  Authentication is already in progress.</exception>
		/// <exception cref="T:System.ObjectDisposedException">This object has been closed.</exception>
		/// <exception cref="T:System.PlatformNotSupportedException">The <see cref="Overload:System.Net.Security.SslStream.AuthenticateAsServer" /> method is not supported on Windows 95, Windows 98, or Windows Millennium.</exception>
		// Token: 0x06000CA9 RID: 3241 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CA9")]
		[Address(RVA = "0x74E340", Offset = "0x74D740", VA = "0x1074E340", Slot = "33")]
		public virtual void AuthenticateAsServer(X509Certificate serverCertificate, bool clientCertificateRequired, SslProtocols enabledSslProtocols, bool checkCertificateRevocation)
		{
		}

		/// <summary>Gets a <see cref="T:System.Boolean" /> value that indicates whether authentication was successful.</summary>
		/// <returns>
		///   <see langword="true" /> if successful authentication occurred; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000CAA RID: 3242 RVA: 0x00006960 File Offset: 0x00004B60
		[Token(Token = "0x1700027C")]
		public override bool IsAuthenticated
		{
			[Token(Token = "0x6000CAA")]
			[Address(RVA = "0x74EEE0", Offset = "0x74E2E0", VA = "0x1074EEE0", Slot = "31")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a <see cref="T:System.Boolean" /> value that indicates whether the underlying stream is seekable.</summary>
		/// <returns>This property always returns <see langword="false" />.</returns>
		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000CAB RID: 3243 RVA: 0x00006978 File Offset: 0x00004B78
		[Token(Token = "0x1700027D")]
		public override bool CanSeek
		{
			[Token(Token = "0x6000CAB")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a <see cref="T:System.Boolean" /> value that indicates whether the underlying stream is readable.</summary>
		/// <returns>
		///   <see langword="true" /> if authentication has occurred and the underlying stream is readable; otherwise <see langword="false" />.</returns>
		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000CAC RID: 3244 RVA: 0x00006990 File Offset: 0x00004B90
		[Token(Token = "0x1700027E")]
		public override bool CanRead
		{
			[Token(Token = "0x6000CAC")]
			[Address(RVA = "0x74EDE0", Offset = "0x74E1E0", VA = "0x1074EDE0", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a <see cref="T:System.Boolean" /> value that indicates whether the underlying stream is writable.</summary>
		/// <returns>
		///   <see langword="true" /> if authentication has occurred and the underlying stream is writable; otherwise <see langword="false" />.</returns>
		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000CAD RID: 3245 RVA: 0x000069A8 File Offset: 0x00004BA8
		[Token(Token = "0x1700027F")]
		public override bool CanWrite
		{
			[Token(Token = "0x6000CAD")]
			[Address(RVA = "0x74EE30", Offset = "0x74E230", VA = "0x1074EE30", Slot = "9")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the amount of time a read operation blocks waiting for data.</summary>
		/// <returns>The amount of time that elapses before a synchronous read operation fails.</returns>
		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000CAE RID: 3246 RVA: 0x000069C0 File Offset: 0x00004BC0
		[Token(Token = "0x17000280")]
		public override int ReadTimeout
		{
			[Token(Token = "0x6000CAE")]
			[Address(RVA = "0x74F090", Offset = "0x74E490", VA = "0x1074F090", Slot = "13")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets the amount of time a write operation blocks waiting for data.</summary>
		/// <returns>The amount of time that elapses before a synchronous write operation fails.</returns>
		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000CAF RID: 3247 RVA: 0x000069D8 File Offset: 0x00004BD8
		[Token(Token = "0x17000281")]
		public override int WriteTimeout
		{
			[Token(Token = "0x6000CAF")]
			[Address(RVA = "0x74F120", Offset = "0x74E520", VA = "0x1074F120", Slot = "14")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the length of the underlying stream.</summary>
		/// <returns>The length of the underlying stream.</returns>
		/// <exception cref="T:System.NotSupportedException">Getting the value of this property is not supported when the underlying stream is a <see cref="T:System.Net.Sockets.NetworkStream" />.</exception>
		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000CB0 RID: 3248 RVA: 0x000069F0 File Offset: 0x00004BF0
		[Token(Token = "0x17000282")]
		public override long Length
		{
			[Token(Token = "0x6000CB0")]
			[Address(RVA = "0x74EF70", Offset = "0x74E370", VA = "0x1074EF70", Slot = "10")]
			get
			{
				return 0L;
			}
		}

		/// <summary>Gets or sets the current position in the underlying stream.</summary>
		/// <returns>The current position in the underlying stream.</returns>
		/// <exception cref="T:System.NotSupportedException">Setting this property is not supported.  
		///  -or-  
		///  Getting the value of this property is not supported when the underlying stream is a <see cref="T:System.Net.Sockets.NetworkStream" />.</exception>
		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000CB1 RID: 3249 RVA: 0x00006A08 File Offset: 0x00004C08
		// (set) Token: 0x06000CB2 RID: 3250 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000283")]
		public override long Position
		{
			[Token(Token = "0x6000CB1")]
			[Address(RVA = "0x74F000", Offset = "0x74E400", VA = "0x1074F000", Slot = "11")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x6000CB2")]
			[Address(RVA = "0x74F1B0", Offset = "0x74E5B0", VA = "0x1074F1B0", Slot = "12")]
			set
			{
			}
		}

		/// <summary>Sets the length of the underlying stream.</summary>
		/// <param name="value">An <see cref="T:System.Int64" /> value that specifies the length of the stream.</param>
		// Token: 0x06000CB3 RID: 3251 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CB3")]
		[Address(RVA = "0x74EAD0", Offset = "0x74DED0", VA = "0x1074EAD0", Slot = "26")]
		public override void SetLength(long value)
		{
		}

		/// <summary>Throws a <see cref="T:System.NotSupportedException" />.</summary>
		/// <param name="offset">This value is ignored.</param>
		/// <param name="origin">This value is ignored.</param>
		/// <returns>Always throws a <see cref="T:System.NotSupportedException" />.</returns>
		/// <exception cref="T:System.NotSupportedException">Seeking is not supported by <see cref="T:System.Net.Security.SslStream" /> objects.</exception>
		// Token: 0x06000CB4 RID: 3252 RVA: 0x00006A20 File Offset: 0x00004C20
		[Token(Token = "0x6000CB4")]
		[Address(RVA = "0x74EA70", Offset = "0x74DE70", VA = "0x1074EA70", Slot = "25")]
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CB5")]
		[Address(RVA = "0x74E950", Offset = "0x74DD50", VA = "0x1074E950", Slot = "18")]
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		/// <summary>Causes any buffered data to be written to the underlying device.</summary>
		// Token: 0x06000CB6 RID: 3254 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CB6")]
		[Address(RVA = "0x1F4580", Offset = "0x1F3980", VA = "0x101F4580", Slot = "17")]
		public override void Flush()
		{
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CB7")]
		[Address(RVA = "0x74E560", Offset = "0x74D960", VA = "0x1074E560")]
		private void CheckDisposed()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Net.Security.SslStream" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06000CB8 RID: 3256 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CB8")]
		[Address(RVA = "0x74E690", Offset = "0x74DA90", VA = "0x1074E690", Slot = "16")]
		protected override void Dispose(bool disposing)
		{
		}

		/// <summary>Reads data from this stream and stores it in the specified array.</summary>
		/// <param name="buffer">A <see cref="T:System.Byte" /> array that receives the bytes read from this stream.</param>
		/// <param name="offset">A <see cref="T:System.Int32" /> that contains the zero-based location in <paramref name="buffer" /> at which to begin storing the data read from this stream.</param>
		/// <param name="count">A <see cref="T:System.Int32" /> that contains the maximum number of bytes to read from this stream.</param>
		/// <returns>A <see cref="T:System.Int32" /> value that specifies the number of bytes read. When there is no more data to be read, returns 0.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="offset" />
		///   <paramref name="&lt;" />
		///   <paramref name="0" />.  
		/// <paramref name="-or-" /><paramref name="offset" /> &gt; the length of <paramref name="buffer" />.  
		/// -or-  
		/// <paramref name="offset" /> + count &gt; the length of <paramref name="buffer" />.</exception>
		/// <exception cref="T:System.IO.IOException">The read operation failed. Check the inner exception, if present to determine the cause of the failure.</exception>
		/// <exception cref="T:System.NotSupportedException">There is already a read operation in progress.</exception>
		/// <exception cref="T:System.ObjectDisposedException">This object has been closed.</exception>
		/// <exception cref="T:System.InvalidOperationException">Authentication has not occurred.</exception>
		// Token: 0x06000CB9 RID: 3257 RVA: 0x00006A38 File Offset: 0x00004C38
		[Token(Token = "0x6000CB9")]
		[Address(RVA = "0x74E990", Offset = "0x74DD90", VA = "0x1074E990", Slot = "27")]
		public override int Read(byte[] buffer, int offset, int count)
		{
			return 0;
		}

		/// <summary>Write the specified number of <see cref="T:System.Byte" />s to the underlying stream using the specified buffer and offset.</summary>
		/// <param name="buffer">A <see cref="T:System.Byte" /> array that supplies the bytes written to the stream.</param>
		/// <param name="offset">A <see cref="T:System.Int32" /> that contains the zero-based location in <paramref name="buffer" /> at which to begin reading bytes to be written to the stream.</param>
		/// <param name="count">A <see cref="T:System.Int32" /> that contains the number of bytes to read from <paramref name="buffer" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="offset" />
		///   <paramref name="&lt;" />
		///   <paramref name="0" />.  
		/// <paramref name="-or-" /><paramref name="offset" /> &gt; the length of <paramref name="buffer" />.  
		/// -or-  
		/// <paramref name="offset" /> + count &gt; the length of <paramref name="buffer" />.</exception>
		/// <exception cref="T:System.IO.IOException">The write operation failed.</exception>
		/// <exception cref="T:System.NotSupportedException">There is already a write operation in progress.</exception>
		/// <exception cref="T:System.ObjectDisposedException">This object has been closed.</exception>
		/// <exception cref="T:System.InvalidOperationException">Authentication has not occurred.</exception>
		// Token: 0x06000CBA RID: 3258 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CBA")]
		[Address(RVA = "0x74EBB0", Offset = "0x74DFB0", VA = "0x1074EBB0", Slot = "29")]
		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		/// <summary>Begins an asynchronous read operation that reads data from the stream and stores it in the specified array.</summary>
		/// <param name="buffer">A <see cref="T:System.Byte" /> array that receives the bytes read from the stream.</param>
		/// <param name="offset">The zero-based location in <paramref name="buffer" /> at which to begin storing the data read from this stream.</param>
		/// <param name="count">The maximum number of bytes to read from the stream.</param>
		/// <param name="asyncCallback">An <see cref="T:System.AsyncCallback" /> delegate that references the method to invoke when the read operation is complete.</param>
		/// <param name="asyncState">A user-defined object that contains information about the read operation. This object is passed to the <paramref name="asyncCallback" /> delegate when the operation completes.</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> object that indicates the status of the asynchronous operation.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="offset" />
		///   <paramref name="&lt;" />
		///   <paramref name="0" />.  
		/// <paramref name="-or-" /><paramref name="offset" /> &gt; the length of <paramref name="buffer" />.  
		/// -or-  
		/// <paramref name="offset" /> + count &gt; the length of <paramref name="buffer" />.</exception>
		/// <exception cref="T:System.IO.IOException">The read operation failed.  
		///  -or-  
		///  Encryption is in use, but the data could not be decrypted.</exception>
		/// <exception cref="T:System.NotSupportedException">There is already a read operation in progress.</exception>
		/// <exception cref="T:System.ObjectDisposedException">This object has been closed.</exception>
		/// <exception cref="T:System.InvalidOperationException">Authentication has not occurred.</exception>
		// Token: 0x06000CBB RID: 3259 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CBB")]
		[Address(RVA = "0x74E420", Offset = "0x74D820", VA = "0x1074E420", Slot = "19")]
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback asyncCallback, object asyncState)
		{
			return null;
		}

		/// <summary>Ends an asynchronous read operation started with a previous call to <see cref="M:System.Net.Security.SslStream.BeginRead(System.Byte[],System.Int32,System.Int32,System.AsyncCallback,System.Object)" />.</summary>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> instance returned by a call to <see cref="M:System.Net.Security.SslStream.BeginRead(System.Byte[],System.Int32,System.Int32,System.AsyncCallback,System.Object)" /></param>
		/// <returns>A <see cref="T:System.Int32" /> value that specifies the number of bytes read from the underlying stream.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="asyncResult" /> was not created by a call to <see cref="M:System.Net.Security.SslStream.BeginRead(System.Byte[],System.Int32,System.Int32,System.AsyncCallback,System.Object)" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">There is no pending read operation to complete.
		/// -or-
		/// Authentication has not occurred.</exception>
		/// <exception cref="T:System.IO.IOException">The read operation failed.</exception>
		// Token: 0x06000CBC RID: 3260 RVA: 0x00006A50 File Offset: 0x00004C50
		[Token(Token = "0x6000CBC")]
		[Address(RVA = "0x74E790", Offset = "0x74DB90", VA = "0x1074E790", Slot = "20")]
		public override int EndRead(IAsyncResult asyncResult)
		{
			return 0;
		}

		/// <summary>Begins an asynchronous write operation that writes <see cref="T:System.Byte" />s from the specified buffer to the stream.</summary>
		/// <param name="buffer">A <see cref="T:System.Byte" /> array that supplies the bytes to be written to the stream.</param>
		/// <param name="offset">The zero-based location in <paramref name="buffer" /> at which to begin reading bytes to be written to the stream.</param>
		/// <param name="count">An <see cref="T:System.Int32" /> value that specifies the number of bytes to read from <paramref name="buffer" />.</param>
		/// <param name="asyncCallback">An <see cref="T:System.AsyncCallback" /> delegate that references the method to invoke when the write operation is complete.</param>
		/// <param name="asyncState">A user-defined object that contains information about the write operation. This object is passed to the <paramref name="asyncCallback" /> delegate when the operation completes.</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> object indicating the status of the asynchronous operation.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="offset" />
		///   <paramref name="&lt;" />
		///   <paramref name="0" />.  
		/// <paramref name="-or-" /><paramref name="offset" /> &gt; the length of <paramref name="buffer" />.  
		/// -or-  
		/// <paramref name="offset" /> + count &gt; the length of <paramref name="buffer" />.</exception>
		/// <exception cref="T:System.IO.IOException">The write operation failed.</exception>
		/// <exception cref="T:System.NotSupportedException">There is already a write operation in progress.</exception>
		/// <exception cref="T:System.ObjectDisposedException">This object has been closed.</exception>
		/// <exception cref="T:System.InvalidOperationException">Authentication has not occurred.</exception>
		// Token: 0x06000CBD RID: 3261 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CBD")]
		[Address(RVA = "0x74E4C0", Offset = "0x74D8C0", VA = "0x1074E4C0", Slot = "22")]
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback asyncCallback, object asyncState)
		{
			return null;
		}

		/// <summary>Ends an asynchronous write operation started with a previous call to <see cref="M:System.Net.Security.SslStream.BeginWrite(System.Byte[],System.Int32,System.Int32,System.AsyncCallback,System.Object)" />.</summary>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> instance returned by a call to <see cref="M:System.Net.Security.SslStream.BeginWrite(System.Byte[],System.Int32,System.Int32,System.AsyncCallback,System.Object)" /></param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="asyncResult" /> was not created by a call to <see cref="M:System.Net.Security.SslStream.BeginWrite(System.Byte[],System.Int32,System.Int32,System.AsyncCallback,System.Object)" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">There is no pending write operation to complete.
		/// -or-
		/// Authentication has not occurred.</exception>
		/// <exception cref="T:System.IO.IOException">The write operation failed.</exception>
		// Token: 0x06000CBE RID: 3262 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CBE")]
		[Address(RVA = "0x74E870", Offset = "0x74DC70", VA = "0x1074E870", Slot = "23")]
		public override void EndWrite(IAsyncResult asyncResult)
		{
		}

		// Token: 0x04000955 RID: 2389
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000955")]
		private MonoTlsProvider provider;

		// Token: 0x04000956 RID: 2390
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000956")]
		private IMonoSslStream impl;
	}
}
