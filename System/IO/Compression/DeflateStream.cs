using System;
using Cpp2IlInjected;

namespace System.IO.Compression
{
	/// <summary>Provides methods and properties for compressing and decompressing streams by using the Deflate algorithm.</summary>
	// Token: 0x0200015B RID: 347
	[Token(Token = "0x200015B")]
	public class DeflateStream : Stream
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.Compression.DeflateStream" /> class by using the specified stream and compression mode.</summary>
		/// <param name="stream">The stream to compress or decompress.</param>
		/// <param name="mode">One of the enumeration values that indicates whether to compress or decompress the stream.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="stream" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="mode" /> is not a valid <see cref="T:System.IO.Compression.CompressionMode" /> value.  
		/// -or-  
		/// <see cref="T:System.IO.Compression.CompressionMode" /> is <see cref="F:System.IO.Compression.CompressionMode.Compress" /> and <see cref="P:System.IO.Stream.CanWrite" /> is <see langword="false" />.  
		/// -or-  
		/// <see cref="T:System.IO.Compression.CompressionMode" /> is <see cref="F:System.IO.Compression.CompressionMode.Decompress" /> and <see cref="P:System.IO.Stream.CanRead" /> is <see langword="false" />.</exception>
		// Token: 0x0600077D RID: 1917 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600077D")]
		[Address(RVA = "0x848560", Offset = "0x847960", VA = "0x10848560")]
		public DeflateStream(Stream stream, CompressionMode mode)
		{
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600077E")]
		[Address(RVA = "0x848540", Offset = "0x847940", VA = "0x10848540")]
		internal DeflateStream(Stream stream, CompressionMode mode, bool leaveOpen, int windowsBits)
		{
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600077F")]
		[Address(RVA = "0x848580", Offset = "0x847980", VA = "0x10848580")]
		internal DeflateStream(Stream compressedStream, CompressionMode mode, bool leaveOpen, bool gzip)
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.IO.Compression.DeflateStream" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06000780 RID: 1920 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000780")]
		[Address(RVA = "0x847B70", Offset = "0x846F70", VA = "0x10847B70", Slot = "16")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x00004B30 File Offset: 0x00002D30
		[Token(Token = "0x6000781")]
		[Address(RVA = "0x847EE0", Offset = "0x8472E0", VA = "0x10847EE0")]
		private int ReadInternal(byte[] array, int offset, int count)
		{
			return 0;
		}

		/// <summary>Reads a number of decompressed bytes into the specified byte array.</summary>
		/// <param name="array">The array to store decompressed bytes.</param>
		/// <param name="offset">The byte offset in <paramref name="array" /> at which the read bytes will be placed.</param>
		/// <param name="count">The maximum number of decompressed bytes to read.</param>
		/// <returns>The number of bytes that were read into the byte array.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.IO.Compression.CompressionMode" /> value was <see langword="Compress" /> when the object was created.  
		/// -or-
		///  The underlying stream does not support reading.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="array" /> length minus the index starting point is less than <paramref name="count" />.</exception>
		/// <exception cref="T:System.IO.InvalidDataException">The data is in an invalid format.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x06000782 RID: 1922 RVA: 0x00004B48 File Offset: 0x00002D48
		[Token(Token = "0x6000782")]
		[Address(RVA = "0x847FB0", Offset = "0x8473B0", VA = "0x10847FB0", Slot = "27")]
		public override int Read(byte[] array, int offset, int count)
		{
			return 0;
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000783")]
		[Address(RVA = "0x848260", Offset = "0x847660", VA = "0x10848260")]
		private void WriteInternal(byte[] array, int offset, int count)
		{
		}

		/// <summary>Writes compressed bytes to the underlying stream from the specified byte array.</summary>
		/// <param name="array">The buffer that contains the data to compress.</param>
		/// <param name="offset">The byte offset in <paramref name="array" /> from which the bytes will be read.</param>
		/// <param name="count">The maximum number of bytes to write.</param>
		// Token: 0x06000784 RID: 1924 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000784")]
		[Address(RVA = "0x848320", Offset = "0x847720", VA = "0x10848320", Slot = "29")]
		public override void Write(byte[] array, int offset, int count)
		{
		}

		/// <summary>The current implementation of this method has no functionality.</summary>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x06000785 RID: 1925 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000785")]
		[Address(RVA = "0x847DC0", Offset = "0x8471C0", VA = "0x10847DC0", Slot = "17")]
		public override void Flush()
		{
		}

		/// <summary>Begins an asynchronous read operation. (Consider using the <see cref="M:System.IO.Stream.ReadAsync(System.Byte[],System.Int32,System.Int32)" /> method instead.)</summary>
		/// <param name="array">The byte array to read the data into.</param>
		/// <param name="offset">The byte offset in <paramref name="array" /> at which to begin reading data from the stream.</param>
		/// <param name="count">The maximum number of bytes to read.</param>
		/// <param name="asyncCallback">An optional asynchronous callback, to be called when the read operation is complete.</param>
		/// <param name="asyncState">A user-provided object that distinguishes this particular asynchronous read request from other requests.</param>
		/// <returns>An  object that represents the asynchronous read operation, which could still be pending.</returns>
		/// <exception cref="T:System.IO.IOException">The method tried to read asynchronously past the end of the stream, or a disk error occurred.</exception>
		/// <exception cref="T:System.ArgumentException">One or more of the arguments is invalid.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		/// <exception cref="T:System.NotSupportedException">The current <see cref="T:System.IO.Compression.DeflateStream" /> implementation does not support the read operation.</exception>
		/// <exception cref="T:System.InvalidOperationException">This call cannot be completed.</exception>
		// Token: 0x06000786 RID: 1926 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000786")]
		[Address(RVA = "0x847750", Offset = "0x846B50", VA = "0x10847750", Slot = "19")]
		public override IAsyncResult BeginRead(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState)
		{
			return null;
		}

		/// <summary>Begins an asynchronous write operation. (Consider using the <see cref="M:System.IO.Stream.WriteAsync(System.Byte[],System.Int32,System.Int32)" /> method instead.)</summary>
		/// <param name="array">The buffer to write data from.</param>
		/// <param name="offset">The byte offset in <paramref name="buffer" /> to begin writing from.</param>
		/// <param name="count">The maximum number of bytes to write.</param>
		/// <param name="asyncCallback">An optional asynchronous callback, to be called when the write operation is complete.</param>
		/// <param name="asyncState">A user-provided object that distinguishes this particular asynchronous write request from other requests.</param>
		/// <returns>An object that represents the asynchronous write operation, which could still be pending.</returns>
		/// <exception cref="T:System.IO.IOException">The method tried to write asynchronously past the end of the stream, or a disk error occurred.</exception>
		/// <exception cref="T:System.ArgumentException">One or more of the arguments is invalid.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		/// <exception cref="T:System.NotSupportedException">The current <see cref="T:System.IO.Compression.DeflateStream" /> implementation does not support the write operation.</exception>
		/// <exception cref="T:System.InvalidOperationException">The write operation cannot be performed because the stream is closed.</exception>
		// Token: 0x06000787 RID: 1927 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000787")]
		[Address(RVA = "0x847960", Offset = "0x846D60", VA = "0x10847960", Slot = "22")]
		public override IAsyncResult BeginWrite(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState)
		{
			return null;
		}

		/// <summary>Waits for the pending asynchronous read to complete. (Consider using the <see cref="M:System.IO.Stream.ReadAsync(System.Byte[],System.Int32,System.Int32)" /> method instead.)</summary>
		/// <param name="asyncResult">The reference to the pending asynchronous request to finish.</param>
		/// <returns>The number of bytes read from the stream, between 0 (zero) and the number of bytes you requested. <see cref="T:System.IO.Compression.DeflateStream" /> returns 0 only at the end of the stream; otherwise, it blocks until at least one byte is available.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="asyncResult" /> did not originate from a <see cref="M:System.IO.Compression.DeflateStream.BeginRead(System.Byte[],System.Int32,System.Int32,System.AsyncCallback,System.Object)" /> method on the current stream.</exception>
		/// <exception cref="T:System.SystemException">An exception was thrown during a call to <see cref="M:System.Threading.WaitHandle.WaitOne" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The end call is invalid because asynchronous read operations for this stream are not yet complete.
		/// -or-
		/// The stream is <see langword="null" />.</exception>
		// Token: 0x06000788 RID: 1928 RVA: 0x00004B60 File Offset: 0x00002D60
		[Token(Token = "0x6000788")]
		[Address(RVA = "0x847BE0", Offset = "0x846FE0", VA = "0x10847BE0", Slot = "20")]
		public override int EndRead(IAsyncResult asyncResult)
		{
			return 0;
		}

		/// <summary>Ends an asynchronous write operation. (Consider using the <see cref="M:System.IO.Stream.WriteAsync(System.Byte[],System.Int32,System.Int32)" /> method instead.)</summary>
		/// <param name="asyncResult">A reference to the outstanding asynchronous I/O request.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="asyncResult" /> did not originate from a <see cref="M:System.IO.Compression.DeflateStream.BeginWrite(System.Byte[],System.Int32,System.Int32,System.AsyncCallback,System.Object)" /> method on the current stream.</exception>
		/// <exception cref="T:System.Exception">An exception was thrown during a call to <see cref="M:System.Threading.WaitHandle.WaitOne" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The stream is <see langword="null" />.
		/// -or-
		/// The end write call is invalid.</exception>
		// Token: 0x06000789 RID: 1929 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000789")]
		[Address(RVA = "0x847CE0", Offset = "0x8470E0", VA = "0x10847CE0", Slot = "23")]
		public override void EndWrite(IAsyncResult asyncResult)
		{
		}

		/// <summary>This operation is not supported and always throws a <see cref="T:System.NotSupportedException" />.</summary>
		/// <param name="offset">The location in the stream.</param>
		/// <param name="origin">One of the <see cref="T:System.IO.SeekOrigin" /> values.</param>
		/// <returns>A long value.</returns>
		/// <exception cref="T:System.NotSupportedException">This property is not supported on this stream.</exception>
		// Token: 0x0600078A RID: 1930 RVA: 0x00004B78 File Offset: 0x00002D78
		[Token(Token = "0x600078A")]
		[Address(RVA = "0x8481C0", Offset = "0x8475C0", VA = "0x108481C0", Slot = "25")]
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		/// <summary>This operation is not supported and always throws a <see cref="T:System.NotSupportedException" />.</summary>
		/// <param name="value">The length of the stream.</param>
		/// <exception cref="T:System.NotSupportedException">This property is not supported on this stream.</exception>
		// Token: 0x0600078B RID: 1931 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600078B")]
		[Address(RVA = "0x848210", Offset = "0x847610", VA = "0x10848210", Slot = "26")]
		public override void SetLength(long value)
		{
		}

		/// <summary>Gets a value indicating whether the stream supports reading while decompressing a file.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.IO.Compression.CompressionMode" /> value is <see langword="Decompress" />, and the underlying stream is opened and supports reading; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x00004B90 File Offset: 0x00002D90
		[Token(Token = "0x17000137")]
		public override bool CanRead
		{
			[Token(Token = "0x600078C")]
			[Address(RVA = "0x8487D0", Offset = "0x847BD0", VA = "0x108487D0", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the stream supports seeking.</summary>
		/// <returns>
		///   <see langword="false" /> in all cases.</returns>
		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x00004BA8 File Offset: 0x00002DA8
		[Token(Token = "0x17000138")]
		public override bool CanSeek
		{
			[Token(Token = "0x600078D")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the stream supports writing.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.IO.Compression.CompressionMode" /> value is <see langword="Compress" />, and the underlying stream supports writing and is not closed; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x00004BC0 File Offset: 0x00002DC0
		[Token(Token = "0x17000139")]
		public override bool CanWrite
		{
			[Token(Token = "0x600078E")]
			[Address(RVA = "0x848810", Offset = "0x847C10", VA = "0x10848810", Slot = "9")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>This property is not supported and always throws a <see cref="T:System.NotSupportedException" />.</summary>
		/// <returns>A long value.</returns>
		/// <exception cref="T:System.NotSupportedException">This property is not supported on this stream.</exception>
		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x00004BD8 File Offset: 0x00002DD8
		[Token(Token = "0x1700013A")]
		public override long Length
		{
			[Token(Token = "0x600078F")]
			[Address(RVA = "0x848850", Offset = "0x847C50", VA = "0x10848850", Slot = "10")]
			get
			{
				return 0L;
			}
		}

		/// <summary>This property is not supported and always throws a <see cref="T:System.NotSupportedException" />.</summary>
		/// <returns>A long value.</returns>
		/// <exception cref="T:System.NotSupportedException">This property is not supported on this stream.</exception>
		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x00004BF0 File Offset: 0x00002DF0
		// (set) Token: 0x06000791 RID: 1937 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700013B")]
		public override long Position
		{
			[Token(Token = "0x6000790")]
			[Address(RVA = "0x8488A0", Offset = "0x847CA0", VA = "0x108488A0", Slot = "11")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x6000791")]
			[Address(RVA = "0x8488F0", Offset = "0x847CF0", VA = "0x108488F0", Slot = "12")]
			set
			{
			}
		}

		// Token: 0x040004CA RID: 1226
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40004CA")]
		private Stream base_stream;

		// Token: 0x040004CB RID: 1227
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40004CB")]
		private CompressionMode mode;

		// Token: 0x040004CC RID: 1228
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40004CC")]
		private bool leaveOpen;

		// Token: 0x040004CD RID: 1229
		[FieldOffset(Offset = "0x1D")]
		[Token(Token = "0x40004CD")]
		private bool disposed;

		// Token: 0x040004CE RID: 1230
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40004CE")]
		private DeflateStreamNative native;

		// Token: 0x0200015C RID: 348
		// (Invoke) Token: 0x06000793 RID: 1939
		[Token(Token = "0x200015C")]
		private delegate int ReadMethod(byte[] array, int offset, int count);

		// Token: 0x0200015D RID: 349
		// (Invoke) Token: 0x06000797 RID: 1943
		[Token(Token = "0x200015D")]
		private delegate void WriteMethod(byte[] array, int offset, int count);
	}
}
