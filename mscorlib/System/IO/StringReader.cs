using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>Implements a <see cref="T:System.IO.TextReader" /> that reads from a string.</summary>
	// Token: 0x02000290 RID: 656
	[Token(Token = "0x2000290")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class StringReader : TextReader
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.StringReader" /> class that reads from the specified string.</summary>
		/// <param name="s">The string to which the <see cref="T:System.IO.StringReader" /> should be initialized.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="s" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001734 RID: 5940 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001734")]
		[Address(RVA = "0x7F9150", Offset = "0x7F8550", VA = "0x107F9150")]
		public StringReader(string s)
		{
		}

		/// <summary>Closes the <see cref="T:System.IO.StringReader" />.</summary>
		// Token: 0x06001735 RID: 5941 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001735")]
		[Address(RVA = "0x7F4F90", Offset = "0x7F4390", VA = "0x107F4F90", Slot = "7")]
		public override void Close()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.IO.StringReader" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06001736 RID: 5942 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001736")]
		[Address(RVA = "0x7F8DE0", Offset = "0x7F81E0", VA = "0x107F8DE0", Slot = "8")]
		protected override void Dispose(bool disposing)
		{
		}

		/// <summary>Returns the next available character but does not consume it.</summary>
		/// <returns>An integer representing the next character to be read, or -1 if no more characters are available or the stream does not support seeking.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The current reader is closed.</exception>
		// Token: 0x06001737 RID: 5943 RVA: 0x0000FD68 File Offset: 0x0000DF68
		[Token(Token = "0x6001737")]
		[Address(RVA = "0x7F8E10", Offset = "0x7F8210", VA = "0x107F8E10", Slot = "9")]
		public override int Peek()
		{
			return 0;
		}

		/// <summary>Reads the next character from the input string and advances the character position by one character.</summary>
		/// <returns>The next character from the underlying string, or -1 if no more characters are available.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The current reader is closed.</exception>
		// Token: 0x06001738 RID: 5944 RVA: 0x0000FD80 File Offset: 0x0000DF80
		[Token(Token = "0x6001738")]
		[Address(RVA = "0x7F8F90", Offset = "0x7F8390", VA = "0x107F8F90", Slot = "10")]
		public override int Read()
		{
			return 0;
		}

		/// <summary>Reads a block of characters from the input string and advances the character position by <paramref name="count" />.</summary>
		/// <param name="buffer">When this method returns, contains the specified character array with the values between <paramref name="index" /> and (<paramref name="index" /> + <paramref name="count" /> - 1) replaced by the characters read from the current source.</param>
		/// <param name="index">The starting index in the buffer.</param>
		/// <param name="count">The number of characters to read.</param>
		/// <returns>The total number of characters read into the buffer. This can be less than the number of characters requested if that many characters are not currently available, or zero if the end of the underlying string has been reached.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The buffer length minus <paramref name="index" /> is less than <paramref name="count" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The current reader is closed.</exception>
		// Token: 0x06001739 RID: 5945 RVA: 0x0000FD98 File Offset: 0x0000DF98
		[Token(Token = "0x6001739")]
		[Address(RVA = "0x7F8FE0", Offset = "0x7F83E0", VA = "0x107F8FE0", Slot = "11")]
		public override int Read([In] [Out] char[] buffer, int index, int count)
		{
			return 0;
		}

		/// <summary>Reads all characters from the current position to the end of the string and returns them as a single string.</summary>
		/// <returns>The content from the current position to the end of the underlying string.</returns>
		/// <exception cref="T:System.OutOfMemoryException">There is insufficient memory to allocate a buffer for the returned string.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The current reader is closed.</exception>
		// Token: 0x0600173A RID: 5946 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600173A")]
		[Address(RVA = "0x7F8F40", Offset = "0x7F8340", VA = "0x107F8F40", Slot = "12")]
		public override string ReadToEnd()
		{
			return null;
		}

		/// <summary>Reads a line of characters from the current string and returns the data as a string.</summary>
		/// <returns>The next line from the current string, or <see langword="null" /> if the end of the string is reached.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The current reader is closed.</exception>
		/// <exception cref="T:System.OutOfMemoryException">There is insufficient memory to allocate a buffer for the returned string.</exception>
		// Token: 0x0600173B RID: 5947 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600173B")]
		[Address(RVA = "0x7F8E60", Offset = "0x7F8260", VA = "0x107F8E60", Slot = "13")]
		public override string ReadLine()
		{
			return null;
		}

		// Token: 0x04000C0C RID: 3084
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000C0C")]
		private string _s;

		// Token: 0x04000C0D RID: 3085
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000C0D")]
		private int _pos;

		// Token: 0x04000C0E RID: 3086
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000C0E")]
		private int _length;
	}
}
