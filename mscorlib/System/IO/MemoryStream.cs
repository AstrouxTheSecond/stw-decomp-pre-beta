using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>Creates a stream whose backing store is memory.</summary>
	// Token: 0x02000283 RID: 643
	[Token(Token = "0x2000283")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class MemoryStream : Stream
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.MemoryStream" /> class with an expandable capacity initialized to zero.</summary>
		// Token: 0x06001673 RID: 5747 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001673")]
		[Address(RVA = "0x7EF0C0", Offset = "0x7EE4C0", VA = "0x107EF0C0")]
		public MemoryStream()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.MemoryStream" /> class with an expandable capacity initialized as specified.</summary>
		/// <param name="capacity">The initial size of the internal array in bytes.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="capacity" /> is negative.</exception>
		// Token: 0x06001674 RID: 5748 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001674")]
		[Address(RVA = "0x7EF000", Offset = "0x7EE400", VA = "0x107EF000")]
		public MemoryStream(int capacity)
		{
		}

		/// <summary>Initializes a new non-resizable instance of the <see cref="T:System.IO.MemoryStream" /> class based on the specified byte array.</summary>
		/// <param name="buffer">The array of unsigned bytes from which to create the current stream.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		// Token: 0x06001675 RID: 5749 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001675")]
		[Address(RVA = "0x7EEF30", Offset = "0x7EE330", VA = "0x107EEF30")]
		public MemoryStream(byte[] buffer)
		{
		}

		/// <summary>Initializes a new non-resizable instance of the <see cref="T:System.IO.MemoryStream" /> class based on the specified byte array with the <see cref="P:System.IO.MemoryStream.CanWrite" /> property set as specified.</summary>
		/// <param name="buffer">The array of unsigned bytes from which to create this stream.</param>
		/// <param name="writable">The setting of the <see cref="P:System.IO.MemoryStream.CanWrite" /> property, which determines whether the stream supports writing.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		// Token: 0x06001676 RID: 5750 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001676")]
		[Address(RVA = "0x7EED00", Offset = "0x7EE100", VA = "0x107EED00")]
		public MemoryStream(byte[] buffer, bool writable)
		{
		}

		/// <summary>Initializes a new non-resizable instance of the <see cref="T:System.IO.MemoryStream" /> class based on the specified region (index) of a byte array.</summary>
		/// <param name="buffer">The array of unsigned bytes from which to create this stream.</param>
		/// <param name="index">The index into <paramref name="buffer" /> at which the stream begins.</param>
		/// <param name="count">The length of the stream in bytes.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">The buffer length minus <paramref name="index" /> is less than <paramref name="count" />.</exception>
		// Token: 0x06001677 RID: 5751 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001677")]
		[Address(RVA = "0x7EEBA0", Offset = "0x7EDFA0", VA = "0x107EEBA0")]
		public MemoryStream(byte[] buffer, int index, int count)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.MemoryStream" /> class based on the specified region of a byte array, with the <see cref="P:System.IO.MemoryStream.CanWrite" /> property set as specified, and the ability to call <see cref="M:System.IO.MemoryStream.GetBuffer" /> set as specified.</summary>
		/// <param name="buffer">The array of unsigned bytes from which to create this stream.</param>
		/// <param name="index">The index into <paramref name="buffer" /> at which the stream begins.</param>
		/// <param name="count">The length of the stream in bytes.</param>
		/// <param name="writable">The setting of the <see cref="P:System.IO.MemoryStream.CanWrite" /> property, which determines whether the stream supports writing.</param>
		/// <param name="publiclyVisible">
		///   <see langword="true" /> to enable <see cref="M:System.IO.MemoryStream.GetBuffer" />, which returns the unsigned byte array from which the stream was created; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.ArgumentException">The buffer length minus <paramref name="index" /> is less than <paramref name="count" />.</exception>
		// Token: 0x06001678 RID: 5752 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001678")]
		[Address(RVA = "0x7EEDC0", Offset = "0x7EE1C0", VA = "0x107EEDC0")]
		public MemoryStream(byte[] buffer, int index, int count, bool writable, bool publiclyVisible)
		{
		}

		/// <summary>Gets a value indicating whether the current stream supports reading.</summary>
		/// <returns>
		///   <see langword="true" /> if the stream is open.</returns>
		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06001679 RID: 5753 RVA: 0x0000F8E8 File Offset: 0x0000DAE8
		[Token(Token = "0x1700029E")]
		public override bool CanRead
		{
			[Token(Token = "0x6001679")]
			[Address(RVA = "0x7EF140", Offset = "0x7EE540", VA = "0x107EF140", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the current stream supports seeking.</summary>
		/// <returns>
		///   <see langword="true" /> if the stream is open.</returns>
		// Token: 0x1700029F RID: 671
		// (get) Token: 0x0600167A RID: 5754 RVA: 0x0000F900 File Offset: 0x0000DB00
		[Token(Token = "0x1700029F")]
		public override bool CanSeek
		{
			[Token(Token = "0x600167A")]
			[Address(RVA = "0x7EF140", Offset = "0x7EE540", VA = "0x107EF140", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the current stream supports writing.</summary>
		/// <returns>
		///   <see langword="true" /> if the stream supports writing; otherwise, <see langword="false" />.</returns>
		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x0600167B RID: 5755 RVA: 0x0000F918 File Offset: 0x0000DB18
		[Token(Token = "0x170002A0")]
		public override bool CanWrite
		{
			[Token(Token = "0x600167B")]
			[Address(RVA = "0x5FDE10", Offset = "0x5FD210", VA = "0x105FDE10", Slot = "9")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600167C RID: 5756 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600167C")]
		[Address(RVA = "0x7EDA30", Offset = "0x7ECE30", VA = "0x107EDA30")]
		private void EnsureWriteable()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.IO.MemoryStream" /> class and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x0600167D RID: 5757 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600167D")]
		[Address(RVA = "0x7ED940", Offset = "0x7ECD40", VA = "0x107ED940", Slot = "16")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x0600167E RID: 5758 RVA: 0x0000F930 File Offset: 0x0000DB30
		[Token(Token = "0x600167E")]
		[Address(RVA = "0x7ED980", Offset = "0x7ECD80", VA = "0x107ED980")]
		private bool EnsureCapacity(int value)
		{
			return default(bool);
		}

		/// <summary>Overrides the <see cref="M:System.IO.Stream.Flush" /> method so that no action is performed.</summary>
		// Token: 0x0600167F RID: 5759 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600167F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "17")]
		public override void Flush()
		{
		}

		/// <summary>Asynchronously clears all buffers for this stream, and monitors cancellation requests.</summary>
		/// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
		/// <returns>A task that represents the asynchronous flush operation.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The stream has been disposed.</exception>
		// Token: 0x06001680 RID: 5760 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001680")]
		[Address(RVA = "0x7EDA60", Offset = "0x7ECE60", VA = "0x107EDA60", Slot = "18")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		/// <summary>Returns the array of unsigned bytes from which this stream was created.</summary>
		/// <returns>The byte array from which this stream was created, or the underlying array if a byte array was not provided to the <see cref="T:System.IO.MemoryStream" /> constructor during construction of the current instance.</returns>
		/// <exception cref="T:System.UnauthorizedAccessException">The <see langword="MemoryStream" /> instance was not created with a publicly visible buffer.</exception>
		// Token: 0x06001681 RID: 5761 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001681")]
		[Address(RVA = "0x7EDBD0", Offset = "0x7ECFD0", VA = "0x107EDBD0", Slot = "31")]
		public virtual byte[] GetBuffer()
		{
			return null;
		}

		// Token: 0x06001682 RID: 5762 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001682")]
		[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
		internal byte[] InternalGetBuffer()
		{
			return null;
		}

		// Token: 0x06001683 RID: 5763 RVA: 0x0000F948 File Offset: 0x0000DB48
		[Token(Token = "0x6001683")]
		[Address(RVA = "0x7EDC80", Offset = "0x7ED080", VA = "0x107EDC80")]
		internal int InternalGetPosition()
		{
			return 0;
		}

		// Token: 0x06001684 RID: 5764 RVA: 0x0000F960 File Offset: 0x0000DB60
		[Token(Token = "0x6001684")]
		[Address(RVA = "0x7EDCA0", Offset = "0x7ED0A0", VA = "0x107EDCA0")]
		internal int InternalReadInt32()
		{
			return 0;
		}

		// Token: 0x06001685 RID: 5765 RVA: 0x0000F978 File Offset: 0x0000DB78
		[Token(Token = "0x6001685")]
		[Address(RVA = "0x7EDC40", Offset = "0x7ED040", VA = "0x107EDC40")]
		internal int InternalEmulateRead(int count)
		{
			return 0;
		}

		/// <summary>Gets or sets the number of bytes allocated for this stream.</summary>
		/// <returns>The length of the usable portion of the buffer for the stream.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">A capacity is set that is negative or less than the current length of the stream.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The current stream is closed.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <see langword="set" /> is invoked on a stream whose capacity cannot be modified.</exception>
		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06001686 RID: 5766 RVA: 0x0000F990 File Offset: 0x0000DB90
		// (set) Token: 0x06001687 RID: 5767 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002A1")]
		public virtual int Capacity
		{
			[Token(Token = "0x6001686")]
			[Address(RVA = "0x7EF150", Offset = "0x7EE550", VA = "0x107EF150", Slot = "32")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6001687")]
			[Address(RVA = "0x7EF1D0", Offset = "0x7EE5D0", VA = "0x107EF1D0", Slot = "33")]
			set
			{
			}
		}

		/// <summary>Gets the length of the stream in bytes.</summary>
		/// <returns>The length of the stream in bytes.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06001688 RID: 5768 RVA: 0x0000F9A8 File Offset: 0x0000DBA8
		[Token(Token = "0x170002A2")]
		public override long Length
		{
			[Token(Token = "0x6001688")]
			[Address(RVA = "0x7EF170", Offset = "0x7EE570", VA = "0x107EF170", Slot = "10")]
			get
			{
				return 0L;
			}
		}

		/// <summary>Gets or sets the current position within the stream.</summary>
		/// <returns>The current position within the stream.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The position is set to a negative value or a value greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06001689 RID: 5769 RVA: 0x0000F9C0 File Offset: 0x0000DBC0
		// (set) Token: 0x0600168A RID: 5770 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002A3")]
		public override long Position
		{
			[Token(Token = "0x6001689")]
			[Address(RVA = "0x7EF1A0", Offset = "0x7EE5A0", VA = "0x107EF1A0", Slot = "11")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x600168A")]
			[Address(RVA = "0x7EF2F0", Offset = "0x7EE6F0", VA = "0x107EF2F0", Slot = "12")]
			set
			{
			}
		}

		/// <summary>Reads a block of bytes from the current stream and writes the data to a buffer.</summary>
		/// <param name="buffer">When this method returns, contains the specified byte array with the values between <paramref name="offset" /> and (<paramref name="offset" /> + <paramref name="count" /> - 1) replaced by the characters read from the current stream.</param>
		/// <param name="offset">The zero-based byte offset in <paramref name="buffer" /> at which to begin storing data from the current stream.</param>
		/// <param name="count">The maximum number of bytes to read.</param>
		/// <returns>The total number of bytes written into the buffer. This can be less than the number of bytes requested if that number of bytes are not currently available, or zero if the end of the stream is reached before any bytes are read.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="offset" /> subtracted from the buffer length is less than <paramref name="count" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The current stream instance is closed.</exception>
		// Token: 0x0600168B RID: 5771 RVA: 0x0000F9D8 File Offset: 0x0000DBD8
		[Token(Token = "0x600168B")]
		[Address(RVA = "0x7EE0C0", Offset = "0x7ED4C0", VA = "0x107EE0C0", Slot = "27")]
		public override int Read([In] [Out] byte[] buffer, int offset, int count)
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
		// Token: 0x0600168C RID: 5772 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600168C")]
		[Address(RVA = "0x7EDD80", Offset = "0x7ED180", VA = "0x107EDD80", Slot = "21")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		/// <summary>Reads a byte from the current stream.</summary>
		/// <returns>The byte cast to a <see cref="T:System.Int32" />, or -1 if the end of the stream has been reached.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The current stream instance is closed.</exception>
		// Token: 0x0600168D RID: 5773 RVA: 0x0000F9F0 File Offset: 0x0000DBF0
		[Token(Token = "0x600168D")]
		[Address(RVA = "0x7EE060", Offset = "0x7ED460", VA = "0x107EE060", Slot = "28")]
		public override int ReadByte()
		{
			return 0;
		}

		/// <summary>Sets the position within the current stream to the specified value.</summary>
		/// <param name="offset">The new position within the stream. This is relative to the <paramref name="loc" /> parameter, and can be positive or negative.</param>
		/// <param name="loc">A value of type <see cref="T:System.IO.SeekOrigin" />, which acts as the seek reference point.</param>
		/// <returns>The new position within the stream, calculated by combining the initial reference point and the offset.</returns>
		/// <exception cref="T:System.IO.IOException">Seeking is attempted before the beginning of the stream.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> is greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		/// <exception cref="T:System.ArgumentException">There is an invalid <see cref="T:System.IO.SeekOrigin" />.  
		///  -or-  
		///  <paramref name="offset" /> caused an arithmetic overflow.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The current stream instance is closed.</exception>
		// Token: 0x0600168E RID: 5774 RVA: 0x0000FA08 File Offset: 0x0000DC08
		[Token(Token = "0x600168E")]
		[Address(RVA = "0x7EE290", Offset = "0x7ED690", VA = "0x107EE290", Slot = "25")]
		public override long Seek(long offset, SeekOrigin loc)
		{
			return 0L;
		}

		/// <summary>Sets the length of the current stream to the specified value.</summary>
		/// <param name="value">The value at which to set the length.</param>
		/// <exception cref="T:System.NotSupportedException">The current stream is not resizable and <paramref name="value" /> is larger than the current capacity.  
		///  -or-  
		///  The current stream does not support writing.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="value" /> is negative or is greater than the maximum length of the <see cref="T:System.IO.MemoryStream" />, where the maximum length is(<see cref="F:System.Int32.MaxValue" /> - origin), and origin is the index into the underlying buffer at which the stream starts.</exception>
		// Token: 0x0600168F RID: 5775 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600168F")]
		[Address(RVA = "0x7EE420", Offset = "0x7ED820", VA = "0x107EE420", Slot = "26")]
		public override void SetLength(long value)
		{
		}

		/// <summary>Writes the stream contents to a byte array, regardless of the <see cref="P:System.IO.MemoryStream.Position" /> property.</summary>
		/// <returns>A new byte array.</returns>
		// Token: 0x06001690 RID: 5776 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001690")]
		[Address(RVA = "0x7EE530", Offset = "0x7ED930", VA = "0x107EE530", Slot = "34")]
		public virtual byte[] ToArray()
		{
			return null;
		}

		/// <summary>Writes a block of bytes to the current stream using data read from a buffer.</summary>
		/// <param name="buffer">The buffer to write data from.</param>
		/// <param name="offset">The zero-based byte offset in <paramref name="buffer" /> at which to begin copying bytes to the current stream.</param>
		/// <param name="count">The maximum number of bytes to write.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support writing. For additional information see <see cref="P:System.IO.Stream.CanWrite" />.  
		///  -or-  
		///  The current position is closer than <paramref name="count" /> bytes to the end of the stream, and the capacity cannot be modified.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="offset" /> subtracted from the buffer length is less than <paramref name="count" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="count" /> are negative.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The current stream instance is closed.</exception>
		// Token: 0x06001691 RID: 5777 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001691")]
		[Address(RVA = "0x7EE950", Offset = "0x7EDD50", VA = "0x107EE950", Slot = "29")]
		public override void Write(byte[] buffer, int offset, int count)
		{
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
		// Token: 0x06001692 RID: 5778 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001692")]
		[Address(RVA = "0x7EE5C0", Offset = "0x7ED9C0", VA = "0x107EE5C0", Slot = "24")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		/// <summary>Writes a byte to the current stream at the current position.</summary>
		/// <param name="value">The byte to write.</param>
		/// <exception cref="T:System.NotSupportedException">The stream does not support writing. For additional information see <see cref="P:System.IO.Stream.CanWrite" />.  
		///  -or-  
		///  The current position is at the end of the stream, and the capacity cannot be modified.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The current stream is closed.</exception>
		// Token: 0x06001693 RID: 5779 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001693")]
		[Address(RVA = "0x7EE890", Offset = "0x7EDC90", VA = "0x107EE890", Slot = "30")]
		public override void WriteByte(byte value)
		{
		}

		// Token: 0x04000BBF RID: 3007
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000BBF")]
		private byte[] _buffer;

		// Token: 0x04000BC0 RID: 3008
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000BC0")]
		private int _origin;

		// Token: 0x04000BC1 RID: 3009
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000BC1")]
		private int _position;

		// Token: 0x04000BC2 RID: 3010
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000BC2")]
		private int _length;

		// Token: 0x04000BC3 RID: 3011
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000BC3")]
		private int _capacity;

		// Token: 0x04000BC4 RID: 3012
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000BC4")]
		private bool _expandable;

		// Token: 0x04000BC5 RID: 3013
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BC5")]
		private bool _writable;

		// Token: 0x04000BC6 RID: 3014
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BC6")]
		private bool _exposable;

		// Token: 0x04000BC7 RID: 3015
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BC7")]
		private bool _isOpen;

		// Token: 0x04000BC8 RID: 3016
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BC8")]
		[NonSerialized]
		private Task<int> _lastReadTask;

		// Token: 0x04000BC9 RID: 3017
		[Token(Token = "0x4000BC9")]
		private const int MemStreamMaxLength = 2147483647;
	}
}
