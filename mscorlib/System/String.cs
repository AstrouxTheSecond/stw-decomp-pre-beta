using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents text as a sequence of UTF-16 code units.</summary>
	// Token: 0x02000131 RID: 305
	[Token(Token = "0x2000131")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x4BE80", Offset = "0x4B280")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x4BE80", Offset = "0x4B280")]
	[Serializable]
	public sealed class String : IComparable, ICloneable, IConvertible, IEnumerable, IComparable<string>, IEnumerable<char>, IEquatable<string>
	{
		/// <summary>Concatenates all the elements of a string array, using the specified separator between each element.</summary>
		/// <param name="separator">The string to use as a separator. <paramref name="separator" /> is included in the returned string only if <paramref name="value" /> has more than one element.</param>
		/// <param name="value">An array that contains the elements to concatenate.</param>
		/// <returns>A string that consists of the elements in <paramref name="value" /> delimited by the <paramref name="separator" /> string. If <paramref name="value" /> is an empty array, the method returns <see cref="F:System.String.Empty" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06000B01 RID: 2817 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B01")]
		[Address(RVA = "0xA408C0", Offset = "0xA3FCC0", VA = "0x10A408C0")]
		public static string Join(string separator, params string[] value)
		{
			return null;
		}

		/// <summary>Concatenates the specified elements of a string array, using the specified separator between each element.</summary>
		/// <param name="separator">The string to use as a separator. <paramref name="separator" /> is included in the returned string only if <paramref name="value" /> has more than one element.</param>
		/// <param name="value">An array that contains the elements to concatenate.</param>
		/// <param name="startIndex">The first element in <paramref name="value" /> to use.</param>
		/// <param name="count">The number of elements of <paramref name="value" /> to use.</param>
		/// <returns>A string that consists of the strings in <paramref name="value" /> delimited by the <paramref name="separator" /> string.  
		///  -or-  
		///  <see cref="F:System.String.Empty" /> if <paramref name="count" /> is zero, <paramref name="value" /> has no elements, or <paramref name="separator" /> and all the elements of <paramref name="value" /> are <see cref="F:System.String.Empty" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> or <paramref name="count" /> is less than 0.  
		/// -or-  
		/// <paramref name="startIndex" /> plus <paramref name="count" /> is greater than the number of elements in <paramref name="value" />.</exception>
		/// <exception cref="T:System.OutOfMemoryException">Out of memory.</exception>
		// Token: 0x06000B02 RID: 2818 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B02")]
		[Address(RVA = "0xA40930", Offset = "0xA3FD30", VA = "0x10A40930")]
		public static string Join(string separator, string[] value, int startIndex, int count)
		{
			return null;
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x00009CA8 File Offset: 0x00007EA8
		[Token(Token = "0x6000B03")]
		[Address(RVA = "0xA3BDA0", Offset = "0xA3B1A0", VA = "0x10A3BDA0")]
		private static int CompareOrdinalIgnoreCaseHelper(string strA, string strB)
		{
			return 0;
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x00009CC0 File Offset: 0x00007EC0
		[Token(Token = "0x6000B04")]
		[Address(RVA = "0xA3E6E0", Offset = "0xA3DAE0", VA = "0x10A3E6E0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
		private static bool EqualsHelper(string strA, string strB)
		{
			return default(bool);
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x00009CD8 File Offset: 0x00007ED8
		[Token(Token = "0x6000B05")]
		[Address(RVA = "0xA3BC30", Offset = "0xA3B030", VA = "0x10A3BC30")]
		private static int CompareOrdinalHelper(string strA, string strB)
		{
			return 0;
		}

		/// <summary>Determines whether this instance and a specified object, which must also be a <see cref="T:System.String" /> object, have the same value.</summary>
		/// <param name="obj">The string to compare to this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is a <see cref="T:System.String" /> and its value is the same as this instance; otherwise, <see langword="false" />.  If <paramref name="obj" /> is <see langword="null" />, the method returns <see langword="false" />.</returns>
		// Token: 0x06000B06 RID: 2822 RVA: 0x00009CF0 File Offset: 0x00007EF0
		[Token(Token = "0x6000B06")]
		[Address(RVA = "0xA3EA00", Offset = "0xA3DE00", VA = "0x10A3EA00", Slot = "0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Determines whether this instance and another specified <see cref="T:System.String" /> object have the same value.</summary>
		/// <param name="value">The string to compare to this instance.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the <paramref name="value" /> parameter is the same as the value of this instance; otherwise, <see langword="false" />. If <paramref name="value" /> is <see langword="null" />, the method returns <see langword="false" />.</returns>
		// Token: 0x06000B07 RID: 2823 RVA: 0x00009D08 File Offset: 0x00007F08
		[Token(Token = "0x6000B07")]
		[Address(RVA = "0xA3EBA0", Offset = "0xA3DFA0", VA = "0x10A3EBA0", Slot = "26")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
		public bool Equals(string value)
		{
			return default(bool);
		}

		/// <summary>Determines whether this string and a specified <see cref="T:System.String" /> object have the same value. A parameter specifies the culture, case, and sort rules used in the comparison.</summary>
		/// <param name="value">The string to compare to this instance.</param>
		/// <param name="comparisonType">One of the enumeration values that specifies how the strings will be compared.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the <paramref name="value" /> parameter is the same as this string; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="comparisonType" /> is not a <see cref="T:System.StringComparison" /> value.</exception>
		// Token: 0x06000B08 RID: 2824 RVA: 0x00009D20 File Offset: 0x00007F20
		[Token(Token = "0x6000B08")]
		[Address(RVA = "0xA3EC20", Offset = "0xA3E020", VA = "0x10A3EC20")]
		public bool Equals(string value, StringComparison comparisonType)
		{
			return default(bool);
		}

		/// <summary>Determines whether two specified <see cref="T:System.String" /> objects have the same value.</summary>
		/// <param name="a">The first string to compare, or <see langword="null" />.</param>
		/// <param name="b">The second string to compare, or <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if the value of <paramref name="a" /> is the same as the value of <paramref name="b" />; otherwise, <see langword="false" />. If both <paramref name="a" /> and <paramref name="b" /> are <see langword="null" />, the method returns <see langword="true" />.</returns>
		// Token: 0x06000B09 RID: 2825 RVA: 0x00009D38 File Offset: 0x00007F38
		[Token(Token = "0x6000B09")]
		[Address(RVA = "0xA3EB60", Offset = "0xA3DF60", VA = "0x10A3EB60")]
		public static bool Equals(string a, string b)
		{
			return default(bool);
		}

		/// <summary>Determines whether two specified <see cref="T:System.String" /> objects have the same value. A parameter specifies the culture, case, and sort rules used in the comparison.</summary>
		/// <param name="a">The first string to compare, or <see langword="null" />.</param>
		/// <param name="b">The second string to compare, or <see langword="null" />.</param>
		/// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the <paramref name="a" /> parameter is equal to the value of the <paramref name="b" /> parameter; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="comparisonType" /> is not a <see cref="T:System.StringComparison" /> value.</exception>
		// Token: 0x06000B0A RID: 2826 RVA: 0x00009D50 File Offset: 0x00007F50
		[Token(Token = "0x6000B0A")]
		[Address(RVA = "0xA3E7E0", Offset = "0xA3DBE0", VA = "0x10A3E7E0")]
		public static bool Equals(string a, string b, StringComparison comparisonType)
		{
			return default(bool);
		}

		/// <summary>Determines whether two specified strings have the same value.</summary>
		/// <param name="a">The first string to compare, or <see langword="null" />.</param>
		/// <param name="b">The second string to compare, or <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if the value of <paramref name="a" /> is the same as the value of <paramref name="b" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000B0B RID: 2827 RVA: 0x00009D68 File Offset: 0x00007F68
		[Token(Token = "0x6000B0B")]
		[Address(RVA = "0xA3EB60", Offset = "0xA3DF60", VA = "0x10A3EB60")]
		public static bool operator ==(string a, string b)
		{
			return default(bool);
		}

		/// <summary>Determines whether two specified strings have different values.</summary>
		/// <param name="a">The first string to compare, or <see langword="null" />.</param>
		/// <param name="b">The second string to compare, or <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if the value of <paramref name="a" /> is different from the value of <paramref name="b" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000B0C RID: 2828 RVA: 0x00009D80 File Offset: 0x00007F80
		[Token(Token = "0x6000B0C")]
		[Address(RVA = "0xA43CB0", Offset = "0xA430B0", VA = "0x10A43CB0")]
		public static bool operator !=(string a, string b)
		{
			return default(bool);
		}

		/// <summary>Gets the <see cref="T:System.Char" /> object at a specified position in the current <see cref="T:System.String" /> object.</summary>
		/// <param name="index">A position in the current string.</param>
		/// <returns>The object at position <paramref name="index" />.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">
		///   <paramref name="index" /> is greater than or equal to the length of this object or less than zero.</exception>
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000B0D RID: 2829 RVA: 0x00009D98 File Offset: 0x00007F98
		[Token(Token = "0x170000E3")]
		public char Chars
		{
			[Token(Token = "0x6000B0D")]
			[Address(RVA = "0xA43A20", Offset = "0xA42E20", VA = "0x10A43A20")]
			get
			{
				return '\0';
			}
		}

		/// <summary>Copies a specified number of characters from a specified position in this instance to a specified position in an array of Unicode characters.</summary>
		/// <param name="sourceIndex">The index of the first character in this instance to copy.</param>
		/// <param name="destination">An array of Unicode characters to which characters in this instance are copied.</param>
		/// <param name="destinationIndex">The index in <paramref name="destination" /> at which the copy operation begins.</param>
		/// <param name="count">The number of characters in this instance to copy to <paramref name="destination" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="destination" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="sourceIndex" />, <paramref name="destinationIndex" />, or <paramref name="count" /> is negative  
		/// -or-  
		/// <paramref name="sourceIndex" /> does not identify a position in the current instance.  
		/// -or-  
		/// <paramref name="destinationIndex" /> does not identify a valid index in the <paramref name="destination" /> array.  
		/// -or-  
		/// <paramref name="count" /> is greater than the length of the substring from <paramref name="sourceIndex" /> to the end of this instance  
		/// -or-  
		/// <paramref name="count" /> is greater than the length of the subarray from <paramref name="destinationIndex" /> to the end of the <paramref name="destination" /> array.</exception>
		// Token: 0x06000B0E RID: 2830 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B0E")]
		[Address(RVA = "0xA3D680", Offset = "0xA3CA80", VA = "0x10A3D680")]
		public void CopyTo(int sourceIndex, char[] destination, int destinationIndex, int count)
		{
		}

		/// <summary>Copies the characters in this instance to a Unicode character array.</summary>
		/// <returns>A Unicode character array whose elements are the individual characters of this instance. If this instance is an empty string, the returned array is empty and has a zero length.</returns>
		// Token: 0x06000B0F RID: 2831 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B0F")]
		[Address(RVA = "0xA42F60", Offset = "0xA42360", VA = "0x10A42F60")]
		public char[] ToCharArray()
		{
			return null;
		}

		/// <summary>Copies the characters in a specified substring in this instance to a Unicode character array.</summary>
		/// <param name="startIndex">The starting position of a substring in this instance.</param>
		/// <param name="length">The length of the substring in this instance.</param>
		/// <returns>A Unicode character array whose elements are the <paramref name="length" /> number of characters in this instance starting from character position <paramref name="startIndex" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> or <paramref name="length" /> is less than zero.  
		/// -or-  
		/// <paramref name="startIndex" /> plus <paramref name="length" /> is greater than the length of this instance.</exception>
		// Token: 0x06000B10 RID: 2832 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B10")]
		[Address(RVA = "0xA42E60", Offset = "0xA42260", VA = "0x10A42E60")]
		public char[] ToCharArray(int startIndex, int length)
		{
			return null;
		}

		/// <summary>Indicates whether the specified string is <see langword="null" /> or an empty string ("").</summary>
		/// <param name="value">The string to test.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="value" /> parameter is <see langword="null" /> or an empty string (""); otherwise, <see langword="false" />.</returns>
		// Token: 0x06000B11 RID: 2833 RVA: 0x00009DB0 File Offset: 0x00007FB0
		[Token(Token = "0x6000B11")]
		[Address(RVA = "0x54BB40", Offset = "0x54AF40", VA = "0x1054BB40")]
		public static bool IsNullOrEmpty(string value)
		{
			return default(bool);
		}

		/// <summary>Indicates whether a specified string is <see langword="null" />, empty, or consists only of white-space characters.</summary>
		/// <param name="value">The string to test.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="value" /> parameter is <see langword="null" /> or <see cref="F:System.String.Empty" />, or if <paramref name="value" /> consists exclusively of white-space characters.</returns>
		// Token: 0x06000B12 RID: 2834 RVA: 0x00009DC8 File Offset: 0x00007FC8
		[Token(Token = "0x6000B12")]
		[Address(RVA = "0xA407F0", Offset = "0xA3FBF0", VA = "0x10A407F0")]
		public static bool IsNullOrWhiteSpace(string value)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this string.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000B13 RID: 2835 RVA: 0x00009DE0 File Offset: 0x00007FE0
		[Token(Token = "0x6000B13")]
		[Address(RVA = "0xA3F6C0", Offset = "0xA3EAC0", VA = "0x10A3F6C0", Slot = "2")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x00009DF8 File Offset: 0x00007FF8
		[Token(Token = "0x6000B14")]
		[Address(RVA = "0xA3F6C0", Offset = "0xA3EAC0", VA = "0x10A3F6C0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
		internal int GetLegacyNonRandomizedHashCode()
		{
			return 0;
		}

		/// <summary>Splits a string into substrings that are based on the characters in an array.</summary>
		/// <param name="separator">A character array that delimits the substrings in this string, an empty array that contains no delimiters, or <see langword="null" />.</param>
		/// <returns>An array whose elements contain the substrings from this instance that are delimited by one or more characters in <paramref name="separator" />. For more information, see the Remarks section.</returns>
		// Token: 0x06000B15 RID: 2837 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B15")]
		[Address(RVA = "0xA42480", Offset = "0xA41880", VA = "0x10A42480")]
		public string[] Split(params char[] separator)
		{
			return null;
		}

		/// <summary>Splits a string into substrings based on the characters in an array. You can specify whether the substrings include empty array elements.</summary>
		/// <param name="separator">A character array that delimits the substrings in this string, an empty array that contains no delimiters, or <see langword="null" />.</param>
		/// <param name="options">
		///   <see cref="F:System.StringSplitOptions.RemoveEmptyEntries" /> to omit empty array elements from the array returned; or <see cref="F:System.StringSplitOptions.None" /> to include empty array elements in the array returned.</param>
		/// <returns>An array whose elements contain the substrings in this string that are delimited by one or more characters in <paramref name="separator" />. For more information, see the Remarks section.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="options" /> is not one of the <see cref="T:System.StringSplitOptions" /> values.</exception>
		// Token: 0x06000B16 RID: 2838 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B16")]
		[Address(RVA = "0xA424A0", Offset = "0xA418A0", VA = "0x10A424A0")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public string[] Split(char[] separator, StringSplitOptions options)
		{
			return null;
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B17")]
		[Address(RVA = "0xA422C0", Offset = "0xA416C0", VA = "0x10A422C0")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		internal string[] SplitInternal(char[] separator, int count, StringSplitOptions options)
		{
			return null;
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B18")]
		[Address(RVA = "0xA40350", Offset = "0xA3F750", VA = "0x10A40350")]
		private string[] InternalSplitKeepEmptyEntries(int[] sepList, int[] lengthList, int numReplaces, int count)
		{
			return null;
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B19")]
		[Address(RVA = "0xA40510", Offset = "0xA3F910", VA = "0x10A40510")]
		private string[] InternalSplitOmitEmptyEntries(int[] sepList, int[] lengthList, int numReplaces, int count)
		{
			return null;
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x00009E10 File Offset: 0x00008010
		[Token(Token = "0x6000B1A")]
		[Address(RVA = "0xA413A0", Offset = "0xA407A0", VA = "0x10A413A0")]
		private int MakeSeparatorList(char[] separator, ref int[] sepList)
		{
			return 0;
		}

		/// <summary>Retrieves a substring from this instance. The substring starts at a specified character position and continues to the end of the string.</summary>
		/// <param name="startIndex">The zero-based starting character position of a substring in this instance.</param>
		/// <returns>A string that is equivalent to the substring that begins at <paramref name="startIndex" /> in this instance, or <see cref="F:System.String.Empty" /> if <paramref name="startIndex" /> is equal to the length of this instance.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is less than zero or greater than the length of this instance.</exception>
		// Token: 0x06000B1B RID: 2843 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B1B")]
		[Address(RVA = "0xA42790", Offset = "0xA41B90", VA = "0x10A42790")]
		public string Substring(int startIndex)
		{
			return null;
		}

		/// <summary>Retrieves a substring from this instance. The substring starts at a specified character position and has a specified length.</summary>
		/// <param name="startIndex">The zero-based starting character position of a substring in this instance.</param>
		/// <param name="length">The number of characters in the substring.</param>
		/// <returns>A string that is equivalent to the substring of length <paramref name="length" /> that begins at <paramref name="startIndex" /> in this instance, or <see cref="F:System.String.Empty" /> if <paramref name="startIndex" /> is equal to the length of this instance and <paramref name="length" /> is zero.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> plus <paramref name="length" /> indicates a position not within this instance.  
		/// -or-  
		/// <paramref name="startIndex" /> or <paramref name="length" /> is less than zero.</exception>
		// Token: 0x06000B1C RID: 2844 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B1C")]
		[Address(RVA = "0xA427B0", Offset = "0xA41BB0", VA = "0x10A427B0")]
		public string Substring(int startIndex, int length)
		{
			return null;
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B1D")]
		[Address(RVA = "0xA40770", Offset = "0xA3FB70", VA = "0x10A40770")]
		private string InternalSubString(int startIndex, int length)
		{
			return null;
		}

		/// <summary>Removes all leading and trailing occurrences of a set of characters specified in an array from the current <see cref="T:System.String" /> object.</summary>
		/// <param name="trimChars">An array of Unicode characters to remove, or <see langword="null" />.</param>
		/// <returns>The string that remains after all occurrences of the characters in the <paramref name="trimChars" /> parameter are removed from the start and end of the current string. If <paramref name="trimChars" /> is <see langword="null" /> or an empty array, white-space characters are removed instead. If no characters can be trimmed from the current instance, the method returns the current instance unchanged.</returns>
		// Token: 0x06000B1E RID: 2846 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B1E")]
		[Address(RVA = "0xA43850", Offset = "0xA42C50", VA = "0x10A43850")]
		public string Trim(params char[] trimChars)
		{
			return null;
		}

		/// <summary>Removes all leading occurrences of a set of characters specified in an array from the current <see cref="T:System.String" /> object.</summary>
		/// <param name="trimChars">An array of Unicode characters to remove, or <see langword="null" />.</param>
		/// <returns>The string that remains after all occurrences of characters in the <paramref name="trimChars" /> parameter are removed from the start of the current string. If <paramref name="trimChars" /> is <see langword="null" /> or an empty array, white-space characters are removed instead.</returns>
		// Token: 0x06000B1F RID: 2847 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B1F")]
		[Address(RVA = "0xA43810", Offset = "0xA42C10", VA = "0x10A43810")]
		public string TrimStart(params char[] trimChars)
		{
			return null;
		}

		/// <summary>Removes all trailing occurrences of a set of characters specified in an array from the current <see cref="T:System.String" /> object.</summary>
		/// <param name="trimChars">An array of Unicode characters to remove, or <see langword="null" />.</param>
		/// <returns>The string that remains after all occurrences of the characters in the <paramref name="trimChars" /> parameter are removed from the end of the current string. If <paramref name="trimChars" /> is <see langword="null" /> or an empty array, Unicode white-space characters are removed instead. If no characters can be trimmed from the current instance, the method returns the current instance unchanged.</returns>
		// Token: 0x06000B20 RID: 2848 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B20")]
		[Address(RVA = "0xA43470", Offset = "0xA42870", VA = "0x10A43470")]
		public string TrimEnd(params char[] trimChars)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.String" /> class to the value indicated by a specified pointer to an array of Unicode characters.</summary>
		/// <param name="value">A pointer to a null-terminated array of Unicode characters.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The current process does not have read access to all the addressed characters.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> specifies an array that contains an invalid Unicode character, or <paramref name="value" /> specifies an address less than 64000.</exception>
		// Token: 0x06000B21 RID: 2849 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B21")]
		[Address(RVA = "0xA438F0", Offset = "0xA42CF0", VA = "0x10A438F0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public unsafe String(char* value)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.String" /> class to the value indicated by a specified pointer to an array of Unicode characters, a starting character position within that array, and a length.</summary>
		/// <param name="value">A pointer to an array of Unicode characters.</param>
		/// <param name="startIndex">The starting position within <paramref name="value" />.</param>
		/// <param name="length">The number of characters within <paramref name="value" /> to use.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> or <paramref name="length" /> is less than zero, <paramref name="value" /> + <paramref name="startIndex" /> cause a pointer overflow, or the current process does not have read access to all the addressed characters.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> specifies an array that contains an invalid Unicode character, or <paramref name="value" /> + <paramref name="startIndex" /> specifies an address less than 64000.</exception>
		// Token: 0x06000B22 RID: 2850 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B22")]
		[Address(RVA = "0xA438D0", Offset = "0xA42CD0", VA = "0x10A438D0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public unsafe String(char* value, int startIndex, int length)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.String" /> class to the value indicated by a specified pointer to an array of 8-bit signed integers, a starting position within that array, a length, and an <see cref="T:System.Text.Encoding" /> object.</summary>
		/// <param name="value">A pointer to an array of 8-bit signed integers.</param>
		/// <param name="startIndex">The starting position within <paramref name="value" />.</param>
		/// <param name="length">The number of characters within <paramref name="value" /> to use.</param>
		/// <param name="enc">An object that specifies how the array referenced by <paramref name="value" /> is encoded. If <paramref name="enc" /> is <see langword="null" />, ANSI encoding is assumed.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> or <paramref name="length" /> is less than zero.  
		/// -or-  
		/// The address specified by <paramref name="value" /> + <paramref name="startIndex" /> is too large for the current platform; that is, the address calculation overflowed.  
		/// -or-  
		/// The length of the new string to initialize is too large to allocate.</exception>
		/// <exception cref="T:System.ArgumentException">The address specified by <paramref name="value" /> + <paramref name="startIndex" /> is less than 64K.  
		///  -or-  
		///  A new instance of <see cref="T:System.String" /> could not be initialized using <paramref name="value" />, assuming <paramref name="value" /> is encoded as specified by <paramref name="enc" />.</exception>
		/// <exception cref="T:System.AccessViolationException">
		///   <paramref name="value" />, <paramref name="startIndex" />, and <paramref name="length" /> collectively specify an invalid address.</exception>
		// Token: 0x06000B23 RID: 2851 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B23")]
		[Address(RVA = "0xA43910", Offset = "0xA42D10", VA = "0x10A43910")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public unsafe String(sbyte* value, int startIndex, int length, Encoding enc)
		{
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B24")]
		[Address(RVA = "0xA3D890", Offset = "0xA3CC90", VA = "0x10A3D890")]
		internal unsafe static string CreateStringFromEncoding(byte* bytes, int byteLength, Encoding encoding)
		{
			return null;
		}

		/// <summary>Returns a new string whose textual value is the same as this string, but whose binary representation is in Unicode normalization form C.</summary>
		/// <returns>A new, normalized string whose textual value is the same as this string, but whose binary representation is in normalization form C.</returns>
		/// <exception cref="T:System.ArgumentException">The current instance contains invalid Unicode characters.</exception>
		// Token: 0x06000B25 RID: 2853 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B25")]
		[Address(RVA = "0xA41590", Offset = "0xA40990", VA = "0x10A41590")]
		public string Normalize()
		{
			return null;
		}

		/// <summary>Returns a new string whose textual value is the same as this string, but whose binary representation is in the specified Unicode normalization form.</summary>
		/// <param name="normalizationForm">A Unicode normalization form.</param>
		/// <returns>A new string whose textual value is the same as this string, but whose binary representation is in the normalization form specified by the <paramref name="normalizationForm" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentException">The current instance contains invalid Unicode characters.</exception>
		// Token: 0x06000B26 RID: 2854 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B26")]
		[Address(RVA = "0xA414F0", Offset = "0xA408F0", VA = "0x10A414F0")]
		public string Normalize(NormalizationForm normalizationForm)
		{
			return null;
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B27")]
		[Address(RVA = "0xA3EE30", Offset = "0xA3E230", VA = "0x10A3EE30")]
		internal static string FastAllocateString(int length)
		{
			return null;
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B28")]
		[Address(RVA = "0xA3EE40", Offset = "0xA3E240", VA = "0x10A3EE40")]
		private static void FillStringChecked(string dest, int destPos, string src)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.String" /> class to the value indicated by an array of Unicode characters, a starting character position within that array, and a length.</summary>
		/// <param name="value">An array of Unicode characters.</param>
		/// <param name="startIndex">The starting position within <paramref name="value" />.</param>
		/// <param name="length">The number of characters within <paramref name="value" /> to use.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> or <paramref name="length" /> is less than zero.  
		/// -or-  
		/// The sum of <paramref name="startIndex" /> and <paramref name="length" /> is greater than the number of elements in <paramref name="value" />.</exception>
		// Token: 0x06000B29 RID: 2857 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B29")]
		[Address(RVA = "0xA438D0", Offset = "0xA42CD0", VA = "0x10A438D0")]
		public String(char[] value, int startIndex, int length)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.String" /> class to the value indicated by an array of Unicode characters.</summary>
		/// <param name="value">An array of Unicode characters.</param>
		// Token: 0x06000B2A RID: 2858 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B2A")]
		[Address(RVA = "0xA438F0", Offset = "0xA42CF0", VA = "0x10A438F0")]
		public String(char[] value)
		{
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B2B")]
		[Address(RVA = "0xA43D50", Offset = "0xA43150", VA = "0x10A43D50")]
		internal unsafe static void wstrcpy(char* dmem, char* smem, int charCount)
		{
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B2C")]
		[Address(RVA = "0xA3DFB0", Offset = "0xA3D3B0", VA = "0x10A3DFB0")]
		private string CtorCharArray(char[] value)
		{
			return null;
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B2D")]
		[Address(RVA = "0xA3DE60", Offset = "0xA3D260", VA = "0x10A3DE60")]
		private string CtorCharArrayStartLength(char[] value, int startIndex, int length)
		{
			return null;
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x00009E28 File Offset: 0x00008028
		[Token(Token = "0x6000B2E")]
		[Address(RVA = "0xA43CF0", Offset = "0xA430F0", VA = "0x10A43CF0")]
		private unsafe static int wcslen(char* ptr)
		{
			return 0;
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B2F")]
		[Address(RVA = "0xA3E250", Offset = "0xA3D650", VA = "0x10A3E250")]
		private unsafe string CtorCharPtr(char* ptr)
		{
			return null;
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B30")]
		[Address(RVA = "0xA3E030", Offset = "0xA3D430", VA = "0x10A3E030")]
		private unsafe string CtorCharPtrStartLength(char* ptr, int startIndex, int length)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.String" /> class to the value indicated by a specified Unicode character repeated a specified number of times.</summary>
		/// <param name="c">A Unicode character.</param>
		/// <param name="count">The number of times <paramref name="c" /> occurs.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="count" /> is less than zero.</exception>
		// Token: 0x06000B31 RID: 2865 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B31")]
		[Address(RVA = "0xA438B0", Offset = "0xA42CB0", VA = "0x10A438B0")]
		public String(char c, int count)
		{
		}

		/// <summary>Compares two specified <see cref="T:System.String" /> objects, ignoring or honoring their case, and returns an integer that indicates their relative position in the sort order.</summary>
		/// <param name="strA">The first string to compare.</param>
		/// <param name="strB">The second string to compare.</param>
		/// <param name="ignoreCase">
		///   <see langword="true" /> to ignore case during the comparison; otherwise, <see langword="false" />.</param>
		/// <returns>A 32-bit signed integer that indicates the lexical relationship between the two comparands.  
		///   Value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///  <paramref name="strA" /> precedes <paramref name="strB" /> in the sort order.  
		///
		///   Zero  
		///
		///  <paramref name="strA" /> occurs in the same position as <paramref name="strB" /> in the sort order.  
		///
		///   Greater than zero  
		///
		///  <paramref name="strA" /> follows <paramref name="strB" /> in the sort order.</returns>
		// Token: 0x06000B32 RID: 2866 RVA: 0x00009E40 File Offset: 0x00008040
		[Token(Token = "0x6000B32")]
		[Address(RVA = "0xA3C810", Offset = "0xA3BC10", VA = "0x10A3C810")]
		public static int Compare(string strA, string strB, bool ignoreCase)
		{
			return 0;
		}

		/// <summary>Compares two specified <see cref="T:System.String" /> objects using the specified rules, and returns an integer that indicates their relative position in the sort order.</summary>
		/// <param name="strA">The first string to compare.</param>
		/// <param name="strB">The second string to compare.</param>
		/// <param name="comparisonType">One of the enumeration values that specifies the rules to use in the comparison.</param>
		/// <returns>A 32-bit signed integer that indicates the lexical relationship between the two comparands.  
		///   Value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///  <paramref name="strA" /> precedes <paramref name="strB" /> in the sort order.  
		///
		///   Zero  
		///
		///  <paramref name="strA" /> is in the same position as <paramref name="strB" /> in the sort order.  
		///
		///   Greater than zero  
		///
		///  <paramref name="strA" /> follows <paramref name="strB" /> in the sort order.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="comparisonType" /> is not a <see cref="T:System.StringComparison" /> value.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <see cref="T:System.StringComparison" /> is not supported.</exception>
		// Token: 0x06000B33 RID: 2867 RVA: 0x00009E58 File Offset: 0x00008058
		[Token(Token = "0x6000B33")]
		[Address(RVA = "0xA3C5F0", Offset = "0xA3B9F0", VA = "0x10A3C5F0")]
		public static int Compare(string strA, string strB, StringComparison comparisonType)
		{
			return 0;
		}

		/// <summary>Compares two specified <see cref="T:System.String" /> objects, ignoring or honoring their case, and using culture-specific information to influence the comparison, and returns an integer that indicates their relative position in the sort order.</summary>
		/// <param name="strA">The first string to compare.</param>
		/// <param name="strB">The second string to compare.</param>
		/// <param name="ignoreCase">
		///   <see langword="true" /> to ignore case during the comparison; otherwise, <see langword="false" />.</param>
		/// <param name="culture">An object that supplies culture-specific comparison information.</param>
		/// <returns>A 32-bit signed integer that indicates the lexical relationship between the two comparands.  
		///   Value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///  <paramref name="strA" /> precedes <paramref name="strB" /> in the sort order.  
		///
		///   Zero  
		///
		///  <paramref name="strA" /> occurs in the same position as <paramref name="strB" /> in the sort order.  
		///
		///   Greater than zero  
		///
		///  <paramref name="strA" /> follows <paramref name="strB" /> in the sort order.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="culture" /> is <see langword="null" />.</exception>
		// Token: 0x06000B34 RID: 2868 RVA: 0x00009E70 File Offset: 0x00008070
		[Token(Token = "0x6000B34")]
		[Address(RVA = "0xA3C9E0", Offset = "0xA3BDE0", VA = "0x10A3C9E0")]
		public static int Compare(string strA, string strB, bool ignoreCase, CultureInfo culture)
		{
			return 0;
		}

		/// <summary>Compares substrings of two specified <see cref="T:System.String" /> objects and returns an integer that indicates their relative position in the sort order.</summary>
		/// <param name="strA">The first string to use in the comparison.</param>
		/// <param name="indexA">The position of the substring within <paramref name="strA" />.</param>
		/// <param name="strB">The second string to use in the comparison.</param>
		/// <param name="indexB">The position of the substring within <paramref name="strB" />.</param>
		/// <param name="length">The maximum number of characters in the substrings to compare.</param>
		/// <returns>A 32-bit signed integer indicating the lexical relationship between the two comparands.  
		///   Value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///   The substring in <paramref name="strA" /> precedes the substring in <paramref name="strB" /> in the sort order.  
		///
		///   Zero  
		///
		///   The substrings occur in the same position in the sort order, or <paramref name="length" /> is zero.  
		///
		///   Greater than zero  
		///
		///   The substring in <paramref name="strA" /> follows the substring in <paramref name="strB" /> in the sort order.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="indexA" /> is greater than <paramref name="strA" />.<see cref="P:System.String.Length" />.  
		/// -or-  
		/// <paramref name="indexB" /> is greater than <paramref name="strB" />.<see cref="P:System.String.Length" />.  
		/// -or-  
		/// <paramref name="indexA" />, <paramref name="indexB" />, or <paramref name="length" /> is negative.  
		/// -or-  
		/// Either <paramref name="indexA" /> or <paramref name="indexB" /> is <see langword="null" />, and <paramref name="length" /> is greater than zero.</exception>
		// Token: 0x06000B35 RID: 2869 RVA: 0x00009E88 File Offset: 0x00008088
		[Token(Token = "0x6000B35")]
		[Address(RVA = "0xA3C910", Offset = "0xA3BD10", VA = "0x10A3C910")]
		public static int Compare(string strA, int indexA, string strB, int indexB, int length)
		{
			return 0;
		}

		/// <summary>Compares substrings of two specified <see cref="T:System.String" /> objects using the specified comparison options and culture-specific information to influence the comparison, and returns an integer that indicates the relationship of the two substrings to each other in the sort order.</summary>
		/// <param name="strA">The first string to use in the comparison.</param>
		/// <param name="indexA">The starting position of the substring within <paramref name="strA" />.</param>
		/// <param name="strB">The second string to use in the comparison.</param>
		/// <param name="indexB">The starting position of the substring within <paramref name="strB" />.</param>
		/// <param name="length">The maximum number of characters in the substrings to compare.</param>
		/// <param name="culture">An object that supplies culture-specific comparison information.</param>
		/// <param name="options">Options to use when performing the comparison (such as ignoring case or symbols).</param>
		/// <returns>An integer that indicates the lexical relationship between the two substrings, as shown in the following table.  
		///   Value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///   The substring in <paramref name="strA" /> precedes the substring in <paramref name="strB" /> in the sort order.  
		///
		///   Zero  
		///
		///   The substrings occur in the same position in the sort order, or <paramref name="length" /> is zero.  
		///
		///   Greater than zero  
		///
		///   The substring in <paramref name="strA" /> follows the substring in <paramref name="strB" /> in the sort order.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="options" /> is not a <see cref="T:System.Globalization.CompareOptions" /> value.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="indexA" /> is greater than <paramref name="strA" /><see langword=".Length" />.  
		/// -or-  
		/// <paramref name="indexB" /> is greater than <paramref name="strB" /><see langword=".Length" />.  
		/// -or-  
		/// <paramref name="indexA" />, <paramref name="indexB" />, or <paramref name="length" /> is negative.  
		/// -or-  
		/// Either <paramref name="strA" /> or <paramref name="strB" /> is <see langword="null" />, and <paramref name="length" /> is greater than zero.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="culture" /> is <see langword="null" />.</exception>
		// Token: 0x06000B36 RID: 2870 RVA: 0x00009EA0 File Offset: 0x000080A0
		[Token(Token = "0x6000B36")]
		[Address(RVA = "0xA3C520", Offset = "0xA3B920", VA = "0x10A3C520")]
		public static int Compare(string strA, int indexA, string strB, int indexB, int length, CultureInfo culture, CompareOptions options)
		{
			return 0;
		}

		/// <summary>Compares substrings of two specified <see cref="T:System.String" /> objects using the specified rules, and returns an integer that indicates their relative position in the sort order.</summary>
		/// <param name="strA">The first string to use in the comparison.</param>
		/// <param name="indexA">The position of the substring within <paramref name="strA" />.</param>
		/// <param name="strB">The second string to use in the comparison.</param>
		/// <param name="indexB">The position of the substring within <paramref name="strB" />.</param>
		/// <param name="length">The maximum number of characters in the substrings to compare.</param>
		/// <param name="comparisonType">One of the enumeration values that specifies the rules to use in the comparison.</param>
		/// <returns>A 32-bit signed integer that indicates the lexical relationship between the two comparands.  
		///   Value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///   The substring in <paramref name="strA" /> precedes the substring in <paramref name="strB" /> in the sort order.  
		///
		///   Zero  
		///
		///   The substrings occur in the same position in the sort order, or the <paramref name="length" /> parameter is zero.  
		///
		///   Greater than zero  
		///
		///   The substring in <paramref name="strA" /> follllows the substring in <paramref name="strB" /> in the sort order.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="indexA" /> is greater than <paramref name="strA" />.<see cref="P:System.String.Length" />.  
		/// -or-  
		/// <paramref name="indexB" /> is greater than <paramref name="strB" />.<see cref="P:System.String.Length" />.  
		/// -or-  
		/// <paramref name="indexA" />, <paramref name="indexB" />, or <paramref name="length" /> is negative.  
		/// -or-  
		/// Either <paramref name="indexA" /> or <paramref name="indexB" /> is <see langword="null" />, and <paramref name="length" /> is greater than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="comparisonType" /> is not a <see cref="T:System.StringComparison" /> value.</exception>
		// Token: 0x06000B37 RID: 2871 RVA: 0x00009EB8 File Offset: 0x000080B8
		[Token(Token = "0x6000B37")]
		[Address(RVA = "0xA3C220", Offset = "0xA3B620", VA = "0x10A3C220")]
		public static int Compare(string strA, int indexA, string strB, int indexB, int length, StringComparison comparisonType)
		{
			return 0;
		}

		/// <summary>Compares this instance with a specified <see cref="T:System.Object" /> and indicates whether this instance precedes, follows, or appears in the same position in the sort order as the specified <see cref="T:System.Object" />.</summary>
		/// <param name="value">An object that evaluates to a <see cref="T:System.String" />.</param>
		/// <returns>A 32-bit signed integer that indicates whether this instance precedes, follows, or appears in the same position in the sort order as the <paramref name="value" /> parameter.  
		///   Value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///   This instance precedes <paramref name="value" />.  
		///
		///   Zero  
		///
		///   This instance has the same position in the sort order as <paramref name="value" />.  
		///
		///   Greater than zero  
		///
		///   This instance follows <paramref name="value" />.  
		///
		///  -or-  
		///
		///  <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is not a <see cref="T:System.String" />.</exception>
		// Token: 0x06000B38 RID: 2872 RVA: 0x00009ED0 File Offset: 0x000080D0
		[Token(Token = "0x6000B38")]
		[Address(RVA = "0xA3C100", Offset = "0xA3B500", VA = "0x10A3C100", Slot = "4")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this instance with a specified <see cref="T:System.String" /> object and indicates whether this instance precedes, follows, or appears in the same position in the sort order as the specified string.</summary>
		/// <param name="strB">The string to compare with this instance.</param>
		/// <returns>A 32-bit signed integer that indicates whether this instance precedes, follows, or appears in the same position in the sort order as the <paramref name="strB" /> parameter.  
		///   Value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///   This instance precedes <paramref name="strB" />.  
		///
		///   Zero  
		///
		///   This instance has the same position in the sort order as <paramref name="strB" />.  
		///
		///   Greater than zero  
		///
		///   This instance follows <paramref name="strB" />.  
		///
		///  -or-  
		///
		///  <paramref name="strB" /> is <see langword="null" />.</returns>
		// Token: 0x06000B39 RID: 2873 RVA: 0x00009EE8 File Offset: 0x000080E8
		[Token(Token = "0x6000B39")]
		[Address(RVA = "0xA3C060", Offset = "0xA3B460", VA = "0x10A3C060", Slot = "24")]
		public int CompareTo(string strB)
		{
			return 0;
		}

		/// <summary>Compares two specified <see cref="T:System.String" /> objects by evaluating the numeric values of the corresponding <see cref="T:System.Char" /> objects in each string.</summary>
		/// <param name="strA">The first string to compare.</param>
		/// <param name="strB">The second string to compare.</param>
		/// <returns>An integer that indicates the lexical relationship between the two comparands.  
		///   Value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///  <paramref name="strA" /> is less than <paramref name="strB" />.  
		///
		///   Zero  
		///
		///  <paramref name="strA" /> and <paramref name="strB" /> are equal.  
		///
		///   Greater than zero  
		///
		///  <paramref name="strA" /> is greater than <paramref name="strB" />.</returns>
		// Token: 0x06000B3A RID: 2874 RVA: 0x00009F00 File Offset: 0x00008100
		[Token(Token = "0x6000B3A")]
		[Address(RVA = "0xA3BFD0", Offset = "0xA3B3D0", VA = "0x10A3BFD0")]
		public static int CompareOrdinal(string strA, string strB)
		{
			return 0;
		}

		/// <summary>Compares substrings of two specified <see cref="T:System.String" /> objects by evaluating the numeric values of the corresponding <see cref="T:System.Char" /> objects in each substring.</summary>
		/// <param name="strA">The first string to use in the comparison.</param>
		/// <param name="indexA">The starting index of the substring in <paramref name="strA" />.</param>
		/// <param name="strB">The second string to use in the comparison.</param>
		/// <param name="indexB">The starting index of the substring in <paramref name="strB" />.</param>
		/// <param name="length">The maximum number of characters in the substrings to compare.</param>
		/// <returns>A 32-bit signed integer that indicates the lexical relationship between the two comparands.  
		///   Value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///   The substring in <paramref name="strA" /> is less than the substring in <paramref name="strB" />.  
		///
		///   Zero  
		///
		///   The substrings are equal, or <paramref name="length" /> is zero.  
		///
		///   Greater than zero  
		///
		///   The substring in <paramref name="strA" /> is greater than the substring in <paramref name="strB" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="strA" /> is not <see langword="null" /> and <paramref name="indexA" /> is greater than <paramref name="strA" />.<see cref="P:System.String.Length" />.  
		/// -or-  
		/// <paramref name="strB" /> is not <see langword="null" /> and <paramref name="indexB" /> is greater than <paramref name="strB" />.<see cref="P:System.String.Length" />.  
		/// -or-  
		/// <paramref name="indexA" />, <paramref name="indexB" />, or <paramref name="length" /> is negative.</exception>
		// Token: 0x06000B3B RID: 2875 RVA: 0x00009F18 File Offset: 0x00008118
		[Token(Token = "0x6000B3B")]
		[Address(RVA = "0xA3C020", Offset = "0xA3B420", VA = "0x10A3C020")]
		public static int CompareOrdinal(string strA, int indexA, string strB, int indexB, int length)
		{
			return 0;
		}

		/// <summary>Returns a value indicating whether a specified substring occurs within this string.</summary>
		/// <param name="value">The string to seek.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="value" /> parameter occurs within this string, or if <paramref name="value" /> is the empty string (""); otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06000B3C RID: 2876 RVA: 0x00009F30 File Offset: 0x00008130
		[Token(Token = "0x6000B3C")]
		[Address(RVA = "0xA3D540", Offset = "0xA3C940", VA = "0x10A3D540")]
		public bool Contains(string value)
		{
			return default(bool);
		}

		/// <summary>Determines whether the end of this string instance matches the specified string.</summary>
		/// <param name="value">The string to compare to the substring at the end of this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> matches the end of this instance; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06000B3D RID: 2877 RVA: 0x00009F48 File Offset: 0x00008148
		[Token(Token = "0x6000B3D")]
		[Address(RVA = "0xA3E6C0", Offset = "0xA3DAC0", VA = "0x10A3E6C0")]
		public bool EndsWith(string value)
		{
			return default(bool);
		}

		/// <summary>Determines whether the end of this string instance matches the specified string when compared using the specified comparison option.</summary>
		/// <param name="value">The string to compare to the substring at the end of this instance.</param>
		/// <param name="comparisonType">One of the enumeration values that determines how this string and <paramref name="value" /> are compared.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="value" /> parameter matches the end of this string; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="comparisonType" /> is not a <see cref="T:System.StringComparison" /> value.</exception>
		// Token: 0x06000B3E RID: 2878 RVA: 0x00009F60 File Offset: 0x00008160
		[Token(Token = "0x6000B3E")]
		[Address(RVA = "0xA3E490", Offset = "0xA3D890", VA = "0x10A3E490")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public bool EndsWith(string value, StringComparison comparisonType)
		{
			return default(bool);
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x00009F78 File Offset: 0x00008178
		[Token(Token = "0x6000B3F")]
		[Address(RVA = "0xA3E460", Offset = "0xA3D860", VA = "0x10A3E460")]
		internal bool EndsWith(char value)
		{
			return default(bool);
		}

		/// <summary>Reports the zero-based index of the first occurrence of the specified Unicode character in this string.</summary>
		/// <param name="value">A Unicode character to seek.</param>
		/// <returns>The zero-based index position of <paramref name="value" /> if that character is found, or -1 if it is not.</returns>
		// Token: 0x06000B40 RID: 2880 RVA: 0x00009F90 File Offset: 0x00008190
		[Token(Token = "0x6000B40")]
		[Address(RVA = "0xA3FD60", Offset = "0xA3F160", VA = "0x10A3FD60")]
		public int IndexOf(char value)
		{
			return 0;
		}

		/// <summary>Reports the zero-based index of the first occurrence of the specified Unicode character in this string. The search starts at a specified character position.</summary>
		/// <param name="value">A Unicode character to seek.</param>
		/// <param name="startIndex">The search starting position.</param>
		/// <returns>The zero-based index position of <paramref name="value" /> from the start of the string if that character is found, or -1 if it is not.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is less than 0 (zero) or greater than the length of the string.</exception>
		// Token: 0x06000B41 RID: 2881 RVA: 0x00009FA8 File Offset: 0x000081A8
		[Token(Token = "0x6000B41")]
		[Address(RVA = "0xA3FDB0", Offset = "0xA3F1B0", VA = "0x10A3FDB0")]
		public int IndexOf(char value, int startIndex)
		{
			return 0;
		}

		/// <summary>Reports the zero-based index of the first occurrence in this instance of any character in a specified array of Unicode characters.</summary>
		/// <param name="anyOf">A Unicode character array containing one or more characters to seek.</param>
		/// <returns>The zero-based index position of the first occurrence in this instance where any character in <paramref name="anyOf" /> was found; -1 if no character in <paramref name="anyOf" /> was found.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="anyOf" /> is <see langword="null" />.</exception>
		// Token: 0x06000B42 RID: 2882 RVA: 0x00009FC0 File Offset: 0x000081C0
		[Token(Token = "0x6000B42")]
		[Address(RVA = "0xA3F840", Offset = "0xA3EC40", VA = "0x10A3F840")]
		public int IndexOfAny(char[] anyOf)
		{
			return 0;
		}

		/// <summary>Reports the zero-based index of the first occurrence in this instance of any character in a specified array of Unicode characters. The search starts at a specified character position.</summary>
		/// <param name="anyOf">A Unicode character array containing one or more characters to seek.</param>
		/// <param name="startIndex">The search starting position.</param>
		/// <returns>The zero-based index position of the first occurrence in this instance where any character in <paramref name="anyOf" /> was found; -1 if no character in <paramref name="anyOf" /> was found.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="anyOf" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is negative.  
		/// -or-  
		/// <paramref name="startIndex" /> is greater than the number of characters in this instance.</exception>
		// Token: 0x06000B43 RID: 2883 RVA: 0x00009FD8 File Offset: 0x000081D8
		[Token(Token = "0x6000B43")]
		[Address(RVA = "0xA3F860", Offset = "0xA3EC60", VA = "0x10A3F860")]
		public int IndexOfAny(char[] anyOf, int startIndex)
		{
			return 0;
		}

		/// <summary>Reports the zero-based index of the first occurrence of the specified string in this instance.</summary>
		/// <param name="value">The string to seek.</param>
		/// <returns>The zero-based index position of <paramref name="value" /> if that string is found, or -1 if it is not. If <paramref name="value" /> is <see cref="F:System.String.Empty" />, the return value is 0.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06000B44 RID: 2884 RVA: 0x00009FF0 File Offset: 0x000081F0
		[Token(Token = "0x6000B44")]
		[Address(RVA = "0xA3FE00", Offset = "0xA3F200", VA = "0x10A3FE00")]
		public int IndexOf(string value)
		{
			return 0;
		}

		/// <summary>Reports the zero-based index of the first occurrence of the specified string in this instance. The search starts at a specified character position.</summary>
		/// <param name="value">The string to seek.</param>
		/// <param name="startIndex">The search starting position.</param>
		/// <returns>The zero-based index position of <paramref name="value" /> from the start of the current instance if that string is found, or -1 if it is not. If <paramref name="value" /> is <see cref="F:System.String.Empty" />, the return value is <paramref name="startIndex" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is less than 0 (zero) or greater than the length of this string.</exception>
		// Token: 0x06000B45 RID: 2885 RVA: 0x0000A008 File Offset: 0x00008208
		[Token(Token = "0x6000B45")]
		[Address(RVA = "0xA3FDD0", Offset = "0xA3F1D0", VA = "0x10A3FDD0")]
		public int IndexOf(string value, int startIndex)
		{
			return 0;
		}

		/// <summary>Reports the zero-based index of the first occurrence of the specified string in the current <see cref="T:System.String" /> object. A parameter specifies the type of search to use for the specified string.</summary>
		/// <param name="value">The string to seek.</param>
		/// <param name="comparisonType">One of the enumeration values that specifies the rules for the search.</param>
		/// <returns>The index position of the <paramref name="value" /> parameter if that string is found, or -1 if it is not. If <paramref name="value" /> is <see cref="F:System.String.Empty" />, the return value is 0.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="comparisonType" /> is not a valid <see cref="T:System.StringComparison" /> value.</exception>
		// Token: 0x06000B46 RID: 2886 RVA: 0x0000A020 File Offset: 0x00008220
		[Token(Token = "0x6000B46")]
		[Address(RVA = "0xA40200", Offset = "0xA3F600", VA = "0x10A40200")]
		public int IndexOf(string value, StringComparison comparisonType)
		{
			return 0;
		}

		/// <summary>Reports the zero-based index of the first occurrence of the specified string in the current <see cref="T:System.String" /> object. Parameters specify the starting search position in the current string and the type of search to use for the specified string.</summary>
		/// <param name="value">The string to seek.</param>
		/// <param name="startIndex">The search starting position.</param>
		/// <param name="comparisonType">One of the enumeration values that specifies the rules for the search.</param>
		/// <returns>The zero-based index position of the <paramref name="value" /> parameter from the start of the current instance if that string is found, or -1 if it is not. If <paramref name="value" /> is <see cref="F:System.String.Empty" />, the return value is <paramref name="startIndex" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is less than 0 (zero) or greater than the length of this string.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="comparisonType" /> is not a valid <see cref="T:System.StringComparison" /> value.</exception>
		// Token: 0x06000B47 RID: 2887 RVA: 0x0000A038 File Offset: 0x00008238
		[Token(Token = "0x6000B47")]
		[Address(RVA = "0xA3FD80", Offset = "0xA3F180", VA = "0x10A3FD80")]
		public int IndexOf(string value, int startIndex, StringComparison comparisonType)
		{
			return 0;
		}

		/// <summary>Reports the zero-based index of the first occurrence of the specified string in the current <see cref="T:System.String" /> object. Parameters specify the starting search position in the current string, the number of characters in the current string to search, and the type of search to use for the specified string.</summary>
		/// <param name="value">The string to seek.</param>
		/// <param name="startIndex">The search starting position.</param>
		/// <param name="count">The number of character positions to examine.</param>
		/// <param name="comparisonType">One of the enumeration values that specifies the rules for the search.</param>
		/// <returns>The zero-based index position of the <paramref name="value" /> parameter from the start of the current instance if that string is found, or -1 if it is not. If <paramref name="value" /> is <see cref="F:System.String.Empty" />, the return value is <paramref name="startIndex" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="count" /> or <paramref name="startIndex" /> is negative.  
		/// -or-  
		/// <paramref name="startIndex" /> is greater than the length of this instance.  
		/// -or-  
		/// <paramref name="count" /> is greater than the length of this string minus <paramref name="startIndex" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="comparisonType" /> is not a valid <see cref="T:System.StringComparison" /> value.</exception>
		// Token: 0x06000B48 RID: 2888 RVA: 0x0000A050 File Offset: 0x00008250
		[Token(Token = "0x6000B48")]
		[Address(RVA = "0xA3FF30", Offset = "0xA3F330", VA = "0x10A3FF30")]
		public int IndexOf(string value, int startIndex, int count, StringComparison comparisonType)
		{
			return 0;
		}

		/// <summary>Reports the zero-based index position of the last occurrence of a specified Unicode character within this instance.</summary>
		/// <param name="value">The Unicode character to seek.</param>
		/// <returns>The zero-based index position of <paramref name="value" /> if that character is found, or -1 if it is not.</returns>
		// Token: 0x06000B49 RID: 2889 RVA: 0x0000A068 File Offset: 0x00008268
		[Token(Token = "0x6000B49")]
		[Address(RVA = "0xA41240", Offset = "0xA40640", VA = "0x10A41240")]
		public int LastIndexOf(char value)
		{
			return 0;
		}

		/// <summary>Reports the zero-based index position of the last occurrence of a specified Unicode character within this instance. The search starts at a specified character position and proceeds backward toward the beginning of the string.</summary>
		/// <param name="value">The Unicode character to seek.</param>
		/// <param name="startIndex">The starting position of the search. The search proceeds from <paramref name="startIndex" /> toward the beginning of this instance.</param>
		/// <returns>The zero-based index position of <paramref name="value" /> if that character is found, or -1 if it is not found or if the current instance equals <see cref="F:System.String.Empty" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The current instance does not equal <see cref="F:System.String.Empty" />, and <paramref name="startIndex" /> is less than zero or greater than or equal to the length of this instance.</exception>
		// Token: 0x06000B4A RID: 2890 RVA: 0x0000A080 File Offset: 0x00008280
		[Token(Token = "0x6000B4A")]
		[Address(RVA = "0xA41280", Offset = "0xA40680", VA = "0x10A41280")]
		public int LastIndexOf(char value, int startIndex)
		{
			return 0;
		}

		/// <summary>Reports the zero-based index position of the last occurrence in this instance of one or more characters specified in a Unicode array.</summary>
		/// <param name="anyOf">A Unicode character array containing one or more characters to seek.</param>
		/// <returns>The index position of the last occurrence in this instance where any character in <paramref name="anyOf" /> was found; -1 if no character in <paramref name="anyOf" /> was found.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="anyOf" /> is <see langword="null" />.</exception>
		// Token: 0x06000B4B RID: 2891 RVA: 0x0000A098 File Offset: 0x00008298
		[Token(Token = "0x6000B4B")]
		[Address(RVA = "0xA40DF0", Offset = "0xA401F0", VA = "0x10A40DF0")]
		public int LastIndexOfAny(char[] anyOf)
		{
			return 0;
		}

		/// <summary>Reports the zero-based index position of the last occurrence in this instance of one or more characters specified in a Unicode array. The search starts at a specified character position and proceeds backward toward the beginning of the string.</summary>
		/// <param name="anyOf">A Unicode character array containing one or more characters to seek.</param>
		/// <param name="startIndex">The search starting position. The search proceeds from <paramref name="startIndex" /> toward the beginning of this instance.</param>
		/// <returns>The index position of the last occurrence in this instance where any character in <paramref name="anyOf" /> was found; -1 if no character in <paramref name="anyOf" /> was found or if the current instance equals <see cref="F:System.String.Empty" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="anyOf" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The current instance does not equal <see cref="F:System.String.Empty" />, and <paramref name="startIndex" /> specifies a position that is not within this instance.</exception>
		// Token: 0x06000B4C RID: 2892 RVA: 0x0000A0B0 File Offset: 0x000082B0
		[Token(Token = "0x6000B4C")]
		[Address(RVA = "0xA40E10", Offset = "0xA40210", VA = "0x10A40E10")]
		public int LastIndexOfAny(char[] anyOf, int startIndex)
		{
			return 0;
		}

		/// <summary>Reports the zero-based index position of the last occurrence of a specified string within this instance.</summary>
		/// <param name="value">The string to seek.</param>
		/// <returns>The zero-based starting index position of <paramref name="value" /> if that string is found, or -1 if it is not. If <paramref name="value" /> is <see cref="F:System.String.Empty" />, the return value is the last index position in this instance.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06000B4D RID: 2893 RVA: 0x0000A0C8 File Offset: 0x000082C8
		[Token(Token = "0x6000B4D")]
		[Address(RVA = "0xA412A0", Offset = "0xA406A0", VA = "0x10A412A0")]
		public int LastIndexOf(string value)
		{
			return 0;
		}

		/// <summary>Reports the zero-based index of the last occurrence of a specified string within the current <see cref="T:System.String" /> object. A parameter specifies the type of search to use for the specified string.</summary>
		/// <param name="value">The string to seek.</param>
		/// <param name="comparisonType">One of the enumeration values that specifies the rules for the search.</param>
		/// <returns>The zero-based starting index position of the <paramref name="value" /> parameter if that string is found, or -1 if it is not. If <paramref name="value" /> is <see cref="F:System.String.Empty" />, the return value is the last index position in this instance.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="comparisonType" /> is not a valid <see cref="T:System.StringComparison" /> value.</exception>
		// Token: 0x06000B4E RID: 2894 RVA: 0x0000A0E0 File Offset: 0x000082E0
		[Token(Token = "0x6000B4E")]
		[Address(RVA = "0xA41260", Offset = "0xA40660", VA = "0x10A41260")]
		public int LastIndexOf(string value, StringComparison comparisonType)
		{
			return 0;
		}

		/// <summary>Reports the zero-based index position of the last occurrence of a specified string within this instance. The search starts at a specified character position and proceeds backward toward the beginning of the string for the specified number of character positions. A parameter specifies the type of comparison to perform when searching for the specified string.</summary>
		/// <param name="value">The string to seek.</param>
		/// <param name="startIndex">The search starting position. The search proceeds from <paramref name="startIndex" /> toward the beginning of this instance.</param>
		/// <param name="count">The number of character positions to examine.</param>
		/// <param name="comparisonType">One of the enumeration values that specifies the rules for the search.</param>
		/// <returns>The zero-based starting index position of the <paramref name="value" /> parameter if that string is found, or -1 if it is not found or if the current instance equals <see cref="F:System.String.Empty" />. If <paramref name="value" /> is <see cref="F:System.String.Empty" />, the return value is the smaller of <paramref name="startIndex" /> and the last index position in this instance.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="count" /> is negative.  
		/// -or-  
		/// The current instance does not equal <see cref="F:System.String.Empty" />, and <paramref name="startIndex" /> is negative.  
		/// -or-  
		/// The current instance does not equal <see cref="F:System.String.Empty" />, and <paramref name="startIndex" /> is greater than the length of this instance.  
		/// -or-  
		/// The current instance does not equal <see cref="F:System.String.Empty" />, and <paramref name="startIndex" /> + 1 - <paramref name="count" /> specifies a position that is not within this instance.  
		/// -or-  
		/// The current instance equals <see cref="F:System.String.Empty" /> and <paramref name="start" /> is less than -1 or greater than zero.  
		/// -or-  
		/// The current instance equals <see cref="F:System.String.Empty" /> and <paramref name="count" /> is greater than 1.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="comparisonType" /> is not a valid <see cref="T:System.StringComparison" /> value.</exception>
		// Token: 0x06000B4F RID: 2895 RVA: 0x0000A0F8 File Offset: 0x000082F8
		[Token(Token = "0x6000B4F")]
		[Address(RVA = "0xA40F30", Offset = "0xA40330", VA = "0x10A40F30")]
		public int LastIndexOf(string value, int startIndex, int count, StringComparison comparisonType)
		{
			return 0;
		}

		/// <summary>Returns a new string that left-aligns the characters in this string by padding them on the right with a specified Unicode character, for a specified total length.</summary>
		/// <param name="totalWidth">The number of characters in the resulting string, equal to the number of original characters plus any additional padding characters.</param>
		/// <param name="paddingChar">A Unicode padding character.</param>
		/// <returns>A new string that is equivalent to this instance, but left-aligned and padded on the right with as many <paramref name="paddingChar" /> characters as needed to create a length of <paramref name="totalWidth" />. However, if <paramref name="totalWidth" /> is less than the length of this instance, the method returns a reference to the existing instance. If <paramref name="totalWidth" /> is equal to the length of this instance, the method returns a new string that is identical to this instance.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="totalWidth" /> is less than zero.</exception>
		// Token: 0x06000B50 RID: 2896 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B50")]
		[Address(RVA = "0xA41760", Offset = "0xA40B60", VA = "0x10A41760")]
		public string PadRight(int totalWidth, char paddingChar)
		{
			return null;
		}

		/// <summary>Determines whether the beginning of this string instance matches the specified string.</summary>
		/// <param name="value">The string to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> matches the beginning of this string; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06000B51 RID: 2897 RVA: 0x0000A110 File Offset: 0x00008310
		[Token(Token = "0x6000B51")]
		[Address(RVA = "0xA42500", Offset = "0xA41900", VA = "0x10A42500")]
		public bool StartsWith(string value)
		{
			return default(bool);
		}

		/// <summary>Determines whether the beginning of this string instance matches the specified string when compared using the specified comparison option.</summary>
		/// <param name="value">The string to compare.</param>
		/// <param name="comparisonType">One of the enumeration values that determines how this string and <paramref name="value" /> are compared.</param>
		/// <returns>
		///   <see langword="true" /> if this instance begins with <paramref name="value" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="comparisonType" /> is not a <see cref="T:System.StringComparison" /> value.</exception>
		// Token: 0x06000B52 RID: 2898 RVA: 0x0000A128 File Offset: 0x00008328
		[Token(Token = "0x6000B52")]
		[Address(RVA = "0xA42570", Offset = "0xA41970", VA = "0x10A42570")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public bool StartsWith(string value, StringComparison comparisonType)
		{
			return default(bool);
		}

		/// <summary>Returns a copy of this string converted to lowercase.</summary>
		/// <returns>A string in lowercase.</returns>
		// Token: 0x06000B53 RID: 2899 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B53")]
		[Address(RVA = "0xA430B0", Offset = "0xA424B0", VA = "0x10A430B0")]
		public string ToLower()
		{
			return null;
		}

		/// <summary>Returns a copy of this string converted to lowercase, using the casing rules of the specified culture.</summary>
		/// <param name="culture">An object that supplies culture-specific casing rules.</param>
		/// <returns>The lowercase equivalent of the current string.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="culture" /> is <see langword="null" />.</exception>
		// Token: 0x06000B54 RID: 2900 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B54")]
		[Address(RVA = "0xA43190", Offset = "0xA42590", VA = "0x10A43190")]
		public string ToLower(CultureInfo culture)
		{
			return null;
		}

		/// <summary>Returns a copy of this <see cref="T:System.String" /> object converted to lowercase using the casing rules of the invariant culture.</summary>
		/// <returns>The lowercase equivalent of the current string.</returns>
		// Token: 0x06000B55 RID: 2901 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B55")]
		[Address(RVA = "0xA42FD0", Offset = "0xA423D0", VA = "0x10A42FD0")]
		public string ToLowerInvariant()
		{
			return null;
		}

		/// <summary>Returns a copy of this string converted to uppercase.</summary>
		/// <returns>The uppercase equivalent of the current string.</returns>
		// Token: 0x06000B56 RID: 2902 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B56")]
		[Address(RVA = "0xA43300", Offset = "0xA42700", VA = "0x10A43300")]
		public string ToUpper()
		{
			return null;
		}

		/// <summary>Returns a copy of this string converted to uppercase, using the casing rules of the specified culture.</summary>
		/// <param name="culture">An object that supplies culture-specific casing rules.</param>
		/// <returns>The uppercase equivalent of the current string.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="culture" /> is <see langword="null" />.</exception>
		// Token: 0x06000B57 RID: 2903 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B57")]
		[Address(RVA = "0xA433E0", Offset = "0xA427E0", VA = "0x10A433E0")]
		public string ToUpper(CultureInfo culture)
		{
			return null;
		}

		/// <summary>Returns a copy of this <see cref="T:System.String" /> object converted to uppercase using the casing rules of the invariant culture.</summary>
		/// <returns>The uppercase equivalent of the current string.</returns>
		// Token: 0x06000B58 RID: 2904 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B58")]
		[Address(RVA = "0xA43220", Offset = "0xA42620", VA = "0x10A43220")]
		public string ToUpperInvariant()
		{
			return null;
		}

		/// <summary>Returns this instance of <see cref="T:System.String" />; no actual conversion is performed.</summary>
		/// <returns>The current string.</returns>
		// Token: 0x06000B59 RID: 2905 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B59")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Returns this instance of <see cref="T:System.String" />; no actual conversion is performed.</summary>
		/// <param name="provider">(Reserved) An object that supplies culture-specific formatting information.</param>
		/// <returns>The current string.</returns>
		// Token: 0x06000B5A RID: 2906 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B5A")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "21")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Returns a reference to this instance of <see cref="T:System.String" />.</summary>
		/// <returns>This instance of <see cref="T:System.String" />.</returns>
		// Token: 0x06000B5B RID: 2907 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B5B")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "5")]
		public object Clone()
		{
			return null;
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x0000A140 File Offset: 0x00008340
		[Token(Token = "0x6000B5C")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		private static bool IsBOMWhitespace(char c)
		{
			return default(bool);
		}

		/// <summary>Removes all leading and trailing white-space characters from the current <see cref="T:System.String" /> object.</summary>
		/// <returns>The string that remains after all white-space characters are removed from the start and end of the current string. If no characters can be trimmed from the current instance, the method returns the current instance unchanged.</returns>
		// Token: 0x06000B5D RID: 2909 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B5D")]
		[Address(RVA = "0xA43890", Offset = "0xA42C90", VA = "0x10A43890")]
		public string Trim()
		{
			return null;
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B5E")]
		[Address(RVA = "0xA43640", Offset = "0xA42A40", VA = "0x10A43640")]
		private string TrimHelper(int trimType)
		{
			return null;
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B5F")]
		[Address(RVA = "0xA434B0", Offset = "0xA428B0", VA = "0x10A434B0")]
		private string TrimHelper(char[] trimChars, int trimType)
		{
			return null;
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B60")]
		[Address(RVA = "0xA3DDD0", Offset = "0xA3D1D0", VA = "0x10A3DDD0")]
		private string CreateTrimmedString(int start, int end)
		{
			return null;
		}

		/// <summary>Returns a new string in which a specified string is inserted at a specified index position in this instance.</summary>
		/// <param name="startIndex">The zero-based index position of the insertion.</param>
		/// <param name="value">The string to insert.</param>
		/// <returns>A new string that is equivalent to this instance, but with <paramref name="value" /> inserted at position <paramref name="startIndex" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is negative or greater than the length of this instance.</exception>
		// Token: 0x06000B61 RID: 2913 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B61")]
		[Address(RVA = "0xA40220", Offset = "0xA3F620", VA = "0x10A40220")]
		public string Insert(int startIndex, string value)
		{
			return null;
		}

		/// <summary>Returns a new string in which all occurrences of a specified Unicode character in this instance are replaced with another specified Unicode character.</summary>
		/// <param name="oldChar">The Unicode character to be replaced.</param>
		/// <param name="newChar">The Unicode character to replace all occurrences of <paramref name="oldChar" />.</param>
		/// <returns>A string that is equivalent to this instance except that all instances of <paramref name="oldChar" /> are replaced with <paramref name="newChar" />. If <paramref name="oldChar" /> is not found in the current instance, the method returns the current instance unchanged.</returns>
		// Token: 0x06000B62 RID: 2914 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B62")]
		[Address(RVA = "0xA42100", Offset = "0xA41500", VA = "0x10A42100")]
		public string Replace(char oldChar, char newChar)
		{
			return null;
		}

		/// <summary>Returns a new string in which all occurrences of a specified string in the current instance are replaced with another specified string.</summary>
		/// <param name="oldValue">The string to be replaced.</param>
		/// <param name="newValue">The string to replace all occurrences of <paramref name="oldValue" />.</param>
		/// <returns>A string that is equivalent to the current string except that all instances of <paramref name="oldValue" /> are replaced with <paramref name="newValue" />. If <paramref name="oldValue" /> is not found in the current instance, the method returns the current instance unchanged.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="oldValue" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="oldValue" /> is the empty string ("").</exception>
		// Token: 0x06000B63 RID: 2915 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B63")]
		[Address(RVA = "0xA421E0", Offset = "0xA415E0", VA = "0x10A421E0")]
		public string Replace(string oldValue, string newValue)
		{
			return null;
		}

		/// <summary>Returns a new string in which a specified number of characters in the current instance beginning at a specified position have been deleted.</summary>
		/// <param name="startIndex">The zero-based position to begin deleting characters.</param>
		/// <param name="count">The number of characters to delete.</param>
		/// <returns>A new string that is equivalent to this instance except for the removed characters.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Either <paramref name="startIndex" /> or <paramref name="count" /> is less than zero.  
		///  -or-  
		///  <paramref name="startIndex" /> plus <paramref name="count" /> specify a position outside this instance.</exception>
		// Token: 0x06000B64 RID: 2916 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B64")]
		[Address(RVA = "0xA41780", Offset = "0xA40B80", VA = "0x10A41780")]
		public string Remove(int startIndex, int count)
		{
			return null;
		}

		/// <summary>Replaces one or more format items in a string with the string representation of a specified object.</summary>
		/// <param name="format">A composite format string.</param>
		/// <param name="arg0">The object to format.</param>
		/// <returns>A copy of <paramref name="format" /> in which any format items are replaced by the string representation of <paramref name="arg0" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="format" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">The format item in <paramref name="format" /> is invalid.  
		///  -or-  
		///  The index of a format item is not zero.</exception>
		// Token: 0x06000B65 RID: 2917 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B65")]
		[Address(RVA = "0xA3EF80", Offset = "0xA3E380", VA = "0x10A3EF80")]
		public static string Format(string format, object arg0)
		{
			return null;
		}

		/// <summary>Replaces the format items in a string with the string representation of two specified objects.</summary>
		/// <param name="format">A composite format string.</param>
		/// <param name="arg0">The first object to format.</param>
		/// <param name="arg1">The second object to format.</param>
		/// <returns>A copy of <paramref name="format" /> in which format items are replaced by the string representations of <paramref name="arg0" /> and <paramref name="arg1" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="format" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is invalid.  
		/// -or-  
		/// The index of a format item is not zero or one.</exception>
		// Token: 0x06000B66 RID: 2918 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B66")]
		[Address(RVA = "0xA3F050", Offset = "0xA3E450", VA = "0x10A3F050")]
		public static string Format(string format, object arg0, object arg1)
		{
			return null;
		}

		/// <summary>Replaces the format items in a string with the string representation of three specified objects.</summary>
		/// <param name="format">A composite format string.</param>
		/// <param name="arg0">The first object to format.</param>
		/// <param name="arg1">The second object to format.</param>
		/// <param name="arg2">The third object to format.</param>
		/// <returns>A copy of <paramref name="format" /> in which the format items have been replaced by the string representations of <paramref name="arg0" />, <paramref name="arg1" />, and <paramref name="arg2" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="format" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is invalid.  
		/// -or-  
		/// The index of a format item is less than zero, or greater than two.</exception>
		// Token: 0x06000B67 RID: 2919 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B67")]
		[Address(RVA = "0xA3F120", Offset = "0xA3E520", VA = "0x10A3F120")]
		public static string Format(string format, object arg0, object arg1, object arg2)
		{
			return null;
		}

		/// <summary>Replaces the format item in a specified string with the string representation of a corresponding object in a specified array.</summary>
		/// <param name="format">A composite format string.</param>
		/// <param name="args">An object array that contains zero or more objects to format.</param>
		/// <returns>A copy of <paramref name="format" /> in which the format items have been replaced by the string representation of the corresponding objects in <paramref name="args" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="format" /> or <paramref name="args" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is invalid.  
		/// -or-  
		/// The index of a format item is less than zero, or greater than or equal to the length of the <paramref name="args" /> array.</exception>
		// Token: 0x06000B68 RID: 2920 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B68")]
		[Address(RVA = "0xA3F390", Offset = "0xA3E790", VA = "0x10A3F390")]
		public static string Format(string format, params object[] args)
		{
			return null;
		}

		/// <summary>Replaces the format item or items in a specified string with the string representation of the corresponding object. A parameter supplies culture-specific formatting information.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <param name="format">A composite format string.</param>
		/// <param name="arg0">The object to format.</param>
		/// <returns>A copy of <paramref name="format" /> in which the format item or items have been replaced by the string representation of <paramref name="arg0" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="format" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is invalid.  
		/// -or-  
		/// The index of a format item is not zero.</exception>
		// Token: 0x06000B69 RID: 2921 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B69")]
		[Address(RVA = "0xA3F1F0", Offset = "0xA3E5F0", VA = "0x10A3F1F0")]
		public static string Format(IFormatProvider provider, string format, object arg0)
		{
			return null;
		}

		/// <summary>Replaces the format items in a string with the string representation of two specified objects. A parameter supplies culture-specific formatting information.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <param name="format">A composite format string.</param>
		/// <param name="arg0">The first object to format.</param>
		/// <param name="arg1">The second object to format.</param>
		/// <returns>A copy of <paramref name="format" /> in which format items are replaced by the string representations of <paramref name="arg0" /> and <paramref name="arg1" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="format" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is invalid.  
		/// -or-  
		/// The index of a format item is not zero or one.</exception>
		// Token: 0x06000B6A RID: 2922 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B6A")]
		[Address(RVA = "0xA3F2C0", Offset = "0xA3E6C0", VA = "0x10A3F2C0")]
		public static string Format(IFormatProvider provider, string format, object arg0, object arg1)
		{
			return null;
		}

		/// <summary>Replaces the format items in a string with the string representation of three specified objects. An parameter supplies culture-specific formatting information.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <param name="format">A composite format string.</param>
		/// <param name="arg0">The first object to format.</param>
		/// <param name="arg1">The second object to format.</param>
		/// <param name="arg2">The third object to format.</param>
		/// <returns>A copy of <paramref name="format" /> in which the format items have been replaced by the string representations of <paramref name="arg0" />, <paramref name="arg1" />, and <paramref name="arg2" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="format" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is invalid.  
		/// -or-  
		/// The index of a format item is less than zero, or greater than two.</exception>
		// Token: 0x06000B6B RID: 2923 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B6B")]
		[Address(RVA = "0xA3F4C0", Offset = "0xA3E8C0", VA = "0x10A3F4C0")]
		public static string Format(IFormatProvider provider, string format, object arg0, object arg1, object arg2)
		{
			return null;
		}

		/// <summary>Replaces the format items in a string with the string representations of corresponding objects in a specified array. A parameter supplies culture-specific formatting information.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <param name="format">A composite format string.</param>
		/// <param name="args">An object array that contains zero or more objects to format.</param>
		/// <returns>A copy of <paramref name="format" /> in which the format items have been replaced by the string representation of the corresponding objects in <paramref name="args" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="format" /> or <paramref name="args" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> is invalid.  
		/// -or-  
		/// The index of a format item is less than zero, or greater than or equal to the length of the <paramref name="args" /> array.</exception>
		// Token: 0x06000B6C RID: 2924 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B6C")]
		[Address(RVA = "0xA3F590", Offset = "0xA3E990", VA = "0x10A3F590")]
		public static string Format(IFormatProvider provider, string format, params object[] args)
		{
			return null;
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B6D")]
		[Address(RVA = "0xA3EED0", Offset = "0xA3E2D0", VA = "0x10A3EED0")]
		private static string FormatHelper(IFormatProvider provider, string format, ParamsArray args)
		{
			return null;
		}

		/// <summary>Creates a new instance of <see cref="T:System.String" /> with the same value as a specified <see cref="T:System.String" />.</summary>
		/// <param name="str">The string to copy.</param>
		/// <returns>A new string with the same value as <paramref name="str" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="str" /> is <see langword="null" />.</exception>
		// Token: 0x06000B6E RID: 2926 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B6E")]
		[Address(RVA = "0xA3D800", Offset = "0xA3CC00", VA = "0x10A3D800")]
		public static string Copy(string str)
		{
			return null;
		}

		/// <summary>Creates the string  representation of a specified object.</summary>
		/// <param name="arg0">The object to represent, or <see langword="null" />.</param>
		/// <returns>The string representation of the value of <paramref name="arg0" />, or <see cref="F:System.String.Empty" /> if <paramref name="arg0" /> is <see langword="null" />.</returns>
		// Token: 0x06000B6F RID: 2927 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B6F")]
		[Address(RVA = "0xA3CD90", Offset = "0xA3C190", VA = "0x10A3CD90")]
		public static string Concat(object arg0)
		{
			return null;
		}

		/// <summary>Concatenates the string representations of two specified objects.</summary>
		/// <param name="arg0">The first object to concatenate.</param>
		/// <param name="arg1">The second object to concatenate.</param>
		/// <returns>The concatenated string representations of the values of <paramref name="arg0" /> and <paramref name="arg1" />.</returns>
		// Token: 0x06000B70 RID: 2928 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B70")]
		[Address(RVA = "0xA3D0C0", Offset = "0xA3C4C0", VA = "0x10A3D0C0")]
		public static string Concat(object arg0, object arg1)
		{
			return null;
		}

		/// <summary>Concatenates the string representations of three specified objects.</summary>
		/// <param name="arg0">The first object to concatenate.</param>
		/// <param name="arg1">The second object to concatenate.</param>
		/// <param name="arg2">The third object to concatenate.</param>
		/// <returns>The concatenated string representations of the values of <paramref name="arg0" />, <paramref name="arg1" />, and <paramref name="arg2" />.</returns>
		// Token: 0x06000B71 RID: 2929 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B71")]
		[Address(RVA = "0xA3CCE0", Offset = "0xA3C0E0", VA = "0x10A3CCE0")]
		public static string Concat(object arg0, object arg1, object arg2)
		{
			return null;
		}

		/// <summary>Concatenates the string representations of the elements in a specified <see cref="T:System.Object" /> array.</summary>
		/// <param name="args">An object array that contains the elements to concatenate.</param>
		/// <returns>The concatenated string representations of the values of the elements in <paramref name="args" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="args" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.OutOfMemoryException">Out of memory.</exception>
		// Token: 0x06000B72 RID: 2930 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B72")]
		[Address(RVA = "0xA3CF20", Offset = "0xA3C320", VA = "0x10A3CF20")]
		public static string Concat(params object[] args)
		{
			return null;
		}

		/// <summary>Concatenates two specified instances of <see cref="T:System.String" />.</summary>
		/// <param name="str0">The first string to concatenate.</param>
		/// <param name="str1">The second string to concatenate.</param>
		/// <returns>The concatenation of <paramref name="str0" /> and <paramref name="str1" />.</returns>
		// Token: 0x06000B73 RID: 2931 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B73")]
		[Address(RVA = "0xA3CDE0", Offset = "0xA3C1E0", VA = "0x10A3CDE0")]
		public static string Concat(string str0, string str1)
		{
			return null;
		}

		/// <summary>Concatenates three specified instances of <see cref="T:System.String" />.</summary>
		/// <param name="str0">The first string to concatenate.</param>
		/// <param name="str1">The second string to concatenate.</param>
		/// <param name="str2">The third string to concatenate.</param>
		/// <returns>The concatenation of <paramref name="str0" />, <paramref name="str1" />, and <paramref name="str2" />.</returns>
		// Token: 0x06000B74 RID: 2932 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B74")]
		[Address(RVA = "0xA3D390", Offset = "0xA3C790", VA = "0x10A3D390")]
		public static string Concat(string str0, string str1, string str2)
		{
			return null;
		}

		/// <summary>Concatenates four specified instances of <see cref="T:System.String" />.</summary>
		/// <param name="str0">The first string to concatenate.</param>
		/// <param name="str1">The second string to concatenate.</param>
		/// <param name="str2">The third string to concatenate.</param>
		/// <param name="str3">The fourth string to concatenate.</param>
		/// <returns>The concatenation of <paramref name="str0" />, <paramref name="str1" />, <paramref name="str2" />, and <paramref name="str3" />.</returns>
		// Token: 0x06000B75 RID: 2933 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B75")]
		[Address(RVA = "0xA3D150", Offset = "0xA3C550", VA = "0x10A3D150")]
		public static string Concat(string str0, string str1, string str2, string str3)
		{
			return null;
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B76")]
		[Address(RVA = "0xA3CA90", Offset = "0xA3BE90", VA = "0x10A3CA90")]
		private static string ConcatArray(string[] values, int totalLength)
		{
			return null;
		}

		/// <summary>Concatenates the elements of a specified <see cref="T:System.String" /> array.</summary>
		/// <param name="values">An array of string instances.</param>
		/// <returns>The concatenated elements of <paramref name="values" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="values" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.OutOfMemoryException">Out of memory.</exception>
		// Token: 0x06000B77 RID: 2935 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B77")]
		[Address(RVA = "0xA3CB90", Offset = "0xA3BF90", VA = "0x10A3CB90")]
		public static string Concat(params string[] values)
		{
			return null;
		}

		/// <summary>Returns the <see cref="T:System.TypeCode" /> for class <see cref="T:System.String" />.</summary>
		/// <returns>The enumerated constant, <see cref="F:System.TypeCode.String" />.</returns>
		// Token: 0x06000B78 RID: 2936 RVA: 0x0000A158 File Offset: 0x00008358
		[Token(Token = "0x6000B78")]
		[Address(RVA = "0x820550", Offset = "0x81F950", VA = "0x10820550", Slot = "6")]
		public TypeCode GetTypeCode()
		{
			return TypeCode.Empty;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToBoolean(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the current string is <see cref="F:System.Boolean.TrueString" />; <see langword="false" /> if the value of the current string is <see cref="F:System.Boolean.FalseString" />.</returns>
		/// <exception cref="T:System.FormatException">The value of the current string is not <see cref="F:System.Boolean.TrueString" /> or <see cref="F:System.Boolean.FalseString" />.</exception>
		// Token: 0x06000B79 RID: 2937 RVA: 0x0000A170 File Offset: 0x00008370
		[Token(Token = "0x6000B79")]
		[Address(RVA = "0xA42990", Offset = "0xA41D90", VA = "0x10A42990", Slot = "7")]
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return default(bool);
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToChar(System.IFormatProvider)" />.</summary>
		/// <param name="provider">An object that provides culture-specific formatting information.</param>
		/// <returns>The character at index 0 in the current <see cref="T:System.String" /> object.</returns>
		// Token: 0x06000B7A RID: 2938 RVA: 0x0000A188 File Offset: 0x00008388
		[Token(Token = "0x6000B7A")]
		[Address(RVA = "0xA42A30", Offset = "0xA41E30", VA = "0x10A42A30", Slot = "8")]
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return '\0';
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">An object that provides culture-specific formatting information.</param>
		/// <returns>The converted value of the current <see cref="T:System.String" /> object.</returns>
		/// <exception cref="T:System.FormatException">The value of the current <see cref="T:System.String" /> object cannot be parsed.</exception>
		/// <exception cref="T:System.OverflowException">The value of the current <see cref="T:System.String" /> object is a number greater than <see cref="F:System.SByte.MaxValue" /> or less than <see cref="F:System.SByte.MinValue" />.</exception>
		// Token: 0x06000B7B RID: 2939 RVA: 0x0000A1A0 File Offset: 0x000083A0
		[Token(Token = "0x6000B7B")]
		[Address(RVA = "0xA42C80", Offset = "0xA42080", VA = "0x10A42C80", Slot = "9")]
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">An object that provides culture-specific formatting information.</param>
		/// <returns>The converted value of the current <see cref="T:System.String" /> object.</returns>
		/// <exception cref="T:System.FormatException">The value of the current <see cref="T:System.String" /> object cannot be parsed.</exception>
		/// <exception cref="T:System.OverflowException">The value of the current <see cref="T:System.String" /> object is a number greater than <see cref="F:System.Byte.MaxValue" /> or less than <see cref="F:System.Byte.MinValue" />.</exception>
		// Token: 0x06000B7C RID: 2940 RVA: 0x0000A1B8 File Offset: 0x000083B8
		[Token(Token = "0x6000B7C")]
		[Address(RVA = "0xA429E0", Offset = "0xA41DE0", VA = "0x10A429E0", Slot = "10")]
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">An object that provides culture-specific formatting information.</param>
		/// <returns>The converted value of the current <see cref="T:System.String" /> object.</returns>
		/// <exception cref="T:System.FormatException">The value of the current <see cref="T:System.String" /> object cannot be parsed.</exception>
		/// <exception cref="T:System.OverflowException">The value of the current <see cref="T:System.String" /> object is a number greater than <see cref="F:System.Int16.MaxValue" /> or less than <see cref="F:System.Int16.MinValue" />.</exception>
		// Token: 0x06000B7D RID: 2941 RVA: 0x0000A1D0 File Offset: 0x000083D0
		[Token(Token = "0x6000B7D")]
		[Address(RVA = "0xA42B90", Offset = "0xA41F90", VA = "0x10A42B90", Slot = "11")]
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">An object that provides culture-specific formatting information.</param>
		/// <returns>The converted value of the current <see cref="T:System.String" /> object.</returns>
		/// <exception cref="T:System.FormatException">The value of the current <see cref="T:System.String" /> object cannot be parsed.</exception>
		/// <exception cref="T:System.OverflowException">The value of the current <see cref="T:System.String" /> object is a number greater than <see cref="F:System.UInt16.MaxValue" /> or less than <see cref="F:System.UInt16.MinValue" />.</exception>
		// Token: 0x06000B7E RID: 2942 RVA: 0x0000A1E8 File Offset: 0x000083E8
		[Token(Token = "0x6000B7E")]
		[Address(RVA = "0xA42D70", Offset = "0xA42170", VA = "0x10A42D70", Slot = "12")]
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">An object that provides culture-specific formatting information.</param>
		/// <returns>The converted value of the current <see cref="T:System.String" /> object.</returns>
		// Token: 0x06000B7F RID: 2943 RVA: 0x0000A200 File Offset: 0x00008400
		[Token(Token = "0x6000B7F")]
		[Address(RVA = "0xA42BE0", Offset = "0xA41FE0", VA = "0x10A42BE0", Slot = "13")]
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">An object that provides culture-specific formatting information.</param>
		/// <returns>The converted value of the current <see cref="T:System.String" /> object.</returns>
		/// <exception cref="T:System.FormatException">The value of the current <see cref="T:System.String" /> object cannot be parsed.</exception>
		/// <exception cref="T:System.OverflowException">The value of the current <see cref="T:System.String" /> object is a number greater <see cref="F:System.UInt32.MaxValue" /> or less than <see cref="F:System.UInt32.MinValue" /></exception>
		// Token: 0x06000B80 RID: 2944 RVA: 0x0000A218 File Offset: 0x00008418
		[Token(Token = "0x6000B80")]
		[Address(RVA = "0xA42DC0", Offset = "0xA421C0", VA = "0x10A42DC0", Slot = "14")]
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return 0U;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">An object that provides culture-specific formatting information.</param>
		/// <returns>The converted value of the current <see cref="T:System.String" /> object.</returns>
		// Token: 0x06000B81 RID: 2945 RVA: 0x0000A230 File Offset: 0x00008430
		[Token(Token = "0x6000B81")]
		[Address(RVA = "0xA42C30", Offset = "0xA42030", VA = "0x10A42C30", Slot = "15")]
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return 0L;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">An object that provides culture-specific formatting information.</param>
		/// <returns>The converted value of the current <see cref="T:System.String" /> object.</returns>
		// Token: 0x06000B82 RID: 2946 RVA: 0x0000A248 File Offset: 0x00008448
		[Token(Token = "0x6000B82")]
		[Address(RVA = "0xA42E10", Offset = "0xA42210", VA = "0x10A42E10", Slot = "16")]
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return 0UL;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSingle(System.IFormatProvider)" />.</summary>
		/// <param name="provider">An object that provides culture-specific formatting information.</param>
		/// <returns>The converted value of the current <see cref="T:System.String" /> object.</returns>
		// Token: 0x06000B83 RID: 2947 RVA: 0x0000A260 File Offset: 0x00008460
		[Token(Token = "0x6000B83")]
		[Address(RVA = "0xA42CD0", Offset = "0xA420D0", VA = "0x10A42CD0", Slot = "17")]
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return 0f;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDouble(System.IFormatProvider)" />.</summary>
		/// <param name="provider">An object that provides culture-specific formatting information.</param>
		/// <returns>The converted value of the current <see cref="T:System.String" /> object.</returns>
		/// <exception cref="T:System.FormatException">The value of the current <see cref="T:System.String" /> object cannot be parsed.</exception>
		/// <exception cref="T:System.OverflowException">The value of the current <see cref="T:System.String" /> object is a number less than <see cref="F:System.Double.MinValue" /> or greater than <see cref="F:System.Double.MaxValue" />.</exception>
		// Token: 0x06000B84 RID: 2948 RVA: 0x0000A278 File Offset: 0x00008478
		[Token(Token = "0x6000B84")]
		[Address(RVA = "0xA42B40", Offset = "0xA41F40", VA = "0x10A42B40", Slot = "18")]
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return 0.0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDecimal(System.IFormatProvider)" />.</summary>
		/// <param name="provider">An object that provides culture-specific formatting information.</param>
		/// <returns>The converted value of the current <see cref="T:System.String" /> object.</returns>
		/// <exception cref="T:System.FormatException">The value of the current <see cref="T:System.String" /> object cannot be parsed.</exception>
		/// <exception cref="T:System.OverflowException">The value of the current <see cref="T:System.String" /> object is a number less than <see cref="F:System.Decimal.MinValue" /> or than <see cref="F:System.Decimal.MaxValue" /> greater.</exception>
		// Token: 0x06000B85 RID: 2949 RVA: 0x0000A290 File Offset: 0x00008490
		[Token(Token = "0x6000B85")]
		[Address(RVA = "0xA42AD0", Offset = "0xA41ED0", VA = "0x10A42AD0", Slot = "19")]
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return 0m;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDateTime(System.IFormatProvider)" />.</summary>
		/// <param name="provider">An object that provides culture-specific formatting information.</param>
		/// <returns>The converted value of the current <see cref="T:System.String" /> object.</returns>
		// Token: 0x06000B86 RID: 2950 RVA: 0x0000A2A8 File Offset: 0x000084A8
		[Token(Token = "0x6000B86")]
		[Address(RVA = "0xA42A80", Offset = "0xA41E80", VA = "0x10A42A80", Slot = "20")]
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			return default(DateTime);
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToType(System.Type,System.IFormatProvider)" />.</summary>
		/// <param name="type">The type of the returned object.</param>
		/// <param name="provider">An object that provides culture-specific formatting information.</param>
		/// <returns>The converted value of the current <see cref="T:System.String" /> object.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The value of the current <see cref="T:System.String" /> object cannot be converted to the type specified by the <paramref name="type" /> parameter.</exception>
		// Token: 0x06000B87 RID: 2951 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B87")]
		[Address(RVA = "0xA42D20", Offset = "0xA42120", VA = "0x10A42D20", Slot = "22")]
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B88")]
		[Address(RVA = "0xA428F0", Offset = "0xA41CF0", VA = "0x10A428F0", Slot = "25")]
		IEnumerator<char> IEnumerable<char>.GetEnumerator()
		{
			return null;
		}

		/// <summary>Returns an enumerator that iterates through the current <see cref="T:System.String" /> object.</summary>
		/// <returns>An enumerator that can be used to iterate through the current string.</returns>
		// Token: 0x06000B89 RID: 2953 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B89")]
		[Address(RVA = "0xA42940", Offset = "0xA41D40", VA = "0x10A42940", Slot = "23")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Gets the number of characters in the current <see cref="T:System.String" /> object.</summary>
		/// <returns>The number of characters in the current string.</returns>
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000B8A RID: 2954 RVA: 0x0000A2C0 File Offset: 0x000084C0
		[Token(Token = "0x170000E4")]
		public int Length
		{
			[Token(Token = "0x6000B8A")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x0000A2D8 File Offset: 0x000084D8
		[Token(Token = "0x6000B8B")]
		[Address(RVA = "0xA3BE90", Offset = "0xA3B290", VA = "0x10A3BE90")]
		internal static int CompareOrdinalUnchecked(string strA, int indexA, int lenA, string strB, int indexB, int lenB)
		{
			return 0;
		}

		/// <summary>Reports the zero-based index of the first occurrence of the specified character in this instance. The search starts at a specified character position and examines a specified number of character positions.</summary>
		/// <param name="value">A Unicode character to seek.</param>
		/// <param name="startIndex">The search starting position.</param>
		/// <param name="count">The number of character positions to examine.</param>
		/// <returns>The zero-based index position of <paramref name="value" /> from the start of the string if that character is found, or -1 if it is not.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="count" /> or <paramref name="startIndex" /> is negative.  
		/// -or-  
		/// <paramref name="startIndex" /> is greater than the length of this string.  
		/// -or-  
		/// <paramref name="count" /> is greater than the length of this string minus <paramref name="startIndex" />.</exception>
		// Token: 0x06000B8C RID: 2956 RVA: 0x0000A2F0 File Offset: 0x000084F0
		[Token(Token = "0x6000B8C")]
		[Address(RVA = "0xA3FC80", Offset = "0xA3F080", VA = "0x10A3FC80")]
		public int IndexOf(char value, int startIndex, int count)
		{
			return 0;
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x0000A308 File Offset: 0x00008508
		[Token(Token = "0x6000B8D")]
		[Address(RVA = "0xA3FA50", Offset = "0xA3EE50", VA = "0x10A3FA50")]
		internal int IndexOfUnchecked(char value, int startIndex, int count)
		{
			return 0;
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x0000A320 File Offset: 0x00008520
		[Token(Token = "0x6000B8E")]
		[Address(RVA = "0xA3FB40", Offset = "0xA3EF40", VA = "0x10A3FB40")]
		internal int IndexOfUnchecked(string value, int startIndex, int count)
		{
			return 0;
		}

		/// <summary>Reports the zero-based index of the first occurrence in this instance of any character in a specified array of Unicode characters. The search starts at a specified character position and examines a specified number of character positions.</summary>
		/// <param name="anyOf">A Unicode character array containing one or more characters to seek.</param>
		/// <param name="startIndex">The search starting position.</param>
		/// <param name="count">The number of character positions to examine.</param>
		/// <returns>The zero-based index position of the first occurrence in this instance where any character in <paramref name="anyOf" /> was found; -1 if no character in <paramref name="anyOf" /> was found.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="anyOf" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="count" /> or <paramref name="startIndex" /> is negative.  
		/// -or-  
		/// <paramref name="count" /> + <paramref name="startIndex" /> is greater than the number of characters in this instance.</exception>
		// Token: 0x06000B8F RID: 2959 RVA: 0x0000A338 File Offset: 0x00008538
		[Token(Token = "0x6000B8F")]
		[Address(RVA = "0xA3F880", Offset = "0xA3EC80", VA = "0x10A3F880")]
		public int IndexOfAny(char[] anyOf, int startIndex, int count)
		{
			return 0;
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x0000A350 File Offset: 0x00008550
		[Token(Token = "0x6000B90")]
		[Address(RVA = "0xA3F720", Offset = "0xA3EB20", VA = "0x10A3F720")]
		private int IndexOfAnyUnchecked(char[] anyOf, int startIndex, int count)
		{
			return 0;
		}

		/// <summary>Reports the zero-based index position of the last occurrence of the specified Unicode character in a substring within this instance. The search starts at a specified character position and proceeds backward toward the beginning of the string for a specified number of character positions.</summary>
		/// <param name="value">The Unicode character to seek.</param>
		/// <param name="startIndex">The starting position of the search. The search proceeds from <paramref name="startIndex" /> toward the beginning of this instance.</param>
		/// <param name="count">The number of character positions to examine.</param>
		/// <returns>The zero-based index position of <paramref name="value" /> if that character is found, or -1 if it is not found or if the current instance equals <see cref="F:System.String.Empty" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The current instance does not equal <see cref="F:System.String.Empty" />, and <paramref name="startIndex" /> is less than zero or greater than or equal to the length of this instance.  
		///  -or-  
		///  The current instance does not equal <see cref="F:System.String.Empty" />, and <paramref name="startIndex" /> - <paramref name="count" /> + 1 is less than zero.</exception>
		// Token: 0x06000B91 RID: 2961 RVA: 0x0000A368 File Offset: 0x00008568
		[Token(Token = "0x6000B91")]
		[Address(RVA = "0xA412C0", Offset = "0xA406C0", VA = "0x10A412C0")]
		public int LastIndexOf(char value, int startIndex, int count)
		{
			return 0;
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x0000A380 File Offset: 0x00008580
		[Token(Token = "0x6000B92")]
		[Address(RVA = "0xA40E30", Offset = "0xA40230", VA = "0x10A40E30")]
		internal int LastIndexOfUnchecked(char value, int startIndex, int count)
		{
			return 0;
		}

		/// <summary>Reports the zero-based index position of the last occurrence in this instance of one or more characters specified in a Unicode array. The search starts at a specified character position and proceeds backward toward the beginning of the string for a specified number of character positions.</summary>
		/// <param name="anyOf">A Unicode character array containing one or more characters to seek.</param>
		/// <param name="startIndex">The search starting position. The search proceeds from <paramref name="startIndex" /> toward the beginning of this instance.</param>
		/// <param name="count">The number of character positions to examine.</param>
		/// <returns>The index position of the last occurrence in this instance where any character in <paramref name="anyOf" /> was found; -1 if no character in <paramref name="anyOf" /> was found or if the current instance equals <see cref="F:System.String.Empty" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="anyOf" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The current instance does not equal <see cref="F:System.String.Empty" />, and <paramref name="count" /> or <paramref name="startIndex" /> is negative.  
		///  -or-  
		///  The current instance does not equal <see cref="F:System.String.Empty" />, and <paramref name="startIndex" /> minus <paramref name="count" /> + 1 is less than zero.</exception>
		// Token: 0x06000B93 RID: 2963 RVA: 0x0000A398 File Offset: 0x00008598
		[Token(Token = "0x6000B93")]
		[Address(RVA = "0xA40C50", Offset = "0xA40050", VA = "0x10A40C50")]
		public int LastIndexOfAny(char[] anyOf, int startIndex, int count)
		{
			return 0;
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x0000A3B0 File Offset: 0x000085B0
		[Token(Token = "0x6000B94")]
		[Address(RVA = "0xA40BB0", Offset = "0xA3FFB0", VA = "0x10A40BB0")]
		private int LastIndexOfAnyUnchecked(char[] anyOf, int startIndex, int count)
		{
			return 0;
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x0000A3C8 File Offset: 0x000085C8
		[Token(Token = "0x6000B95")]
		[Address(RVA = "0xA43BB0", Offset = "0xA42FB0", VA = "0x10A43BB0")]
		internal static int nativeCompareOrdinalEx(string strA, int indexA, string strB, int indexB, int count)
		{
			return 0;
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B96")]
		[Address(RVA = "0xA41A00", Offset = "0xA40E00", VA = "0x10A41A00")]
		private string ReplaceInternal(char oldChar, char newChar)
		{
			return null;
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B97")]
		[Address(RVA = "0xA41AE0", Offset = "0xA40EE0", VA = "0x10A41AE0")]
		internal string ReplaceInternal(string oldValue, string newValue)
		{
			return null;
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B98")]
		[Address(RVA = "0xA41BA0", Offset = "0xA40FA0", VA = "0x10A41BA0")]
		private string ReplaceUnchecked(string oldValue, string newValue)
		{
			return null;
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B99")]
		[Address(RVA = "0xA418E0", Offset = "0xA40CE0", VA = "0x10A418E0")]
		private string ReplaceFallback(string oldValue, string newValue, int testedCount)
		{
			return null;
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000B9A")]
		[Address(RVA = "0xA41610", Offset = "0xA40A10", VA = "0x10A41610")]
		private string PadHelper(int totalWidth, char paddingChar, bool isRightPadded)
		{
			return null;
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x0000A3E0 File Offset: 0x000085E0
		[Token(Token = "0x6000B9B")]
		[Address(RVA = "0xA424C0", Offset = "0xA418C0", VA = "0x10A424C0")]
		internal bool StartsWithOrdinalUnchecked(string value)
		{
			return default(bool);
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x0000A3F8 File Offset: 0x000085F8
		[Token(Token = "0x6000B9C")]
		[Address(RVA = "0xA407C0", Offset = "0xA3FBC0", VA = "0x10A407C0")]
		internal bool IsAscii()
		{
			return default(bool);
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B9D")]
		[Address(RVA = "0xA3BBD0", Offset = "0xA3AFD0", VA = "0x10A3BBD0")]
		internal unsafe static void CharCopy(char* dest, char* src, int count)
		{
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B9E")]
		[Address(RVA = "0xA43AF0", Offset = "0xA42EF0", VA = "0x10A43AF0")]
		private unsafe static void memset(byte* dest, int val, int len)
		{
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B9F")]
		[Address(RVA = "0xA43AE0", Offset = "0xA42EE0", VA = "0x10A43AE0")]
		private unsafe static void memcpy(byte* dest, byte* src, int size)
		{
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BA0")]
		[Address(RVA = "0xA43970", Offset = "0xA42D70", VA = "0x10A43970")]
		internal unsafe static void bzero(byte* dest, int len)
		{
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BA1")]
		[Address(RVA = "0xA43930", Offset = "0xA42D30", VA = "0x10A43930")]
		internal unsafe static void bzero_aligned_1(byte* dest, int len)
		{
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BA2")]
		[Address(RVA = "0xA43940", Offset = "0xA42D40", VA = "0x10A43940")]
		internal unsafe static void bzero_aligned_2(byte* dest, int len)
		{
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BA3")]
		[Address(RVA = "0x246D20", Offset = "0x246120", VA = "0x10246D20")]
		internal unsafe static void bzero_aligned_4(byte* dest, int len)
		{
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BA4")]
		[Address(RVA = "0xA43950", Offset = "0xA42D50", VA = "0x10A43950")]
		internal unsafe static void bzero_aligned_8(byte* dest, int len)
		{
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BA5")]
		[Address(RVA = "0xA43A80", Offset = "0xA42E80", VA = "0x10A43A80")]
		internal unsafe static void memcpy_aligned_1(byte* dest, byte* src, int size)
		{
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BA6")]
		[Address(RVA = "0xA43A90", Offset = "0xA42E90", VA = "0x10A43A90")]
		internal unsafe static void memcpy_aligned_2(byte* dest, byte* src, int size)
		{
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BA7")]
		[Address(RVA = "0xA43AB0", Offset = "0xA42EB0", VA = "0x10A43AB0")]
		internal unsafe static void memcpy_aligned_4(byte* dest, byte* src, int size)
		{
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BA8")]
		[Address(RVA = "0xA43AC0", Offset = "0xA42EC0", VA = "0x10A43AC0")]
		internal unsafe static void memcpy_aligned_8(byte* dest, byte* src, int size)
		{
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000BA9")]
		[Address(RVA = "0xA3DD30", Offset = "0xA3D130", VA = "0x10A3DD30")]
		private unsafe string CreateString(sbyte* value)
		{
			return null;
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000BAA")]
		[Address(RVA = "0xA3DA80", Offset = "0xA3CE80", VA = "0x10A3DA80")]
		private unsafe string CreateString(sbyte* value, int startIndex, int length)
		{
			return null;
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000BAB")]
		[Address(RVA = "0xA3DD20", Offset = "0xA3D120", VA = "0x10A3DD20")]
		private unsafe string CreateString(char* value)
		{
			return null;
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000BAC")]
		[Address(RVA = "0xA3DDB0", Offset = "0xA3D1B0", VA = "0x10A3DDB0")]
		private unsafe string CreateString(char* value, int startIndex, int length)
		{
			return null;
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000BAD")]
		[Address(RVA = "0xA3DDC0", Offset = "0xA3D1C0", VA = "0x10A3DDC0")]
		private string CreateString(char[] val, int startIndex, int length)
		{
			return null;
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000BAE")]
		[Address(RVA = "0xA3D9E0", Offset = "0xA3CDE0", VA = "0x10A3D9E0")]
		private string CreateString(char[] val)
		{
			return null;
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000BAF")]
		[Address(RVA = "0xA3D930", Offset = "0xA3CD30", VA = "0x10A3D930")]
		private string CreateString(char c, int count)
		{
			return null;
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000BB0")]
		[Address(RVA = "0xA3DAA0", Offset = "0xA3CEA0", VA = "0x10A3DAA0")]
		private unsafe string CreateString(sbyte* value, int startIndex, int length, Encoding enc)
		{
			return null;
		}

		// Token: 0x040004A3 RID: 1187
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004A3")]
		[NonSerialized]
		private int m_stringLength;

		// Token: 0x040004A4 RID: 1188
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40004A4")]
		[NonSerialized]
		private char m_firstChar;

		// Token: 0x040004A5 RID: 1189
		[Token(Token = "0x40004A5")]
		private const int TrimHead = 0;

		// Token: 0x040004A6 RID: 1190
		[Token(Token = "0x40004A6")]
		private const int TrimTail = 1;

		// Token: 0x040004A7 RID: 1191
		[Token(Token = "0x40004A7")]
		private const int TrimBoth = 2;

		/// <summary>Represents the empty string. This field is read-only.</summary>
		// Token: 0x040004A8 RID: 1192
		[Token(Token = "0x40004A8")]
		public static readonly string Empty;

		// Token: 0x040004A9 RID: 1193
		[Token(Token = "0x40004A9")]
		private const int charPtrAlignConst = 1;

		// Token: 0x040004AA RID: 1194
		[Token(Token = "0x40004AA")]
		private const int alignConst = 3;
	}
}
