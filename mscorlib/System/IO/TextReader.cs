using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>Represents a reader that can read a sequential series of characters.</summary>
	// Token: 0x02000292 RID: 658
	[Token(Token = "0x2000292")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public abstract class TextReader : MarshalByRefObject, IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.TextReader" /> class.</summary>
		// Token: 0x06001747 RID: 5959 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001747")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected TextReader()
		{
		}

		/// <summary>Closes the <see cref="T:System.IO.TextReader" /> and releases any system resources associated with the <see langword="TextReader" />.</summary>
		// Token: 0x06001748 RID: 5960 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001748")]
		[Address(RVA = "0x83D3C0", Offset = "0x83C7C0", VA = "0x1083D3C0", Slot = "7")]
		public virtual void Close()
		{
		}

		/// <summary>Releases all resources used by the <see cref="T:System.IO.TextReader" /> object.</summary>
		// Token: 0x06001749 RID: 5961 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001749")]
		[Address(RVA = "0x83D430", Offset = "0x83C830", VA = "0x1083D430", Slot = "6")]
		public void Dispose()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.IO.TextReader" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x0600174A RID: 5962 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600174A")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "8")]
		protected virtual void Dispose(bool disposing)
		{
		}

		/// <summary>Reads the next character without changing the state of the reader or the character source. Returns the next available character without actually reading it from the reader.</summary>
		/// <returns>An integer representing the next character to be read, or -1 if no more characters are available or the reader does not support seeking.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.IO.TextReader" /> is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x0600174B RID: 5963 RVA: 0x0000FDB0 File Offset: 0x0000DFB0
		[Token(Token = "0x600174B")]
		[Address(RVA = "0x3D55D0", Offset = "0x3D49D0", VA = "0x103D55D0", Slot = "9")]
		public virtual int Peek()
		{
			return 0;
		}

		/// <summary>Reads the next character from the text reader and advances the character position by one character.</summary>
		/// <returns>The next character from the text reader, or -1 if no more characters are available. The default implementation returns -1.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.IO.TextReader" /> is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x0600174C RID: 5964 RVA: 0x0000FDC8 File Offset: 0x0000DFC8
		[Token(Token = "0x600174C")]
		[Address(RVA = "0x3D55D0", Offset = "0x3D49D0", VA = "0x103D55D0", Slot = "10")]
		public virtual int Read()
		{
			return 0;
		}

		/// <summary>Reads a specified maximum number of characters from the current reader and writes the data to a buffer, beginning at the specified index.</summary>
		/// <param name="buffer">When this method returns, contains the specified character array with the values between <paramref name="index" /> and (<paramref name="index" /> + <paramref name="count" /> - 1) replaced by the characters read from the current source.</param>
		/// <param name="index">The position in <paramref name="buffer" /> at which to begin writing.</param>
		/// <param name="count">The maximum number of characters to read. If the end of the reader is reached before the specified number of characters is read into the buffer, the method returns.</param>
		/// <returns>The number of characters that have been read. The number will be less than or equal to <paramref name="count" />, depending on whether the data is available within the reader. This method returns 0 (zero) if it is called when no more characters are left to read.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The buffer length minus <paramref name="index" /> is less than <paramref name="count" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.IO.TextReader" /> is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		// Token: 0x0600174D RID: 5965 RVA: 0x0000FDE0 File Offset: 0x0000DFE0
		[Token(Token = "0x600174D")]
		[Address(RVA = "0x83D650", Offset = "0x83CA50", VA = "0x1083D650", Slot = "11")]
		public virtual int Read([In] [Out] char[] buffer, int index, int count)
		{
			return 0;
		}

		/// <summary>Reads all characters from the current position to the end of the text reader and returns them as one string.</summary>
		/// <returns>A string that contains all characters from the current position to the end of the text reader.</returns>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.IO.TextReader" /> is closed.</exception>
		/// <exception cref="T:System.OutOfMemoryException">There is insufficient memory to allocate a buffer for the returned string.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The number of characters in the next line is larger than <see cref="F:System.Int32.MaxValue" /></exception>
		// Token: 0x0600174E RID: 5966 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600174E")]
		[Address(RVA = "0x83D590", Offset = "0x83C990", VA = "0x1083D590", Slot = "12")]
		public virtual string ReadToEnd()
		{
			return null;
		}

		/// <summary>Reads a line of characters from the text reader and returns the data as a string.</summary>
		/// <returns>The next line from the reader, or <see langword="null" /> if all characters have been read.</returns>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.OutOfMemoryException">There is insufficient memory to allocate a buffer for the returned string.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.IO.TextReader" /> is closed.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The number of characters in the next line is larger than <see cref="F:System.Int32.MaxValue" /></exception>
		// Token: 0x0600174F RID: 5967 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600174F")]
		[Address(RVA = "0x83D4A0", Offset = "0x83C8A0", VA = "0x1083D4A0", Slot = "13")]
		public virtual string ReadLine()
		{
			return null;
		}

		/// <summary>Creates a thread-safe wrapper around the specified <see langword="TextReader" />.</summary>
		/// <param name="reader">The <see langword="TextReader" /> to synchronize.</param>
		/// <returns>A thread-safe <see cref="T:System.IO.TextReader" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="reader" /> is <see langword="null" />.</exception>
		// Token: 0x06001750 RID: 5968 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001750")]
		[Address(RVA = "0x83D7B0", Offset = "0x83CBB0", VA = "0x1083D7B0")]
		public static TextReader Synchronized(TextReader reader)
		{
			return null;
		}

		// Token: 0x06001751 RID: 5969 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001751")]
		[Address(RVA = "0x83D880", Offset = "0x83CC80", VA = "0x1083D880")]
		static TextReader()
		{
		}

		// Token: 0x04000C12 RID: 3090
		[Token(Token = "0x4000C12")]
		[NonSerialized]
		private static Func<object, string> _ReadLineDelegate;

		// Token: 0x04000C13 RID: 3091
		[Token(Token = "0x4000C13")]
		[NonSerialized]
		private static Func<object, int> _ReadDelegate;

		/// <summary>Provides a <see langword="TextReader" /> with no data to read from.</summary>
		// Token: 0x04000C14 RID: 3092
		[Token(Token = "0x4000C14")]
		public static readonly TextReader Null;

		// Token: 0x02000293 RID: 659
		[Token(Token = "0x2000293")]
		[Serializable]
		private sealed class NullTextReader : TextReader
		{
			// Token: 0x06001752 RID: 5970 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001752")]
			[Address(RVA = "0x835300", Offset = "0x834700", VA = "0x10835300")]
			public NullTextReader()
			{
			}

			// Token: 0x06001753 RID: 5971 RVA: 0x0000FDF8 File Offset: 0x0000DFF8
			[Token(Token = "0x6001753")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "11")]
			public override int Read(char[] buffer, int index, int count)
			{
				return 0;
			}

			// Token: 0x06001754 RID: 5972 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6001754")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "13")]
			public override string ReadLine()
			{
				return null;
			}
		}

		// Token: 0x02000294 RID: 660
		[Token(Token = "0x2000294")]
		[Serializable]
		internal sealed class SyncTextReader : TextReader
		{
			// Token: 0x06001755 RID: 5973 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001755")]
			[Address(RVA = "0x83D110", Offset = "0x83C510", VA = "0x1083D110")]
			internal SyncTextReader(TextReader t)
			{
			}

			// Token: 0x06001756 RID: 5974 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001756")]
			[Address(RVA = "0x76F8B0", Offset = "0x76ECB0", VA = "0x1076F8B0", Slot = "7")]
			public override void Close()
			{
			}

			// Token: 0x06001757 RID: 5975 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001757")]
			[Address(RVA = "0x83D020", Offset = "0x83C420", VA = "0x1083D020", Slot = "8")]
			protected override void Dispose(bool disposing)
			{
			}

			// Token: 0x06001758 RID: 5976 RVA: 0x0000FE10 File Offset: 0x0000E010
			[Token(Token = "0x6001758")]
			[Address(RVA = "0x83D070", Offset = "0x83C470", VA = "0x1083D070", Slot = "9")]
			public override int Peek()
			{
				return 0;
			}

			// Token: 0x06001759 RID: 5977 RVA: 0x0000FE28 File Offset: 0x0000E028
			[Token(Token = "0x6001759")]
			[Address(RVA = "0x6786D0", Offset = "0x677AD0", VA = "0x106786D0", Slot = "10")]
			public override int Read()
			{
				return 0;
			}

			// Token: 0x0600175A RID: 5978 RVA: 0x0000FE40 File Offset: 0x0000E040
			[Token(Token = "0x600175A")]
			[Address(RVA = "0x83D0D0", Offset = "0x83C4D0", VA = "0x1083D0D0", Slot = "11")]
			public override int Read([In] [Out] char[] buffer, int index, int count)
			{
				return 0;
			}

			// Token: 0x0600175B RID: 5979 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x600175B")]
			[Address(RVA = "0x76F880", Offset = "0x76EC80", VA = "0x1076F880", Slot = "13")]
			public override string ReadLine()
			{
				return null;
			}

			// Token: 0x0600175C RID: 5980 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x600175C")]
			[Address(RVA = "0x83D0A0", Offset = "0x83C4A0", VA = "0x1083D0A0", Slot = "12")]
			public override string ReadToEnd()
			{
				return null;
			}

			// Token: 0x04000C15 RID: 3093
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000C15")]
			internal TextReader _in;
		}

		// Token: 0x02000295 RID: 661
		[Token(Token = "0x2000295")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x0600175D RID: 5981 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x600175D")]
			[Address(RVA = "0x83E800", Offset = "0x83DC00", VA = "0x1083E800")]
			static <>c()
			{
			}

			// Token: 0x0600175E RID: 5982 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600175E")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x0600175F RID: 5983 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x600175F")]
			[Address(RVA = "0x83E3A0", Offset = "0x83D7A0", VA = "0x1083E3A0")]
			internal string <.cctor>b__22_0(object state)
			{
				return null;
			}

			// Token: 0x06001760 RID: 5984 RVA: 0x0000FE58 File Offset: 0x0000E058
			[Token(Token = "0x6001760")]
			[Address(RVA = "0x83E410", Offset = "0x83D810", VA = "0x1083E410")]
			internal int <.cctor>b__22_1(object state)
			{
				return 0;
			}

			// Token: 0x04000C16 RID: 3094
			[Token(Token = "0x4000C16")]
			public static readonly TextReader.<>c <>9;
		}
	}
}
