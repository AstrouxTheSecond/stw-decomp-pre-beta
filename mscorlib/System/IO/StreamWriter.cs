using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>Implements a <see cref="T:System.IO.TextWriter" /> for writing characters to a stream in a particular encoding.</summary>
	// Token: 0x0200028F RID: 655
	[Token(Token = "0x200028F")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class StreamWriter : TextWriter
	{
		// Token: 0x0600171C RID: 5916 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600171C")]
		[Address(RVA = "0x7F6540", Offset = "0x7F5940", VA = "0x107F6540")]
		private void CheckAsyncTaskInProgress()
		{
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x0600171D RID: 5917 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002BA")]
		internal static Encoding UTF8NoBOM
		{
			[Token(Token = "0x600171D")]
			[Address(RVA = "0x7F73B0", Offset = "0x7F67B0", VA = "0x107F73B0")]
			[FriendAccessAllowed]
			get
			{
				return null;
			}
		}

		// Token: 0x0600171E RID: 5918 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600171E")]
		[Address(RVA = "0x7F6EB0", Offset = "0x7F62B0", VA = "0x107F6EB0")]
		internal StreamWriter()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.StreamWriter" /> class for the specified stream by using UTF-8 encoding and the default buffer size.</summary>
		/// <param name="stream">The stream to write to.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="stream" /> is not writable.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="stream" /> is <see langword="null" />.</exception>
		// Token: 0x0600171F RID: 5919 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600171F")]
		[Address(RVA = "0x7F7110", Offset = "0x7F6510", VA = "0x107F7110")]
		public StreamWriter(Stream stream)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.StreamWriter" /> class for the specified stream by using the specified encoding and the default buffer size.</summary>
		/// <param name="stream">The stream to write to.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="stream" /> or <paramref name="encoding" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="stream" /> is not writable.</exception>
		// Token: 0x06001720 RID: 5920 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001720")]
		[Address(RVA = "0x7F7380", Offset = "0x7F6780", VA = "0x107F7380")]
		public StreamWriter(Stream stream, Encoding encoding)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.StreamWriter" /> class for the specified stream by using the specified encoding and buffer size, and optionally leaves the stream open.</summary>
		/// <param name="stream">The stream to write to.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <param name="bufferSize">The buffer size, in bytes.</param>
		/// <param name="leaveOpen">
		///   <see langword="true" /> to leave the stream open after the <see cref="T:System.IO.StreamWriter" /> object is disposed; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="stream" /> or <paramref name="encoding" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="bufferSize" /> is negative.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="stream" /> is not writable.</exception>
		// Token: 0x06001721 RID: 5921 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001721")]
		[Address(RVA = "0x7F7240", Offset = "0x7F6640", VA = "0x107F7240")]
		public StreamWriter(Stream stream, Encoding encoding, int bufferSize, bool leaveOpen)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.StreamWriter" /> class for the specified file by using the specified encoding and default buffer size. If the file exists, it can be either overwritten or appended to. If the file does not exist, this constructor creates a new file.</summary>
		/// <param name="path">The complete file path to write to.</param>
		/// <param name="append">
		///   <see langword="true" /> to append data to the file; <see langword="false" /> to overwrite the file. If the specified file does not exist, this parameter has no effect, and the constructor creates a new file.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <exception cref="T:System.UnauthorizedAccessException">Access is denied.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> is empty.  
		/// -or-  
		/// <paramref name="path" /> contains the name of a system device (com1, com2, and so on).</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
		/// <exception cref="T:System.IO.IOException">
		///   <paramref name="path" /> includes an incorrect or invalid syntax for file name, directory name, or volume label syntax.</exception>
		/// <exception cref="T:System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		// Token: 0x06001722 RID: 5922 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001722")]
		[Address(RVA = "0x7F6F00", Offset = "0x7F6300", VA = "0x107F6F00")]
		public StreamWriter(string path, bool append, Encoding encoding)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.StreamWriter" /> class for the specified file on the specified path, using the specified encoding and buffer size. If the file exists, it can be either overwritten or appended to. If the file does not exist, this constructor creates a new file.</summary>
		/// <param name="path">The complete file path to write to.</param>
		/// <param name="append">
		///   <see langword="true" /> to append data to the file; <see langword="false" /> to overwrite the file. If the specified file does not exist, this parameter has no effect, and the constructor creates a new file.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <param name="bufferSize">The buffer size, in bytes.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> is an empty string ("").  
		/// -or-  
		/// <paramref name="path" /> contains the name of a system device (com1, com2, and so on).</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> or <paramref name="encoding" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="bufferSize" /> is negative.</exception>
		/// <exception cref="T:System.IO.IOException">
		///   <paramref name="path" /> includes an incorrect or invalid syntax for file name, directory name, or volume label syntax.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		/// <exception cref="T:System.UnauthorizedAccessException">Access is denied.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
		/// <exception cref="T:System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
		// Token: 0x06001723 RID: 5923 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001723")]
		[Address(RVA = "0x7F6E90", Offset = "0x7F6290", VA = "0x107F6E90")]
		public StreamWriter(string path, bool append, Encoding encoding, int bufferSize)
		{
		}

		// Token: 0x06001724 RID: 5924 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001724")]
		[Address(RVA = "0x7F6F30", Offset = "0x7F6330", VA = "0x107F6F30")]
		internal StreamWriter(string path, bool append, Encoding encoding, int bufferSize, bool checkHost)
		{
		}

		// Token: 0x06001725 RID: 5925 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001725")]
		[Address(RVA = "0x7F6990", Offset = "0x7F5D90", VA = "0x107F6990")]
		private void Init(Stream streamArg, Encoding encodingArg, int bufferSize, bool shouldLeaveOpen)
		{
		}

		// Token: 0x06001726 RID: 5926 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001726")]
		[Address(RVA = "0x7F6630", Offset = "0x7F5A30", VA = "0x107F6630")]
		private static Stream CreateFile(string path, bool append, bool checkHost)
		{
			return null;
		}

		/// <summary>Closes the current <see langword="StreamWriter" /> object and the underlying stream.</summary>
		/// <exception cref="T:System.Text.EncoderFallbackException">The current encoding does not support displaying half of a Unicode surrogate pair.</exception>
		// Token: 0x06001727 RID: 5927 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001727")]
		[Address(RVA = "0x7F65C0", Offset = "0x7F59C0", VA = "0x107F65C0", Slot = "8")]
		public override void Close()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.IO.StreamWriter" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		/// <exception cref="T:System.Text.EncoderFallbackException">The current encoding does not support displaying half of a Unicode surrogate pair.</exception>
		// Token: 0x06001728 RID: 5928 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001728")]
		[Address(RVA = "0x7F66C0", Offset = "0x7F5AC0", VA = "0x107F66C0", Slot = "9")]
		protected override void Dispose(bool disposing)
		{
		}

		/// <summary>Clears all buffers for the current writer and causes any buffered data to be written to the underlying stream.</summary>
		/// <exception cref="T:System.ObjectDisposedException">The current writer is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error has occurred.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">The current encoding does not support displaying half of a Unicode surrogate pair.</exception>
		// Token: 0x06001729 RID: 5929 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001729")]
		[Address(RVA = "0x7F6820", Offset = "0x7F5C20", VA = "0x107F6820", Slot = "10")]
		public override void Flush()
		{
		}

		// Token: 0x0600172A RID: 5930 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600172A")]
		[Address(RVA = "0x7F6840", Offset = "0x7F5C40", VA = "0x107F6840")]
		private void Flush(bool flushStream, bool flushEncoder)
		{
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.IO.StreamWriter" /> will flush its buffer to the underlying stream after every call to <see cref="M:System.IO.StreamWriter.Write(System.Char)" />.</summary>
		/// <returns>
		///   <see langword="true" /> to force <see cref="T:System.IO.StreamWriter" /> to flush its buffer; otherwise, <see langword="false" />.</returns>
		// Token: 0x170002BB RID: 699
		// (set) Token: 0x0600172B RID: 5931 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002BB")]
		public virtual bool AutoFlush
		{
			[Token(Token = "0x600172B")]
			[Address(RVA = "0x7F7490", Offset = "0x7F6890", VA = "0x107F7490", Slot = "23")]
			set
			{
			}
		}

		/// <summary>Gets the underlying stream that interfaces with a backing store.</summary>
		/// <returns>The stream this <see langword="StreamWriter" /> is writing to.</returns>
		// Token: 0x170002BC RID: 700
		// (get) Token: 0x0600172C RID: 5932 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002BC")]
		public virtual Stream BaseStream
		{
			[Token(Token = "0x600172C")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "24")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x0600172D RID: 5933 RVA: 0x0000FD50 File Offset: 0x0000DF50
		[Token(Token = "0x170002BD")]
		internal bool LeaveOpen
		{
			[Token(Token = "0x600172D")]
			[Address(RVA = "0x7F73A0", Offset = "0x7F67A0", VA = "0x107F73A0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the <see cref="T:System.Text.Encoding" /> in which the output is written.</summary>
		/// <returns>The <see cref="T:System.Text.Encoding" /> specified in the constructor for the current instance, or <see cref="T:System.Text.UTF8Encoding" /> if an encoding was not specified.</returns>
		// Token: 0x170002BE RID: 702
		// (get) Token: 0x0600172E RID: 5934 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002BE")]
		public override Encoding Encoding
		{
			[Token(Token = "0x600172E")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10", Slot = "11")]
			get
			{
				return null;
			}
		}

		/// <summary>Writes a character to the stream.</summary>
		/// <param name="value">The character to write to the stream.</param>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ObjectDisposedException">
		///   <see cref="P:System.IO.StreamWriter.AutoFlush" /> is true or the <see cref="T:System.IO.StreamWriter" /> buffer is full, and current writer is closed.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <see cref="P:System.IO.StreamWriter.AutoFlush" /> is true or the <see cref="T:System.IO.StreamWriter" /> buffer is full, and the contents of the buffer cannot be written to the underlying fixed size stream because the <see cref="T:System.IO.StreamWriter" /> is at the end the stream.</exception>
		// Token: 0x0600172F RID: 5935 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600172F")]
		[Address(RVA = "0x7F6D80", Offset = "0x7F6180", VA = "0x107F6D80", Slot = "13")]
		public override void Write(char value)
		{
		}

		/// <summary>Writes a character array to the stream.</summary>
		/// <param name="buffer">A character array containing the data to write. If <paramref name="buffer" /> is <see langword="null" />, nothing is written.</param>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ObjectDisposedException">
		///   <see cref="P:System.IO.StreamWriter.AutoFlush" /> is true or the <see cref="T:System.IO.StreamWriter" /> buffer is full, and current writer is closed.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <see cref="P:System.IO.StreamWriter.AutoFlush" /> is true or the <see cref="T:System.IO.StreamWriter" /> buffer is full, and the contents of the buffer cannot be written to the underlying fixed size stream because the <see cref="T:System.IO.StreamWriter" /> is at the end the stream.</exception>
		// Token: 0x06001730 RID: 5936 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001730")]
		[Address(RVA = "0x7F6A90", Offset = "0x7F5E90", VA = "0x107F6A90", Slot = "14")]
		public override void Write(char[] buffer)
		{
		}

		/// <summary>Writes a subarray of characters to the stream.</summary>
		/// <param name="buffer">A character array that contains the data to write.</param>
		/// <param name="index">The character position in the buffer at which to start reading data.</param>
		/// <param name="count">The maximum number of characters to write.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The buffer length minus <paramref name="index" /> is less than <paramref name="count" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ObjectDisposedException">
		///   <see cref="P:System.IO.StreamWriter.AutoFlush" /> is true or the <see cref="T:System.IO.StreamWriter" /> buffer is full, and current writer is closed.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <see cref="P:System.IO.StreamWriter.AutoFlush" /> is true or the <see cref="T:System.IO.StreamWriter" /> buffer is full, and the contents of the buffer cannot be written to the underlying fixed size stream because the <see cref="T:System.IO.StreamWriter" /> is at the end the stream.</exception>
		// Token: 0x06001731 RID: 5937 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001731")]
		[Address(RVA = "0x7F6B40", Offset = "0x7F5F40", VA = "0x107F6B40", Slot = "15")]
		public override void Write(char[] buffer, int index, int count)
		{
		}

		/// <summary>Writes a string to the stream.</summary>
		/// <param name="value">The string to write to the stream. If <paramref name="value" /> is null, nothing is written.</param>
		/// <exception cref="T:System.ObjectDisposedException">
		///   <see cref="P:System.IO.StreamWriter.AutoFlush" /> is true or the <see cref="T:System.IO.StreamWriter" /> buffer is full, and current writer is closed.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <see cref="P:System.IO.StreamWriter.AutoFlush" /> is true or the <see cref="T:System.IO.StreamWriter" /> buffer is full, and the contents of the buffer cannot be written to the underlying fixed size stream because the <see cref="T:System.IO.StreamWriter" /> is at the end the stream.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x06001732 RID: 5938 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001732")]
		[Address(RVA = "0x7F6CE0", Offset = "0x7F60E0", VA = "0x107F6CE0", Slot = "16")]
		public override void Write(string value)
		{
		}

		// Token: 0x06001733 RID: 5939 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001733")]
		[Address(RVA = "0x7F6DF0", Offset = "0x7F61F0", VA = "0x107F6DF0")]
		static StreamWriter()
		{
		}

		/// <summary>Provides a <see langword="StreamWriter" /> with no backing store that can be written to, but not read from.</summary>
		// Token: 0x04000BFF RID: 3071
		[Token(Token = "0x4000BFF")]
		public new static readonly StreamWriter Null;

		// Token: 0x04000C00 RID: 3072
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000C00")]
		private Stream stream;

		// Token: 0x04000C01 RID: 3073
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000C01")]
		private Encoding encoding;

		// Token: 0x04000C02 RID: 3074
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000C02")]
		private Encoder encoder;

		// Token: 0x04000C03 RID: 3075
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000C03")]
		private byte[] byteBuffer;

		// Token: 0x04000C04 RID: 3076
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000C04")]
		private char[] charBuffer;

		// Token: 0x04000C05 RID: 3077
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000C05")]
		private int charPos;

		// Token: 0x04000C06 RID: 3078
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000C06")]
		private int charLen;

		// Token: 0x04000C07 RID: 3079
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C07")]
		private bool autoFlush;

		// Token: 0x04000C08 RID: 3080
		[FieldOffset(Offset = "0x31")]
		[Token(Token = "0x4000C08")]
		private bool haveWrittenPreamble;

		// Token: 0x04000C09 RID: 3081
		[FieldOffset(Offset = "0x32")]
		[Token(Token = "0x4000C09")]
		private bool closable;

		// Token: 0x04000C0A RID: 3082
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000C0A")]
		[NonSerialized]
		private Task _asyncWriteTask;

		// Token: 0x04000C0B RID: 3083
		[Token(Token = "0x4000C0B")]
		private static Encoding _UTF8NoBOM;
	}
}
