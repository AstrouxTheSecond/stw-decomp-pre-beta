using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Defines a stream that links data streams to cryptographic transformations.</summary>
	// Token: 0x020003A1 RID: 929
	[Token(Token = "0x20003A1")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class CryptoStream : Stream, IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.CryptoStream" /> class with a target data stream, the transformation to use, and the mode of the stream.</summary>
		/// <param name="stream">The stream on which to perform the cryptographic transformation.</param>
		/// <param name="transform">The cryptographic transformation that is to be performed on the stream.</param>
		/// <param name="mode">One of the <see cref="T:System.Security.Cryptography.CryptoStreamMode" /> values.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="stream" /> is invalid.</exception>
		// Token: 0x06001ED3 RID: 7891 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001ED3")]
		[Address(RVA = "0x9C5FB0", Offset = "0x9C53B0", VA = "0x109C5FB0")]
		public CryptoStream(Stream stream, ICryptoTransform transform, CryptoStreamMode mode)
		{
		}

		/// <summary>Gets a value indicating whether the current <see cref="T:System.Security.Cryptography.CryptoStream" /> is readable.</summary>
		/// <returns>
		///   <see langword="true" /> if the current stream is readable; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06001ED4 RID: 7892 RVA: 0x000136E0 File Offset: 0x000118E0
		[Token(Token = "0x17000430")]
		public override bool CanRead
		{
			[Token(Token = "0x6001ED4")]
			[Address(RVA = "0x1F1F20", Offset = "0x1F1320", VA = "0x101F1F20", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether you can seek within the current <see cref="T:System.Security.Cryptography.CryptoStream" />.</summary>
		/// <returns>Always <see langword="false" />.</returns>
		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06001ED5 RID: 7893 RVA: 0x000136F8 File Offset: 0x000118F8
		[Token(Token = "0x17000431")]
		public override bool CanSeek
		{
			[Token(Token = "0x6001ED5")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the current <see cref="T:System.Security.Cryptography.CryptoStream" /> is writable.</summary>
		/// <returns>
		///   <see langword="true" /> if the current stream is writable; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06001ED6 RID: 7894 RVA: 0x00013710 File Offset: 0x00011910
		[Token(Token = "0x17000432")]
		public override bool CanWrite
		{
			[Token(Token = "0x6001ED6")]
			[Address(RVA = "0x1EF4C0", Offset = "0x1EE8C0", VA = "0x101EF4C0", Slot = "9")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the length in bytes of the stream.</summary>
		/// <returns>This property is not supported.</returns>
		/// <exception cref="T:System.NotSupportedException">This property is not supported.</exception>
		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06001ED7 RID: 7895 RVA: 0x00013728 File Offset: 0x00011928
		[Token(Token = "0x17000433")]
		public override long Length
		{
			[Token(Token = "0x6001ED7")]
			[Address(RVA = "0x9C61D0", Offset = "0x9C55D0", VA = "0x109C61D0", Slot = "10")]
			get
			{
				return 0L;
			}
		}

		/// <summary>Gets or sets the position within the current stream.</summary>
		/// <returns>This property is not supported.</returns>
		/// <exception cref="T:System.NotSupportedException">This property is not supported.</exception>
		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06001ED8 RID: 7896 RVA: 0x00013740 File Offset: 0x00011940
		// (set) Token: 0x06001ED9 RID: 7897 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000434")]
		public override long Position
		{
			[Token(Token = "0x6001ED8")]
			[Address(RVA = "0x9C6230", Offset = "0x9C5630", VA = "0x109C6230", Slot = "11")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x6001ED9")]
			[Address(RVA = "0x9C6290", Offset = "0x9C5690", VA = "0x109C6290", Slot = "12")]
			set
			{
			}
		}

		/// <summary>Gets a value indicating whether the final buffer block has been written to the underlying stream.</summary>
		/// <returns>
		///   <see langword="true" /> if the final block has been flushed; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06001EDA RID: 7898 RVA: 0x00013758 File Offset: 0x00011958
		[Token(Token = "0x17000435")]
		public bool HasFlushedFinalBlock
		{
			[Token(Token = "0x6001EDA")]
			[Address(RVA = "0x1F1F10", Offset = "0x1F1310", VA = "0x101F1F10")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Updates the underlying data source or repository with the current state of the buffer, then clears the buffer.</summary>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The key is corrupt which can cause invalid padding to the stream.</exception>
		/// <exception cref="T:System.NotSupportedException">The current stream is not writable.  
		///  -or-  
		///  The final block has already been transformed.</exception>
		// Token: 0x06001EDB RID: 7899 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EDB")]
		[Address(RVA = "0x9C4DE0", Offset = "0x9C41E0", VA = "0x109C4DE0")]
		public void FlushFinalBlock()
		{
		}

		/// <summary>Clears all buffers for the current stream and causes any buffered data to be written to the underlying device.</summary>
		// Token: 0x06001EDC RID: 7900 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EDC")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "17")]
		public override void Flush()
		{
		}

		/// <summary>Clears all buffers for the current stream asynchronously, causes any buffered data to be written to the underlying device, and monitors cancellation requests.</summary>
		/// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="P:System.Threading.CancellationToken.None" />.</param>
		/// <returns>A task that represents the asynchronous flush operation.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The stream has been disposed.</exception>
		// Token: 0x06001EDD RID: 7901 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001EDD")]
		[Address(RVA = "0x9C4CF0", Offset = "0x9C40F0", VA = "0x109C4CF0", Slot = "18")]
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		/// <summary>Sets the position within the current stream.</summary>
		/// <param name="offset">A byte offset relative to the <paramref name="origin" /> parameter.</param>
		/// <param name="origin">A <see cref="T:System.IO.SeekOrigin" /> object indicating the reference point used to obtain the new position.</param>
		/// <returns>This method is not supported.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
		// Token: 0x06001EDE RID: 7902 RVA: 0x00013770 File Offset: 0x00011970
		[Token(Token = "0x6001EDE")]
		[Address(RVA = "0x9C5830", Offset = "0x9C4C30", VA = "0x109C5830", Slot = "25")]
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		/// <summary>Sets the length of the current stream.</summary>
		/// <param name="value">The desired length of the current stream in bytes.</param>
		/// <exception cref="T:System.NotSupportedException">This property exists only to support inheritance from <see cref="T:System.IO.Stream" />, and cannot be used.</exception>
		// Token: 0x06001EDF RID: 7903 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EDF")]
		[Address(RVA = "0x9C5890", Offset = "0x9C4C90", VA = "0x109C5890", Slot = "26")]
		public override void SetLength(long value)
		{
		}

		/// <summary>Reads a sequence of bytes from the current stream and advances the position within the stream by the number of bytes read.</summary>
		/// <param name="buffer">An array of bytes. A maximum of <paramref name="count" /> bytes are read from the current stream and stored in <paramref name="buffer" />.</param>
		/// <param name="offset">The byte offset in <paramref name="buffer" /> at which to begin storing the data read from the current stream.</param>
		/// <param name="count">The maximum number of bytes to be read from the current stream.</param>
		/// <returns>The total number of bytes read into the buffer. This can be less than the number of bytes requested if that many bytes are not currently available, or zero if the end of the stream has been reached.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Security.Cryptography.CryptoStreamMode" /> associated with current <see cref="T:System.Security.Cryptography.CryptoStream" /> object does not match the underlying stream.  For example, this exception is thrown when using <see cref="F:System.Security.Cryptography.CryptoStreamMode.Read" /> with an underlying stream that is write only.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="offset" /> parameter is less than zero.  
		///  -or-  
		///  The <paramref name="count" /> parameter is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">Thesum of the <paramref name="count" /> and <paramref name="offset" /> parameters is longer than the length of the buffer.</exception>
		// Token: 0x06001EE0 RID: 7904 RVA: 0x00013788 File Offset: 0x00011988
		[Token(Token = "0x6001EE0")]
		[Address(RVA = "0x9C53B0", Offset = "0x9C47B0", VA = "0x109C53B0", Slot = "27")]
		public override int Read([In] [Out] byte[] buffer, int offset, int count)
		{
			return 0;
		}

		/// <summary>Reads a sequence of bytes from the current stream asynchronously, advances the position within the stream by the number of bytes read, and monitors cancellation requests.</summary>
		/// <param name="buffer">The buffer to write the data into.</param>
		/// <param name="offset">The byte offset in <paramref name="buffer" /> at which to begin writing data from the stream.</param>
		/// <param name="count">The maximum number of bytes to read.</param>
		/// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="P:System.Threading.CancellationToken.None" />.</param>
		/// <returns>A task that represents the asynchronous read operation. The value of the task object's <paramref name="TResult" /> parameter contains the total number of bytes read into the buffer. The result can be less than the number of bytes requested if the number of bytes currently available is less than the requested number, or it can be 0 (zero) if the end of the stream has been reached.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.ArgumentException">The sum of <paramref name="offset" /> and <paramref name="count" /> is larger than the buffer length.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support reading.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream has been disposed.</exception>
		/// <exception cref="T:System.InvalidOperationException">The stream is currently in use by a previous read operation.</exception>
		// Token: 0x06001EE1 RID: 7905 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001EE1")]
		[Address(RVA = "0x9C50E0", Offset = "0x9C44E0", VA = "0x109C50E0", Slot = "21")]
		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x06001EE2 RID: 7906 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001EE2")]
		[Address(RVA = "0x9C5000", Offset = "0x9C4400", VA = "0x109C5000")]
		private Task<int> ReadAsyncInternal(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		/// <summary>Writes a sequence of bytes to the current <see cref="T:System.Security.Cryptography.CryptoStream" /> and advances the current position within the stream by the number of bytes written.</summary>
		/// <param name="buffer">An array of bytes. This method copies <paramref name="count" /> bytes from <paramref name="buffer" /> to the current stream.</param>
		/// <param name="offset">The byte offset in <paramref name="buffer" /> at which to begin copying bytes to the current stream.</param>
		/// <param name="count">The number of bytes to be written to the current stream.</param>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Security.Cryptography.CryptoStreamMode" /> associated with current <see cref="T:System.Security.Cryptography.CryptoStream" /> object does not match the underlying stream.  For example, this exception is thrown when using <see cref="F:System.Security.Cryptography.CryptoStreamMode.Write" /> with an underlying stream that is read only.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="offset" /> parameter is less than zero.  
		///  -or-  
		///  The <paramref name="count" /> parameter is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">The sum of the <paramref name="count" /> and <paramref name="offset" /> parameters is longer than the length of the buffer.</exception>
		// Token: 0x06001EE3 RID: 7907 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EE3")]
		[Address(RVA = "0x9C5C90", Offset = "0x9C5090", VA = "0x109C5C90", Slot = "29")]
		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		/// <summary>Writes a sequence of bytes to the current stream asynchronously, advances the current position within the stream by the number of bytes written, and monitors cancellation requests.</summary>
		/// <param name="buffer">The buffer to write data from.</param>
		/// <param name="offset">The zero-based byte offset in <paramref name="buffer" /> from which to begin writing bytes to the stream.</param>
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
		// Token: 0x06001EE4 RID: 7908 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001EE4")]
		[Address(RVA = "0x9C59D0", Offset = "0x9C4DD0", VA = "0x109C59D0", Slot = "24")]
		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x06001EE5 RID: 7909 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001EE5")]
		[Address(RVA = "0x9C58F0", Offset = "0x9C4CF0", VA = "0x109C58F0")]
		private Task WriteAsyncInternal(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		/// <summary>Releases all resources used by the <see cref="T:System.Security.Cryptography.CryptoStream" />.</summary>
		// Token: 0x06001EE6 RID: 7910 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EE6")]
		[Address(RVA = "0x7F7EE0", Offset = "0x7F72E0", VA = "0x107F7EE0")]
		public void Clear()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Security.Cryptography.CryptoStream" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06001EE7 RID: 7911 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EE7")]
		[Address(RVA = "0x9C4BA0", Offset = "0x9C3FA0", VA = "0x109C4BA0", Slot = "16")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x06001EE8 RID: 7912 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EE8")]
		[Address(RVA = "0x9C4F70", Offset = "0x9C4370", VA = "0x109C4F70")]
		private void InitializeBuffer()
		{
		}

		// Token: 0x04001191 RID: 4497
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001191")]
		private Stream _stream;

		// Token: 0x04001192 RID: 4498
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001192")]
		private ICryptoTransform _Transform;

		// Token: 0x04001193 RID: 4499
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001193")]
		private byte[] _InputBuffer;

		// Token: 0x04001194 RID: 4500
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001194")]
		private int _InputBufferIndex;

		// Token: 0x04001195 RID: 4501
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001195")]
		private int _InputBlockSize;

		// Token: 0x04001196 RID: 4502
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001196")]
		private byte[] _OutputBuffer;

		// Token: 0x04001197 RID: 4503
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4001197")]
		private int _OutputBufferIndex;

		// Token: 0x04001198 RID: 4504
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4001198")]
		private int _OutputBlockSize;

		// Token: 0x04001199 RID: 4505
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4001199")]
		private CryptoStreamMode _transformMode;

		// Token: 0x0400119A RID: 4506
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400119A")]
		private bool _canRead;

		// Token: 0x0400119B RID: 4507
		[Cpp2IlInjected.FieldOffset(Offset = "0x39")]
		[Token(Token = "0x400119B")]
		private bool _canWrite;

		// Token: 0x0400119C RID: 4508
		[Cpp2IlInjected.FieldOffset(Offset = "0x3A")]
		[Token(Token = "0x400119C")]
		private bool _finalBlockTransformed;

		// Token: 0x020003A2 RID: 930
		[Token(Token = "0x20003A2")]
		private struct HopToThreadPoolAwaitable : INotifyCompletion
		{
			// Token: 0x06001EE9 RID: 7913 RVA: 0x000137A0 File Offset: 0x000119A0
			[Token(Token = "0x6001EE9")]
			[Address(RVA = "0x916F40", Offset = "0x916340", VA = "0x10916F40")]
			public CryptoStream.HopToThreadPoolAwaitable GetAwaiter()
			{
				return default(CryptoStream.HopToThreadPoolAwaitable);
			}

			// Token: 0x17000436 RID: 1078
			// (get) Token: 0x06001EEA RID: 7914 RVA: 0x000137B8 File Offset: 0x000119B8
			[Token(Token = "0x17000436")]
			public bool IsCompleted
			{
				[Token(Token = "0x6001EEA")]
				[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x06001EEB RID: 7915 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001EEB")]
			[Address(RVA = "0x9CAD80", Offset = "0x9CA180", VA = "0x109CAD80", Slot = "4")]
			public void OnCompleted(Action continuation)
			{
			}

			// Token: 0x06001EEC RID: 7916 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001EEC")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
			public void GetResult()
			{
			}
		}

		// Token: 0x020003A3 RID: 931
		[Token(Token = "0x20003A3")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <ReadAsyncInternal>d__34 : IAsyncStateMachine
		{
			// Token: 0x06001EED RID: 7917 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001EED")]
			[Address(RVA = "0x9D2520", Offset = "0x9D1920", VA = "0x109D2520", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x06001EEE RID: 7918 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001EEE")]
			[Address(RVA = "0x9D2CD0", Offset = "0x9D20D0", VA = "0x109D2CD0", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x0400119D RID: 4509
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400119D")]
			public int <>1__state;

			// Token: 0x0400119E RID: 4510
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400119E")]
			public AsyncTaskMethodBuilder<int> <>t__builder;

			// Token: 0x0400119F RID: 4511
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400119F")]
			public CryptoStream <>4__this;

			// Token: 0x040011A0 RID: 4512
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40011A0")]
			public int count;

			// Token: 0x040011A1 RID: 4513
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40011A1")]
			public int offset;

			// Token: 0x040011A2 RID: 4514
			[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40011A2")]
			public byte[] buffer;

			// Token: 0x040011A3 RID: 4515
			[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
			[Token(Token = "0x40011A3")]
			public CancellationToken cancellationToken;

			// Token: 0x040011A4 RID: 4516
			[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
			[Token(Token = "0x40011A4")]
			private byte[] <tempInputBuffer>5__1;

			// Token: 0x040011A5 RID: 4517
			[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
			[Token(Token = "0x40011A5")]
			private int <currentOutputIndex>5__2;

			// Token: 0x040011A6 RID: 4518
			[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x40011A6")]
			private int <bytesToDeliver>5__3;

			// Token: 0x040011A7 RID: 4519
			[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
			[Token(Token = "0x40011A7")]
			private SemaphoreSlim <sem>5__4;

			// Token: 0x040011A8 RID: 4520
			[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
			[Token(Token = "0x40011A8")]
			private CryptoStream.HopToThreadPoolAwaitable <>u__1;

			// Token: 0x040011A9 RID: 4521
			[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
			[Token(Token = "0x40011A9")]
			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter <>u__2;

			// Token: 0x040011AA RID: 4522
			[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
			[Token(Token = "0x40011AA")]
			private int <>7__wrap1;

			// Token: 0x040011AB RID: 4523
			[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
			[Token(Token = "0x40011AB")]
			private ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter <>u__3;
		}

		// Token: 0x020003A4 RID: 932
		[Token(Token = "0x20003A4")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <WriteAsyncInternal>d__37 : IAsyncStateMachine
		{
			// Token: 0x06001EEF RID: 7919 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001EEF")]
			[Address(RVA = "0x9D2D10", Offset = "0x9D2110", VA = "0x109D2D10", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x06001EF0 RID: 7920 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001EF0")]
			[Address(RVA = "0x5DCC70", Offset = "0x5DC070", VA = "0x105DCC70", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x040011AC RID: 4524
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40011AC")]
			public int <>1__state;

			// Token: 0x040011AD RID: 4525
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x40011AD")]
			public AsyncTaskMethodBuilder <>t__builder;

			// Token: 0x040011AE RID: 4526
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40011AE")]
			public CryptoStream <>4__this;

			// Token: 0x040011AF RID: 4527
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40011AF")]
			public int count;

			// Token: 0x040011B0 RID: 4528
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40011B0")]
			public int offset;

			// Token: 0x040011B1 RID: 4529
			[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40011B1")]
			public byte[] buffer;

			// Token: 0x040011B2 RID: 4530
			[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
			[Token(Token = "0x40011B2")]
			public CancellationToken cancellationToken;

			// Token: 0x040011B3 RID: 4531
			[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
			[Token(Token = "0x40011B3")]
			private int <bytesToWrite>5__1;

			// Token: 0x040011B4 RID: 4532
			[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
			[Token(Token = "0x40011B4")]
			private int <currentInputIndex>5__2;

			// Token: 0x040011B5 RID: 4533
			[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x40011B5")]
			private int <numWholeBlocksInBytes>5__3;

			// Token: 0x040011B6 RID: 4534
			[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
			[Token(Token = "0x40011B6")]
			private SemaphoreSlim <sem>5__4;

			// Token: 0x040011B7 RID: 4535
			[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
			[Token(Token = "0x40011B7")]
			private CryptoStream.HopToThreadPoolAwaitable <>u__1;

			// Token: 0x040011B8 RID: 4536
			[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
			[Token(Token = "0x40011B8")]
			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter <>u__2;
		}
	}
}
