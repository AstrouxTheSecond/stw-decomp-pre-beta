using System;
using System.Text;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>Implements a <see cref="T:System.IO.TextWriter" /> for writing information to a string. The information is stored in an underlying <see cref="T:System.Text.StringBuilder" />.</summary>
	// Token: 0x02000291 RID: 657
	[Token(Token = "0x2000291")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class StringWriter : TextWriter
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.StringWriter" /> class.</summary>
		// Token: 0x0600173C RID: 5948 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600173C")]
		[Address(RVA = "0x7F9620", Offset = "0x7F8A20", VA = "0x107F9620")]
		public StringWriter()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.StringWriter" /> class with the specified format control.</summary>
		/// <param name="formatProvider">An <see cref="T:System.IFormatProvider" /> object that controls formatting.</param>
		// Token: 0x0600173D RID: 5949 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600173D")]
		[Address(RVA = "0x7F9540", Offset = "0x7F8940", VA = "0x107F9540")]
		public StringWriter(IFormatProvider formatProvider)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.StringWriter" /> class that writes to the specified <see cref="T:System.Text.StringBuilder" />.</summary>
		/// <param name="sb">The <see cref="T:System.Text.StringBuilder" /> object to write to.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="sb" /> is <see langword="null" />.</exception>
		// Token: 0x0600173E RID: 5950 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600173E")]
		[Address(RVA = "0x7F9720", Offset = "0x7F8B20", VA = "0x107F9720")]
		public StringWriter(StringBuilder sb)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.StringWriter" /> class that writes to the specified <see cref="T:System.Text.StringBuilder" /> and has the specified format provider.</summary>
		/// <param name="sb">The <see cref="T:System.Text.StringBuilder" /> object to write to.</param>
		/// <param name="formatProvider">An <see cref="T:System.IFormatProvider" /> object that controls formatting.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="sb" /> is <see langword="null" />.</exception>
		// Token: 0x0600173F RID: 5951 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600173F")]
		[Address(RVA = "0x7F9810", Offset = "0x7F8C10", VA = "0x107F9810")]
		public StringWriter(StringBuilder sb, IFormatProvider formatProvider)
		{
		}

		/// <summary>Closes the current <see cref="T:System.IO.StringWriter" /> and the underlying stream.</summary>
		// Token: 0x06001740 RID: 5952 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001740")]
		[Address(RVA = "0x7F92F0", Offset = "0x7F86F0", VA = "0x107F92F0", Slot = "8")]
		public override void Close()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.IO.StringWriter" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06001741 RID: 5953 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001741")]
		[Address(RVA = "0x7F9310", Offset = "0x7F8710", VA = "0x107F9310", Slot = "9")]
		protected override void Dispose(bool disposing)
		{
		}

		/// <summary>Gets the <see cref="T:System.Text.Encoding" /> in which the output is written.</summary>
		/// <returns>The <see langword="Encoding" /> in which the output is written.</returns>
		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06001742 RID: 5954 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002BF")]
		public override Encoding Encoding
		{
			[Token(Token = "0x6001742")]
			[Address(RVA = "0x7F98B0", Offset = "0x7F8CB0", VA = "0x107F98B0", Slot = "11")]
			get
			{
				return null;
			}
		}

		/// <summary>Writes a character to the string.</summary>
		/// <param name="value">The character to write.</param>
		/// <exception cref="T:System.ObjectDisposedException">The writer is closed.</exception>
		// Token: 0x06001743 RID: 5955 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001743")]
		[Address(RVA = "0x7F9500", Offset = "0x7F8900", VA = "0x107F9500", Slot = "13")]
		public override void Write(char value)
		{
		}

		/// <summary>Writes a subarray of characters to the string.</summary>
		/// <param name="buffer">The character array to write data from.</param>
		/// <param name="index">The position in the buffer at which to start reading data.</param>
		/// <param name="count">The maximum number of characters to write.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.ArgumentException">(<paramref name="index" /> + <paramref name="count" />)&gt; <paramref name="buffer" />. <see langword="Length" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The writer is closed.</exception>
		// Token: 0x06001744 RID: 5956 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001744")]
		[Address(RVA = "0x7F9360", Offset = "0x7F8760", VA = "0x107F9360", Slot = "15")]
		public override void Write(char[] buffer, int index, int count)
		{
		}

		/// <summary>Writes a string to the current string.</summary>
		/// <param name="value">The string to write.</param>
		/// <exception cref="T:System.ObjectDisposedException">The writer is closed.</exception>
		// Token: 0x06001745 RID: 5957 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001745")]
		[Address(RVA = "0x7F94B0", Offset = "0x7F88B0", VA = "0x107F94B0", Slot = "16")]
		public override void Write(string value)
		{
		}

		/// <summary>Returns a string containing the characters written to the current <see langword="StringWriter" /> so far.</summary>
		/// <returns>The string containing the characters written to the current <see langword="StringWriter" />.</returns>
		// Token: 0x06001746 RID: 5958 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001746")]
		[Address(RVA = "0x7F9330", Offset = "0x7F8730", VA = "0x107F9330", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000C0F RID: 3087
		[Token(Token = "0x4000C0F")]
		private static UnicodeEncoding m_encoding;

		// Token: 0x04000C10 RID: 3088
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000C10")]
		private StringBuilder _sb;

		// Token: 0x04000C11 RID: 3089
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000C11")]
		private bool _isOpen;
	}
}
