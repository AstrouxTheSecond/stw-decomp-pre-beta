using System;
using System.Text;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>Reads primitive data types as binary values in a specific encoding.</summary>
	// Token: 0x0200026C RID: 620
	[Token(Token = "0x200026C")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class BinaryReader : IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.BinaryReader" /> class based on the specified stream and using UTF-8 encoding.</summary>
		/// <param name="input">The input stream.</param>
		/// <exception cref="T:System.ArgumentException">The stream does not support reading, is <see langword="null" />, or is already closed.</exception>
		// Token: 0x060015AF RID: 5551 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015AF")]
		[Address(RVA = "0x859AA0", Offset = "0x858EA0", VA = "0x10859AA0")]
		public BinaryReader(Stream input)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.BinaryReader" /> class based on the specified stream and character encoding.</summary>
		/// <param name="input">The input stream.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <exception cref="T:System.ArgumentException">The stream does not support reading, is <see langword="null" />, or is already closed.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="encoding" /> is <see langword="null" />.</exception>
		// Token: 0x060015B0 RID: 5552 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015B0")]
		[Address(RVA = "0x8598B0", Offset = "0x858CB0", VA = "0x108598B0")]
		public BinaryReader(Stream input, Encoding encoding)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.BinaryReader" /> class based on the specified stream and character encoding, and optionally leaves the stream open.</summary>
		/// <param name="input">The input stream.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <param name="leaveOpen">
		///   <see langword="true" /> to leave the stream open after the <see cref="T:System.IO.BinaryReader" /> object is disposed; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.ArgumentException">The stream does not support reading, is <see langword="null" />, or is already closed.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="encoding" /> or <paramref name="input" /> is <see langword="null" />.</exception>
		// Token: 0x060015B1 RID: 5553 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015B1")]
		[Address(RVA = "0x8598D0", Offset = "0x858CD0", VA = "0x108598D0")]
		public BinaryReader(Stream input, Encoding encoding, bool leaveOpen)
		{
		}

		/// <summary>Exposes access to the underlying stream of the <see cref="T:System.IO.BinaryReader" />.</summary>
		/// <returns>The underlying stream associated with the <see langword="BinaryReader" />.</returns>
		// Token: 0x1700028D RID: 653
		// (get) Token: 0x060015B2 RID: 5554 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700028D")]
		public virtual Stream BaseStream
		{
			[Token(Token = "0x60015B2")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Closes the current reader and the underlying stream.</summary>
		// Token: 0x060015B3 RID: 5555 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015B3")]
		[Address(RVA = "0x8583E0", Offset = "0x8577E0", VA = "0x108583E0", Slot = "6")]
		public virtual void Close()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.IO.BinaryReader" /> class and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x060015B4 RID: 5556 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015B4")]
		[Address(RVA = "0x858400", Offset = "0x857800", VA = "0x10858400", Slot = "7")]
		protected virtual void Dispose(bool disposing)
		{
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.IO.BinaryReader" /> class.</summary>
		// Token: 0x060015B5 RID: 5557 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015B5")]
		[Address(RVA = "0x8583E0", Offset = "0x8577E0", VA = "0x108583E0", Slot = "4")]
		public void Dispose()
		{
		}

		/// <summary>Reads characters from the underlying stream and advances the current position of the stream in accordance with the <see langword="Encoding" /> used and the specific character being read from the stream.</summary>
		/// <returns>The next character from the input stream, or -1 if no characters are currently available.</returns>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x060015B6 RID: 5558 RVA: 0x0000F5B8 File Offset: 0x0000D7B8
		[Token(Token = "0x60015B6")]
		[Address(RVA = "0x859880", Offset = "0x858C80", VA = "0x10859880", Slot = "8")]
		public virtual int Read()
		{
			return 0;
		}

		/// <summary>Reads a <see langword="Boolean" /> value from the current stream and advances the current position of the stream by one byte.</summary>
		/// <returns>
		///   <see langword="true" /> if the byte is nonzero; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.IO.EndOfStreamException">The end of the stream is reached.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x060015B7 RID: 5559 RVA: 0x0000F5D0 File Offset: 0x0000D7D0
		[Token(Token = "0x60015B7")]
		[Address(RVA = "0x858BC0", Offset = "0x857FC0", VA = "0x10858BC0", Slot = "9")]
		public virtual bool ReadBoolean()
		{
			return default(bool);
		}

		/// <summary>Reads the next byte from the current stream and advances the current position of the stream by one byte.</summary>
		/// <returns>The next byte read from the current stream.</returns>
		/// <exception cref="T:System.IO.EndOfStreamException">The end of the stream is reached.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x060015B8 RID: 5560 RVA: 0x0000F5E8 File Offset: 0x0000D7E8
		[Token(Token = "0x60015B8")]
		[Address(RVA = "0x858C10", Offset = "0x858010", VA = "0x10858C10", Slot = "10")]
		public virtual byte ReadByte()
		{
			return 0;
		}

		/// <summary>Reads a signed byte from this stream and advances the current position of the stream by one byte.</summary>
		/// <returns>A signed byte read from the current stream.</returns>
		/// <exception cref="T:System.IO.EndOfStreamException">The end of the stream is reached.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x060015B9 RID: 5561 RVA: 0x0000F600 File Offset: 0x0000D800
		[Token(Token = "0x60015B9")]
		[Address(RVA = "0x859370", Offset = "0x858770", VA = "0x10859370", Slot = "11")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public virtual sbyte ReadSByte()
		{
			return 0;
		}

		/// <summary>Reads the next character from the current stream and advances the current position of the stream in accordance with the <see langword="Encoding" /> used and the specific character being read from the stream.</summary>
		/// <returns>A character read from the current stream.</returns>
		/// <exception cref="T:System.IO.EndOfStreamException">The end of the stream is reached.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ArgumentException">A surrogate character was read.</exception>
		// Token: 0x060015BA RID: 5562 RVA: 0x0000F618 File Offset: 0x0000D818
		[Token(Token = "0x60015BA")]
		[Address(RVA = "0x858DA0", Offset = "0x8581A0", VA = "0x10858DA0", Slot = "12")]
		public virtual char ReadChar()
		{
			return '\0';
		}

		/// <summary>Reads a 2-byte signed integer from the current stream and advances the current position of the stream by two bytes.</summary>
		/// <returns>A 2-byte signed integer read from the current stream.</returns>
		/// <exception cref="T:System.IO.EndOfStreamException">The end of the stream is reached.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x060015BB RID: 5563 RVA: 0x0000F630 File Offset: 0x0000D830
		[Token(Token = "0x60015BB")]
		[Address(RVA = "0x859040", Offset = "0x858440", VA = "0x10859040", Slot = "13")]
		public virtual short ReadInt16()
		{
			return 0;
		}

		/// <summary>Reads a 2-byte unsigned integer from the current stream using little-endian encoding and advances the position of the stream by two bytes.</summary>
		/// <returns>A 2-byte unsigned integer read from this stream.</returns>
		/// <exception cref="T:System.IO.EndOfStreamException">The end of the stream is reached.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x060015BC RID: 5564 RVA: 0x0000F648 File Offset: 0x0000D848
		[Token(Token = "0x60015BC")]
		[Address(RVA = "0x859040", Offset = "0x858440", VA = "0x10859040", Slot = "14")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public virtual ushort ReadUInt16()
		{
			return 0;
		}

		/// <summary>Reads a 4-byte signed integer from the current stream and advances the current position of the stream by four bytes.</summary>
		/// <returns>A 4-byte signed integer read from the current stream.</returns>
		/// <exception cref="T:System.IO.EndOfStreamException">The end of the stream is reached.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x060015BD RID: 5565 RVA: 0x0000F660 File Offset: 0x0000D860
		[Token(Token = "0x60015BD")]
		[Address(RVA = "0x8590B0", Offset = "0x8584B0", VA = "0x108590B0", Slot = "15")]
		public virtual int ReadInt32()
		{
			return 0;
		}

		/// <summary>Reads a 4-byte unsigned integer from the current stream and advances the position of the stream by four bytes.</summary>
		/// <returns>A 4-byte unsigned integer read from this stream.</returns>
		/// <exception cref="T:System.IO.EndOfStreamException">The end of the stream is reached.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x060015BE RID: 5566 RVA: 0x0000F678 File Offset: 0x0000D878
		[Token(Token = "0x60015BE")]
		[Address(RVA = "0x859680", Offset = "0x858A80", VA = "0x10859680", Slot = "16")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public virtual uint ReadUInt32()
		{
			return 0U;
		}

		/// <summary>Reads an 8-byte signed integer from the current stream and advances the current position of the stream by eight bytes.</summary>
		/// <returns>An 8-byte signed integer read from the current stream.</returns>
		/// <exception cref="T:System.IO.EndOfStreamException">The end of the stream is reached.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x060015BF RID: 5567 RVA: 0x0000F690 File Offset: 0x0000D890
		[Token(Token = "0x60015BF")]
		[Address(RVA = "0x8591E0", Offset = "0x8585E0", VA = "0x108591E0", Slot = "17")]
		public virtual long ReadInt64()
		{
			return 0L;
		}

		/// <summary>Reads an 8-byte unsigned integer from the current stream and advances the position of the stream by eight bytes.</summary>
		/// <returns>An 8-byte unsigned integer read from this stream.</returns>
		/// <exception cref="T:System.IO.EndOfStreamException">The end of the stream is reached.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x060015C0 RID: 5568 RVA: 0x0000F6A8 File Offset: 0x0000D8A8
		[Token(Token = "0x60015C0")]
		[Address(RVA = "0x8591E0", Offset = "0x8585E0", VA = "0x108591E0", Slot = "18")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public virtual ulong ReadUInt64()
		{
			return 0UL;
		}

		/// <summary>Reads a 4-byte floating point value from the current stream and advances the current position of the stream by four bytes.</summary>
		/// <returns>A 4-byte floating point value read from the current stream.</returns>
		/// <exception cref="T:System.IO.EndOfStreamException">The end of the stream is reached.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x060015C1 RID: 5569 RVA: 0x0000F6C0 File Offset: 0x0000D8C0
		[Token(Token = "0x60015C1")]
		[Address(RVA = "0x8593C0", Offset = "0x8587C0", VA = "0x108593C0", Slot = "19")]
		public virtual float ReadSingle()
		{
			return 0f;
		}

		/// <summary>Reads an 8-byte floating point value from the current stream and advances the current position of the stream by eight bytes.</summary>
		/// <returns>An 8-byte floating point value read from the current stream.</returns>
		/// <exception cref="T:System.IO.EndOfStreamException">The end of the stream is reached.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x060015C2 RID: 5570 RVA: 0x0000F6D8 File Offset: 0x0000D8D8
		[Token(Token = "0x60015C2")]
		[Address(RVA = "0x859010", Offset = "0x858410", VA = "0x10859010", Slot = "20")]
		public virtual double ReadDouble()
		{
			return 0.0;
		}

		/// <summary>Reads a decimal value from the current stream and advances the current position of the stream by sixteen bytes.</summary>
		/// <returns>A decimal value read from the current stream.</returns>
		/// <exception cref="T:System.IO.EndOfStreamException">The end of the stream is reached.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x060015C3 RID: 5571 RVA: 0x0000F6F0 File Offset: 0x0000D8F0
		[Token(Token = "0x60015C3")]
		[Address(RVA = "0x858ED0", Offset = "0x8582D0", VA = "0x10858ED0", Slot = "21")]
		public virtual decimal ReadDecimal()
		{
			return 0m;
		}

		/// <summary>Reads a string from the current stream. The string is prefixed with the length, encoded as an integer seven bits at a time.</summary>
		/// <returns>The string being read.</returns>
		/// <exception cref="T:System.IO.EndOfStreamException">The end of the stream is reached.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x060015C4 RID: 5572 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60015C4")]
		[Address(RVA = "0x8593F0", Offset = "0x8587F0", VA = "0x108593F0", Slot = "22")]
		public virtual string ReadString()
		{
			return null;
		}

		// Token: 0x060015C5 RID: 5573 RVA: 0x0000F708 File Offset: 0x0000D908
		[Token(Token = "0x60015C5")]
		[Address(RVA = "0x8585A0", Offset = "0x8579A0", VA = "0x108585A0")]
		private int InternalReadChars(char[] buffer, int index, int count)
		{
			return 0;
		}

		// Token: 0x060015C6 RID: 5574 RVA: 0x0000F720 File Offset: 0x0000D920
		[Token(Token = "0x60015C6")]
		[Address(RVA = "0x858880", Offset = "0x857C80", VA = "0x10858880")]
		private int InternalReadOneChar()
		{
			return 0;
		}

		/// <summary>Reads the specified number of characters from the current stream, returns the data in a character array, and advances the current position in accordance with the <see langword="Encoding" /> used and the specific character being read from the stream.</summary>
		/// <param name="count">The number of characters to read.</param>
		/// <returns>A character array containing data read from the underlying stream. This might be less than the number of characters requested if the end of the stream is reached.</returns>
		/// <exception cref="T:System.ArgumentException">The number of decoded characters to read is greater than <paramref name="count" />. This can happen if a Unicode decoder returns fallback characters or a surrogate pair.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="count" /> is negative.</exception>
		// Token: 0x060015C7 RID: 5575 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60015C7")]
		[Address(RVA = "0x858DD0", Offset = "0x8581D0", VA = "0x10858DD0", Slot = "23")]
		public virtual char[] ReadChars(int count)
		{
			return null;
		}

		/// <summary>Reads the specified number of bytes from the stream, starting from a specified point in the byte array.</summary>
		/// <param name="buffer">The buffer to read data into.</param>
		/// <param name="index">The starting point in the buffer at which to begin reading into the buffer.</param>
		/// <param name="count">The number of bytes to read.</param>
		/// <returns>The number of bytes read into <paramref name="buffer" />. This might be less than the number of bytes requested if that many bytes are not available, or it might be zero if the end of the stream is reached.</returns>
		/// <exception cref="T:System.ArgumentException">The buffer length minus <paramref name="index" /> is less than <paramref name="count" />.  
		///  -or-  
		///  The number of decoded characters to read is greater than <paramref name="count" />. This can happen if a Unicode decoder returns fallback characters or a surrogate pair.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x060015C8 RID: 5576 RVA: 0x0000F738 File Offset: 0x0000D938
		[Token(Token = "0x60015C8")]
		[Address(RVA = "0x859720", Offset = "0x858B20", VA = "0x10859720", Slot = "24")]
		public virtual int Read(byte[] buffer, int index, int count)
		{
			return 0;
		}

		/// <summary>Reads the specified number of bytes from the current stream into a byte array and advances the current position by that number of bytes.</summary>
		/// <param name="count">The number of bytes to read. This value must be 0 or a non-negative number or an exception will occur.</param>
		/// <returns>A byte array containing data read from the underlying stream. This might be less than the number of bytes requested if the end of the stream is reached.</returns>
		/// <exception cref="T:System.ArgumentException">The number of decoded characters to read is greater than <paramref name="count" />. This can happen if a Unicode decoder returns fallback characters or a surrogate pair.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="count" /> is negative.</exception>
		// Token: 0x060015C9 RID: 5577 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60015C9")]
		[Address(RVA = "0x858C60", Offset = "0x858060", VA = "0x10858C60", Slot = "25")]
		public virtual byte[] ReadBytes(int count)
		{
			return null;
		}

		/// <summary>Fills the internal buffer with the specified number of bytes read from the stream.</summary>
		/// <param name="numBytes">The number of bytes to be read.</param>
		/// <exception cref="T:System.IO.EndOfStreamException">The end of the stream is reached before <paramref name="numBytes" /> could be read.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Requested <paramref name="numBytes" /> is larger than the internal buffer size.</exception>
		// Token: 0x060015CA RID: 5578 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015CA")]
		[Address(RVA = "0x858470", Offset = "0x857870", VA = "0x10858470", Slot = "26")]
		protected virtual void FillBuffer(int numBytes)
		{
		}

		/// <summary>Reads in a 32-bit integer in compressed format.</summary>
		/// <returns>A 32-bit integer in compressed format.</returns>
		/// <exception cref="T:System.IO.EndOfStreamException">The end of the stream is reached.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.FormatException">The stream is corrupted.</exception>
		// Token: 0x060015CB RID: 5579 RVA: 0x0000F750 File Offset: 0x0000D950
		[Token(Token = "0x60015CB")]
		[Address(RVA = "0x858B20", Offset = "0x857F20", VA = "0x10858B20")]
		protected internal int Read7BitEncodedInt()
		{
			return 0;
		}

		// Token: 0x04000B59 RID: 2905
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B59")]
		private Stream m_stream;

		// Token: 0x04000B5A RID: 2906
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000B5A")]
		private byte[] m_buffer;

		// Token: 0x04000B5B RID: 2907
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B5B")]
		private Decoder m_decoder;

		// Token: 0x04000B5C RID: 2908
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000B5C")]
		private byte[] m_charBytes;

		// Token: 0x04000B5D RID: 2909
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B5D")]
		private char[] m_singleChar;

		// Token: 0x04000B5E RID: 2910
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000B5E")]
		private char[] m_charBuffer;

		// Token: 0x04000B5F RID: 2911
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B5F")]
		private int m_maxCharsSize;

		// Token: 0x04000B60 RID: 2912
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000B60")]
		private bool m_2BytesPerChar;

		// Token: 0x04000B61 RID: 2913
		[FieldOffset(Offset = "0x25")]
		[Token(Token = "0x4000B61")]
		private bool m_isMemoryStream;

		// Token: 0x04000B62 RID: 2914
		[FieldOffset(Offset = "0x26")]
		[Token(Token = "0x4000B62")]
		private bool m_leaveOpen;
	}
}
