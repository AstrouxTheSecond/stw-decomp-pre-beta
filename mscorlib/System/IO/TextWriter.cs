using System;
using System.Runtime.CompilerServices;
using System.Text;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>Represents a writer that can write a sequential series of characters. This class is abstract.</summary>
	// Token: 0x02000296 RID: 662
	[Token(Token = "0x2000296")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public abstract class TextWriter : MarshalByRefObject, IDisposable
	{
		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06001761 RID: 5985 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002C0")]
		private static string InitialNewLine
		{
			[Token(Token = "0x6001761")]
			[Address(RVA = "0x83E370", Offset = "0x83D770", VA = "0x1083E370")]
			get
			{
				return null;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.TextWriter" /> class.</summary>
		// Token: 0x06001762 RID: 5986 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001762")]
		[Address(RVA = "0x83E230", Offset = "0x83D630", VA = "0x1083E230")]
		protected TextWriter()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.TextWriter" /> class with the specified format provider.</summary>
		/// <param name="formatProvider">An <see cref="T:System.IFormatProvider" /> object that controls formatting.</param>
		// Token: 0x06001763 RID: 5987 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001763")]
		[Address(RVA = "0x83E2B0", Offset = "0x83D6B0", VA = "0x1083E2B0")]
		protected TextWriter(IFormatProvider formatProvider)
		{
		}

		/// <summary>Gets an object that controls formatting.</summary>
		/// <returns>An <see cref="T:System.IFormatProvider" /> object for a specific culture, or the formatting of the current culture if no other culture is specified.</returns>
		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06001764 RID: 5988 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002C1")]
		public virtual IFormatProvider FormatProvider
		{
			[Token(Token = "0x6001764")]
			[Address(RVA = "0x83E330", Offset = "0x83D730", VA = "0x1083E330", Slot = "7")]
			get
			{
				return null;
			}
		}

		/// <summary>Closes the current writer and releases any system resources associated with the writer.</summary>
		// Token: 0x06001765 RID: 5989 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001765")]
		[Address(RVA = "0x83D990", Offset = "0x83CD90", VA = "0x1083D990", Slot = "8")]
		public virtual void Close()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.IO.TextWriter" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06001766 RID: 5990 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001766")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "9")]
		protected virtual void Dispose(bool disposing)
		{
		}

		/// <summary>Releases all resources used by the <see cref="T:System.IO.TextWriter" /> object.</summary>
		// Token: 0x06001767 RID: 5991 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001767")]
		[Address(RVA = "0x83DA00", Offset = "0x83CE00", VA = "0x1083DA00", Slot = "6")]
		public void Dispose()
		{
		}

		/// <summary>Clears all buffers for the current writer and causes any buffered data to be written to the underlying device.</summary>
		// Token: 0x06001768 RID: 5992 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001768")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "10")]
		public virtual void Flush()
		{
		}

		/// <summary>When overridden in a derived class, returns the character encoding in which the output is written.</summary>
		/// <returns>The character encoding in which the output is written.</returns>
		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06001769 RID: 5993
		[Token(Token = "0x170002C2")]
		public abstract Encoding Encoding { [Token(Token = "0x6001769")] [Address(Slot = "11")] get; }

		/// <summary>Gets or sets the line terminator string used by the current <see langword="TextWriter" />.</summary>
		/// <returns>The line terminator string for the current <see langword="TextWriter" />.</returns>
		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x0600176A RID: 5994 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002C3")]
		public virtual string NewLine
		{
			[Token(Token = "0x600176A")]
			[Address(RVA = "0x83E380", Offset = "0x83D780", VA = "0x1083E380", Slot = "12")]
			get
			{
				return null;
			}
		}

		/// <summary>Creates a thread-safe wrapper around the specified <see langword="TextWriter" />.</summary>
		/// <param name="writer">The <see langword="TextWriter" /> to synchronize.</param>
		/// <returns>A thread-safe wrapper.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="writer" /> is <see langword="null" />.</exception>
		// Token: 0x0600176B RID: 5995 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600176B")]
		[Address(RVA = "0x83DA70", Offset = "0x83CE70", VA = "0x1083DA70")]
		public static TextWriter Synchronized(TextWriter writer)
		{
			return null;
		}

		/// <summary>Writes a character to the text string or stream.</summary>
		/// <param name="value">The character to write to the text stream.</param>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.IO.TextWriter" /> is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x0600176C RID: 5996 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600176C")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "13")]
		public virtual void Write(char value)
		{
		}

		/// <summary>Writes a character array to the text string or stream.</summary>
		/// <param name="buffer">The character array to write to the text stream.</param>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.IO.TextWriter" /> is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x0600176D RID: 5997 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600176D")]
		[Address(RVA = "0x83DFB0", Offset = "0x83D3B0", VA = "0x1083DFB0", Slot = "14")]
		public virtual void Write(char[] buffer)
		{
		}

		/// <summary>Writes a subarray of characters to the text string or stream.</summary>
		/// <param name="buffer">The character array to write data from.</param>
		/// <param name="index">The character position in the buffer at which to start retrieving data.</param>
		/// <param name="count">The number of characters to write.</param>
		/// <exception cref="T:System.ArgumentException">The buffer length minus <paramref name="index" /> is less than <paramref name="count" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="buffer" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.IO.TextWriter" /> is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x0600176E RID: 5998 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600176E")]
		[Address(RVA = "0x83DE40", Offset = "0x83D240", VA = "0x1083DE40", Slot = "15")]
		public virtual void Write(char[] buffer, int index, int count)
		{
		}

		/// <summary>Writes a string to the text string or stream.</summary>
		/// <param name="value">The string to write.</param>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.IO.TextWriter" /> is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x0600176F RID: 5999 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600176F")]
		[Address(RVA = "0x83DE10", Offset = "0x83D210", VA = "0x1083DE10", Slot = "16")]
		public virtual void Write(string value)
		{
		}

		/// <summary>Writes a line terminator to the text string or stream.</summary>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.IO.TextWriter" /> is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x06001770 RID: 6000 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001770")]
		[Address(RVA = "0x83DDF0", Offset = "0x83D1F0", VA = "0x1083DDF0", Slot = "17")]
		public virtual void WriteLine()
		{
		}

		/// <summary>Writes a character followed by a line terminator to the text string or stream.</summary>
		/// <param name="value">The character to write to the text stream.</param>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.IO.TextWriter" /> is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x06001771 RID: 6001 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001771")]
		[Address(RVA = "0x83DB50", Offset = "0x83CF50", VA = "0x1083DB50", Slot = "18")]
		public virtual void WriteLine(char value)
		{
		}

		/// <summary>Writes a subarray of characters followed by a line terminator to the text string or stream.</summary>
		/// <param name="buffer">The character array from which data is read.</param>
		/// <param name="index">The character position in <paramref name="buffer" /> at which to start reading data.</param>
		/// <param name="count">The maximum number of characters to write.</param>
		/// <exception cref="T:System.ArgumentException">The buffer length minus <paramref name="index" /> is less than <paramref name="count" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="buffer" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.IO.TextWriter" /> is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x06001772 RID: 6002 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001772")]
		[Address(RVA = "0x83DDB0", Offset = "0x83D1B0", VA = "0x1083DDB0", Slot = "19")]
		public virtual void WriteLine(char[] buffer, int index, int count)
		{
		}

		/// <summary>Writes a string followed by a line terminator to the text string or stream.</summary>
		/// <param name="value">The string to write. If <paramref name="value" /> is <see langword="null" />, only the line terminator is written.</param>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.IO.TextWriter" /> is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x06001773 RID: 6003 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001773")]
		[Address(RVA = "0x83DC20", Offset = "0x83D020", VA = "0x1083DC20", Slot = "20")]
		public virtual void WriteLine(string value)
		{
		}

		/// <summary>Writes a formatted string and a new line to the text string or stream, using the same semantics as the <see cref="M:System.String.Format(System.String,System.Object)" /> method.</summary>
		/// <param name="format">A composite format string.</param>
		/// <param name="arg0">The object to format and write.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="format" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.IO.TextWriter" /> is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is not a valid composite format string.  
		/// -or-  
		/// The index of a format item is less than 0 (zero), or greater than or equal to the number of objects to be formatted (which, for this method overload, is one).</exception>
		// Token: 0x06001774 RID: 6004 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001774")]
		[Address(RVA = "0x83DBE0", Offset = "0x83CFE0", VA = "0x1083DBE0", Slot = "21")]
		public virtual void WriteLine(string format, object arg0)
		{
		}

		/// <summary>Writes a formatted string and a new line to the text string or stream, using the same semantics as the <see cref="M:System.String.Format(System.String,System.Object,System.Object)" /> method.</summary>
		/// <param name="format">A composite format string.</param>
		/// <param name="arg0">The first object to format and write.</param>
		/// <param name="arg1">The second object to format and write.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="format" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.IO.TextWriter" /> is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is not a valid composite format string.  
		/// -or-  
		/// The index of a format item is less than 0 (zero), or greater than or equal to the number of objects to be formatted (which, for this method overload, is two).</exception>
		// Token: 0x06001775 RID: 6005 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001775")]
		[Address(RVA = "0x83DB90", Offset = "0x83CF90", VA = "0x1083DB90", Slot = "22")]
		public virtual void WriteLine(string format, object arg0, object arg1)
		{
		}

		// Token: 0x06001776 RID: 6006 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001776")]
		[Address(RVA = "0x83DFE0", Offset = "0x83D3E0", VA = "0x1083DFE0")]
		static TextWriter()
		{
		}

		/// <summary>Provides a <see langword="TextWriter" /> with no backing store that can be written to, but not read from.</summary>
		// Token: 0x04000C17 RID: 3095
		[Token(Token = "0x4000C17")]
		public static readonly TextWriter Null;

		// Token: 0x04000C18 RID: 3096
		[Token(Token = "0x4000C18")]
		[NonSerialized]
		private static Action<object> _WriteCharDelegate;

		// Token: 0x04000C19 RID: 3097
		[Token(Token = "0x4000C19")]
		[NonSerialized]
		private static Action<object> _WriteStringDelegate;

		// Token: 0x04000C1A RID: 3098
		[Token(Token = "0x4000C1A")]
		[NonSerialized]
		private static Action<object> _WriteCharArrayRangeDelegate;

		// Token: 0x04000C1B RID: 3099
		[Token(Token = "0x4000C1B")]
		[NonSerialized]
		private static Action<object> _WriteLineCharDelegate;

		// Token: 0x04000C1C RID: 3100
		[Token(Token = "0x4000C1C")]
		[NonSerialized]
		private static Action<object> _WriteLineStringDelegate;

		// Token: 0x04000C1D RID: 3101
		[Token(Token = "0x4000C1D")]
		[NonSerialized]
		private static Action<object> _WriteLineCharArrayRangeDelegate;

		// Token: 0x04000C1E RID: 3102
		[Token(Token = "0x4000C1E")]
		[NonSerialized]
		private static Action<object> _FlushDelegate;

		/// <summary>Stores the newline characters used for this <see langword="TextWriter" />.</summary>
		// Token: 0x04000C1F RID: 3103
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000C1F")]
		protected char[] CoreNewLine;

		// Token: 0x04000C20 RID: 3104
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000C20")]
		private IFormatProvider InternalFormatProvider;

		// Token: 0x02000297 RID: 663
		[Token(Token = "0x2000297")]
		[Serializable]
		private sealed class NullTextWriter : TextWriter
		{
			// Token: 0x06001777 RID: 6007 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001777")]
			[Address(RVA = "0x835350", Offset = "0x834750", VA = "0x10835350")]
			internal NullTextWriter()
			{
			}

			// Token: 0x170002C4 RID: 708
			// (get) Token: 0x06001778 RID: 6008 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170002C4")]
			public override Encoding Encoding
			{
				[Token(Token = "0x6001778")]
				[Address(RVA = "0x8353D0", Offset = "0x8347D0", VA = "0x108353D0", Slot = "11")]
				get
				{
					return null;
				}
			}

			// Token: 0x06001779 RID: 6009 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001779")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "15")]
			public override void Write(char[] buffer, int index, int count)
			{
			}

			// Token: 0x0600177A RID: 6010 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600177A")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "16")]
			public override void Write(string value)
			{
			}

			// Token: 0x0600177B RID: 6011 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600177B")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "17")]
			public override void WriteLine()
			{
			}

			// Token: 0x0600177C RID: 6012 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600177C")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "20")]
			public override void WriteLine(string value)
			{
			}
		}

		// Token: 0x02000298 RID: 664
		[Token(Token = "0x2000298")]
		[Serializable]
		internal sealed class SyncTextWriter : TextWriter, IDisposable
		{
			// Token: 0x0600177D RID: 6013 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600177D")]
			[Address(RVA = "0x83D310", Offset = "0x83C710", VA = "0x1083D310")]
			internal SyncTextWriter(TextWriter t)
			{
			}

			// Token: 0x170002C5 RID: 709
			// (get) Token: 0x0600177E RID: 6014 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170002C5")]
			public override Encoding Encoding
			{
				[Token(Token = "0x600177E")]
				[Address(RVA = "0x1F4830", Offset = "0x1F3C30", VA = "0x101F4830", Slot = "11")]
				get
				{
					return null;
				}
			}

			// Token: 0x170002C6 RID: 710
			// (get) Token: 0x0600177F RID: 6015 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170002C6")]
			public override IFormatProvider FormatProvider
			{
				[Token(Token = "0x600177F")]
				[Address(RVA = "0x1F4770", Offset = "0x1F3B70", VA = "0x101F4770", Slot = "7")]
				get
				{
					return null;
				}
			}

			// Token: 0x170002C7 RID: 711
			// (get) Token: 0x06001780 RID: 6016 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170002C7")]
			public override string NewLine
			{
				[Token(Token = "0x6001780")]
				[Address(RVA = "0x83D390", Offset = "0x83C790", VA = "0x1083D390", Slot = "12")]
				get
				{
					return null;
				}
			}

			// Token: 0x06001781 RID: 6017 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001781")]
			[Address(RVA = "0x1F47A0", Offset = "0x1F3BA0", VA = "0x101F47A0", Slot = "8")]
			public override void Close()
			{
			}

			// Token: 0x06001782 RID: 6018 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001782")]
			[Address(RVA = "0x83D170", Offset = "0x83C570", VA = "0x1083D170", Slot = "9")]
			protected override void Dispose(bool disposing)
			{
			}

			// Token: 0x06001783 RID: 6019 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001783")]
			[Address(RVA = "0x1F4800", Offset = "0x1F3C00", VA = "0x101F4800", Slot = "10")]
			public override void Flush()
			{
			}

			// Token: 0x06001784 RID: 6020 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001784")]
			[Address(RVA = "0x83D270", Offset = "0x83C670", VA = "0x1083D270", Slot = "13")]
			public override void Write(char value)
			{
			}

			// Token: 0x06001785 RID: 6021 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001785")]
			[Address(RVA = "0x3D1CF0", Offset = "0x3D10F0", VA = "0x103D1CF0", Slot = "14")]
			public override void Write(char[] buffer)
			{
			}

			// Token: 0x06001786 RID: 6022 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001786")]
			[Address(RVA = "0x83D2D0", Offset = "0x83C6D0", VA = "0x1083D2D0", Slot = "15")]
			public override void Write(char[] buffer, int index, int count)
			{
			}

			// Token: 0x06001787 RID: 6023 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001787")]
			[Address(RVA = "0x83D2A0", Offset = "0x83C6A0", VA = "0x1083D2A0", Slot = "16")]
			public override void Write(string value)
			{
			}

			// Token: 0x06001788 RID: 6024 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001788")]
			[Address(RVA = "0x1F4580", Offset = "0x1F3980", VA = "0x101F4580", Slot = "17")]
			public override void WriteLine()
			{
			}

			// Token: 0x06001789 RID: 6025 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001789")]
			[Address(RVA = "0x74E950", Offset = "0x74DD50", VA = "0x1074E950", Slot = "18")]
			public override void WriteLine(char value)
			{
			}

			// Token: 0x0600178A RID: 6026 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600178A")]
			[Address(RVA = "0x83D1C0", Offset = "0x83C5C0", VA = "0x1083D1C0", Slot = "19")]
			public override void WriteLine(char[] buffer, int index, int count)
			{
			}

			// Token: 0x0600178B RID: 6027 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600178B")]
			[Address(RVA = "0x1F4460", Offset = "0x1F3860", VA = "0x101F4460", Slot = "20")]
			public override void WriteLine(string value)
			{
			}

			// Token: 0x0600178C RID: 6028 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600178C")]
			[Address(RVA = "0x83D200", Offset = "0x83C600", VA = "0x1083D200", Slot = "21")]
			public override void WriteLine(string format, object arg0)
			{
			}

			// Token: 0x0600178D RID: 6029 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600178D")]
			[Address(RVA = "0x83D230", Offset = "0x83C630", VA = "0x1083D230", Slot = "22")]
			public override void WriteLine(string format, object arg0, object arg1)
			{
			}

			// Token: 0x04000C21 RID: 3105
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000C21")]
			private TextWriter _out;
		}

		// Token: 0x02000299 RID: 665
		[Token(Token = "0x2000299")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x0600178E RID: 6030 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x600178E")]
			[Address(RVA = "0x83E850", Offset = "0x83DC50", VA = "0x1083E850")]
			static <>c()
			{
			}

			// Token: 0x0600178F RID: 6031 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600178F")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06001790 RID: 6032 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001790")]
			[Address(RVA = "0x83E490", Offset = "0x83D890", VA = "0x1083E490")]
			internal void <.cctor>b__73_0(object state)
			{
			}

			// Token: 0x06001791 RID: 6033 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001791")]
			[Address(RVA = "0x83E510", Offset = "0x83D910", VA = "0x1083E510")]
			internal void <.cctor>b__73_1(object state)
			{
			}

			// Token: 0x06001792 RID: 6034 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001792")]
			[Address(RVA = "0x83E590", Offset = "0x83D990", VA = "0x1083E590")]
			internal void <.cctor>b__73_2(object state)
			{
			}

			// Token: 0x06001793 RID: 6035 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001793")]
			[Address(RVA = "0x83E610", Offset = "0x83DA10", VA = "0x1083E610")]
			internal void <.cctor>b__73_3(object state)
			{
			}

			// Token: 0x06001794 RID: 6036 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001794")]
			[Address(RVA = "0x83E690", Offset = "0x83DA90", VA = "0x1083E690")]
			internal void <.cctor>b__73_4(object state)
			{
			}

			// Token: 0x06001795 RID: 6037 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001795")]
			[Address(RVA = "0x83E710", Offset = "0x83DB10", VA = "0x1083E710")]
			internal void <.cctor>b__73_5(object state)
			{
			}

			// Token: 0x06001796 RID: 6038 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001796")]
			[Address(RVA = "0x83E790", Offset = "0x83DB90", VA = "0x1083E790")]
			internal void <.cctor>b__73_6(object state)
			{
			}

			// Token: 0x04000C22 RID: 3106
			[Token(Token = "0x4000C22")]
			public static readonly TextWriter.<>c <>9;
		}
	}
}
