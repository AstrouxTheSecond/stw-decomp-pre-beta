using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>Provides access to unmanaged blocks of memory from managed code.</summary>
	// Token: 0x0200029A RID: 666
	[Token(Token = "0x200029A")]
	public class UnmanagedMemoryStream : Stream
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.UnmanagedMemoryStream" /> class.</summary>
		/// <exception cref="T:System.Security.SecurityException">The user does not have the required permission.</exception>
		// Token: 0x06001797 RID: 6039 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001797")]
		[Address(RVA = "0x840C40", Offset = "0x840040", VA = "0x10840C40")]
		protected UnmanagedMemoryStream()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.UnmanagedMemoryStream" /> class using the specified location and memory length.</summary>
		/// <param name="pointer">A pointer to an unmanaged memory location.</param>
		/// <param name="length">The length of the memory to use.</param>
		/// <exception cref="T:System.Security.SecurityException">The user does not have the required permission.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="pointer" /> value is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="length" /> value is less than zero.  
		/// -or-
		///  The <paramref name="length" /> is large enough to cause an overflow.</exception>
		// Token: 0x06001798 RID: 6040 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001798")]
		[Address(RVA = "0x840D10", Offset = "0x840110", VA = "0x10840D10")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public unsafe UnmanagedMemoryStream(byte* pointer, long length)
		{
		}

		// Token: 0x06001799 RID: 6041 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001799")]
		[Address(RVA = "0x840CA0", Offset = "0x8400A0", VA = "0x10840CA0")]
		internal unsafe UnmanagedMemoryStream(byte* pointer, long length, long capacity, FileAccess access, bool skipSecurityCheck)
		{
		}

		// Token: 0x0600179A RID: 6042 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600179A")]
		[Address(RVA = "0x83F670", Offset = "0x83EA70", VA = "0x1083F670")]
		internal unsafe void Initialize(byte* pointer, long length, long capacity, FileAccess access, bool skipSecurityCheck)
		{
		}

		/// <summary>Gets a value indicating whether a stream supports reading.</summary>
		/// <returns>
		///   <see langword="false" /> if the object was created by a constructor with an <paramref name="access" /> parameter that did not include reading the stream and if the stream is closed; otherwise, <see langword="true" />.</returns>
		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x0600179B RID: 6043 RVA: 0x0000FE70 File Offset: 0x0000E070
		[Token(Token = "0x170002C8")]
		public override bool CanRead
		{
			[Token(Token = "0x600179B")]
			[Address(RVA = "0x840D80", Offset = "0x840180", VA = "0x10840D80", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether a stream supports seeking.</summary>
		/// <returns>
		///   <see langword="false" /> if the stream is closed; otherwise, <see langword="true" />.</returns>
		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x0600179C RID: 6044 RVA: 0x0000FE88 File Offset: 0x0000E088
		[Token(Token = "0x170002C9")]
		public override bool CanSeek
		{
			[Token(Token = "0x600179C")]
			[Address(RVA = "0x34AE80", Offset = "0x34A280", VA = "0x1034AE80", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether a stream supports writing.</summary>
		/// <returns>
		///   <see langword="false" /> if the object was created by a constructor with an <paramref name="access" /> parameter value that supports writing or was created by a constructor that had no parameters, or if the stream is closed; otherwise, <see langword="true" />.</returns>
		// Token: 0x170002CA RID: 714
		// (get) Token: 0x0600179D RID: 6045 RVA: 0x0000FEA0 File Offset: 0x0000E0A0
		[Token(Token = "0x170002CA")]
		public override bool CanWrite
		{
			[Token(Token = "0x600179D")]
			[Address(RVA = "0x840DA0", Offset = "0x8401A0", VA = "0x10840DA0", Slot = "9")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.IO.UnmanagedMemoryStream" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x0600179E RID: 6046 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600179E")]
		[Address(RVA = "0x83F4B0", Offset = "0x83E8B0", VA = "0x1083F4B0", Slot = "16")]
		protected override void Dispose(bool disposing)
		{
		}

		/// <summary>Overrides the <see cref="M:System.IO.Stream.Flush" /> method so that no action is performed.</summary>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x0600179F RID: 6047 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600179F")]
		[Address(RVA = "0x83F650", Offset = "0x83EA50", VA = "0x1083F650", Slot = "17")]
		public override void Flush()
		{
		}

		/// <summary>Overrides the <see cref="M:System.IO.Stream.FlushAsync(System.Threading.CancellationToken)" /> method so that the operation is cancelled if specified, but no other action is performed.  
		///  Available starting in .NET Framework 4.6</summary>
		/// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="P:System.Threading.CancellationToken.None" />.</param>
		/// <returns>A task that represents the asynchronous flush operation.</returns>
		// Token: 0x060017A0 RID: 6048 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60017A0")]
		[Address(RVA = "0x83F4E0", Offset = "0x83E8E0", VA = "0x1083F4E0", Slot = "18")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		/// <summary>Gets the length of the data in a stream.</summary>
		/// <returns>The length of the data in the stream.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060017A1 RID: 6049 RVA: 0x0000FEB8 File Offset: 0x0000E0B8
		[Token(Token = "0x170002CB")]
		public override long Length
		{
			[Token(Token = "0x60017A1")]
			[Address(RVA = "0x840DC0", Offset = "0x8401C0", VA = "0x10840DC0", Slot = "10")]
			get
			{
				return 0L;
			}
		}

		/// <summary>Gets or sets the current position in a stream.</summary>
		/// <returns>The current position in the stream.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The position is set to a value that is less than zero, or the position is larger than <see cref="F:System.Int32.MaxValue" /> or results in overflow when added to the current pointer.</exception>
		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060017A2 RID: 6050 RVA: 0x0000FED0 File Offset: 0x0000E0D0
		// (set) Token: 0x060017A3 RID: 6051 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002CC")]
		public override long Position
		{
			[Token(Token = "0x60017A2")]
			[Address(RVA = "0x840EC0", Offset = "0x8402C0", VA = "0x10840EC0", Slot = "11")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x60017A3")]
			[Address(RVA = "0x840F00", Offset = "0x840300", VA = "0x10840F00", Slot = "12")]
			set
			{
			}
		}

		/// <summary>Gets or sets a byte pointer to a stream based on the current position in the stream.</summary>
		/// <returns>A byte pointer.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">The current position is larger than the capacity of the stream.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The position is being set is not a valid position in the current stream.</exception>
		/// <exception cref="T:System.IO.IOException">The pointer is being set to a lower value than the starting position of the stream.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream was initialized for use with a <see cref="T:System.Runtime.InteropServices.SafeBuffer" />. The <see cref="P:System.IO.UnmanagedMemoryStream.PositionPointer" /> property is valid only for streams that are initialized with a <see cref="T:System.Byte" /> pointer.</exception>
		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060017A4 RID: 6052 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002CD")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public unsafe byte* PositionPointer
		{
			[Token(Token = "0x60017A4")]
			[Address(RVA = "0x840DF0", Offset = "0x8401F0", VA = "0x10840DF0")]
			get
			{
				return null;
			}
		}

		/// <summary>Reads the specified number of bytes into the specified array.</summary>
		/// <param name="buffer">When this method returns, contains the specified byte array with the values between <paramref name="offset" /> and (<paramref name="offset" /> + <paramref name="count" /> - 1) replaced by the bytes read from the current source. This parameter is passed uninitialized.</param>
		/// <param name="offset">The zero-based byte offset in <paramref name="buffer" /> at which to begin storing the data read from the current stream.</param>
		/// <param name="count">The maximum number of bytes to read from the current stream.</param>
		/// <returns>The total number of bytes read into the buffer. This can be less than the number of bytes requested if that many bytes are not currently available, or zero (0) if the end of the stream has been reached.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.NotSupportedException">The underlying memory does not support reading.  
		/// -or-
		///  The <see cref="P:System.IO.UnmanagedMemoryStream.CanRead" /> property is set to <see langword="false" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="buffer" /> parameter is set to <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="offset" /> parameter is less than zero.  
		/// -or-
		///  The <paramref name="count" /> parameter is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">The length of the buffer array minus the <paramref name="offset" /> parameter is less than the <paramref name="count" /> parameter.</exception>
		// Token: 0x060017A5 RID: 6053 RVA: 0x0000FEE8 File Offset: 0x0000E0E8
		[Token(Token = "0x60017A5")]
		[Address(RVA = "0x83FCC0", Offset = "0x83F0C0", VA = "0x1083FCC0", Slot = "27")]
		public override int Read([In] [Out] byte[] buffer, int offset, int count)
		{
			return 0;
		}

		/// <summary>Asynchronously reads the specified number of bytes into the specified array.  
		///  Available starting in .NET Framework 4.6</summary>
		/// <param name="buffer">The buffer to write the data into.</param>
		/// <param name="offset">The byte offset in <paramref name="buffer" /> at which to begin writing data from the stream.</param>
		/// <param name="count">The maximum number of bytes to read.</param>
		/// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="P:System.Threading.CancellationToken.None" />.</param>
		/// <returns>A task that represents the asynchronous read operation. The value of the <paramref name="TResult" /> parameter contains the total number of bytes read into the buffer. The result value can be less than the number of bytes requested if the number of bytes currently available is less than the requested number, or it can be 0 (zero) if the end of the stream has been reached.</returns>
		// Token: 0x060017A6 RID: 6054 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60017A6")]
		[Address(RVA = "0x83F850", Offset = "0x83EC50", VA = "0x1083F850", Slot = "21")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		/// <summary>Reads a byte from a stream and advances the position within the stream by one byte, or returns -1 if at the end of the stream.</summary>
		/// <returns>The unsigned byte cast to an <see cref="T:System.Int32" /> object, or -1 if at the end of the stream.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.NotSupportedException">The underlying memory does not support reading.  
		/// -or-
		///  The current position is at the end of the stream.</exception>
		// Token: 0x060017A7 RID: 6055 RVA: 0x0000FF00 File Offset: 0x0000E100
		[Token(Token = "0x60017A7")]
		[Address(RVA = "0x83FAE0", Offset = "0x83EEE0", VA = "0x1083FAE0", Slot = "28")]
		public override int ReadByte()
		{
			return 0;
		}

		/// <summary>Sets the current position of the current stream to the given value.</summary>
		/// <param name="offset">The point relative to origin to begin seeking from.</param>
		/// <param name="loc">Specifies the beginning, the end, or the current position as a reference point for origin, using a value of type <see cref="T:System.IO.SeekOrigin" />.</param>
		/// <returns>The new position in the stream.</returns>
		/// <exception cref="T:System.IO.IOException">An attempt was made to seek before the beginning of the stream.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="offset" /> value is larger than the maximum size of the stream.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="loc" /> is invalid.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x060017A8 RID: 6056 RVA: 0x0000FF18 File Offset: 0x0000E118
		[Token(Token = "0x60017A8")]
		[Address(RVA = "0x840000", Offset = "0x83F400", VA = "0x10840000", Slot = "25")]
		public override long Seek(long offset, SeekOrigin loc)
		{
			return 0L;
		}

		/// <summary>Sets the length of a stream to a specified value.</summary>
		/// <param name="value">The length of the stream.</param>
		/// <exception cref="T:System.IO.IOException">An I/O error has occurred.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.NotSupportedException">The underlying memory does not support writing.  
		/// -or-
		///  An attempt is made to write to the stream and the <see cref="P:System.IO.UnmanagedMemoryStream.CanWrite" /> property is <see langword="false" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified <paramref name="value" /> exceeds the capacity of the stream.  
		/// -or-
		///  The specified <paramref name="value" /> is negative.</exception>
		// Token: 0x060017A9 RID: 6057 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017A9")]
		[Address(RVA = "0x840120", Offset = "0x83F520", VA = "0x10840120", Slot = "26")]
		public override void SetLength(long value)
		{
		}

		/// <summary>Writes a block of bytes to the current stream using data from a buffer.</summary>
		/// <param name="buffer">The byte array from which to copy bytes to the current stream.</param>
		/// <param name="offset">The offset in the buffer at which to begin copying bytes to the current stream.</param>
		/// <param name="count">The number of bytes to write to the current stream.</param>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.NotSupportedException">The underlying memory does not support writing.  
		/// -or-
		///  An attempt is made to write to the stream and the <see cref="P:System.IO.UnmanagedMemoryStream.CanWrite" /> property is <see langword="false" />.  
		/// -or-
		///  The <paramref name="count" /> value is greater than the capacity of the stream.  
		/// -or-
		///  The position is at the end of the stream capacity.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">One of the specified parameters is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="offset" /> parameter minus the length of the <paramref name="buffer" /> parameter is less than the <paramref name="count" /> parameter.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="buffer" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060017AA RID: 6058 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017AA")]
		[Address(RVA = "0x840810", Offset = "0x83FC10", VA = "0x10840810", Slot = "29")]
		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		/// <summary>Asynchronously writes a sequence of bytes to the current stream, advances the current position within this stream by the number of bytes written, and monitors cancellation requests.  
		///  Available starting in .NET Framework 4.6</summary>
		/// <param name="buffer">The buffer to write data from.</param>
		/// <param name="offset">The zero-based byte offset in <paramref name="buffer" /> from which to begin copying bytes to the stream.</param>
		/// <param name="count">The maximum number of bytes to write.</param>
		/// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="P:System.Threading.CancellationToken.None" />.</param>
		/// <returns>A task that represents the asynchronous write operation.</returns>
		// Token: 0x060017AB RID: 6059 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60017AB")]
		[Address(RVA = "0x8402E0", Offset = "0x83F6E0", VA = "0x108402E0", Slot = "24")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		/// <summary>Writes a byte to the current position in the file stream.</summary>
		/// <param name="value">A byte value written to the stream.</param>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.NotSupportedException">The underlying memory does not support writing.  
		/// -or-
		///  An attempt is made to write to the stream and the <see cref="P:System.IO.UnmanagedMemoryStream.CanWrite" /> property is <see langword="false" />.  
		/// -or-
		///  The current position is at the end of the capacity of the stream.</exception>
		/// <exception cref="T:System.IO.IOException">The supplied <paramref name="value" /> causes the stream exceed its maximum capacity.</exception>
		// Token: 0x060017AC RID: 6060 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017AC")]
		[Address(RVA = "0x840550", Offset = "0x83F950", VA = "0x10840550", Slot = "30")]
		public override void WriteByte(byte value)
		{
		}

		// Token: 0x04000C23 RID: 3107
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000C23")]
		private SafeBuffer _buffer;

		// Token: 0x04000C24 RID: 3108
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000C24")]
		private unsafe byte* _mem;

		// Token: 0x04000C25 RID: 3109
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000C25")]
		private long _length;

		// Token: 0x04000C26 RID: 3110
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000C26")]
		private long _capacity;

		// Token: 0x04000C27 RID: 3111
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C27")]
		private long _position;

		// Token: 0x04000C28 RID: 3112
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000C28")]
		private long _offset;

		// Token: 0x04000C29 RID: 3113
		[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000C29")]
		private FileAccess _access;

		// Token: 0x04000C2A RID: 3114
		[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000C2A")]
		internal bool _isOpen;

		// Token: 0x04000C2B RID: 3115
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000C2B")]
		[NonSerialized]
		private Task<int> _lastReadTask;
	}
}
