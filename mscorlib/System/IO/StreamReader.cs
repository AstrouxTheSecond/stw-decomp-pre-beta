using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>Implements a <see cref="T:System.IO.TextReader" /> that reads characters from a byte stream in a particular encoding.</summary>
	// Token: 0x0200028D RID: 653
	[Token(Token = "0x200028D")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class StreamReader : TextReader
	{
		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060016F3 RID: 5875 RVA: 0x0000FC18 File Offset: 0x0000DE18
		[Token(Token = "0x170002B4")]
		internal static int DefaultBufferSize
		{
			[Token(Token = "0x60016F3")]
			[Address(RVA = "0x7F6520", Offset = "0x7F5920", VA = "0x107F6520")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060016F4 RID: 5876 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016F4")]
		[Address(RVA = "0x7F4F10", Offset = "0x7F4310", VA = "0x107F4F10")]
		private void CheckAsyncTaskInProgress()
		{
		}

		// Token: 0x060016F5 RID: 5877 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016F5")]
		[Address(RVA = "0x7F64D0", Offset = "0x7F58D0", VA = "0x107F64D0")]
		internal StreamReader()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.StreamReader" /> class for the specified stream.</summary>
		/// <param name="stream">The stream to be read.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="stream" /> does not support reading.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="stream" /> is <see langword="null" />.</exception>
		// Token: 0x060016F6 RID: 5878 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016F6")]
		[Address(RVA = "0x7F6060", Offset = "0x7F5460", VA = "0x107F6060")]
		public StreamReader(Stream stream)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.StreamReader" /> class for the specified stream, with the specified byte order mark detection option.</summary>
		/// <param name="stream">The stream to be read.</param>
		/// <param name="detectEncodingFromByteOrderMarks">Indicates whether to look for byte order marks at the beginning of the file.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="stream" /> does not support reading.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="stream" /> is <see langword="null" />.</exception>
		// Token: 0x060016F7 RID: 5879 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016F7")]
		[Address(RVA = "0x7F60D0", Offset = "0x7F54D0", VA = "0x107F60D0")]
		public StreamReader(Stream stream, bool detectEncodingFromByteOrderMarks)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.StreamReader" /> class for the specified stream, with the specified character encoding.</summary>
		/// <param name="stream">The stream to be read.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="stream" /> does not support reading.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="stream" /> or <paramref name="encoding" /> is <see langword="null" />.</exception>
		// Token: 0x060016F8 RID: 5880 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016F8")]
		[Address(RVA = "0x7F62F0", Offset = "0x7F56F0", VA = "0x107F62F0")]
		public StreamReader(Stream stream, Encoding encoding)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.StreamReader" /> class for the specified stream based on the specified character encoding, byte order mark detection option, and buffer size, and optionally leaves the stream open.</summary>
		/// <param name="stream">The stream to read.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <param name="detectEncodingFromByteOrderMarks">
		///   <see langword="true" /> to look for byte order marks at the beginning of the file; otherwise, <see langword="false" />.</param>
		/// <param name="bufferSize">The minimum buffer size.</param>
		/// <param name="leaveOpen">
		///   <see langword="true" /> to leave the stream open after the <see cref="T:System.IO.StreamReader" /> object is disposed; otherwise, <see langword="false" />.</param>
		// Token: 0x060016F9 RID: 5881 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016F9")]
		[Address(RVA = "0x7F6140", Offset = "0x7F5540", VA = "0x107F6140")]
		public StreamReader(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize, bool leaveOpen)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.StreamReader" /> class for the specified file name.</summary>
		/// <param name="path">The complete file path to be read.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> is an empty string ("").</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The file cannot be found.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The specified path is invalid, such as being on an unmapped drive.</exception>
		/// <exception cref="T:System.IO.IOException">
		///   <paramref name="path" /> includes an incorrect or invalid syntax for file name, directory name, or volume label.</exception>
		// Token: 0x060016FA RID: 5882 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016FA")]
		[Address(RVA = "0x7F6280", Offset = "0x7F5680", VA = "0x107F6280")]
		public StreamReader(string path)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.StreamReader" /> class for the specified file name, with the specified byte order mark detection option.</summary>
		/// <param name="path">The complete file path to be read.</param>
		/// <param name="detectEncodingFromByteOrderMarks">Indicates whether to look for byte order marks at the beginning of the file.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> is an empty string ("").</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The file cannot be found.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The specified path is invalid, such as being on an unmapped drive.</exception>
		/// <exception cref="T:System.IO.IOException">
		///   <paramref name="path" /> includes an incorrect or invalid syntax for file name, directory name, or volume label.</exception>
		// Token: 0x060016FB RID: 5883 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016FB")]
		[Address(RVA = "0x7F5F60", Offset = "0x7F5360", VA = "0x107F5F60")]
		public StreamReader(string path, bool detectEncodingFromByteOrderMarks)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.StreamReader" /> class for the specified file name, with the specified character encoding.</summary>
		/// <param name="path">The complete file path to be read.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> is an empty string ("").</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> or <paramref name="encoding" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The file cannot be found.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The specified path is invalid, such as being on an unmapped drive.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="path" /> includes an incorrect or invalid syntax for file name, directory name, or volume label.</exception>
		// Token: 0x060016FC RID: 5884 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016FC")]
		[Address(RVA = "0x7F6000", Offset = "0x7F5400", VA = "0x107F6000")]
		public StreamReader(string path, Encoding encoding)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.StreamReader" /> class for the specified file name, with the specified character encoding, byte order mark detection option, and buffer size.</summary>
		/// <param name="path">The complete file path to be read.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <param name="detectEncodingFromByteOrderMarks">Indicates whether to look for byte order marks at the beginning of the file.</param>
		/// <param name="bufferSize">The minimum buffer size, in number of 16-bit characters.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> is an empty string ("").</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> or <paramref name="encoding" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The file cannot be found.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The specified path is invalid, such as being on an unmapped drive.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="path" /> includes an incorrect or invalid syntax for file name, directory name, or volume label.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="buffersize" /> is less than or equal to zero.</exception>
		// Token: 0x060016FD RID: 5885 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016FD")]
		[Address(RVA = "0x7F5FD0", Offset = "0x7F53D0", VA = "0x107F5FD0")]
		public StreamReader(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize)
		{
		}

		// Token: 0x060016FE RID: 5886 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016FE")]
		[Address(RVA = "0x7F6350", Offset = "0x7F5750", VA = "0x107F6350")]
		internal StreamReader(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize, bool checkHost)
		{
		}

		// Token: 0x060016FF RID: 5887 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016FF")]
		[Address(RVA = "0x7F53D0", Offset = "0x7F47D0", VA = "0x107F53D0")]
		private void Init(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize, bool leaveOpen)
		{
		}

		// Token: 0x06001700 RID: 5888 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001700")]
		[Address(RVA = "0x7F54B0", Offset = "0x7F48B0", VA = "0x107F54B0")]
		internal void Init(Stream stream)
		{
		}

		/// <summary>Closes the <see cref="T:System.IO.StreamReader" /> object and the underlying stream, and releases any system resources associated with the reader.</summary>
		// Token: 0x06001701 RID: 5889 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001701")]
		[Address(RVA = "0x7F4F90", Offset = "0x7F4390", VA = "0x107F4F90", Slot = "7")]
		public override void Close()
		{
		}

		/// <summary>Closes the underlying stream, releases the unmanaged resources used by the <see cref="T:System.IO.StreamReader" />, and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06001702 RID: 5890 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001702")]
		[Address(RVA = "0x7F52D0", Offset = "0x7F46D0", VA = "0x107F52D0", Slot = "8")]
		protected override void Dispose(bool disposing)
		{
		}

		/// <summary>Gets the current character encoding that the current <see cref="T:System.IO.StreamReader" /> object is using.</summary>
		/// <returns>The current character encoding used by the current reader. The value can be different after the first call to any <see cref="Overload:System.IO.StreamReader.Read" /> method of <see cref="T:System.IO.StreamReader" />, since encoding autodetection is not done until the first call to a <see cref="Overload:System.IO.StreamReader.Read" /> method.</returns>
		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06001703 RID: 5891 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002B5")]
		public virtual Encoding CurrentEncoding
		{
			[Token(Token = "0x6001703")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "14")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the underlying stream.</summary>
		/// <returns>The underlying stream.</returns>
		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06001704 RID: 5892 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002B6")]
		public virtual Stream BaseStream
		{
			[Token(Token = "0x6001704")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "15")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06001705 RID: 5893 RVA: 0x0000FC30 File Offset: 0x0000DE30
		[Token(Token = "0x170002B7")]
		internal bool LeaveOpen
		{
			[Token(Token = "0x6001705")]
			[Address(RVA = "0x7F6530", Offset = "0x7F5930", VA = "0x107F6530")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Returns the next available character but does not consume it.</summary>
		/// <returns>An integer representing the next character to be read, or -1 if there are no characters to be read or if the stream does not support seeking.</returns>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x06001706 RID: 5894 RVA: 0x0000FC48 File Offset: 0x0000DE48
		[Token(Token = "0x6001706")]
		[Address(RVA = "0x7F55C0", Offset = "0x7F49C0", VA = "0x107F55C0", Slot = "9")]
		public override int Peek()
		{
			return 0;
		}

		// Token: 0x06001707 RID: 5895 RVA: 0x0000FC60 File Offset: 0x0000DE60
		[Token(Token = "0x6001707")]
		[Address(RVA = "0x7F4FE0", Offset = "0x7F43E0", VA = "0x107F4FE0")]
		internal bool DataAvailable()
		{
			return default(bool);
		}

		/// <summary>Reads the next character from the input stream and advances the character position by one character.</summary>
		/// <returns>The next character from the input stream represented as an <see cref="T:System.Int32" /> object, or -1 if no more characters are available.</returns>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x06001708 RID: 5896 RVA: 0x0000FC78 File Offset: 0x0000DE78
		[Token(Token = "0x6001708")]
		[Address(RVA = "0x7F5C30", Offset = "0x7F5030", VA = "0x107F5C30", Slot = "10")]
		public override int Read()
		{
			return 0;
		}

		/// <summary>Reads a specified maximum of characters from the current stream into a buffer, beginning at the specified index.</summary>
		/// <param name="buffer">When this method returns, contains the specified character array with the values between <paramref name="index" /> and (index + count - 1) replaced by the characters read from the current source.</param>
		/// <param name="index">The index of <paramref name="buffer" /> at which to begin writing.</param>
		/// <param name="count">The maximum number of characters to read.</param>
		/// <returns>The number of characters that have been read, or 0 if at the end of the stream and no data was read. The number will be less than or equal to the <paramref name="count" /> parameter, depending on whether the data is available within the stream.</returns>
		/// <exception cref="T:System.ArgumentException">The buffer length minus <paramref name="index" /> is less than <paramref name="count" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs, such as the stream is closed.</exception>
		// Token: 0x06001709 RID: 5897 RVA: 0x0000FC90 File Offset: 0x0000DE90
		[Token(Token = "0x6001709")]
		[Address(RVA = "0x7F5CB0", Offset = "0x7F50B0", VA = "0x107F5CB0", Slot = "11")]
		public override int Read([In] [Out] char[] buffer, int index, int count)
		{
			return 0;
		}

		/// <summary>Reads all characters from the current position to the end of the stream.</summary>
		/// <returns>The rest of the stream as a string, from the current position to the end. If the current position is at the end of the stream, returns an empty string ("").</returns>
		/// <exception cref="T:System.OutOfMemoryException">There is insufficient memory to allocate a buffer for the returned string.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x0600170A RID: 5898 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600170A")]
		[Address(RVA = "0x7F5B70", Offset = "0x7F4F70", VA = "0x107F5B70", Slot = "12")]
		public override string ReadToEnd()
		{
			return null;
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600170B")]
		[Address(RVA = "0x7F4FB0", Offset = "0x7F43B0", VA = "0x107F4FB0")]
		private void CompressBuffer(int n)
		{
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600170C")]
		[Address(RVA = "0x7F5000", Offset = "0x7F4400", VA = "0x107F5000")]
		private void DetectEncoding()
		{
		}

		// Token: 0x0600170D RID: 5901 RVA: 0x0000FCA8 File Offset: 0x0000DEA8
		[Token(Token = "0x600170D")]
		[Address(RVA = "0x7F54D0", Offset = "0x7F48D0", VA = "0x107F54D0")]
		private bool IsPreamble()
		{
			return default(bool);
		}

		// Token: 0x0600170E RID: 5902 RVA: 0x0000FCC0 File Offset: 0x0000DEC0
		[Token(Token = "0x600170E")]
		[Address(RVA = "0x7F5840", Offset = "0x7F4C40", VA = "0x107F5840", Slot = "16")]
		internal virtual int ReadBuffer()
		{
			return 0;
		}

		// Token: 0x0600170F RID: 5903 RVA: 0x0000FCD8 File Offset: 0x0000DED8
		[Token(Token = "0x600170F")]
		[Address(RVA = "0x7F5640", Offset = "0x7F4A40", VA = "0x107F5640")]
		private int ReadBuffer(char[] userBuffer, int userOffset, int desiredChars, out bool readToUserBuffer)
		{
			return 0;
		}

		/// <summary>Reads a line of characters from the current stream and returns the data as a string.</summary>
		/// <returns>The next line from the input stream, or <see langword="null" /> if the end of the input stream is reached.</returns>
		/// <exception cref="T:System.OutOfMemoryException">There is insufficient memory to allocate a buffer for the returned string.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x06001710 RID: 5904 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001710")]
		[Address(RVA = "0x7F59B0", Offset = "0x7F4DB0", VA = "0x107F59B0", Slot = "13")]
		public override string ReadLine()
		{
			return null;
		}

		// Token: 0x06001711 RID: 5905 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001711")]
		[Address(RVA = "0x7F5E70", Offset = "0x7F5270", VA = "0x107F5E70")]
		static StreamReader()
		{
		}

		/// <summary>A <see cref="T:System.IO.StreamReader" /> object around an empty stream.</summary>
		// Token: 0x04000BEE RID: 3054
		[Token(Token = "0x4000BEE")]
		public new static readonly StreamReader Null;

		// Token: 0x04000BEF RID: 3055
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000BEF")]
		private Stream stream;

		// Token: 0x04000BF0 RID: 3056
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000BF0")]
		private Encoding encoding;

		// Token: 0x04000BF1 RID: 3057
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000BF1")]
		private Decoder decoder;

		// Token: 0x04000BF2 RID: 3058
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000BF2")]
		private byte[] byteBuffer;

		// Token: 0x04000BF3 RID: 3059
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000BF3")]
		private char[] charBuffer;

		// Token: 0x04000BF4 RID: 3060
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000BF4")]
		private byte[] _preamble;

		// Token: 0x04000BF5 RID: 3061
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000BF5")]
		private int charPos;

		// Token: 0x04000BF6 RID: 3062
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000BF6")]
		private int charLen;

		// Token: 0x04000BF7 RID: 3063
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000BF7")]
		private int byteLen;

		// Token: 0x04000BF8 RID: 3064
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000BF8")]
		private int bytePos;

		// Token: 0x04000BF9 RID: 3065
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000BF9")]
		private int _maxCharsPerBuffer;

		// Token: 0x04000BFA RID: 3066
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000BFA")]
		private bool _detectEncoding;

		// Token: 0x04000BFB RID: 3067
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BFB")]
		private bool _checkPreamble;

		// Token: 0x04000BFC RID: 3068
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BFC")]
		private bool _isBlocked;

		// Token: 0x04000BFD RID: 3069
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BFD")]
		private bool _closable;

		// Token: 0x04000BFE RID: 3070
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BFE")]
		[NonSerialized]
		private Task _asyncReadTask;

		// Token: 0x0200028E RID: 654
		[Token(Token = "0x200028E")]
		private class NullStreamReader : StreamReader
		{
			// Token: 0x06001712 RID: 5906 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001712")]
			[Address(RVA = "0x7F09E0", Offset = "0x7EFDE0", VA = "0x107F09E0")]
			internal NullStreamReader()
			{
			}

			// Token: 0x170002B8 RID: 696
			// (get) Token: 0x06001713 RID: 5907 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170002B8")]
			public override Stream BaseStream
			{
				[Token(Token = "0x6001713")]
				[Address(RVA = "0x7F0AA0", Offset = "0x7EFEA0", VA = "0x107F0AA0", Slot = "15")]
				get
				{
					return null;
				}
			}

			// Token: 0x170002B9 RID: 697
			// (get) Token: 0x06001714 RID: 5908 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170002B9")]
			public override Encoding CurrentEncoding
			{
				[Token(Token = "0x6001714")]
				[Address(RVA = "0x7F0AF0", Offset = "0x7EFEF0", VA = "0x107F0AF0", Slot = "14")]
				get
				{
					return null;
				}
			}

			// Token: 0x06001715 RID: 5909 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001715")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "8")]
			protected override void Dispose(bool disposing)
			{
			}

			// Token: 0x06001716 RID: 5910 RVA: 0x0000FCF0 File Offset: 0x0000DEF0
			[Token(Token = "0x6001716")]
			[Address(RVA = "0x3D55D0", Offset = "0x3D49D0", VA = "0x103D55D0", Slot = "9")]
			public override int Peek()
			{
				return 0;
			}

			// Token: 0x06001717 RID: 5911 RVA: 0x0000FD08 File Offset: 0x0000DF08
			[Token(Token = "0x6001717")]
			[Address(RVA = "0x3D55D0", Offset = "0x3D49D0", VA = "0x103D55D0", Slot = "10")]
			public override int Read()
			{
				return 0;
			}

			// Token: 0x06001718 RID: 5912 RVA: 0x0000FD20 File Offset: 0x0000DF20
			[Token(Token = "0x6001718")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "11")]
			public override int Read(char[] buffer, int index, int count)
			{
				return 0;
			}

			// Token: 0x06001719 RID: 5913 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6001719")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "13")]
			public override string ReadLine()
			{
				return null;
			}

			// Token: 0x0600171A RID: 5914 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x600171A")]
			[Address(RVA = "0x7F09B0", Offset = "0x7EFDB0", VA = "0x107F09B0", Slot = "12")]
			public override string ReadToEnd()
			{
				return null;
			}

			// Token: 0x0600171B RID: 5915 RVA: 0x0000FD38 File Offset: 0x0000DF38
			[Token(Token = "0x600171B")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "16")]
			internal override int ReadBuffer()
			{
				return 0;
			}
		}
	}
}
