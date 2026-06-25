using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>Provides a generic view of a sequence of bytes. This is an abstract class.</summary>
	// Token: 0x02000286 RID: 646
	[Token(Token = "0x2000286")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public abstract class Stream : MarshalByRefObject, IDisposable
	{
		// Token: 0x0600169A RID: 5786 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600169A")]
		[Address(RVA = "0x7F82F0", Offset = "0x7F76F0", VA = "0x107F82F0")]
		internal SemaphoreSlim EnsureAsyncActiveSemaphoreInitialized()
		{
			return null;
		}

		/// <summary>When overridden in a derived class, gets a value indicating whether the current stream supports reading.</summary>
		/// <returns>
		///   <see langword="true" /> if the stream supports reading; otherwise, <see langword="false" />.</returns>
		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x0600169B RID: 5787
		[Token(Token = "0x170002A4")]
		public abstract bool CanRead { [Token(Token = "0x600169B")] [Address(Slot = "7")] get; }

		/// <summary>When overridden in a derived class, gets a value indicating whether the current stream supports seeking.</summary>
		/// <returns>
		///   <see langword="true" /> if the stream supports seeking; otherwise, <see langword="false" />.</returns>
		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x0600169C RID: 5788
		[Token(Token = "0x170002A5")]
		public abstract bool CanSeek { [Token(Token = "0x600169C")] [Address(Slot = "8")] get; }

		/// <summary>When overridden in a derived class, gets a value indicating whether the current stream supports writing.</summary>
		/// <returns>
		///   <see langword="true" /> if the stream supports writing; otherwise, <see langword="false" />.</returns>
		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x0600169D RID: 5789
		[Token(Token = "0x170002A6")]
		public abstract bool CanWrite { [Token(Token = "0x600169D")] [Address(Slot = "9")] get; }

		/// <summary>When overridden in a derived class, gets the length in bytes of the stream.</summary>
		/// <returns>A long value representing the length of the stream in bytes.</returns>
		/// <exception cref="T:System.NotSupportedException">A class derived from <see langword="Stream" /> does not support seeking.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x0600169E RID: 5790
		[Token(Token = "0x170002A7")]
		public abstract long Length { [Token(Token = "0x600169E")] [Address(Slot = "10")] get; }

		/// <summary>When overridden in a derived class, gets or sets the position within the current stream.</summary>
		/// <returns>The current position within the stream.</returns>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support seeking.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x0600169F RID: 5791
		// (set) Token: 0x060016A0 RID: 5792
		[Token(Token = "0x170002A8")]
		public abstract long Position { [Token(Token = "0x600169F")] [Address(Slot = "11")] get; [Token(Token = "0x60016A0")] [Address(Slot = "12")] set; }

		/// <summary>Gets or sets a value, in miliseconds, that determines how long the stream will attempt to read before timing out.</summary>
		/// <returns>A value, in miliseconds, that determines how long the stream will attempt to read before timing out.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.IO.Stream.ReadTimeout" /> method always throws an <see cref="T:System.InvalidOperationException" />.</exception>
		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x060016A1 RID: 5793 RVA: 0x0000FA20 File Offset: 0x0000DC20
		[Token(Token = "0x170002A9")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public virtual int ReadTimeout
		{
			[Token(Token = "0x60016A1")]
			[Address(RVA = "0x7F8D20", Offset = "0x7F8120", VA = "0x107F8D20", Slot = "13")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets a value, in miliseconds, that determines how long the stream will attempt to write before timing out.</summary>
		/// <returns>A value, in miliseconds, that determines how long the stream will attempt to write before timing out.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.IO.Stream.WriteTimeout" /> method always throws an <see cref="T:System.InvalidOperationException" />.</exception>
		// Token: 0x170002AA RID: 682
		// (get) Token: 0x060016A2 RID: 5794 RVA: 0x0000FA38 File Offset: 0x0000DC38
		[Token(Token = "0x170002AA")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public virtual int WriteTimeout
		{
			[Token(Token = "0x60016A2")]
			[Address(RVA = "0x7F8D80", Offset = "0x7F8180", VA = "0x107F8D80", Slot = "14")]
			get
			{
				return 0;
			}
		}

		/// <summary>Closes the current stream and releases any resources (such as sockets and file handles) associated with the current stream. Instead of calling this method, ensure that the stream is properly disposed.</summary>
		// Token: 0x060016A3 RID: 5795 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016A3")]
		[Address(RVA = "0x7F7E70", Offset = "0x7F7270", VA = "0x107F7E70", Slot = "15")]
		public virtual void Close()
		{
		}

		/// <summary>Releases all resources used by the <see cref="T:System.IO.Stream" />.</summary>
		// Token: 0x060016A4 RID: 5796 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016A4")]
		[Address(RVA = "0x7F7EE0", Offset = "0x7F72E0", VA = "0x107F7EE0", Slot = "6")]
		public void Dispose()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.IO.Stream" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x060016A5 RID: 5797 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016A5")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "16")]
		protected virtual void Dispose(bool disposing)
		{
		}

		/// <summary>When overridden in a derived class, clears all buffers for this stream and causes any buffered data to be written to the underlying device.</summary>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x060016A6 RID: 5798
		[Token(Token = "0x60016A6")]
		[Address(Slot = "17")]
		public abstract void Flush();

		/// <summary>Asynchronously clears all buffers for this stream, causes any buffered data to be written to the underlying device, and monitors cancellation requests.</summary>
		/// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="P:System.Threading.CancellationToken.None" />.</param>
		/// <returns>A task that represents the asynchronous flush operation.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The stream has been disposed.</exception>
		// Token: 0x060016A7 RID: 5799 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60016A7")]
		[Address(RVA = "0x7F83B0", Offset = "0x7F77B0", VA = "0x107F83B0", Slot = "18")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public virtual Task FlushAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		/// <summary>Begins an asynchronous read operation. (Consider using <see cref="M:System.IO.Stream.ReadAsync(System.Byte[],System.Int32,System.Int32)" /> instead.)</summary>
		/// <param name="buffer">The buffer to read the data into.</param>
		/// <param name="offset">The byte offset in <paramref name="buffer" /> at which to begin writing data read from the stream.</param>
		/// <param name="count">The maximum number of bytes to read.</param>
		/// <param name="callback">An optional asynchronous callback, to be called when the read is complete.</param>
		/// <param name="state">A user-provided object that distinguishes this particular asynchronous read request from other requests.</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that represents the asynchronous read, which could still be pending.</returns>
		/// <exception cref="T:System.IO.IOException">Attempted an asynchronous read past the end of the stream, or a disk error occurs.</exception>
		/// <exception cref="T:System.ArgumentException">One or more of the arguments is invalid.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		/// <exception cref="T:System.NotSupportedException">The current <see langword="Stream" /> implementation does not support the read operation.</exception>
		// Token: 0x060016A8 RID: 5800 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60016A8")]
		[Address(RVA = "0x7F7910", Offset = "0x7F6D10", VA = "0x107F7910", Slot = "19")]
		public virtual IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return null;
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60016A9")]
		[Address(RVA = "0x7F7780", Offset = "0x7F6B80", VA = "0x107F7780")]
		internal IAsyncResult BeginReadInternal(byte[] buffer, int offset, int count, AsyncCallback callback, object state, bool serializeAsynchronously)
		{
			return null;
		}

		/// <summary>Waits for the pending asynchronous read to complete. (Consider using <see cref="M:System.IO.Stream.ReadAsync(System.Byte[],System.Int32,System.Int32)" /> instead.)</summary>
		/// <param name="asyncResult">The reference to the pending asynchronous request to finish.</param>
		/// <returns>The number of bytes read from the stream, between zero (0) and the number of bytes you requested. Streams return zero (0) only at the end of the stream, otherwise, they should block until at least one byte is available.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">A handle to the pending read operation is not available.  
		///  -or-  
		///  The pending operation does not support reading.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="asyncResult" /> did not originate from a <see cref="M:System.IO.Stream.BeginRead(System.Byte[],System.Int32,System.Int32,System.AsyncCallback,System.Object)" /> method on the current stream.</exception>
		/// <exception cref="T:System.IO.IOException">The stream is closed or an internal error has occurred.</exception>
		// Token: 0x060016AA RID: 5802 RVA: 0x0000FA50 File Offset: 0x0000DC50
		[Token(Token = "0x60016AA")]
		[Address(RVA = "0x7F7F00", Offset = "0x7F7300", VA = "0x107F7F00", Slot = "20")]
		public virtual int EndRead(IAsyncResult asyncResult)
		{
			return 0;
		}

		/// <summary>Asynchronously reads a sequence of bytes from the current stream, advances the position within the stream by the number of bytes read, and monitors cancellation requests.</summary>
		/// <param name="buffer">The buffer to write the data into.</param>
		/// <param name="offset">The byte offset in <paramref name="buffer" /> at which to begin writing data from the stream.</param>
		/// <param name="count">The maximum number of bytes to read.</param>
		/// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="P:System.Threading.CancellationToken.None" />.</param>
		/// <returns>A task that represents the asynchronous read operation. The value of the <paramref name="TResult" /> parameter contains the total number of bytes read into the buffer. The result value can be less than the number of bytes requested if the number of bytes currently available is less than the requested number, or it can be 0 (zero) if the end of the stream has been reached.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.ArgumentException">The sum of <paramref name="offset" /> and <paramref name="count" /> is larger than the buffer length.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support reading.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream has been disposed.</exception>
		/// <exception cref="T:System.InvalidOperationException">The stream is currently in use by a previous read operation.</exception>
		// Token: 0x060016AB RID: 5803 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60016AB")]
		[Address(RVA = "0x7F8550", Offset = "0x7F7950", VA = "0x107F8550", Slot = "21")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public virtual Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x060016AC RID: 5804 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60016AC")]
		[Address(RVA = "0x7F74C0", Offset = "0x7F68C0", VA = "0x107F74C0")]
		private Task<int> BeginEndReadAsync(byte[] buffer, int offset, int count)
		{
			return null;
		}

		/// <summary>Begins an asynchronous write operation. (Consider using <see cref="M:System.IO.Stream.WriteAsync(System.Byte[],System.Int32,System.Int32)" /> instead.)</summary>
		/// <param name="buffer">The buffer to write data from.</param>
		/// <param name="offset">The byte offset in <paramref name="buffer" /> from which to begin writing.</param>
		/// <param name="count">The maximum number of bytes to write.</param>
		/// <param name="callback">An optional asynchronous callback, to be called when the write is complete.</param>
		/// <param name="state">A user-provided object that distinguishes this particular asynchronous write request from other requests.</param>
		/// <returns>An <see langword="IAsyncResult" /> that represents the asynchronous write, which could still be pending.</returns>
		/// <exception cref="T:System.IO.IOException">Attempted an asynchronous write past the end of the stream, or a disk error occurs.</exception>
		/// <exception cref="T:System.ArgumentException">One or more of the arguments is invalid.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		/// <exception cref="T:System.NotSupportedException">The current <see langword="Stream" /> implementation does not support the write operation.</exception>
		// Token: 0x060016AD RID: 5805 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60016AD")]
		[Address(RVA = "0x7F7AD0", Offset = "0x7F6ED0", VA = "0x107F7AD0", Slot = "22")]
		public virtual IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return null;
		}

		// Token: 0x060016AE RID: 5806 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60016AE")]
		[Address(RVA = "0x7F7940", Offset = "0x7F6D40", VA = "0x107F7940")]
		internal IAsyncResult BeginWriteInternal(byte[] buffer, int offset, int count, AsyncCallback callback, object state, bool serializeAsynchronously)
		{
			return null;
		}

		// Token: 0x060016AF RID: 5807 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016AF")]
		[Address(RVA = "0x7F87A0", Offset = "0x7F7BA0", VA = "0x107F87A0")]
		private void RunReadWriteTaskWhenReady(Task asyncWaiter, Stream.ReadWriteTask readWriteTask)
		{
		}

		// Token: 0x060016B0 RID: 5808 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016B0")]
		[Address(RVA = "0x7F8920", Offset = "0x7F7D20", VA = "0x107F8920")]
		private void RunReadWriteTask(Stream.ReadWriteTask readWriteTask)
		{
		}

		/// <summary>Ends an asynchronous write operation. (Consider using <see cref="M:System.IO.Stream.WriteAsync(System.Byte[],System.Int32,System.Int32)" /> instead.)</summary>
		/// <param name="asyncResult">A reference to the outstanding asynchronous I/O request.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">A handle to the pending write operation is not available.  
		///  -or-  
		///  The pending operation does not support writing.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="asyncResult" /> did not originate from a <see cref="M:System.IO.Stream.BeginWrite(System.Byte[],System.Int32,System.Int32,System.AsyncCallback,System.Object)" /> method on the current stream.</exception>
		/// <exception cref="T:System.IO.IOException">The stream is closed or an internal error has occurred.</exception>
		// Token: 0x060016B1 RID: 5809 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016B1")]
		[Address(RVA = "0x7F8110", Offset = "0x7F7510", VA = "0x107F8110", Slot = "23")]
		public virtual void EndWrite(IAsyncResult asyncResult)
		{
		}

		/// <summary>Asynchronously writes a sequence of bytes to the current stream and advances the current position within this stream by the number of bytes written.</summary>
		/// <param name="buffer">The buffer to write data from.</param>
		/// <param name="offset">The zero-based byte offset in <paramref name="buffer" /> from which to begin copying bytes to the stream.</param>
		/// <param name="count">The maximum number of bytes to write.</param>
		/// <returns>A task that represents the asynchronous write operation.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.ArgumentException">The sum of <paramref name="offset" /> and <paramref name="count" /> is larger than the buffer length.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support writing.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream has been disposed.</exception>
		/// <exception cref="T:System.InvalidOperationException">The stream is currently in use by a previous write operation.</exception>
		// Token: 0x060016B2 RID: 5810 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60016B2")]
		[Address(RVA = "0x7F89D0", Offset = "0x7F7DD0", VA = "0x107F89D0")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public Task WriteAsync(byte[] buffer, int offset, int count)
		{
			return null;
		}

		/// <summary>Asynchronously writes a sequence of bytes to the current stream, advances the current position within this stream by the number of bytes written, and monitors cancellation requests.</summary>
		/// <param name="buffer">The buffer to write data from.</param>
		/// <param name="offset">The zero-based byte offset in <paramref name="buffer" /> from which to begin copying bytes to the stream.</param>
		/// <param name="count">The maximum number of bytes to write.</param>
		/// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="P:System.Threading.CancellationToken.None" />.</param>
		/// <returns>A task that represents the asynchronous write operation.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.ArgumentException">The sum of <paramref name="offset" /> and <paramref name="count" /> is larger than the buffer length.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support writing.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream has been disposed.</exception>
		/// <exception cref="T:System.InvalidOperationException">The stream is currently in use by a previous write operation.</exception>
		// Token: 0x060016B3 RID: 5811 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60016B3")]
		[Address(RVA = "0x7F8A40", Offset = "0x7F7E40", VA = "0x107F8A40", Slot = "24")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public virtual Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x060016B4 RID: 5812 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60016B4")]
		[Address(RVA = "0x7F7620", Offset = "0x7F6A20", VA = "0x107F7620")]
		private Task BeginEndWriteAsync(byte[] buffer, int offset, int count)
		{
			return null;
		}

		/// <summary>When overridden in a derived class, sets the position within the current stream.</summary>
		/// <param name="offset">A byte offset relative to the <paramref name="origin" /> parameter.</param>
		/// <param name="origin">A value of type <see cref="T:System.IO.SeekOrigin" /> indicating the reference point used to obtain the new position.</param>
		/// <returns>The new position within the current stream.</returns>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support seeking, such as if the stream is constructed from a pipe or console output.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x060016B5 RID: 5813
		[Token(Token = "0x60016B5")]
		[Address(Slot = "25")]
		public abstract long Seek(long offset, SeekOrigin origin);

		/// <summary>When overridden in a derived class, sets the length of the current stream.</summary>
		/// <param name="value">The desired length of the current stream in bytes.</param>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support both writing and seeking, such as if the stream is constructed from a pipe or console output.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x060016B6 RID: 5814
		[Token(Token = "0x60016B6")]
		[Address(Slot = "26")]
		public abstract void SetLength(long value);

		/// <summary>When overridden in a derived class, reads a sequence of bytes from the current stream and advances the position within the stream by the number of bytes read.</summary>
		/// <param name="buffer">An array of bytes. When this method returns, the buffer contains the specified byte array with the values between <paramref name="offset" /> and (<paramref name="offset" /> + <paramref name="count" /> - 1) replaced by the bytes read from the current source.</param>
		/// <param name="offset">The zero-based byte offset in <paramref name="buffer" /> at which to begin storing the data read from the current stream.</param>
		/// <param name="count">The maximum number of bytes to be read from the current stream.</param>
		/// <returns>The total number of bytes read into the buffer. This can be less than the number of bytes requested if that many bytes are not currently available, or zero (0) if the end of the stream has been reached.</returns>
		/// <exception cref="T:System.ArgumentException">The sum of <paramref name="offset" /> and <paramref name="count" /> is larger than the buffer length.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support reading.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x060016B7 RID: 5815
		[Token(Token = "0x60016B7")]
		[Address(Slot = "27")]
		public abstract int Read([In] [Out] byte[] buffer, int offset, int count);

		/// <summary>Reads a byte from the stream and advances the position within the stream by one byte, or returns -1 if at the end of the stream.</summary>
		/// <returns>The unsigned byte cast to an <see langword="Int32" />, or -1 if at the end of the stream.</returns>
		/// <exception cref="T:System.NotSupportedException">The stream does not support reading.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x060016B8 RID: 5816 RVA: 0x0000FA68 File Offset: 0x0000DC68
		[Token(Token = "0x60016B8")]
		[Address(RVA = "0x7F8720", Offset = "0x7F7B20", VA = "0x107F8720", Slot = "28")]
		public virtual int ReadByte()
		{
			return 0;
		}

		/// <summary>When overridden in a derived class, writes a sequence of bytes to the current stream and advances the current position within this stream by the number of bytes written.</summary>
		/// <param name="buffer">An array of bytes. This method copies <paramref name="count" /> bytes from <paramref name="buffer" /> to the current stream.</param>
		/// <param name="offset">The zero-based byte offset in <paramref name="buffer" /> at which to begin copying bytes to the current stream.</param>
		/// <param name="count">The number of bytes to be written to the current stream.</param>
		/// <exception cref="T:System.ArgumentException">The sum of <paramref name="offset" /> and <paramref name="count" /> is greater than the buffer length.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occured, such as the specified file cannot be found.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support writing.</exception>
		/// <exception cref="T:System.ObjectDisposedException">
		///   <see cref="M:System.IO.Stream.Write(System.Byte[],System.Int32,System.Int32)" /> was called after the stream was closed.</exception>
		// Token: 0x060016B9 RID: 5817
		[Token(Token = "0x60016B9")]
		[Address(Slot = "29")]
		public abstract void Write(byte[] buffer, int offset, int count);

		/// <summary>Writes a byte to the current position in the stream and advances the position within the stream by one byte.</summary>
		/// <param name="value">The byte to write to the stream.</param>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support writing, or the stream is already closed.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x060016BA RID: 5818 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016BA")]
		[Address(RVA = "0x7F8C10", Offset = "0x7F8010", VA = "0x107F8C10", Slot = "30")]
		public virtual void WriteByte(byte value)
		{
		}

		// Token: 0x060016BB RID: 5819 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60016BB")]
		[Address(RVA = "0x7F7B00", Offset = "0x7F6F00", VA = "0x107F7B00")]
		internal IAsyncResult BlockingBeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return null;
		}

		// Token: 0x060016BC RID: 5820 RVA: 0x0000FA80 File Offset: 0x0000DC80
		[Token(Token = "0x60016BC")]
		[Address(RVA = "0x7F7D60", Offset = "0x7F7160", VA = "0x107F7D60")]
		internal static int BlockingEndRead(IAsyncResult asyncResult)
		{
			return 0;
		}

		// Token: 0x060016BD RID: 5821 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60016BD")]
		[Address(RVA = "0x7F7C30", Offset = "0x7F7030", VA = "0x107F7C30")]
		internal IAsyncResult BlockingBeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return null;
		}

		// Token: 0x060016BE RID: 5822 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016BE")]
		[Address(RVA = "0x7F7DE0", Offset = "0x7F71E0", VA = "0x107F7DE0")]
		internal static void BlockingEndWrite(IAsyncResult asyncResult)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.Stream" /> class.</summary>
		// Token: 0x060016BF RID: 5823 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016BF")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		protected Stream()
		{
		}

		// Token: 0x060016C0 RID: 5824 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60016C0")]
		[Address(RVA = "0x7F8C90", Offset = "0x7F8090", VA = "0x107F8C90")]
		static Stream()
		{
		}

		/// <summary>A <see langword="Stream" /> with no backing store.</summary>
		// Token: 0x04000BCC RID: 3020
		[Token(Token = "0x4000BCC")]
		public static readonly Stream Null;

		// Token: 0x04000BCD RID: 3021
		[Token(Token = "0x4000BCD")]
		private const int _DefaultCopyBufferSize = 81920;

		// Token: 0x04000BCE RID: 3022
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000BCE")]
		[NonSerialized]
		private Stream.ReadWriteTask _activeReadWriteTask;

		// Token: 0x04000BCF RID: 3023
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000BCF")]
		[NonSerialized]
		private SemaphoreSlim _asyncActiveSemaphore;

		// Token: 0x02000287 RID: 647
		[Token(Token = "0x2000287")]
		private struct ReadWriteParameters
		{
			// Token: 0x04000BD0 RID: 3024
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000BD0")]
			internal byte[] Buffer;

			// Token: 0x04000BD1 RID: 3025
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000BD1")]
			internal int Offset;

			// Token: 0x04000BD2 RID: 3026
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000BD2")]
			internal int Count;
		}

		// Token: 0x02000288 RID: 648
		[Token(Token = "0x2000288")]
		private sealed class ReadWriteTask : Task<int>, ITaskCompletionAction
		{
			// Token: 0x060016C1 RID: 5825 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60016C1")]
			[Address(RVA = "0x7F4C10", Offset = "0x7F4010", VA = "0x107F4C10")]
			internal void ClearBeginState()
			{
			}

			// Token: 0x060016C2 RID: 5826 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60016C2")]
			[Address(RVA = "0x7F4E10", Offset = "0x7F4210", VA = "0x107F4E10")]
			public ReadWriteTask(bool isRead, Func<object, int> function, object state, Stream stream, byte[] buffer, int offset, int count, AsyncCallback callback)
			{
			}

			// Token: 0x060016C3 RID: 5827 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60016C3")]
			[Address(RVA = "0x7F4C30", Offset = "0x7F4030", VA = "0x107F4C30")]
			private static void InvokeAsyncCallback(object completedTask)
			{
			}

			// Token: 0x060016C4 RID: 5828 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60016C4")]
			[Address(RVA = "0x7F4CA0", Offset = "0x7F40A0", VA = "0x107F4CA0", Slot = "20")]
			void ITaskCompletionAction.Invoke(Task completingTask)
			{
			}

			// Token: 0x04000BD3 RID: 3027
			[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x4000BD3")]
			internal readonly bool _isRead;

			// Token: 0x04000BD4 RID: 3028
			[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
			[Token(Token = "0x4000BD4")]
			internal Stream _stream;

			// Token: 0x04000BD5 RID: 3029
			[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
			[Token(Token = "0x4000BD5")]
			internal byte[] _buffer;

			// Token: 0x04000BD6 RID: 3030
			[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
			[Token(Token = "0x4000BD6")]
			internal int _offset;

			// Token: 0x04000BD7 RID: 3031
			[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
			[Token(Token = "0x4000BD7")]
			internal int _count;

			// Token: 0x04000BD8 RID: 3032
			[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
			[Token(Token = "0x4000BD8")]
			private AsyncCallback _callback;

			// Token: 0x04000BD9 RID: 3033
			[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
			[Token(Token = "0x4000BD9")]
			private ExecutionContext _context;

			// Token: 0x04000BDA RID: 3034
			[Token(Token = "0x4000BDA")]
			private static ContextCallback s_invokeAsyncCallback;
		}

		// Token: 0x02000289 RID: 649
		[Token(Token = "0x2000289")]
		[Serializable]
		private sealed class NullStream : Stream
		{
			// Token: 0x060016C5 RID: 5829 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60016C5")]
			[Address(RVA = "0x7F0E50", Offset = "0x7F0250", VA = "0x107F0E50")]
			internal NullStream()
			{
			}

			// Token: 0x170002AB RID: 683
			// (get) Token: 0x060016C6 RID: 5830 RVA: 0x0000FA98 File Offset: 0x0000DC98
			[Token(Token = "0x170002AB")]
			public override bool CanRead
			{
				[Token(Token = "0x60016C6")]
				[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "7")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x170002AC RID: 684
			// (get) Token: 0x060016C7 RID: 5831 RVA: 0x0000FAB0 File Offset: 0x0000DCB0
			[Token(Token = "0x170002AC")]
			public override bool CanWrite
			{
				[Token(Token = "0x60016C7")]
				[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "9")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x170002AD RID: 685
			// (get) Token: 0x060016C8 RID: 5832 RVA: 0x0000FAC8 File Offset: 0x0000DCC8
			[Token(Token = "0x170002AD")]
			public override bool CanSeek
			{
				[Token(Token = "0x60016C8")]
				[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "8")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x170002AE RID: 686
			// (get) Token: 0x060016C9 RID: 5833 RVA: 0x0000FAE0 File Offset: 0x0000DCE0
			[Token(Token = "0x170002AE")]
			public override long Length
			{
				[Token(Token = "0x60016C9")]
				[Address(RVA = "0x60EA00", Offset = "0x60DE00", VA = "0x1060EA00", Slot = "10")]
				get
				{
					return 0L;
				}
			}

			// Token: 0x170002AF RID: 687
			// (get) Token: 0x060016CA RID: 5834 RVA: 0x0000FAF8 File Offset: 0x0000DCF8
			// (set) Token: 0x060016CB RID: 5835 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002AF")]
			public override long Position
			{
				[Token(Token = "0x60016CA")]
				[Address(RVA = "0x60EA00", Offset = "0x60DE00", VA = "0x1060EA00", Slot = "11")]
				get
				{
					return 0L;
				}
				[Token(Token = "0x60016CB")]
				[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "12")]
				set
				{
				}
			}

			// Token: 0x060016CC RID: 5836 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60016CC")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "16")]
			protected override void Dispose(bool disposing)
			{
			}

			// Token: 0x060016CD RID: 5837 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60016CD")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "17")]
			public override void Flush()
			{
			}

			// Token: 0x060016CE RID: 5838 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60016CE")]
			[Address(RVA = "0x7F0CA0", Offset = "0x7F00A0", VA = "0x107F0CA0", Slot = "18")]
			[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			public override Task FlushAsync(CancellationToken cancellationToken)
			{
				return null;
			}

			// Token: 0x060016CF RID: 5839 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60016CF")]
			[Address(RVA = "0x7F0B00", Offset = "0x7EFF00", VA = "0x107F0B00", Slot = "19")]
			public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				return null;
			}

			// Token: 0x060016D0 RID: 5840 RVA: 0x0000FB10 File Offset: 0x0000DD10
			[Token(Token = "0x60016D0")]
			[Address(RVA = "0x7F0BA0", Offset = "0x7EFFA0", VA = "0x107F0BA0", Slot = "20")]
			public override int EndRead(IAsyncResult asyncResult)
			{
				return 0;
			}

			// Token: 0x060016D1 RID: 5841 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60016D1")]
			[Address(RVA = "0x7F0B50", Offset = "0x7EFF50", VA = "0x107F0B50", Slot = "22")]
			public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				return null;
			}

			// Token: 0x060016D2 RID: 5842 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60016D2")]
			[Address(RVA = "0x7F0C20", Offset = "0x7F0020", VA = "0x107F0C20", Slot = "23")]
			public override void EndWrite(IAsyncResult asyncResult)
			{
			}

			// Token: 0x060016D3 RID: 5843 RVA: 0x0000FB28 File Offset: 0x0000DD28
			[Token(Token = "0x60016D3")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "27")]
			public override int Read([In] [Out] byte[] buffer, int offset, int count)
			{
				return 0;
			}

			// Token: 0x060016D4 RID: 5844 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60016D4")]
			[Address(RVA = "0x7F0D30", Offset = "0x7F0130", VA = "0x107F0D30", Slot = "21")]
			[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
			{
				return null;
			}

			// Token: 0x060016D5 RID: 5845 RVA: 0x0000FB40 File Offset: 0x0000DD40
			[Token(Token = "0x60016D5")]
			[Address(RVA = "0x3D55D0", Offset = "0x3D49D0", VA = "0x103D55D0", Slot = "28")]
			public override int ReadByte()
			{
				return 0;
			}

			// Token: 0x060016D6 RID: 5846 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60016D6")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "29")]
			public override void Write(byte[] buffer, int offset, int count)
			{
			}

			// Token: 0x060016D7 RID: 5847 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60016D7")]
			[Address(RVA = "0x7F0DC0", Offset = "0x7F01C0", VA = "0x107F0DC0", Slot = "24")]
			[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
			{
				return null;
			}

			// Token: 0x060016D8 RID: 5848 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60016D8")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "30")]
			public override void WriteByte(byte value)
			{
			}

			// Token: 0x060016D9 RID: 5849 RVA: 0x0000FB58 File Offset: 0x0000DD58
			[Token(Token = "0x60016D9")]
			[Address(RVA = "0x60EA00", Offset = "0x60DE00", VA = "0x1060EA00", Slot = "25")]
			public override long Seek(long offset, SeekOrigin origin)
			{
				return 0L;
			}

			// Token: 0x060016DA RID: 5850 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60016DA")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "26")]
			public override void SetLength(long length)
			{
			}

			// Token: 0x04000BDB RID: 3035
			[Token(Token = "0x4000BDB")]
			private static Task<int> s_nullReadTask;
		}

		// Token: 0x0200028A RID: 650
		[Token(Token = "0x200028A")]
		internal sealed class SynchronousAsyncResult : IAsyncResult
		{
			// Token: 0x060016DB RID: 5851 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60016DB")]
			[Address(RVA = "0x7F9980", Offset = "0x7F8D80", VA = "0x107F9980")]
			internal SynchronousAsyncResult(int bytesRead, object asyncStateObject)
			{
			}

			// Token: 0x060016DC RID: 5852 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60016DC")]
			[Address(RVA = "0x7F99B0", Offset = "0x7F8DB0", VA = "0x107F99B0")]
			internal SynchronousAsyncResult(object asyncStateObject)
			{
			}

			// Token: 0x060016DD RID: 5853 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60016DD")]
			[Address(RVA = "0x7F9950", Offset = "0x7F8D50", VA = "0x107F9950")]
			internal SynchronousAsyncResult(Exception ex, object asyncStateObject, bool isWrite)
			{
			}

			// Token: 0x170002B0 RID: 688
			// (get) Token: 0x060016DE RID: 5854 RVA: 0x0000FB70 File Offset: 0x0000DD70
			[Token(Token = "0x170002B0")]
			public bool IsCompleted
			{
				[Token(Token = "0x60016DE")]
				[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "4")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x170002B1 RID: 689
			// (get) Token: 0x060016DF RID: 5855 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170002B1")]
			public WaitHandle AsyncWaitHandle
			{
				[Token(Token = "0x60016DF")]
				[Address(RVA = "0x7F99D0", Offset = "0x7F8DD0", VA = "0x107F99D0", Slot = "5")]
				get
				{
					return null;
				}
			}

			// Token: 0x170002B2 RID: 690
			// (get) Token: 0x060016E0 RID: 5856 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170002B2")]
			public object AsyncState
			{
				[Token(Token = "0x60016E0")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "6")]
				get
				{
					return null;
				}
			}

			// Token: 0x170002B3 RID: 691
			// (get) Token: 0x060016E1 RID: 5857 RVA: 0x0000FB88 File Offset: 0x0000DD88
			[Token(Token = "0x170002B3")]
			public bool CompletedSynchronously
			{
				[Token(Token = "0x60016E1")]
				[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "7")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x060016E2 RID: 5858 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60016E2")]
			[Address(RVA = "0x7F9930", Offset = "0x7F8D30", VA = "0x107F9930")]
			internal void ThrowIfError()
			{
			}

			// Token: 0x060016E3 RID: 5859 RVA: 0x0000FBA0 File Offset: 0x0000DDA0
			[Token(Token = "0x60016E3")]
			[Address(RVA = "0x7F7D60", Offset = "0x7F7160", VA = "0x107F7D60")]
			internal static int EndRead(IAsyncResult asyncResult)
			{
				return 0;
			}

			// Token: 0x060016E4 RID: 5860 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60016E4")]
			[Address(RVA = "0x7F7DE0", Offset = "0x7F71E0", VA = "0x107F7DE0")]
			internal static void EndWrite(IAsyncResult asyncResult)
			{
			}

			// Token: 0x04000BDC RID: 3036
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000BDC")]
			private readonly object _stateObject;

			// Token: 0x04000BDD RID: 3037
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000BDD")]
			private readonly bool _isWrite;

			// Token: 0x04000BDE RID: 3038
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000BDE")]
			private ManualResetEvent _waitHandle;

			// Token: 0x04000BDF RID: 3039
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000BDF")]
			private ExceptionDispatchInfo _exceptionInfo;

			// Token: 0x04000BE0 RID: 3040
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000BE0")]
			private bool _endXxxCalled;

			// Token: 0x04000BE1 RID: 3041
			[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000BE1")]
			private int _bytesRead;

			// Token: 0x0200028B RID: 651
			[Token(Token = "0x200028B")]
			[CompilerGenerated]
			[Serializable]
			private sealed class <>c
			{
				// Token: 0x060016E5 RID: 5861 RVA: 0x00002050 File Offset: 0x00000250
				// Note: this type is marked as 'beforefieldinit'.
				[Token(Token = "0x60016E5")]
				[Address(RVA = "0x7FAF10", Offset = "0x7FA310", VA = "0x107FAF10")]
				static <>c()
				{
				}

				// Token: 0x060016E6 RID: 5862 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x60016E6")]
				[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
				public <>c()
				{
				}

				// Token: 0x060016E7 RID: 5863 RVA: 0x00002082 File Offset: 0x00000282
				[Token(Token = "0x60016E7")]
				[Address(RVA = "0x7FAE80", Offset = "0x7FA280", VA = "0x107FAE80")]
				internal ManualResetEvent <get_AsyncWaitHandle>b__12_0()
				{
					return null;
				}

				// Token: 0x04000BE2 RID: 3042
				[Token(Token = "0x4000BE2")]
				public static readonly Stream.SynchronousAsyncResult.<>c <>9;

				// Token: 0x04000BE3 RID: 3043
				[Token(Token = "0x4000BE3")]
				public static Func<ManualResetEvent> <>9__12_0;
			}
		}

		// Token: 0x0200028C RID: 652
		[Token(Token = "0x200028C")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x060016E8 RID: 5864 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60016E8")]
			[Address(RVA = "0x7FAEC0", Offset = "0x7FA2C0", VA = "0x107FAEC0")]
			static <>c()
			{
			}

			// Token: 0x060016E9 RID: 5865 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60016E9")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x060016EA RID: 5866 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60016EA")]
			[Address(RVA = "0x7FAD60", Offset = "0x7FA160", VA = "0x107FAD60")]
			internal SemaphoreSlim <EnsureAsyncActiveSemaphoreInitialized>b__4_0()
			{
				return null;
			}

			// Token: 0x060016EB RID: 5867 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60016EB")]
			[Address(RVA = "0x7FADA0", Offset = "0x7FA1A0", VA = "0x107FADA0")]
			internal void <FlushAsync>b__36_0(object state)
			{
			}

			// Token: 0x060016EC RID: 5868 RVA: 0x0000FBB8 File Offset: 0x0000DDB8
			[Token(Token = "0x60016EC")]
			[Address(RVA = "0x7FABA0", Offset = "0x7F9FA0", VA = "0x107FABA0")]
			internal int <BeginReadInternal>b__39_0(object <p0>)
			{
				return 0;
			}

			// Token: 0x060016ED RID: 5869 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60016ED")]
			[Address(RVA = "0x7FAAC0", Offset = "0x7F9EC0", VA = "0x107FAAC0")]
			internal IAsyncResult <BeginEndReadAsync>b__43_0(Stream stream, Stream.ReadWriteParameters args, AsyncCallback callback, object state)
			{
				return null;
			}

			// Token: 0x060016EE RID: 5870 RVA: 0x0000FBD0 File Offset: 0x0000DDD0
			[Token(Token = "0x60016EE")]
			[Address(RVA = "0x7FAB00", Offset = "0x7F9F00", VA = "0x107FAB00")]
			internal int <BeginEndReadAsync>b__43_1(Stream stream, IAsyncResult asyncResult)
			{
				return 0;
			}

			// Token: 0x060016EF RID: 5871 RVA: 0x0000FBE8 File Offset: 0x0000DDE8
			[Token(Token = "0x60016EF")]
			[Address(RVA = "0x7FAC80", Offset = "0x7FA080", VA = "0x107FAC80")]
			internal int <BeginWriteInternal>b__46_0(object <p0>)
			{
				return 0;
			}

			// Token: 0x060016F0 RID: 5872 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60016F0")]
			[Address(RVA = "0x7FAE10", Offset = "0x7FA210", VA = "0x107FAE10")]
			internal void <RunReadWriteTaskWhenReady>b__47_0(Task t, object state)
			{
			}

			// Token: 0x060016F1 RID: 5873 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60016F1")]
			[Address(RVA = "0x7FAB30", Offset = "0x7F9F30", VA = "0x107FAB30")]
			internal IAsyncResult <BeginEndWriteAsync>b__53_0(Stream stream, Stream.ReadWriteParameters args, AsyncCallback callback, object state)
			{
				return null;
			}

			// Token: 0x060016F2 RID: 5874 RVA: 0x0000FC00 File Offset: 0x0000DE00
			[Token(Token = "0x60016F2")]
			[Address(RVA = "0x7FAB70", Offset = "0x7F9F70", VA = "0x107FAB70")]
			internal VoidTaskResult <BeginEndWriteAsync>b__53_1(Stream stream, IAsyncResult asyncResult)
			{
				return default(VoidTaskResult);
			}

			// Token: 0x04000BE4 RID: 3044
			[Token(Token = "0x4000BE4")]
			public static readonly Stream.<>c <>9;

			// Token: 0x04000BE5 RID: 3045
			[Token(Token = "0x4000BE5")]
			public static Func<SemaphoreSlim> <>9__4_0;

			// Token: 0x04000BE6 RID: 3046
			[Token(Token = "0x4000BE6")]
			public static Action<object> <>9__36_0;

			// Token: 0x04000BE7 RID: 3047
			[Token(Token = "0x4000BE7")]
			public static Func<object, int> <>9__39_0;

			// Token: 0x04000BE8 RID: 3048
			[Token(Token = "0x4000BE8")]
			public static Func<Stream, Stream.ReadWriteParameters, AsyncCallback, object, IAsyncResult> <>9__43_0;

			// Token: 0x04000BE9 RID: 3049
			[Token(Token = "0x4000BE9")]
			public static Func<Stream, IAsyncResult, int> <>9__43_1;

			// Token: 0x04000BEA RID: 3050
			[Token(Token = "0x4000BEA")]
			public static Func<object, int> <>9__46_0;

			// Token: 0x04000BEB RID: 3051
			[Token(Token = "0x4000BEB")]
			public static Action<Task, object> <>9__47_0;

			// Token: 0x04000BEC RID: 3052
			[Token(Token = "0x4000BEC")]
			public static Func<Stream, Stream.ReadWriteParameters, AsyncCallback, object, IAsyncResult> <>9__53_0;

			// Token: 0x04000BED RID: 3053
			[Token(Token = "0x4000BED")]
			public static Func<Stream, IAsyncResult, VoidTaskResult> <>9__53_1;
		}
	}
}
