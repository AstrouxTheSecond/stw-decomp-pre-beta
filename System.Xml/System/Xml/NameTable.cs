using System;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Implements a single-threaded <see cref="T:System.Xml.XmlNameTable" />.</summary>
	// Token: 0x020000D0 RID: 208
	[Token(Token = "0x20000D0")]
	public class NameTable : XmlNameTable
	{
		/// <summary>Initializes a new instance of the <see langword="NameTable" /> class.</summary>
		// Token: 0x06000A7F RID: 2687 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A7F")]
		[Address(RVA = "0x3D1720", Offset = "0x3D0B20", VA = "0x103D1720")]
		public NameTable()
		{
		}

		/// <summary>Atomizes the specified string and adds it to the <see langword="NameTable" />.</summary>
		/// <param name="key">The string to add. </param>
		/// <returns>The atomized string or the existing string if it already exists in the <see langword="NameTable" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="key" /> is <see langword="null" />. </exception>
		// Token: 0x06000A80 RID: 2688 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A80")]
		[Address(RVA = "0x3D1200", Offset = "0x3D0600", VA = "0x103D1200", Slot = "6")]
		public override string Add(string key)
		{
			return null;
		}

		/// <summary>Atomizes the specified string and adds it to the <see langword="NameTable" />.</summary>
		/// <param name="key">The character array containing the string to add. </param>
		/// <param name="start">The zero-based index into the array specifying the first character of the string. </param>
		/// <param name="len">The number of characters in the string. </param>
		/// <returns>The atomized string or the existing string if one already exists in the <see langword="NameTable" />. If <paramref name="len" /> is zero, String.Empty is returned.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">0 &gt; <paramref name="start" />-or- 
		///         <paramref name="start" /> &gt;= <paramref name="key" />.Length -or- 
		///         <paramref name="len" /> &gt;= <paramref name="key" />.Length The above conditions do not cause an exception to be thrown if <paramref name="len" /> =0. </exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="len" /> &lt; 0. </exception>
		// Token: 0x06000A81 RID: 2689 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A81")]
		[Address(RVA = "0x3D1330", Offset = "0x3D0730", VA = "0x103D1330", Slot = "5")]
		public override string Add(char[] key, int start, int len)
		{
			return null;
		}

		/// <summary>Gets the atomized string with the specified value.</summary>
		/// <param name="value">The name to find. </param>
		/// <returns>The atomized string object or <see langword="null" /> if the string has not already been atomized.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="value" /> is <see langword="null" />. </exception>
		// Token: 0x06000A82 RID: 2690 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A82")]
		[Address(RVA = "0x3D1480", Offset = "0x3D0880", VA = "0x103D1480", Slot = "4")]
		public override string Get(string value)
		{
			return null;
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A83")]
		[Address(RVA = "0x3D1020", Offset = "0x3D0420", VA = "0x103D1020")]
		private string AddEntry(string str, int hashCode)
		{
			return null;
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A84")]
		[Address(RVA = "0x3D15A0", Offset = "0x3D09A0", VA = "0x103D15A0")]
		private void Grow()
		{
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x00005AF0 File Offset: 0x00003CF0
		[Token(Token = "0x6000A85")]
		[Address(RVA = "0x3D16A0", Offset = "0x3D0AA0", VA = "0x103D16A0")]
		private static bool TextEquals(string str1, char[] str2, int str2Start, int str2Length)
		{
			return default(bool);
		}

		// Token: 0x0400056A RID: 1386
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400056A")]
		private NameTable.Entry[] entries;

		// Token: 0x0400056B RID: 1387
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400056B")]
		private int count;

		// Token: 0x0400056C RID: 1388
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400056C")]
		private int mask;

		// Token: 0x0400056D RID: 1389
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400056D")]
		private int hashCodeRandomizer;

		// Token: 0x020000D1 RID: 209
		[Token(Token = "0x20000D1")]
		private class Entry
		{
			// Token: 0x06000A86 RID: 2694 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A86")]
			[Address(RVA = "0x2A1560", Offset = "0x2A0960", VA = "0x102A1560")]
			internal Entry(string str, int hashCode, NameTable.Entry next)
			{
			}

			// Token: 0x0400056E RID: 1390
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400056E")]
			internal string str;

			// Token: 0x0400056F RID: 1391
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400056F")]
			internal int hashCode;

			// Token: 0x04000570 RID: 1392
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000570")]
			internal NameTable.Entry next;
		}
	}
}
