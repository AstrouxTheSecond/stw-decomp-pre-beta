using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>Adds a buffering layer to read and write operations on another stream. This class cannot be inherited.</summary>
	// Token: 0x0200026E RID: 622
	[Token(Token = "0x200026E")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public sealed class BufferedStream : Stream
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.BufferedStream" /> class with a default buffer size of 4096 bytes.</summary>
		/// <param name="stream">The current stream.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="stream" /> is <see langword="null" />.</exception>
		// Token: 0x060015E3 RID: 5603 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015E3")]
		[Address(RVA = "0x85D4D0", Offset = "0x85C8D0", VA = "0x1085D4D0")]
		public BufferedStream(Stream stream)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.BufferedStream" /> class with the specified buffer size.</summary>
		/// <param name="stream">The current stream.</param>
		/// <param name="bufferSize">The buffer size in bytes.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="stream" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="bufferSize" /> is negative.</exception>
		// Token: 0x060015E4 RID: 5604 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015E4")]
		[Address(RVA = "0x85D340", Offset = "0x85C740", VA = "0x1085D340")]
		public BufferedStream(Stream stream, int bufferSize)
		{
		}

		// Token: 0x060015E5 RID: 5605 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015E5")]
		[Address(RVA = "0x85B750", Offset = "0x85AB50", VA = "0x1085B750")]
		private void EnsureNotClosed()
		{
		}

		// Token: 0x060015E6 RID: 5606 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015E6")]
		[Address(RVA = "0x85B6D0", Offset = "0x85AAD0", VA = "0x1085B6D0")]
		private void EnsureCanSeek()
		{
		}

		// Token: 0x060015E7 RID: 5607 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015E7")]
		[Address(RVA = "0x85B690", Offset = "0x85AA90", VA = "0x1085B690")]
		private void EnsureCanRead()
		{
		}

		// Token: 0x060015E8 RID: 5608 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015E8")]
		[Address(RVA = "0x85B710", Offset = "0x85AB10", VA = "0x1085B710")]
		private void EnsureCanWrite()
		{
		}

		// Token: 0x060015E9 RID: 5609 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015E9")]
		[Address(RVA = "0x85B5F0", Offset = "0x85A9F0", VA = "0x1085B5F0")]
		private void EnsureBeginEndAwaitableAllocated()
		{
		}

		// Token: 0x060015EA RID: 5610 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015EA")]
		[Address(RVA = "0x85B770", Offset = "0x85AB70", VA = "0x1085B770")]
		private void EnsureShadowBufferAllocated()
		{
		}

		// Token: 0x060015EB RID: 5611 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015EB")]
		[Address(RVA = "0x85B640", Offset = "0x85AA40", VA = "0x1085B640")]
		private void EnsureBufferAllocated()
		{
		}

		/// <summary>Gets a value indicating whether the current stream supports reading.</summary>
		/// <returns>
		///   <see langword="true" /> if the stream supports reading; <see langword="false" /> if the stream is closed or was opened with write-only access.</returns>
		// Token: 0x1700028E RID: 654
		// (get) Token: 0x060015EC RID: 5612 RVA: 0x0000F768 File Offset: 0x0000D968
		[Token(Token = "0x1700028E")]
		public override bool CanRead
		{
			[Token(Token = "0x60015EC")]
			[Address(RVA = "0x85D4F0", Offset = "0x85C8F0", VA = "0x1085D4F0", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the current stream supports writing.</summary>
		/// <returns>
		///   <see langword="true" /> if the stream supports writing; <see langword="false" /> if the stream is closed or was opened with read-only access.</returns>
		// Token: 0x1700028F RID: 655
		// (get) Token: 0x060015ED RID: 5613 RVA: 0x0000F780 File Offset: 0x0000D980
		[Token(Token = "0x1700028F")]
		public override bool CanWrite
		{
			[Token(Token = "0x60015ED")]
			[Address(RVA = "0x85D550", Offset = "0x85C950", VA = "0x1085D550", Slot = "9")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the current stream supports seeking.</summary>
		/// <returns>
		///   <see langword="true" /> if the stream supports seeking; <see langword="false" /> if the stream is closed or if the stream was constructed from an operating system handle such as a pipe or output to the console.</returns>
		// Token: 0x17000290 RID: 656
		// (get) Token: 0x060015EE RID: 5614 RVA: 0x0000F798 File Offset: 0x0000D998
		[Token(Token = "0x17000290")]
		public override bool CanSeek
		{
			[Token(Token = "0x60015EE")]
			[Address(RVA = "0x85D520", Offset = "0x85C920", VA = "0x1085D520", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the stream length in bytes.</summary>
		/// <returns>The stream length in bytes.</returns>
		/// <exception cref="T:System.IO.IOException">The underlying stream is <see langword="null" /> or closed.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support seeking.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x17000291 RID: 657
		// (get) Token: 0x060015EF RID: 5615 RVA: 0x0000F7B0 File Offset: 0x0000D9B0
		[Token(Token = "0x17000291")]
		public override long Length
		{
			[Token(Token = "0x60015EF")]
			[Address(RVA = "0x85D580", Offset = "0x85C980", VA = "0x1085D580", Slot = "10")]
			get
			{
				return 0L;
			}
		}

		/// <summary>Gets the position within the current stream.</summary>
		/// <returns>The position within the current stream.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value passed to <see cref="M:System.IO.BufferedStream.Seek(System.Int64,System.IO.SeekOrigin)" /> is negative.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs, such as the stream being closed.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support seeking.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x17000292 RID: 658
		// (get) Token: 0x060015F0 RID: 5616 RVA: 0x0000F7C8 File Offset: 0x0000D9C8
		// (set) Token: 0x060015F1 RID: 5617 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000292")]
		public override long Position
		{
			[Token(Token = "0x60015F0")]
			[Address(RVA = "0x85D5D0", Offset = "0x85C9D0", VA = "0x1085D5D0", Slot = "11")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x60015F1")]
			[Address(RVA = "0x85D650", Offset = "0x85CA50", VA = "0x1085D650", Slot = "12")]
			set
			{
			}
		}

		// Token: 0x060015F2 RID: 5618 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015F2")]
		[Address(RVA = "0x85B390", Offset = "0x85A790", VA = "0x1085B390", Slot = "16")]
		protected override void Dispose(bool disposing)
		{
		}

		/// <summary>Clears all buffers for this stream and causes any buffered data to be written to the underlying device.</summary>
		/// <exception cref="T:System.ObjectDisposedException">The stream has been disposed.</exception>
		/// <exception cref="T:System.IO.IOException">The data source or repository is not open.</exception>
		// Token: 0x060015F3 RID: 5619 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015F3")]
		[Address(RVA = "0x85BBA0", Offset = "0x85AFA0", VA = "0x1085BBA0", Slot = "17")]
		public override void Flush()
		{
		}

		/// <summary>Asynchronously clears all buffers for this stream, causes any buffered data to be written to the underlying device, and monitors cancellation requests.</summary>
		/// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
		/// <returns>A task that represents the asynchronous flush operation.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The stream has been disposed.</exception>
		// Token: 0x060015F4 RID: 5620 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60015F4")]
		[Address(RVA = "0x85B8E0", Offset = "0x85ACE0", VA = "0x1085B8E0", Slot = "18")]
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60015F5")]
		[Address(RVA = "0x85B810", Offset = "0x85AC10", VA = "0x1085B810")]
		private static Task FlushAsyncInternal(CancellationToken cancellationToken, BufferedStream _this, Stream stream, int writePos, int readPos, int readLen)
		{
			return null;
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015F6")]
		[Address(RVA = "0x85BA40", Offset = "0x85AE40", VA = "0x1085BA40")]
		private void FlushRead()
		{
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015F7")]
		[Address(RVA = "0x85B2E0", Offset = "0x85A6E0", VA = "0x1085B2E0")]
		private void ClearReadBufferBeforeWrite()
		{
		}

		// Token: 0x060015F8 RID: 5624 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015F8")]
		[Address(RVA = "0x85BB40", Offset = "0x85AF40", VA = "0x1085BB40")]
		private void FlushWrite()
		{
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60015F9")]
		[Address(RVA = "0x85BA90", Offset = "0x85AE90", VA = "0x1085BA90")]
		private Task FlushWriteAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x060015FA RID: 5626 RVA: 0x0000F7E0 File Offset: 0x0000D9E0
		[Token(Token = "0x60015FA")]
		[Address(RVA = "0x85C230", Offset = "0x85B630", VA = "0x1085C230")]
		private int ReadFromBuffer(byte[] array, int offset, int count)
		{
			return 0;
		}

		// Token: 0x060015FB RID: 5627 RVA: 0x0000F7F8 File Offset: 0x0000D9F8
		[Token(Token = "0x60015FB")]
		[Address(RVA = "0x85C270", Offset = "0x85B670", VA = "0x1085C270")]
		private int ReadFromBuffer(byte[] array, int offset, int count, out Exception error)
		{
			return 0;
		}

		/// <summary>Copies bytes from the current buffered stream to an array.</summary>
		/// <param name="array">The buffer to which bytes are to be copied.</param>
		/// <param name="offset">The byte offset in the buffer at which to begin reading bytes.</param>
		/// <param name="count">The number of bytes to be read.</param>
		/// <returns>The total number of bytes read into <paramref name="array" />. This can be less than the number of bytes requested if that many bytes are not currently available, or 0 if the end of the stream has been reached before any data can be read.</returns>
		/// <exception cref="T:System.ArgumentException">Length of <paramref name="array" /> minus <paramref name="offset" /> is less than <paramref name="count" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.IO.IOException">The stream is not open or is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support reading.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x060015FC RID: 5628 RVA: 0x0000F810 File Offset: 0x0000DA10
		[Token(Token = "0x60015FC")]
		[Address(RVA = "0x85C460", Offset = "0x85B860", VA = "0x1085C460", Slot = "27")]
		public override int Read([In] [Out] byte[] array, int offset, int count)
		{
			return 0;
		}

		/// <summary>Begins an asynchronous read operation. (Consider using <see cref="M:System.IO.BufferedStream.ReadAsync(System.Byte[],System.Int32,System.Int32,System.Threading.CancellationToken)" /> instead.)</summary>
		/// <param name="buffer">The buffer to read the data into.</param>
		/// <param name="offset">The byte offset in <paramref name="buffer" /> at which to begin writing data read from the stream.</param>
		/// <param name="count">The maximum number of bytes to read.</param>
		/// <param name="callback">An optional asynchronous callback, to be called when the read is complete.</param>
		/// <param name="state">A user-provided object that distinguishes this particular asynchronous read request from other requests.</param>
		/// <returns>An object that represents the asynchronous read, which could still be pending.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.IO.IOException">Attempted an asynchronous read past the end of the stream.</exception>
		/// <exception cref="T:System.ArgumentException">The buffer length minus <paramref name="offset" /> is less than <paramref name="count" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The current stream does not support the read operation.</exception>
		// Token: 0x060015FD RID: 5629 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60015FD")]
		[Address(RVA = "0x85AB70", Offset = "0x859F70", VA = "0x1085AB70", Slot = "19")]
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return null;
		}

		// Token: 0x060015FE RID: 5630 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60015FE")]
		[Address(RVA = "0x85AAF0", Offset = "0x859EF0", VA = "0x1085AAF0")]
		private IAsyncResult BeginReadFromUnderlyingStream(byte[] buffer, int offset, int count, AsyncCallback callback, object state, int bytesAlreadySatisfied, Task semaphoreLockTask)
		{
			return null;
		}

		/// <summary>Waits for the pending asynchronous read operation to complete. (Consider using <see cref="M:System.IO.BufferedStream.ReadAsync(System.Byte[],System.Int32,System.Int32,System.Threading.CancellationToken)" /> instead.)</summary>
		/// <param name="asyncResult">The reference to the pending asynchronous request to wait for.</param>
		/// <returns>The number of bytes read from the stream, between 0 (zero) and the number of bytes you requested. Streams only return 0 only at the end of the stream, otherwise, they should block until at least 1 byte is available.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">This <see cref="T:System.IAsyncResult" /> object was not created by calling <see cref="M:System.IO.BufferedStream.BeginRead(System.Byte[],System.Int32,System.Int32,System.AsyncCallback,System.Object)" /> on this class.</exception>
		// Token: 0x060015FF RID: 5631 RVA: 0x0000F828 File Offset: 0x0000DA28
		[Token(Token = "0x60015FF")]
		[Address(RVA = "0x85B4E0", Offset = "0x85A8E0", VA = "0x1085B4E0", Slot = "20")]
		public override int EndRead(IAsyncResult asyncResult)
		{
			return 0;
		}

		// Token: 0x06001600 RID: 5632 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001600")]
		[Address(RVA = "0x85BCF0", Offset = "0x85B0F0", VA = "0x1085BCF0")]
		private Task<int> LastSyncCompletedReadTask(int val)
		{
			return null;
		}

		/// <summary>Asynchronously reads a sequence of bytes from the current stream, advances the position within the stream by the number of bytes read, and monitors cancellation requests.</summary>
		/// <param name="buffer">The buffer to write the data into.</param>
		/// <param name="offset">The byte offset in <paramref name="buffer" /> at which to begin writing data from the stream.</param>
		/// <param name="count">The maximum number of bytes to read.</param>
		/// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
		/// <returns>A task that represents the asynchronous read operation. The value of the <paramref name="TResult" /> parameter contains the total number of bytes read into the buffer. The result value can be less than the number of bytes requested if the number of bytes currently available is less than the requested number, or it can be 0 (zero) if the end of the stream has been reached.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.ArgumentException">The sum of <paramref name="offset" /> and <paramref name="count" /> is larger than the buffer length.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support reading.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream has been disposed.</exception>
		/// <exception cref="T:System.InvalidOperationException">The stream is currently in use by a previous read operation.</exception>
		// Token: 0x06001601 RID: 5633 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001601")]
		[Address(RVA = "0x85BD70", Offset = "0x85B170", VA = "0x1085BD70", Slot = "21")]
		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x06001602 RID: 5634 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001602")]
		[Address(RVA = "0x85C360", Offset = "0x85B760", VA = "0x1085C360")]
		private Task<int> ReadFromUnderlyingStreamAsync(byte[] array, int offset, int count, CancellationToken cancellationToken, int bytesAlreadySatisfied, Task semaphoreLockTask, bool useApmPattern)
		{
			return null;
		}

		/// <summary>Reads a byte from the underlying stream and returns the byte cast to an <see langword="int" />, or returns -1 if reading from the end of the stream.</summary>
		/// <returns>The byte cast to an <see langword="int" />, or -1 if reading from the end of the stream.</returns>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs, such as the stream being closed.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support reading.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x06001603 RID: 5635 RVA: 0x0000F840 File Offset: 0x0000DA40
		[Token(Token = "0x6001603")]
		[Address(RVA = "0x85C130", Offset = "0x85B530", VA = "0x1085C130", Slot = "28")]
		public override int ReadByte()
		{
			return 0;
		}

		// Token: 0x06001604 RID: 5636 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001604")]
		[Address(RVA = "0x85CE00", Offset = "0x85C200", VA = "0x1085CE00")]
		private void WriteToBuffer(byte[] array, ref int offset, ref int count)
		{
		}

		// Token: 0x06001605 RID: 5637 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001605")]
		[Address(RVA = "0x85CD20", Offset = "0x85C120", VA = "0x1085CD20")]
		private void WriteToBuffer(byte[] array, ref int offset, ref int count, out Exception error)
		{
		}

		/// <summary>Copies bytes to the buffered stream and advances the current position within the buffered stream by the number of bytes written.</summary>
		/// <param name="array">The byte array from which to copy <paramref name="count" /> bytes to the current buffered stream.</param>
		/// <param name="offset">The offset in the buffer at which to begin copying bytes to the current buffered stream.</param>
		/// <param name="count">The number of bytes to be written to the current buffered stream.</param>
		/// <exception cref="T:System.ArgumentException">Length of <paramref name="array" /> minus <paramref name="offset" /> is less than <paramref name="count" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.IO.IOException">The stream is closed or <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support writing.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x06001606 RID: 5638 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001606")]
		[Address(RVA = "0x85CFB0", Offset = "0x85C3B0", VA = "0x1085CFB0", Slot = "29")]
		public override void Write(byte[] array, int offset, int count)
		{
		}

		/// <summary>Begins an asynchronous write operation. (Consider using <see cref="M:System.IO.BufferedStream.WriteAsync(System.Byte[],System.Int32,System.Int32,System.Threading.CancellationToken)" /> instead.)</summary>
		/// <param name="buffer">The buffer containing data to write to the current stream.</param>
		/// <param name="offset">The zero-based byte offset in <paramref name="buffer" /> at which to begin copying bytes to the current stream.</param>
		/// <param name="count">The maximum number of bytes to write.</param>
		/// <param name="callback">The method to be called when the asynchronous write operation is completed.</param>
		/// <param name="state">A user-provided object that distinguishes this particular asynchronous write request from other requests.</param>
		/// <returns>An object that references the asynchronous write which could still be pending.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="buffer" /> length minus <paramref name="offset" /> is less than <paramref name="count" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support writing.</exception>
		// Token: 0x06001607 RID: 5639 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001607")]
		[Address(RVA = "0x85AF70", Offset = "0x85A370", VA = "0x1085AF70", Slot = "22")]
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return null;
		}

		// Token: 0x06001608 RID: 5640 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001608")]
		[Address(RVA = "0x85AEF0", Offset = "0x85A2F0", VA = "0x1085AEF0")]
		private IAsyncResult BeginWriteToUnderlyingStream(byte[] buffer, int offset, int count, AsyncCallback callback, object state, Task semaphoreLockTask)
		{
			return null;
		}

		/// <summary>Ends an asynchronous write operation and blocks until the I/O operation is complete. (Consider using <see cref="M:System.IO.BufferedStream.WriteAsync(System.Byte[],System.Int32,System.Int32,System.Threading.CancellationToken)" /> instead.)</summary>
		/// <param name="asyncResult">The pending asynchronous request.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">This <see cref="T:System.IAsyncResult" /> object was not created by calling <see cref="M:System.IO.BufferedStream.BeginWrite(System.Byte[],System.Int32,System.Int32,System.AsyncCallback,System.Object)" /> on this class.</exception>
		// Token: 0x06001609 RID: 5641 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001609")]
		[Address(RVA = "0x85B570", Offset = "0x85A970", VA = "0x1085B570", Slot = "23")]
		public override void EndWrite(IAsyncResult asyncResult)
		{
		}

		/// <summary>Asynchronously writes a sequence of bytes to the current stream, advances the current position within this stream by the number of bytes written, and monitors cancellation requests.</summary>
		/// <param name="buffer">The buffer to write data from.</param>
		/// <param name="offset">The zero-based byte offset in <paramref name="buffer" /> from which to begin copying bytes to the stream.</param>
		/// <param name="count">The maximum number of bytes to write.</param>
		/// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
		/// <returns>A task that represents the asynchronous write operation.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.ArgumentException">The sum of <paramref name="offset" /> and <paramref name="count" /> is larger than the buffer length.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support writing.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream has been disposed.</exception>
		/// <exception cref="T:System.InvalidOperationException">The stream is currently in use by a previous write operation.</exception>
		// Token: 0x0600160A RID: 5642 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600160A")]
		[Address(RVA = "0x85C8B0", Offset = "0x85BCB0", VA = "0x1085C8B0", Slot = "24")]
		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x0600160B RID: 5643 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600160B")]
		[Address(RVA = "0x85CED0", Offset = "0x85C2D0", VA = "0x1085CED0")]
		private Task WriteToUnderlyingStreamAsync(byte[] array, int offset, int count, CancellationToken cancellationToken, Task semaphoreLockTask, bool useApmPattern)
		{
			return null;
		}

		/// <summary>Writes a byte to the current position in the buffered stream.</summary>
		/// <param name="value">A byte to write to the stream.</param>
		/// <exception cref="T:System.NotSupportedException">The stream does not support writing.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x0600160C RID: 5644 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600160C")]
		[Address(RVA = "0x85CC40", Offset = "0x85C040", VA = "0x1085CC40", Slot = "30")]
		public override void WriteByte(byte value)
		{
		}

		/// <summary>Sets the position within the current buffered stream.</summary>
		/// <param name="offset">A byte offset relative to <paramref name="origin" />.</param>
		/// <param name="origin">A value of type <see cref="T:System.IO.SeekOrigin" /> indicating the reference point from which to obtain the new position.</param>
		/// <returns>The new position within the current buffered stream.</returns>
		/// <exception cref="T:System.IO.IOException">The stream is not open or is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support seeking.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x0600160D RID: 5645 RVA: 0x0000F858 File Offset: 0x0000DA58
		[Token(Token = "0x600160D")]
		[Address(RVA = "0x85C640", Offset = "0x85BA40", VA = "0x1085C640", Slot = "25")]
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		/// <summary>Sets the length of the buffered stream.</summary>
		/// <param name="value">An integer indicating the desired length of the current buffered stream in bytes.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="value" /> is negative.</exception>
		/// <exception cref="T:System.IO.IOException">The stream is not open or is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support both writing and seeking.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x0600160E RID: 5646 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600160E")]
		[Address(RVA = "0x85C790", Offset = "0x85BB90", VA = "0x1085C790", Slot = "26")]
		public override void SetLength(long value)
		{
		}

		// Token: 0x04000B6B RID: 2923
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000B6B")]
		private Stream _stream;

		// Token: 0x04000B6C RID: 2924
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B6C")]
		private byte[] _buffer;

		// Token: 0x04000B6D RID: 2925
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000B6D")]
		private readonly int _bufferSize;

		// Token: 0x04000B6E RID: 2926
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B6E")]
		private int _readPos;

		// Token: 0x04000B6F RID: 2927
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000B6F")]
		private int _readLen;

		// Token: 0x04000B70 RID: 2928
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000B70")]
		private int _writePos;

		// Token: 0x04000B71 RID: 2929
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000B71")]
		private BeginEndAwaitableAdapter _beginEndAwaitable;

		// Token: 0x04000B72 RID: 2930
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000B72")]
		private Task<int> _lastSyncCompletedReadTask;

		// Token: 0x0200026F RID: 623
		[Token(Token = "0x200026F")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <FlushAsyncInternal>d__38 : IAsyncStateMachine
		{
			// Token: 0x0600160F RID: 5647 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600160F")]
			[Address(RVA = "0x7F9AE0", Offset = "0x7F8EE0", VA = "0x107F9AE0", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x06001610 RID: 5648 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001610")]
			[Address(RVA = "0x5DCC70", Offset = "0x5DC070", VA = "0x105DCC70", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x04000B73 RID: 2931
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000B73")]
			public int <>1__state;

			// Token: 0x04000B74 RID: 2932
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000B74")]
			public AsyncTaskMethodBuilder <>t__builder;

			// Token: 0x04000B75 RID: 2933
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000B75")]
			public BufferedStream _this;

			// Token: 0x04000B76 RID: 2934
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000B76")]
			public int writePos;

			// Token: 0x04000B77 RID: 2935
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000B77")]
			public CancellationToken cancellationToken;

			// Token: 0x04000B78 RID: 2936
			[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000B78")]
			public int readPos;

			// Token: 0x04000B79 RID: 2937
			[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000B79")]
			public int readLen;

			// Token: 0x04000B7A RID: 2938
			[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4000B7A")]
			public Stream stream;

			// Token: 0x04000B7B RID: 2939
			[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000B7B")]
			private SemaphoreSlim <sem>5__1;

			// Token: 0x04000B7C RID: 2940
			[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x4000B7C")]
			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter <>u__1;
		}

		// Token: 0x02000270 RID: 624
		[Token(Token = "0x2000270")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <FlushWriteAsync>d__42 : IAsyncStateMachine
		{
			// Token: 0x06001611 RID: 5649 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001611")]
			[Address(RVA = "0x7F9FF0", Offset = "0x7F93F0", VA = "0x107F9FF0", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x06001612 RID: 5650 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001612")]
			[Address(RVA = "0x5DCC70", Offset = "0x5DC070", VA = "0x105DCC70", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x04000B7D RID: 2941
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000B7D")]
			public int <>1__state;

			// Token: 0x04000B7E RID: 2942
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000B7E")]
			public AsyncTaskMethodBuilder <>t__builder;

			// Token: 0x04000B7F RID: 2943
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000B7F")]
			public BufferedStream <>4__this;

			// Token: 0x04000B80 RID: 2944
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000B80")]
			public CancellationToken cancellationToken;

			// Token: 0x04000B81 RID: 2945
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000B81")]
			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter <>u__1;
		}

		// Token: 0x02000271 RID: 625
		[Token(Token = "0x2000271")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <ReadFromUnderlyingStreamAsync>d__51 : IAsyncStateMachine
		{
			// Token: 0x06001613 RID: 5651 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001613")]
			[Address(RVA = "0x7FA260", Offset = "0x7F9660", VA = "0x107FA260", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x06001614 RID: 5652 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001614")]
			[Address(RVA = "0x7FAA80", Offset = "0x7F9E80", VA = "0x107FAA80", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x04000B82 RID: 2946
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000B82")]
			public int <>1__state;

			// Token: 0x04000B83 RID: 2947
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000B83")]
			public AsyncTaskMethodBuilder<int> <>t__builder;

			// Token: 0x04000B84 RID: 2948
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000B84")]
			public Task semaphoreLockTask;

			// Token: 0x04000B85 RID: 2949
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000B85")]
			public BufferedStream <>4__this;

			// Token: 0x04000B86 RID: 2950
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000B86")]
			public byte[] array;

			// Token: 0x04000B87 RID: 2951
			[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000B87")]
			public int offset;

			// Token: 0x04000B88 RID: 2952
			[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000B88")]
			public int count;

			// Token: 0x04000B89 RID: 2953
			[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4000B89")]
			public int bytesAlreadySatisfied;

			// Token: 0x04000B8A RID: 2954
			[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000B8A")]
			public CancellationToken cancellationToken;

			// Token: 0x04000B8B RID: 2955
			[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x4000B8B")]
			public bool useApmPattern;

			// Token: 0x04000B8C RID: 2956
			[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
			[Token(Token = "0x4000B8C")]
			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter <>u__1;

			// Token: 0x04000B8D RID: 2957
			[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
			[Token(Token = "0x4000B8D")]
			private int <>7__wrap1;

			// Token: 0x04000B8E RID: 2958
			[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
			[Token(Token = "0x4000B8E")]
			private Stream <>7__wrap2;

			// Token: 0x04000B8F RID: 2959
			[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
			[Token(Token = "0x4000B8F")]
			private object <>u__2;

			// Token: 0x04000B90 RID: 2960
			[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
			[Token(Token = "0x4000B90")]
			private ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter <>u__3;
		}

		// Token: 0x02000272 RID: 626
		[Token(Token = "0x2000272")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <WriteToUnderlyingStreamAsync>d__60 : IAsyncStateMachine
		{
			// Token: 0x06001615 RID: 5653 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001615")]
			[Address(RVA = "0x7FAF60", Offset = "0x7FA360", VA = "0x107FAF60", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x06001616 RID: 5654 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001616")]
			[Address(RVA = "0x5DCC70", Offset = "0x5DC070", VA = "0x105DCC70", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x04000B91 RID: 2961
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000B91")]
			public int <>1__state;

			// Token: 0x04000B92 RID: 2962
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000B92")]
			public AsyncTaskMethodBuilder <>t__builder;

			// Token: 0x04000B93 RID: 2963
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000B93")]
			public Task semaphoreLockTask;

			// Token: 0x04000B94 RID: 2964
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000B94")]
			public BufferedStream <>4__this;

			// Token: 0x04000B95 RID: 2965
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000B95")]
			public int count;

			// Token: 0x04000B96 RID: 2966
			[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000B96")]
			public byte[] array;

			// Token: 0x04000B97 RID: 2967
			[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000B97")]
			public int offset;

			// Token: 0x04000B98 RID: 2968
			[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4000B98")]
			public bool useApmPattern;

			// Token: 0x04000B99 RID: 2969
			[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000B99")]
			public CancellationToken cancellationToken;

			// Token: 0x04000B9A RID: 2970
			[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x4000B9A")]
			private int <totalUserBytes>5__1;

			// Token: 0x04000B9B RID: 2971
			[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
			[Token(Token = "0x4000B9B")]
			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter <>u__1;

			// Token: 0x04000B9C RID: 2972
			[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
			[Token(Token = "0x4000B9C")]
			private Stream <>7__wrap1;

			// Token: 0x04000B9D RID: 2973
			[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
			[Token(Token = "0x4000B9D")]
			private object <>u__2;
		}
	}
}
