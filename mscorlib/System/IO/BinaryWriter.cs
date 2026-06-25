using System;
using System.Runtime.Serialization;
using System.Text;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>Writes primitive types in binary to a stream and supports writing strings in a specific encoding.</summary>
	// Token: 0x0200026D RID: 621
	[Token(Token = "0x200026D")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class BinaryWriter : IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.BinaryWriter" /> class that writes to a stream.</summary>
		// Token: 0x060015CC RID: 5580 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015CC")]
		[Address(RVA = "0x85AA40", Offset = "0x859E40", VA = "0x1085AA40")]
		protected BinaryWriter()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.BinaryWriter" /> class based on the specified stream and character encoding.</summary>
		/// <param name="output">The output stream.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <exception cref="T:System.ArgumentException">The stream does not support writing or is already closed.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="output" /> or <paramref name="encoding" /> is <see langword="null" />.</exception>
		// Token: 0x060015CD RID: 5581 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015CD")]
		[Address(RVA = "0x85A930", Offset = "0x859D30", VA = "0x1085A930")]
		public BinaryWriter(Stream output, Encoding encoding)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.BinaryWriter" /> class based on the specified stream and character encoding, and optionally leaves the stream open.</summary>
		/// <param name="output">The output stream.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <param name="leaveOpen">
		///   <see langword="true" /> to leave the stream open after the <see cref="T:System.IO.BinaryWriter" /> object is disposed; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.ArgumentException">The stream does not support writing or is already closed.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="output" /> or <paramref name="encoding" /> is <see langword="null" />.</exception>
		// Token: 0x060015CE RID: 5582 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015CE")]
		[Address(RVA = "0x85A820", Offset = "0x859C20", VA = "0x1085A820")]
		public BinaryWriter(Stream output, Encoding encoding, bool leaveOpen)
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.IO.BinaryWriter" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x060015CF RID: 5583 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015CF")]
		[Address(RVA = "0x859AF0", Offset = "0x858EF0", VA = "0x10859AF0", Slot = "5")]
		protected virtual void Dispose(bool disposing)
		{
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.IO.BinaryWriter" /> class.</summary>
		// Token: 0x060015D0 RID: 5584 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015D0")]
		[Address(RVA = "0x54AAA0", Offset = "0x549EA0", VA = "0x1054AAA0", Slot = "4")]
		public void Dispose()
		{
		}

		/// <summary>Clears all buffers for the current writer and causes any buffered data to be written to the underlying device.</summary>
		// Token: 0x060015D1 RID: 5585 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015D1")]
		[Address(RVA = "0x2122F0", Offset = "0x2116F0", VA = "0x102122F0", Slot = "6")]
		public virtual void Flush()
		{
		}

		/// <summary>Writes a one-byte <see langword="Boolean" /> value to the current stream, with 0 representing <see langword="false" /> and 1 representing <see langword="true" />.</summary>
		/// <param name="value">The <see langword="Boolean" /> value to write (0 or 1).</param>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x060015D2 RID: 5586 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015D2")]
		[Address(RVA = "0x859F50", Offset = "0x859350", VA = "0x10859F50", Slot = "7")]
		public virtual void Write(bool value)
		{
		}

		/// <summary>Writes an unsigned byte to the current stream and advances the stream position by one byte.</summary>
		/// <param name="value">The unsigned byte to write.</param>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x060015D3 RID: 5587 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015D3")]
		[Address(RVA = "0x676D10", Offset = "0x676110", VA = "0x10676D10", Slot = "8")]
		public virtual void Write(byte value)
		{
		}

		/// <summary>Writes a byte array to the underlying stream.</summary>
		/// <param name="buffer">A byte array containing the data to write.</param>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		// Token: 0x060015D4 RID: 5588 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015D4")]
		[Address(RVA = "0x85A6C0", Offset = "0x859AC0", VA = "0x1085A6C0", Slot = "9")]
		public virtual void Write(byte[] buffer)
		{
		}

		/// <summary>Writes a region of a byte array to the current stream.</summary>
		/// <param name="buffer">A byte array containing the data to write.</param>
		/// <param name="index">The index of the first byte to read from <paramref name="buffer" /> and to write to the stream.</param>
		/// <param name="count">The number of bytes to read from <paramref name="buffer" /> and to write to the stream.</param>
		/// <exception cref="T:System.ArgumentException">The buffer length minus <paramref name="index" /> is less than <paramref name="count" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x060015D5 RID: 5589 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015D5")]
		[Address(RVA = "0x85A680", Offset = "0x859A80", VA = "0x1085A680", Slot = "10")]
		public virtual void Write(byte[] buffer, int index, int count)
		{
		}

		/// <summary>Writes a Unicode character to the current stream and advances the current position of the stream in accordance with the <see langword="Encoding" /> used and the specific characters being written to the stream.</summary>
		/// <param name="ch">The non-surrogate, Unicode character to write.</param>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="ch" /> is a single surrogate character.</exception>
		// Token: 0x060015D6 RID: 5590 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015D6")]
		[Address(RVA = "0x85A580", Offset = "0x859980", VA = "0x1085A580", Slot = "11")]
		public virtual void Write(char ch)
		{
		}

		/// <summary>Writes a character array to the current stream and advances the current position of the stream in accordance with the <see langword="Encoding" /> used and the specific characters being written to the stream.</summary>
		/// <param name="chars">A character array containing the data to write.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="chars" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x060015D7 RID: 5591 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015D7")]
		[Address(RVA = "0x859E00", Offset = "0x859200", VA = "0x10859E00", Slot = "12")]
		public virtual void Write(char[] chars)
		{
		}

		/// <summary>Writes an eight-byte floating-point value to the current stream and advances the stream position by eight bytes.</summary>
		/// <param name="value">The eight-byte floating-point value to write.</param>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x060015D8 RID: 5592 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015D8")]
		[Address(RVA = "0x859F00", Offset = "0x859300", VA = "0x10859F00", Slot = "13")]
		public virtual void Write(double value)
		{
		}

		/// <summary>Writes a two-byte signed integer to the current stream and advances the stream position by two bytes.</summary>
		/// <param name="value">The two-byte signed integer to write.</param>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x060015D9 RID: 5593 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015D9")]
		[Address(RVA = "0x859C10", Offset = "0x859010", VA = "0x10859C10", Slot = "14")]
		public virtual void Write(short value)
		{
		}

		/// <summary>Writes a two-byte unsigned integer to the current stream and advances the stream position by two bytes.</summary>
		/// <param name="value">The two-byte unsigned integer to write.</param>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x060015DA RID: 5594 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015DA")]
		[Address(RVA = "0x859BA0", Offset = "0x858FA0", VA = "0x10859BA0", Slot = "15")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public virtual void Write(ushort value)
		{
		}

		/// <summary>Writes a four-byte signed integer to the current stream and advances the stream position by four bytes.</summary>
		/// <param name="value">The four-byte signed integer to write.</param>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x060015DB RID: 5595 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015DB")]
		[Address(RVA = "0x859FA0", Offset = "0x8593A0", VA = "0x10859FA0", Slot = "16")]
		public virtual void Write(int value)
		{
		}

		/// <summary>Writes a four-byte unsigned integer to the current stream and advances the stream position by four bytes.</summary>
		/// <param name="value">The four-byte unsigned integer to write.</param>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x060015DC RID: 5596 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015DC")]
		[Address(RVA = "0x85A1E0", Offset = "0x8595E0", VA = "0x1085A1E0", Slot = "17")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public virtual void Write(uint value)
		{
		}

		/// <summary>Writes an eight-byte signed integer to the current stream and advances the stream position by eight bytes.</summary>
		/// <param name="value">The eight-byte signed integer to write.</param>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x060015DD RID: 5597 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015DD")]
		[Address(RVA = "0x859C80", Offset = "0x859080", VA = "0x10859C80", Slot = "18")]
		public virtual void Write(long value)
		{
		}

		/// <summary>Writes an eight-byte unsigned integer to the current stream and advances the stream position by eight bytes.</summary>
		/// <param name="value">The eight-byte unsigned integer to write.</param>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x060015DE RID: 5598 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015DE")]
		[Address(RVA = "0x85A060", Offset = "0x859460", VA = "0x1085A060", Slot = "19")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public virtual void Write(ulong value)
		{
		}

		/// <summary>Writes a four-byte floating-point value to the current stream and advances the stream position by four bytes.</summary>
		/// <param name="value">The four-byte floating-point value to write.</param>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x060015DF RID: 5599 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015DF")]
		[Address(RVA = "0x859EB0", Offset = "0x8592B0", VA = "0x10859EB0", Slot = "20")]
		public virtual void Write(float value)
		{
		}

		/// <summary>Writes a length-prefixed string to this stream in the current encoding of the <see cref="T:System.IO.BinaryWriter" />, and advances the current position of the stream in accordance with the encoding used and the specific characters being written to the stream.</summary>
		/// <param name="value">The value to write.</param>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x060015E0 RID: 5600 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015E0")]
		[Address(RVA = "0x85A2A0", Offset = "0x8596A0", VA = "0x1085A2A0", Slot = "21")]
		public virtual void Write(string value)
		{
		}

		/// <summary>Writes a 32-bit integer in a compressed format.</summary>
		/// <param name="value">The 32-bit integer to be written.</param>
		/// <exception cref="T:System.IO.EndOfStreamException">The end of the stream is reached.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.IO.IOException">The stream is closed.</exception>
		// Token: 0x060015E1 RID: 5601 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015E1")]
		[Address(RVA = "0x859B40", Offset = "0x858F40", VA = "0x10859B40")]
		protected void Write7BitEncodedInt(int value)
		{
		}

		// Token: 0x060015E2 RID: 5602 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60015E2")]
		[Address(RVA = "0x85A740", Offset = "0x859B40", VA = "0x1085A740")]
		static BinaryWriter()
		{
		}

		/// <summary>Specifies a <see cref="T:System.IO.BinaryWriter" /> with no backing store.</summary>
		// Token: 0x04000B63 RID: 2915
		[Token(Token = "0x4000B63")]
		public static readonly BinaryWriter Null;

		/// <summary>Holds the underlying stream.</summary>
		// Token: 0x04000B64 RID: 2916
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B64")]
		protected Stream OutStream;

		// Token: 0x04000B65 RID: 2917
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000B65")]
		private byte[] _buffer;

		// Token: 0x04000B66 RID: 2918
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B66")]
		private Encoding _encoding;

		// Token: 0x04000B67 RID: 2919
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000B67")]
		private Encoder _encoder;

		// Token: 0x04000B68 RID: 2920
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B68")]
		[OptionalField]
		private bool _leaveOpen;

		// Token: 0x04000B69 RID: 2921
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000B69")]
		private byte[] _largeByteBuffer;

		// Token: 0x04000B6A RID: 2922
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B6A")]
		private int _maxChars;
	}
}
