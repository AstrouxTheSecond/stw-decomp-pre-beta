using System;
using System.Threading;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.IO.Compression
{
	/// <summary>Provides methods and properties used to compress and decompress streams.</summary>
	// Token: 0x0200015A RID: 346
	[Token(Token = "0x200015A")]
	public class GZipStream : Stream
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.Compression.GZipStream" /> class by using the specified stream and compression mode.</summary>
		/// <param name="stream">The stream the compressed or decompressed data is written to.</param>
		/// <param name="mode">One of the enumeration values that indicates whether to compress or decompress the stream.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="stream" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="mode" /> is not a valid <see cref="T:System.IO.Compression.CompressionMode" /> enumeration value.  
		/// -or-  
		/// <see cref="T:System.IO.Compression.CompressionMode" /> is <see cref="F:System.IO.Compression.CompressionMode.Compress" /> and <see cref="P:System.IO.Stream.CanWrite" /> is <see langword="false" />.  
		/// -or-  
		/// <see cref="T:System.IO.Compression.CompressionMode" /> is <see cref="F:System.IO.Compression.CompressionMode.Decompress" /> and <see cref="P:System.IO.Stream.CanRead" /> is <see langword="false" />.</exception>
		// Token: 0x06000765 RID: 1893 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000765")]
		[Address(RVA = "0x849CA0", Offset = "0x8490A0", VA = "0x10849CA0")]
		public GZipStream(Stream stream, CompressionMode mode)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.Compression.GZipStream" /> class by using the specified stream and compression mode, and optionally leaves the stream open.</summary>
		/// <param name="stream">The stream the compressed or decompressed data is written to.</param>
		/// <param name="mode">One of the enumeration values that indicates whether to compress or decompress the stream.</param>
		/// <param name="leaveOpen">
		///   <see langword="true" /> to leave the stream open after disposing the <see cref="T:System.IO.Compression.GZipStream" /> object; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="stream" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="mode" /> is not a valid <see cref="T:System.IO.Compression.CompressionMode" /> value.  
		/// -or-  
		/// <see cref="T:System.IO.Compression.CompressionMode" /> is <see cref="F:System.IO.Compression.CompressionMode.Compress" /> and <see cref="P:System.IO.Stream.CanWrite" /> is <see langword="false" />.  
		/// -or-  
		/// <see cref="T:System.IO.Compression.CompressionMode" /> is <see cref="F:System.IO.Compression.CompressionMode.Decompress" /> and <see cref="P:System.IO.Stream.CanRead" /> is <see langword="false" />.</exception>
		// Token: 0x06000766 RID: 1894 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000766")]
		[Address(RVA = "0x849D20", Offset = "0x849120", VA = "0x10849D20")]
		public GZipStream(Stream stream, CompressionMode mode, bool leaveOpen)
		{
		}

		/// <summary>Gets a value indicating whether the stream supports reading while decompressing a file.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.IO.Compression.CompressionMode" /> value is <see langword="Decompress," /> and the underlying stream supports reading and is not closed; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x00004A58 File Offset: 0x00002C58
		[Token(Token = "0x17000132")]
		public override bool CanRead
		{
			[Token(Token = "0x6000767")]
			[Address(RVA = "0x849DA0", Offset = "0x8491A0", VA = "0x10849DA0", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the stream supports writing.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.IO.Compression.CompressionMode" /> value is <see langword="Compress" />, and the underlying stream supports writing and is not closed; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x00004A70 File Offset: 0x00002C70
		[Token(Token = "0x17000133")]
		public override bool CanWrite
		{
			[Token(Token = "0x6000768")]
			[Address(RVA = "0x849E00", Offset = "0x849200", VA = "0x10849E00", Slot = "9")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the stream supports seeking.</summary>
		/// <returns>
		///   <see langword="false" /> in all cases.</returns>
		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x00004A88 File Offset: 0x00002C88
		[Token(Token = "0x17000134")]
		public override bool CanSeek
		{
			[Token(Token = "0x6000769")]
			[Address(RVA = "0x849DD0", Offset = "0x8491D0", VA = "0x10849DD0", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>This property is not supported and always throws a <see cref="T:System.NotSupportedException" />.</summary>
		/// <returns>A long value.</returns>
		/// <exception cref="T:System.NotSupportedException">This property is not supported on this stream.</exception>
		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x00004AA0 File Offset: 0x00002CA0
		[Token(Token = "0x17000135")]
		public override long Length
		{
			[Token(Token = "0x600076A")]
			[Address(RVA = "0x849E30", Offset = "0x849230", VA = "0x10849E30", Slot = "10")]
			get
			{
				return 0L;
			}
		}

		/// <summary>This property is not supported and always throws a <see cref="T:System.NotSupportedException" />.</summary>
		/// <returns>A long value.</returns>
		/// <exception cref="T:System.NotSupportedException">This property is not supported on this stream.</exception>
		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600076B RID: 1899 RVA: 0x00004AB8 File Offset: 0x00002CB8
		// (set) Token: 0x0600076C RID: 1900 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000136")]
		public override long Position
		{
			[Token(Token = "0x600076B")]
			[Address(RVA = "0x849E80", Offset = "0x849280", VA = "0x10849E80", Slot = "11")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x600076C")]
			[Address(RVA = "0x849ED0", Offset = "0x8492D0", VA = "0x10849ED0", Slot = "12")]
			set
			{
			}
		}

		/// <summary>The current implementation of this method has no functionality.</summary>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x0600076D RID: 1901 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600076D")]
		[Address(RVA = "0x849A50", Offset = "0x848E50", VA = "0x10849A50", Slot = "17")]
		public override void Flush()
		{
		}

		/// <summary>This property is not supported and always throws a <see cref="T:System.NotSupportedException" />.</summary>
		/// <param name="offset">The location in the stream.</param>
		/// <param name="origin">One of the <see cref="T:System.IO.SeekOrigin" /> values.</param>
		/// <returns>A long value.</returns>
		/// <exception cref="T:System.NotSupportedException">This property is not supported on this stream.</exception>
		// Token: 0x0600076E RID: 1902 RVA: 0x00004AD0 File Offset: 0x00002CD0
		[Token(Token = "0x600076E")]
		[Address(RVA = "0x849B30", Offset = "0x848F30", VA = "0x10849B30", Slot = "25")]
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		/// <summary>This property is not supported and always throws a <see cref="T:System.NotSupportedException" />.</summary>
		/// <param name="value">The length of the stream.</param>
		/// <exception cref="T:System.NotSupportedException">This property is not supported on this stream.</exception>
		// Token: 0x0600076F RID: 1903 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600076F")]
		[Address(RVA = "0x849B80", Offset = "0x848F80", VA = "0x10849B80", Slot = "26")]
		public override void SetLength(long value)
		{
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00004AE8 File Offset: 0x00002CE8
		[Token(Token = "0x6000770")]
		[Address(RVA = "0x849AC0", Offset = "0x848EC0", VA = "0x10849AC0", Slot = "28")]
		public override int ReadByte()
		{
			return 0;
		}

		/// <summary>Begins an asynchronous read operation. (Consider using the <see cref="M:System.IO.Stream.ReadAsync(System.Byte[],System.Int32,System.Int32)" /> method instead.)</summary>
		/// <param name="array">The byte array to read the data into.</param>
		/// <param name="offset">The byte offset in <paramref name="array" /> at which to begin reading data from the stream.</param>
		/// <param name="count">The maximum number of bytes to read.</param>
		/// <param name="asyncCallback">An optional asynchronous callback, to be called when the read operation is complete.</param>
		/// <param name="asyncState">A user-provided object that distinguishes this particular asynchronous read request from other requests.</param>
		/// <returns>An object that represents the asynchronous read operation, which could still be pending.</returns>
		/// <exception cref="T:System.IO.IOException">The method tried to  read asynchronously past the end of the stream, or a disk error occurred.</exception>
		/// <exception cref="T:System.ArgumentException">One or more of the arguments is invalid.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		/// <exception cref="T:System.NotSupportedException">The current <see cref="T:System.IO.Compression.GZipStream" /> implementation does not support the read operation.</exception>
		/// <exception cref="T:System.InvalidOperationException">A read operation cannot be performed because the stream is closed.</exception>
		// Token: 0x06000771 RID: 1905 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000771")]
		[Address(RVA = "0x8497F0", Offset = "0x848BF0", VA = "0x108497F0", Slot = "19")]
		public override IAsyncResult BeginRead(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState)
		{
			return null;
		}

		/// <summary>Waits for the pending asynchronous read to complete. (Consider using the <see cref="M:System.IO.Stream.ReadAsync(System.Byte[],System.Int32,System.Int32)" /> method instead.)</summary>
		/// <param name="asyncResult">The reference to the pending asynchronous request to finish.</param>
		/// <returns>The number of bytes read from the stream, between 0 (zero) and the number of bytes you requested. <see cref="T:System.IO.Compression.GZipStream" /> returns 0 only at the end of the stream; otherwise, it blocks until at least one byte is available.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="asyncResult" /> did not originate from a <see cref="M:System.IO.Compression.GZipStream.BeginRead(System.Byte[],System.Int32,System.Int32,System.AsyncCallback,System.Object)" /> method on the current stream.</exception>
		/// <exception cref="T:System.InvalidOperationException">The end operation cannot be performed because the stream is closed.</exception>
		// Token: 0x06000772 RID: 1906 RVA: 0x00004B00 File Offset: 0x00002D00
		[Token(Token = "0x6000772")]
		[Address(RVA = "0x8499E0", Offset = "0x848DE0", VA = "0x108499E0", Slot = "20")]
		public override int EndRead(IAsyncResult asyncResult)
		{
			return 0;
		}

		/// <summary>Reads a number of decompressed bytes into the specified byte array.</summary>
		/// <param name="array">The array used to store decompressed bytes.</param>
		/// <param name="offset">The byte offset in <paramref name="array" /> at which the read bytes will be placed.</param>
		/// <param name="count">The maximum number of decompressed bytes to read.</param>
		/// <returns>The number of bytes that were decompressed into the byte array. If the end of the stream has been reached, zero or the number of bytes read is returned.</returns>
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
		// Token: 0x06000773 RID: 1907 RVA: 0x00004B18 File Offset: 0x00002D18
		[Token(Token = "0x6000773")]
		[Address(RVA = "0x849AF0", Offset = "0x848EF0", VA = "0x10849AF0", Slot = "27")]
		public override int Read(byte[] array, int offset, int count)
		{
			return 0;
		}

		/// <summary>Begins an asynchronous write operation. (Consider using the <see cref="M:System.IO.Stream.WriteAsync(System.Byte[],System.Int32,System.Int32)" /> method instead.)</summary>
		/// <param name="array">The buffer containing data to write to the current stream.</param>
		/// <param name="offset">The byte offset in <paramref name="array" /> at which to begin writing.</param>
		/// <param name="count">The maximum number of bytes to write.</param>
		/// <param name="asyncCallback">An optional asynchronous callback to be called when the write operation is complete.</param>
		/// <param name="asyncState">A user-provided object that distinguishes this particular asynchronous write request from other requests.</param>
		/// <returns>An  object that represents the asynchronous write operation, which could still be pending.</returns>
		/// <exception cref="T:System.InvalidOperationException">The underlying stream is <see langword="null" />.  
		///  -or-  
		///  The underlying stream is closed.</exception>
		// Token: 0x06000774 RID: 1908 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000774")]
		[Address(RVA = "0x849870", Offset = "0x848C70", VA = "0x10849870", Slot = "22")]
		public override IAsyncResult BeginWrite(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState)
		{
			return null;
		}

		/// <summary>Handles the end of an asynchronous write operation. (Consider using the <see cref="M:System.IO.Stream.WriteAsync(System.Byte[],System.Int32,System.Int32)" /> method instead.)</summary>
		/// <param name="asyncResult">The object that represents the asynchronous call.</param>
		/// <exception cref="T:System.InvalidOperationException">The underlying stream is <see langword="null" />.  
		///  -or-  
		///  The underlying stream is closed.</exception>
		// Token: 0x06000775 RID: 1909 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000775")]
		[Address(RVA = "0x5D83A0", Offset = "0x5D77A0", VA = "0x105D83A0", Slot = "23")]
		public override void EndWrite(IAsyncResult asyncResult)
		{
		}

		/// <summary>Writes compressed bytes to the underlying stream from the specified byte array.</summary>
		/// <param name="array">The buffer that contains the data to compress.</param>
		/// <param name="offset">The byte offset in <paramref name="array" /> from which the bytes will be read.</param>
		/// <param name="count">The maximum number of bytes to write.</param>
		/// <exception cref="T:System.ObjectDisposedException">The write operation cannot be performed because the stream is closed.</exception>
		// Token: 0x06000776 RID: 1910 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000776")]
		[Address(RVA = "0x849C60", Offset = "0x849060", VA = "0x10849C60", Slot = "29")]
		public override void Write(byte[] array, int offset, int count)
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.IO.Compression.GZipStream" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06000777 RID: 1911 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000777")]
		[Address(RVA = "0x849910", Offset = "0x848D10", VA = "0x10849910", Slot = "16")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000778")]
		[Address(RVA = "0x849A80", Offset = "0x848E80", VA = "0x10849A80", Slot = "21")]
		public override Task<int> ReadAsync(byte[] array, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000779")]
		[Address(RVA = "0x849C20", Offset = "0x849020", VA = "0x10849C20", Slot = "24")]
		public override Task WriteAsync(byte[] array, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600077A")]
		[Address(RVA = "0x849A20", Offset = "0x848E20", VA = "0x10849A20", Slot = "18")]
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600077B")]
		[Address(RVA = "0x8498F0", Offset = "0x848CF0", VA = "0x108498F0")]
		private void CheckDeflateStream()
		{
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600077C")]
		[Address(RVA = "0x849BD0", Offset = "0x848FD0", VA = "0x10849BD0")]
		private static void ThrowStreamClosedException()
		{
		}

		// Token: 0x040004C9 RID: 1225
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40004C9")]
		private DeflateStream _deflateStream;
	}
}
