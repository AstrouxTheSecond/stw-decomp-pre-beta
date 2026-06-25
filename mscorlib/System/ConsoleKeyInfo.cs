using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Describes the console key that was pressed, including the character represented by the console key and the state of the SHIFT, ALT, and CTRL modifier keys.</summary>
	// Token: 0x020000C3 RID: 195
	[Token(Token = "0x20000C3")]
	[Serializable]
	public struct ConsoleKeyInfo
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ConsoleKeyInfo" /> structure using the specified character, console key, and modifier keys.</summary>
		/// <param name="keyChar">The Unicode character that corresponds to the <paramref name="key" /> parameter.</param>
		/// <param name="key">The console key that corresponds to the <paramref name="keyChar" /> parameter.</param>
		/// <param name="shift">
		///   <see langword="true" /> to indicate that a SHIFT key was pressed; otherwise, <see langword="false" />.</param>
		/// <param name="alt">
		///   <see langword="true" /> to indicate that an ALT key was pressed; otherwise, <see langword="false" />.</param>
		/// <param name="control">
		///   <see langword="true" /> to indicate that a CTRL key was pressed; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The numeric value of the <paramref name="key" /> parameter is less than 0 or greater than 255.</exception>
		// Token: 0x0600059E RID: 1438 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600059E")]
		[Address(RVA = "0x724280", Offset = "0x723680", VA = "0x10724280")]
		public ConsoleKeyInfo(char keyChar, ConsoleKey key, bool shift, bool alt, bool control)
		{
		}

		/// <summary>Gets the Unicode character represented by the current <see cref="T:System.ConsoleKeyInfo" /> object.</summary>
		/// <returns>An object that corresponds to the console key represented by the current <see cref="T:System.ConsoleKeyInfo" /> object.</returns>
		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x00004C68 File Offset: 0x00002E68
		[Token(Token = "0x17000094")]
		public char KeyChar
		{
			[Token(Token = "0x600059F")]
			[Address(RVA = "0x724330", Offset = "0x723730", VA = "0x10724330")]
			get
			{
				return '\0';
			}
		}

		/// <summary>Gets the console key represented by the current <see cref="T:System.ConsoleKeyInfo" /> object.</summary>
		/// <returns>A value that identifies the console key that was pressed.</returns>
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x00004C80 File Offset: 0x00002E80
		[Token(Token = "0x17000095")]
		public ConsoleKey Key
		{
			[Token(Token = "0x60005A0")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return (ConsoleKey)0;
			}
		}

		/// <summary>Gets a value indicating whether the specified object is equal to the current <see cref="T:System.ConsoleKeyInfo" /> object.</summary>
		/// <param name="value">An object to compare to the current <see cref="T:System.ConsoleKeyInfo" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is a <see cref="T:System.ConsoleKeyInfo" /> object and is equal to the current <see cref="T:System.ConsoleKeyInfo" /> object; otherwise, <see langword="false" />.</returns>
		// Token: 0x060005A1 RID: 1441 RVA: 0x00004C98 File Offset: 0x00002E98
		[Token(Token = "0x60005A1")]
		[Address(RVA = "0x7241A0", Offset = "0x7235A0", VA = "0x107241A0", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Gets a value indicating whether the specified <see cref="T:System.ConsoleKeyInfo" /> object is equal to the current <see cref="T:System.ConsoleKeyInfo" /> object.</summary>
		/// <param name="obj">An object to compare to the current <see cref="T:System.ConsoleKeyInfo" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is equal to the current <see cref="T:System.ConsoleKeyInfo" /> object; otherwise, <see langword="false" />.</returns>
		// Token: 0x060005A2 RID: 1442 RVA: 0x00004CB0 File Offset: 0x00002EB0
		[Token(Token = "0x60005A2")]
		[Address(RVA = "0x724240", Offset = "0x723640", VA = "0x10724240")]
		public bool Equals(ConsoleKeyInfo obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for the current <see cref="T:System.ConsoleKeyInfo" /> object.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060005A3 RID: 1443 RVA: 0x00004CC8 File Offset: 0x00002EC8
		[Token(Token = "0x60005A3")]
		[Address(RVA = "0x724270", Offset = "0x723670", VA = "0x10724270", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x040002C4 RID: 708
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40002C4")]
		private char _keyChar;

		// Token: 0x040002C5 RID: 709
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40002C5")]
		private ConsoleKey _key;

		// Token: 0x040002C6 RID: 710
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002C6")]
		private ConsoleModifiers _mods;
	}
}
