using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.Net.Sockets
{
	/// <summary>Provides the underlying stream of data for network access.</summary>
	// Token: 0x020001EE RID: 494
	[Token(Token = "0x20001EE")]
	public class NetworkStream : Stream
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Net.Sockets.NetworkStream" /> class for the specified <see cref="T:System.Net.Sockets.Socket" />.</summary>
		/// <param name="socket">The <see cref="T:System.Net.Sockets.Socket" /> that the <see cref="T:System.Net.Sockets.NetworkStream" /> will use to send and receive data.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="socket" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.IO.IOException">The <paramref name="socket" /> parameter is not connected.  
		///  -or-  
		///  The <see cref="P:System.Net.Sockets.Socket.SocketType" /> property of the <paramref name="socket" /> parameter is not <see cref="F:System.Net.Sockets.SocketType.Stream" />.  
		///  -or-  
		///  The <paramref name="socket" /> parameter is in a nonblocking state.</exception>
		// Token: 0x06000B85 RID: 2949 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B85")]
		[Address(RVA = "0x7418F0", Offset = "0x740CF0", VA = "0x107418F0")]
		public NetworkStream(Socket socket)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Sockets.NetworkStream" /> class for the specified <see cref="T:System.Net.Sockets.Socket" /> with the specified <see cref="T:System.Net.Sockets.Socket" /> ownership.</summary>
		/// <param name="socket">The <see cref="T:System.Net.Sockets.Socket" /> that the <see cref="T:System.Net.Sockets.NetworkStream" /> will use to send and receive data.</param>
		/// <param name="ownsSocket">Set to <see langword="true" /> to indicate that the <see cref="T:System.Net.Sockets.NetworkStream" /> will take ownership of the <see cref="T:System.Net.Sockets.Socket" />; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="socket" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.IO.IOException">The <paramref name="socket" /> parameter is not connected.  
		///  -or-  
		///  the value of the <see cref="P:System.Net.Sockets.Socket.SocketType" /> property of the <paramref name="socket" /> parameter is not <see cref="F:System.Net.Sockets.SocketType.Stream" />.  
		///  -or-  
		///  the <paramref name="socket" /> parameter is in a nonblocking state.</exception>
		// Token: 0x06000B86 RID: 2950 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B86")]
		[Address(RVA = "0x741840", Offset = "0x740C40", VA = "0x10741840")]
		public NetworkStream(Socket socket, bool ownsSocket)
		{
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Net.Sockets.NetworkStream" /> supports reading.</summary>
		/// <returns>
		///   <see langword="true" /> if data can be read from the stream; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000B87 RID: 2951 RVA: 0x000061F8 File Offset: 0x000043F8
		[Token(Token = "0x17000248")]
		public override bool CanRead
		{
			[Token(Token = "0x6000B87")]
			[Address(RVA = "0x1A2100", Offset = "0x1A1500", VA = "0x101A2100", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value that indicates whether the stream supports seeking. This property is not currently supported.This property always returns <see langword="false" />.</summary>
		/// <returns>
		///   <see langword="false" /> in all cases to indicate that <see cref="T:System.Net.Sockets.NetworkStream" /> cannot seek a specific location in the stream.</returns>
		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000B88 RID: 2952 RVA: 0x00006210 File Offset: 0x00004410
		[Token(Token = "0x17000249")]
		public override bool CanSeek
		{
			[Token(Token = "0x6000B88")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Net.Sockets.NetworkStream" /> supports writing.</summary>
		/// <returns>
		///   <see langword="true" /> if data can be written to the <see cref="T:System.Net.Sockets.NetworkStream" />; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000B89 RID: 2953 RVA: 0x00006228 File Offset: 0x00004428
		[Token(Token = "0x1700024A")]
		public override bool CanWrite
		{
			[Token(Token = "0x6000B89")]
			[Address(RVA = "0x511F80", Offset = "0x511380", VA = "0x10511F80", Slot = "9")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the amount of time that a read operation blocks waiting for data.</summary>
		/// <returns>A <see cref="T:System.Int32" /> that specifies the amount of time, in milliseconds, that will elapse before a read operation fails. The default value, <see cref="F:System.Threading.Timeout.Infinite" />, specifies that the read operation does not time out.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified is less than or equal to zero and is not <see cref="F:System.Threading.Timeout.Infinite" />.</exception>
		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000B8A RID: 2954 RVA: 0x00006240 File Offset: 0x00004440
		[Token(Token = "0x1700024B")]
		public override int ReadTimeout
		{
			[Token(Token = "0x6000B8A")]
			[Address(RVA = "0x741A60", Offset = "0x740E60", VA = "0x10741A60", Slot = "13")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets the amount of time that a write operation blocks waiting for data.</summary>
		/// <returns>A <see cref="T:System.Int32" /> that specifies the amount of time, in milliseconds, that will elapse before a write operation fails. The default value, <see cref="F:System.Threading.Timeout.Infinite" />, specifies that the write operation does not time out.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified is less than or equal to zero and is not <see cref="F:System.Threading.Timeout.Infinite" />.</exception>
		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000B8B RID: 2955 RVA: 0x00006258 File Offset: 0x00004458
		[Token(Token = "0x1700024C")]
		public override int WriteTimeout
		{
			[Token(Token = "0x6000B8B")]
			[Address(RVA = "0x741AE0", Offset = "0x740EE0", VA = "0x10741AE0", Slot = "14")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the length of the data available on the stream. This property is not currently supported and always throws a <see cref="T:System.NotSupportedException" />.</summary>
		/// <returns>The length of the data available on the stream.</returns>
		/// <exception cref="T:System.NotSupportedException">Any use of this property.</exception>
		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000B8C RID: 2956 RVA: 0x00006270 File Offset: 0x00004470
		[Token(Token = "0x1700024D")]
		public override long Length
		{
			[Token(Token = "0x6000B8C")]
			[Address(RVA = "0x7419A0", Offset = "0x740DA0", VA = "0x107419A0", Slot = "10")]
			get
			{
				return 0L;
			}
		}

		/// <summary>Gets or sets the current position in the stream. This property is not currently supported and always throws a <see cref="T:System.NotSupportedException" />.</summary>
		/// <returns>The current position in the stream.</returns>
		/// <exception cref="T:System.NotSupportedException">Any use of this property.</exception>
		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000B8D RID: 2957 RVA: 0x00006288 File Offset: 0x00004488
		// (set) Token: 0x06000B8E RID: 2958 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700024E")]
		public override long Position
		{
			[Token(Token = "0x6000B8D")]
			[Address(RVA = "0x741A00", Offset = "0x740E00", VA = "0x10741A00", Slot = "11")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x6000B8E")]
			[Address(RVA = "0x741B60", Offset = "0x740F60", VA = "0x10741B60", Slot = "12")]
			set
			{
			}
		}

		/// <summary>Sets the current position of the stream to the given value. This method is not currently supported and always throws a <see cref="T:System.NotSupportedException" />.</summary>
		/// <param name="offset">This parameter is not used.</param>
		/// <param name="origin">This parameter is not used.</param>
		/// <returns>The position in the stream.</returns>
		/// <exception cref="T:System.NotSupportedException">Any use of this property.</exception>
		// Token: 0x06000B8F RID: 2959 RVA: 0x000062A0 File Offset: 0x000044A0
		[Token(Token = "0x6000B8F")]
		[Address(RVA = "0x741440", Offset = "0x740840", VA = "0x10741440", Slot = "25")]
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B90")]
		[Address(RVA = "0x740FF0", Offset = "0x7403F0", VA = "0x10740FF0")]
		internal void InitNetworkStream(Socket socket, FileAccess Access)
		{
		}

		/// <summary>Reads data from the <see cref="T:System.Net.Sockets.NetworkStream" />.</summary>
		/// <param name="buffer">An array of type <see cref="T:System.Byte" /> that is the location in memory to store data read from the <see cref="T:System.Net.Sockets.NetworkStream" />.</param>
		/// <param name="offset">The location in <paramref name="buffer" /> to begin storing the data to.</param>
		/// <param name="size">The number of bytes to read from the <see cref="T:System.Net.Sockets.NetworkStream" />.</param>
		/// <returns>The number of bytes read from the <see cref="T:System.Net.Sockets.NetworkStream" />, or 0 if the socket is closed.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="buffer" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="offset" /> parameter is less than 0.  
		///  -or-  
		///  The <paramref name="offset" /> parameter is greater than the length of <paramref name="buffer" />.  
		///  -or-  
		///  The <paramref name="size" /> parameter is less than 0.  
		///  -or-  
		///  The <paramref name="size" /> parameter is greater than the length of <paramref name="buffer" /> minus the value of the <paramref name="offset" /> parameter.  
		///  -or-  
		///  An error occurred when accessing the socket.</exception>
		/// <exception cref="T:System.IO.IOException">The underlying <see cref="T:System.Net.Sockets.Socket" /> is closed.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.NetworkStream" /> is closed.  
		///  -or-  
		///  There is a failure reading from the network.</exception>
		// Token: 0x06000B91 RID: 2961 RVA: 0x000062B8 File Offset: 0x000044B8
		[Token(Token = "0x6000B91")]
		[Address(RVA = "0x741100", Offset = "0x740500", VA = "0x10741100", Slot = "27")]
		public override int Read([In] [Out] byte[] buffer, int offset, int size)
		{
			return 0;
		}

		/// <summary>Writes data to the <see cref="T:System.Net.Sockets.NetworkStream" />.</summary>
		/// <param name="buffer">An array of type <see cref="T:System.Byte" /> that contains the data to write to the <see cref="T:System.Net.Sockets.NetworkStream" />.</param>
		/// <param name="offset">The location in <paramref name="buffer" /> from which to start writing data.</param>
		/// <param name="size">The number of bytes to write to the <see cref="T:System.Net.Sockets.NetworkStream" />.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="buffer" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="offset" /> parameter is less than 0.  
		///  -or-  
		///  The <paramref name="offset" /> parameter is greater than the length of <paramref name="buffer" />.  
		///  -or-  
		///  The <paramref name="size" /> parameter is less than 0.  
		///  -or-  
		///  The <paramref name="size" /> parameter is greater than the length of <paramref name="buffer" /> minus the value of the <paramref name="offset" /> parameter.</exception>
		/// <exception cref="T:System.IO.IOException">There was a failure while writing to the network.  
		///  -or-  
		///  An error occurred when accessing the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.NetworkStream" /> is closed.  
		///  -or-  
		///  There was a failure reading from the network.</exception>
		// Token: 0x06000B92 RID: 2962 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B92")]
		[Address(RVA = "0x741500", Offset = "0x740900", VA = "0x10741500", Slot = "29")]
		public override void Write(byte[] buffer, int offset, int size)
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Net.Sockets.NetworkStream" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06000B93 RID: 2963 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B93")]
		[Address(RVA = "0x740A20", Offset = "0x73FE20", VA = "0x10740A20", Slot = "16")]
		protected override void Dispose(bool disposing)
		{
		}

		/// <summary>Releases all resources used by the <see cref="T:System.Net.Sockets.NetworkStream" />.</summary>
		// Token: 0x06000B94 RID: 2964 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B94")]
		[Address(RVA = "0x609A30", Offset = "0x608E30", VA = "0x10609A30", Slot = "1")]
		protected override void Finalize()
		{
		}

		/// <summary>Begins an asynchronous read from the <see cref="T:System.Net.Sockets.NetworkStream" />.</summary>
		/// <param name="buffer">An array of type <see cref="T:System.Byte" /> that is the location in memory to store data read from the <see cref="T:System.Net.Sockets.NetworkStream" />.</param>
		/// <param name="offset">The location in <paramref name="buffer" /> to begin storing the data.</param>
		/// <param name="size">The number of bytes to read from the <see cref="T:System.Net.Sockets.NetworkStream" />.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate that is executed when <see cref="M:System.Net.Sockets.NetworkStream.BeginRead(System.Byte[],System.Int32,System.Int32,System.AsyncCallback,System.Object)" /> completes.</param>
		/// <param name="state">An object that contains any additional user-defined data.</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that represents the asynchronous call.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="buffer" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="offset" /> parameter is less than 0.  
		///  -or-  
		///  The <paramref name="offset" /> parameter is greater than the length of the <paramref name="buffer" /> paramater.  
		///  -or-  
		///  The <paramref name="size" /> is less than 0.  
		///  -or-  
		///  The <paramref name="size" /> is greater than the length of <paramref name="buffer" /> minus the value of the <paramref name="offset" /> parameter.</exception>
		/// <exception cref="T:System.IO.IOException">The underlying <see cref="T:System.Net.Sockets.Socket" /> is closed.  
		///  -or-  
		///  There was a failure while reading from the network.  
		///  -or-  
		///  An error occurred when accessing the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.NetworkStream" /> is closed.</exception>
		// Token: 0x06000B95 RID: 2965 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B95")]
		[Address(RVA = "0x7401E0", Offset = "0x73F5E0", VA = "0x107401E0", Slot = "19")]
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int size, AsyncCallback callback, object state)
		{
			return null;
		}

		/// <summary>Handles the end of an asynchronous read.</summary>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> that represents an asynchronous call.</param>
		/// <returns>The number of bytes read from the <see cref="T:System.Net.Sockets.NetworkStream" />.</returns>
		/// <exception cref="T:System.ArgumentException">The <paramref name="asyncResult" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.IO.IOException">The underlying <see cref="T:System.Net.Sockets.Socket" /> is closed.  
		///  -or-  
		///  An error occurred when accessing the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.NetworkStream" /> is closed.</exception>
		// Token: 0x06000B96 RID: 2966 RVA: 0x000062D0 File Offset: 0x000044D0
		[Token(Token = "0x6000B96")]
		[Address(RVA = "0x740A90", Offset = "0x73FE90", VA = "0x10740A90", Slot = "20")]
		public override int EndRead(IAsyncResult asyncResult)
		{
			return 0;
		}

		/// <summary>Begins an asynchronous write to a stream.</summary>
		/// <param name="buffer">An array of type <see cref="T:System.Byte" /> that contains the data to write to the <see cref="T:System.Net.Sockets.NetworkStream" />.</param>
		/// <param name="offset">The location in <paramref name="buffer" /> to begin sending the data.</param>
		/// <param name="size">The number of bytes to write to the <see cref="T:System.Net.Sockets.NetworkStream" />.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate that is executed when <see cref="M:System.Net.Sockets.NetworkStream.BeginWrite(System.Byte[],System.Int32,System.Int32,System.AsyncCallback,System.Object)" /> completes.</param>
		/// <param name="state">An object that contains any additional user-defined data.</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that represents the asynchronous call.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="buffer" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="offset" /> parameter is less than 0.  
		///  -or-  
		///  The <paramref name="offset" /> parameter is greater than the length of <paramref name="buffer" />.  
		///  -or-  
		///  The <paramref name="size" /> parameter is less than 0.  
		///  -or-  
		///  The <paramref name="size" /> parameter is greater than the length of <paramref name="buffer" /> minus the value of the <paramref name="offset" /> parameter.</exception>
		/// <exception cref="T:System.IO.IOException">The underlying <see cref="T:System.Net.Sockets.Socket" /> is closed.  
		///  -or-  
		///  There was a failure while writing to the network.  
		///  -or-  
		///  An error occurred when accessing the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.NetworkStream" /> is closed.</exception>
		// Token: 0x06000B97 RID: 2967 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B97")]
		[Address(RVA = "0x740670", Offset = "0x73FA70", VA = "0x10740670", Slot = "22")]
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int size, AsyncCallback callback, object state)
		{
			return null;
		}

		/// <summary>Handles the end of an asynchronous write.</summary>
		/// <param name="asyncResult">The <see cref="T:System.IAsyncResult" /> that represents the asynchronous call.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="asyncResult" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.IO.IOException">The underlying <see cref="T:System.Net.Sockets.Socket" /> is closed.  
		///  -or-  
		///  An error occurred while writing to the network.  
		///  -or-  
		///  An error occurred when accessing the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.NetworkStream" /> is closed.</exception>
		// Token: 0x06000B98 RID: 2968 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B98")]
		[Address(RVA = "0x740D10", Offset = "0x740110", VA = "0x10740D10", Slot = "23")]
		public override void EndWrite(IAsyncResult asyncResult)
		{
		}

		/// <summary>Flushes data from the stream. This method is reserved for future use.</summary>
		// Token: 0x06000B99 RID: 2969 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B99")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "17")]
		public override void Flush()
		{
		}

		/// <summary>Flushes data from the stream as an asynchronous operation.</summary>
		/// <param name="cancellationToken">A cancellation token used to propagate notification that this  operation should be canceled.</param>
		/// <returns>The task object representing the asynchronous operation.</returns>
		// Token: 0x06000B9A RID: 2970 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B9A")]
		[Address(RVA = "0x740F90", Offset = "0x740390", VA = "0x10740F90", Slot = "18")]
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		/// <summary>Sets the length of the stream. This method always throws a <see cref="T:System.NotSupportedException" />.</summary>
		/// <param name="value">This parameter is not used.</param>
		/// <exception cref="T:System.NotSupportedException">Any use of this property.</exception>
		// Token: 0x06000B9B RID: 2971 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B9B")]
		[Address(RVA = "0x7414A0", Offset = "0x7408A0", VA = "0x107414A0", Slot = "26")]
		public override void SetLength(long value)
		{
		}

		// Token: 0x04000835 RID: 2101
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000835")]
		private Socket m_StreamSocket;

		// Token: 0x04000836 RID: 2102
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000836")]
		private bool m_Readable;

		// Token: 0x04000837 RID: 2103
		[Cpp2IlInjected.FieldOffset(Offset = "0x19")]
		[Token(Token = "0x4000837")]
		private bool m_Writeable;

		// Token: 0x04000838 RID: 2104
		[Cpp2IlInjected.FieldOffset(Offset = "0x1A")]
		[Token(Token = "0x4000838")]
		private bool m_OwnsSocket;

		// Token: 0x04000839 RID: 2105
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000839")]
		private int m_CloseTimeout;

		// Token: 0x0400083A RID: 2106
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400083A")]
		private bool m_CleanedUp;

		// Token: 0x0400083B RID: 2107
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400083B")]
		private int m_CurrentReadTimeout;

		// Token: 0x0400083C RID: 2108
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400083C")]
		private int m_CurrentWriteTimeout;
	}
}
