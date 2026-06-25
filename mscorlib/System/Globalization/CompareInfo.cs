using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Cpp2IlInjected;
using Mono.Globalization.Unicode;

namespace System.Globalization
{
	/// <summary>Implements a set of methods for culture-sensitive string comparisons.</summary>
	// Token: 0x020002B7 RID: 695
	[Token(Token = "0x20002B7")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class CompareInfo : IDeserializationCallback
	{
		// Token: 0x0600189A RID: 6298 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600189A")]
		[Address(RVA = "0x3D7EA0", Offset = "0x3D72A0", VA = "0x103D7EA0")]
		internal CompareInfo(CultureInfo culture)
		{
		}

		/// <summary>Initializes a new <see cref="T:System.Globalization.CompareInfo" /> object that is associated with the culture with the specified name.</summary>
		/// <param name="name">A string representing the culture name.</param>
		/// <returns>A new <see cref="T:System.Globalization.CompareInfo" /> object associated with the culture with the specified identifier and using string comparison methods in the current <see cref="T:System.Reflection.Assembly" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="name" /> is an invalid culture name.</exception>
		// Token: 0x0600189B RID: 6299 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600189B")]
		[Address(RVA = "0x3D72A0", Offset = "0x3D66A0", VA = "0x103D72A0")]
		public static CompareInfo GetCompareInfo(string name)
		{
			return null;
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600189C")]
		[Address(RVA = "0x3D7DB0", Offset = "0x3D71B0", VA = "0x103D7DB0")]
		[OnDeserializing]
		private void OnDeserializing(StreamingContext ctx)
		{
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600189D")]
		[Address(RVA = "0x3D7CF0", Offset = "0x3D70F0", VA = "0x103D7CF0")]
		private void OnDeserialized()
		{
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600189E")]
		[Address(RVA = "0x3D7D90", Offset = "0x3D7190", VA = "0x103D7D90")]
		[OnDeserialized]
		private void OnDeserialized(StreamingContext ctx)
		{
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600189F")]
		[Address(RVA = "0x3D7DC0", Offset = "0x3D71C0", VA = "0x103D7DC0")]
		[OnSerializing]
		private void OnSerializing(StreamingContext ctx)
		{
		}

		/// <summary>Runs when the entire object graph has been deserialized.</summary>
		/// <param name="sender">The object that initiated the callback.</param>
		// Token: 0x060018A0 RID: 6304 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018A0")]
		[Address(RVA = "0x3D7D90", Offset = "0x3D7190", VA = "0x103D7D90", Slot = "4")]
		void IDeserializationCallback.OnDeserialization(object sender)
		{
		}

		/// <summary>Gets the name of the culture used for sorting operations by this <see cref="T:System.Globalization.CompareInfo" /> object.</summary>
		/// <returns>The name of a culture.</returns>
		// Token: 0x170002EC RID: 748
		// (get) Token: 0x060018A1 RID: 6305 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002EC")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public virtual string Name
		{
			[Token(Token = "0x60018A1")]
			[Address(RVA = "0x3D7F20", Offset = "0x3D7320", VA = "0x103D7F20", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Compares two strings.</summary>
		/// <param name="string1">The first string to compare.</param>
		/// <param name="string2">The second string to compare.</param>
		/// <returns>A 32-bit signed integer indicating the lexical relationship between the two comparands.  
		///   Value  
		///
		///   Condition  
		///
		///   zero  
		///
		///   The two strings are equal.  
		///
		///   less than zero  
		///
		///  <paramref name="string1" /> is less than <paramref name="string2" />.  
		///
		///   greater than zero  
		///
		///  <paramref name="string1" /> is greater than <paramref name="string2" />.</returns>
		// Token: 0x060018A2 RID: 6306 RVA: 0x00010830 File Offset: 0x0000EA30
		[Token(Token = "0x60018A2")]
		[Address(RVA = "0x3D6A60", Offset = "0x3D5E60", VA = "0x103D6A60", Slot = "6")]
		public virtual int Compare(string string1, string string2)
		{
			return 0;
		}

		/// <summary>Compares two strings using the specified <see cref="T:System.Globalization.CompareOptions" /> value.</summary>
		/// <param name="string1">The first string to compare.</param>
		/// <param name="string2">The second string to compare.</param>
		/// <param name="options">A value that defines how <paramref name="string1" /> and <paramref name="string2" /> should be compared. <paramref name="options" /> is either the enumeration value <see cref="F:System.Globalization.CompareOptions.Ordinal" />, or a bitwise combination of one or more of the following values: <see cref="F:System.Globalization.CompareOptions.IgnoreCase" />, <see cref="F:System.Globalization.CompareOptions.IgnoreSymbols" />, <see cref="F:System.Globalization.CompareOptions.IgnoreNonSpace" />, <see cref="F:System.Globalization.CompareOptions.IgnoreWidth" />, <see cref="F:System.Globalization.CompareOptions.IgnoreKanaType" />, and <see cref="F:System.Globalization.CompareOptions.StringSort" />.</param>
		/// <returns>A 32-bit signed integer indicating the lexical relationship between the two comparands.  
		///   Value  
		///
		///   Condition  
		///
		///   zero  
		///
		///   The two strings are equal.  
		///
		///   less than zero  
		///
		///  <paramref name="string1" /> is less than <paramref name="string2" />.  
		///
		///   greater than zero  
		///
		///  <paramref name="string1" /> is greater than <paramref name="string2" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="options" /> contains an invalid <see cref="T:System.Globalization.CompareOptions" /> value.</exception>
		// Token: 0x060018A3 RID: 6307 RVA: 0x00010848 File Offset: 0x0000EA48
		[Token(Token = "0x60018A3")]
		[Address(RVA = "0x3D6A90", Offset = "0x3D5E90", VA = "0x103D6A90", Slot = "7")]
		public virtual int Compare(string string1, string string2, CompareOptions options)
		{
			return 0;
		}

		/// <summary>Compares a section of one string with a section of another string using the specified <see cref="T:System.Globalization.CompareOptions" /> value.</summary>
		/// <param name="string1">The first string to compare.</param>
		/// <param name="offset1">The zero-based index of the character in <paramref name="string1" /> at which to start comparing.</param>
		/// <param name="length1">The number of consecutive characters in <paramref name="string1" /> to compare.</param>
		/// <param name="string2">The second string to compare.</param>
		/// <param name="offset2">The zero-based index of the character in <paramref name="string2" /> at which to start comparing.</param>
		/// <param name="length2">The number of consecutive characters in <paramref name="string2" /> to compare.</param>
		/// <param name="options">A value that defines how <paramref name="string1" /> and <paramref name="string2" /> should be compared. <paramref name="options" /> is either the enumeration value <see cref="F:System.Globalization.CompareOptions.Ordinal" />, or a bitwise combination of one or more of the following values: <see cref="F:System.Globalization.CompareOptions.IgnoreCase" />, <see cref="F:System.Globalization.CompareOptions.IgnoreSymbols" />, <see cref="F:System.Globalization.CompareOptions.IgnoreNonSpace" />, <see cref="F:System.Globalization.CompareOptions.IgnoreWidth" />, <see cref="F:System.Globalization.CompareOptions.IgnoreKanaType" />, and <see cref="F:System.Globalization.CompareOptions.StringSort" />.</param>
		/// <returns>A 32-bit signed integer indicating the lexical relationship between the two comparands.  
		///   Value  
		///
		///   Condition  
		///
		///   zero  
		///
		///   The two strings are equal.  
		///
		///   less than zero  
		///
		///   The specified section of <paramref name="string1" /> is less than the specified section of <paramref name="string2" />.  
		///
		///   greater than zero  
		///
		///   The specified section of <paramref name="string1" /> is greater than the specified section of <paramref name="string2" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset1" /> or <paramref name="length1" /> or <paramref name="offset2" /> or <paramref name="length2" /> is less than zero.  
		/// -or-  
		/// <paramref name="offset1" /> is greater than or equal to the number of characters in <paramref name="string1" />.  
		/// -or-  
		/// <paramref name="offset2" /> is greater than or equal to the number of characters in <paramref name="string2" />.  
		/// -or-  
		/// <paramref name="length1" /> is greater than the number of characters from <paramref name="offset1" /> to the end of <paramref name="string1" />.  
		/// -or-  
		/// <paramref name="length2" /> is greater than the number of characters from <paramref name="offset2" /> to the end of <paramref name="string2" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="options" /> contains an invalid <see cref="T:System.Globalization.CompareOptions" /> value.</exception>
		// Token: 0x060018A4 RID: 6308 RVA: 0x00010860 File Offset: 0x0000EA60
		[Token(Token = "0x60018A4")]
		[Address(RVA = "0x3D6BB0", Offset = "0x3D5FB0", VA = "0x103D6BB0", Slot = "8")]
		public virtual int Compare(string string1, int offset1, int length1, string string2, int offset2, int length2, CompareOptions options)
		{
			return 0;
		}

		// Token: 0x060018A5 RID: 6309 RVA: 0x00010878 File Offset: 0x0000EA78
		[Token(Token = "0x60018A5")]
		[Address(RVA = "0x3D6A10", Offset = "0x3D5E10", VA = "0x103D6A10")]
		private static int CompareOrdinal(string string1, int offset1, int length1, string string2, int offset2, int length2)
		{
			return 0;
		}

		/// <summary>Determines whether the specified source string starts with the specified prefix using the specified <see cref="T:System.Globalization.CompareOptions" /> value.</summary>
		/// <param name="source">The string to search in.</param>
		/// <param name="prefix">The string to compare with the beginning of <paramref name="source" />.</param>
		/// <param name="options">A value that defines how <paramref name="source" /> and <paramref name="prefix" /> should be compared. <paramref name="options" /> is either the enumeration value <see cref="F:System.Globalization.CompareOptions.Ordinal" />, or a bitwise combination of one or more of the following values: <see cref="F:System.Globalization.CompareOptions.IgnoreCase" />, <see cref="F:System.Globalization.CompareOptions.IgnoreSymbols" />, <see cref="F:System.Globalization.CompareOptions.IgnoreNonSpace" />, <see cref="F:System.Globalization.CompareOptions.IgnoreWidth" />, and <see cref="F:System.Globalization.CompareOptions.IgnoreKanaType" />.</param>
		/// <returns>
		///   <see langword="true" /> if the length of <paramref name="prefix" /> is less than or equal to the length of <paramref name="source" /> and <paramref name="source" /> starts with <paramref name="prefix" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="source" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="prefix" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="options" /> contains an invalid <see cref="T:System.Globalization.CompareOptions" /> value.</exception>
		// Token: 0x060018A6 RID: 6310 RVA: 0x00010890 File Offset: 0x0000EA90
		[Token(Token = "0x60018A6")]
		[Address(RVA = "0x3D77F0", Offset = "0x3D6BF0", VA = "0x103D77F0", Slot = "9")]
		public virtual bool IsPrefix(string source, string prefix, CompareOptions options)
		{
			return default(bool);
		}

		/// <summary>Determines whether the specified source string ends with the specified suffix using the specified <see cref="T:System.Globalization.CompareOptions" /> value.</summary>
		/// <param name="source">The string to search in.</param>
		/// <param name="suffix">The string to compare with the end of <paramref name="source" />.</param>
		/// <param name="options">A value that defines how <paramref name="source" /> and <paramref name="suffix" /> should be compared. <paramref name="options" /> is either the enumeration value <see cref="F:System.Globalization.CompareOptions.Ordinal" /> used by itself, or the bitwise combination of one or more of the following values: <see cref="F:System.Globalization.CompareOptions.IgnoreCase" />, <see cref="F:System.Globalization.CompareOptions.IgnoreSymbols" />, <see cref="F:System.Globalization.CompareOptions.IgnoreNonSpace" />, <see cref="F:System.Globalization.CompareOptions.IgnoreWidth" />, and <see cref="F:System.Globalization.CompareOptions.IgnoreKanaType" />.</param>
		/// <returns>
		///   <see langword="true" /> if the length of <paramref name="suffix" /> is less than or equal to the length of <paramref name="source" /> and <paramref name="source" /> ends with <paramref name="suffix" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="source" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="suffix" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="options" /> contains an invalid <see cref="T:System.Globalization.CompareOptions" /> value.</exception>
		// Token: 0x060018A7 RID: 6311 RVA: 0x000108A8 File Offset: 0x0000EAA8
		[Token(Token = "0x60018A7")]
		[Address(RVA = "0x3D7970", Offset = "0x3D6D70", VA = "0x103D7970", Slot = "10")]
		public virtual bool IsSuffix(string source, string suffix, CompareOptions options)
		{
			return default(bool);
		}

		/// <summary>Searches for the specified substring and returns the zero-based index of the first occurrence within the entire source string using the specified <see cref="T:System.Globalization.CompareOptions" /> value.</summary>
		/// <param name="source">The string to search.</param>
		/// <param name="value">The string to locate within <paramref name="source" />.</param>
		/// <param name="options">A value that defines how <paramref name="source" /> and <paramref name="value" /> should be compared. <paramref name="options" /> is either the enumeration value <see cref="F:System.Globalization.CompareOptions.Ordinal" />, or a bitwise combination of one or more of the following values: <see cref="F:System.Globalization.CompareOptions.IgnoreCase" />, <see cref="F:System.Globalization.CompareOptions.IgnoreSymbols" />, <see cref="F:System.Globalization.CompareOptions.IgnoreNonSpace" />, <see cref="F:System.Globalization.CompareOptions.IgnoreWidth" />, and <see cref="F:System.Globalization.CompareOptions.IgnoreKanaType" />.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="value" />, if found, within <paramref name="source" />, using the specified comparison options; otherwise, -1. Returns 0 (zero) if <paramref name="value" /> is an ignorable character.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="source" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="options" /> contains an invalid <see cref="T:System.Globalization.CompareOptions" /> value.</exception>
		// Token: 0x060018A8 RID: 6312 RVA: 0x000108C0 File Offset: 0x0000EAC0
		[Token(Token = "0x60018A8")]
		[Address(RVA = "0x3D75C0", Offset = "0x3D69C0", VA = "0x103D75C0", Slot = "11")]
		public virtual int IndexOf(string source, string value, CompareOptions options)
		{
			return 0;
		}

		/// <summary>Searches for the specified substring and returns the zero-based index of the first occurrence within the section of the source string that starts at the specified index and contains the specified number of elements using the specified <see cref="T:System.Globalization.CompareOptions" /> value.</summary>
		/// <param name="source">The string to search.</param>
		/// <param name="value">The string to locate within <paramref name="source" />.</param>
		/// <param name="startIndex">The zero-based starting index of the search.</param>
		/// <param name="count">The number of elements in the section to search.</param>
		/// <param name="options">A value that defines how <paramref name="source" /> and <paramref name="value" /> should be compared. <paramref name="options" /> is either the enumeration value <see cref="F:System.Globalization.CompareOptions.Ordinal" />, or a bitwise combination of one or more of the following values: <see cref="F:System.Globalization.CompareOptions.IgnoreCase" />, <see cref="F:System.Globalization.CompareOptions.IgnoreSymbols" />, <see cref="F:System.Globalization.CompareOptions.IgnoreNonSpace" />, <see cref="F:System.Globalization.CompareOptions.IgnoreWidth" />, and <see cref="F:System.Globalization.CompareOptions.IgnoreKanaType" />.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="value" />, if found, within the section of <paramref name="source" /> that starts at <paramref name="startIndex" /> and contains the number of elements specified by <paramref name="count" />, using the specified comparison options; otherwise, -1. Returns <paramref name="startIndex" /> if <paramref name="value" /> is an ignorable character.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="source" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is outside the range of valid indexes for <paramref name="source" />.  
		/// -or-  
		/// <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="startIndex" /> and <paramref name="count" /> do not specify a valid section in <paramref name="source" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="options" /> contains an invalid <see cref="T:System.Globalization.CompareOptions" /> value.</exception>
		// Token: 0x060018A9 RID: 6313 RVA: 0x000108D8 File Offset: 0x0000EAD8
		[Token(Token = "0x60018A9")]
		[Address(RVA = "0x3D7640", Offset = "0x3D6A40", VA = "0x103D7640", Slot = "12")]
		public virtual int IndexOf(string source, string value, int startIndex, int count, CompareOptions options)
		{
			return 0;
		}

		/// <summary>Searches for the specified substring and returns the zero-based index of the last occurrence within the section of the source string that contains the specified number of elements and ends at the specified index using the specified <see cref="T:System.Globalization.CompareOptions" /> value.</summary>
		/// <param name="source">The string to search.</param>
		/// <param name="value">The string to locate within <paramref name="source" />.</param>
		/// <param name="startIndex">The zero-based starting index of the backward search.</param>
		/// <param name="count">The number of elements in the section to search.</param>
		/// <param name="options">A value that defines how <paramref name="source" /> and <paramref name="value" /> should be compared. <paramref name="options" /> is either the enumeration value <see cref="F:System.Globalization.CompareOptions.Ordinal" />, or a bitwise combination of one or more of the following values: <see cref="F:System.Globalization.CompareOptions.IgnoreCase" />, <see cref="F:System.Globalization.CompareOptions.IgnoreSymbols" />, <see cref="F:System.Globalization.CompareOptions.IgnoreNonSpace" />, <see cref="F:System.Globalization.CompareOptions.IgnoreWidth" />, and <see cref="F:System.Globalization.CompareOptions.IgnoreKanaType" />.</param>
		/// <returns>The zero-based index of the last occurrence of <paramref name="value" />, if found, within the section of <paramref name="source" /> that contains the number of elements specified by <paramref name="count" /> and that ends at <paramref name="startIndex" />, using the specified comparison options; otherwise, -1. Returns <paramref name="startIndex" /> if <paramref name="value" /> is an ignorable character.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="source" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is outside the range of valid indexes for <paramref name="source" />.  
		/// -or-  
		/// <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="startIndex" /> and <paramref name="count" /> do not specify a valid section in <paramref name="source" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="options" /> contains an invalid <see cref="T:System.Globalization.CompareOptions" /> value.</exception>
		// Token: 0x060018AA RID: 6314 RVA: 0x000108F0 File Offset: 0x0000EAF0
		[Token(Token = "0x60018AA")]
		[Address(RVA = "0x3D7AF0", Offset = "0x3D6EF0", VA = "0x103D7AF0", Slot = "13")]
		public virtual int LastIndexOf(string source, string value, int startIndex, int count, CompareOptions options)
		{
			return 0;
		}

		/// <summary>Gets a <see cref="T:System.Globalization.SortKey" /> object for the specified string using the specified <see cref="T:System.Globalization.CompareOptions" /> value.</summary>
		/// <param name="source">The string for which a <see cref="T:System.Globalization.SortKey" /> object is obtained.</param>
		/// <param name="options">A bitwise combination of one or more of the following enumeration values that define how the sort key is calculated: <see cref="F:System.Globalization.CompareOptions.IgnoreCase" />, <see cref="F:System.Globalization.CompareOptions.IgnoreSymbols" />, <see cref="F:System.Globalization.CompareOptions.IgnoreNonSpace" />, <see cref="F:System.Globalization.CompareOptions.IgnoreWidth" />, <see cref="F:System.Globalization.CompareOptions.IgnoreKanaType" />, and <see cref="F:System.Globalization.CompareOptions.StringSort" />.</param>
		/// <returns>The <see cref="T:System.Globalization.SortKey" /> object that contains the sort key for the specified string.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="options" /> contains an invalid <see cref="T:System.Globalization.CompareOptions" /> value.</exception>
		// Token: 0x060018AB RID: 6315 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60018AB")]
		[Address(RVA = "0x3D7470", Offset = "0x3D6870", VA = "0x103D7470", Slot = "14")]
		public virtual SortKey GetSortKey(string source, CompareOptions options)
		{
			return null;
		}

		// Token: 0x060018AC RID: 6316 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60018AC")]
		[Address(RVA = "0x3D6EC0", Offset = "0x3D62C0", VA = "0x103D6EC0")]
		private SortKey CreateSortKey(string source, CompareOptions options)
		{
			return null;
		}

		/// <summary>Determines whether the specified object is equal to the current <see cref="T:System.Globalization.CompareInfo" /> object.</summary>
		/// <param name="value">The object to compare with the current <see cref="T:System.Globalization.CompareInfo" />.</param>
		/// <returns>
		///   <see langword="true" /> if the specified object is equal to the current <see cref="T:System.Globalization.CompareInfo" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060018AD RID: 6317 RVA: 0x00010908 File Offset: 0x0000EB08
		[Token(Token = "0x60018AD")]
		[Address(RVA = "0x3D7010", Offset = "0x3D6410", VA = "0x103D7010", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Serves as a hash function for the current <see cref="T:System.Globalization.CompareInfo" /> for hashing algorithms and data structures, such as a hash table.</summary>
		/// <returns>A hash code for the current <see cref="T:System.Globalization.CompareInfo" />.</returns>
		// Token: 0x060018AE RID: 6318 RVA: 0x00010920 File Offset: 0x0000EB20
		[Token(Token = "0x60018AE")]
		[Address(RVA = "0x3D7430", Offset = "0x3D6830", VA = "0x103D7430", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060018AF RID: 6319 RVA: 0x00010938 File Offset: 0x0000EB38
		[Token(Token = "0x60018AF")]
		[Address(RVA = "0x3D7340", Offset = "0x3D6740", VA = "0x103D7340")]
		internal int GetHashCodeOfString(string source, CompareOptions options)
		{
			return 0;
		}

		// Token: 0x060018B0 RID: 6320 RVA: 0x00010950 File Offset: 0x0000EB50
		[Token(Token = "0x60018B0")]
		[Address(RVA = "0x3D7340", Offset = "0x3D6740", VA = "0x103D7340")]
		internal int GetHashCodeOfString(string source, CompareOptions options, bool forceRandomizedHashing, long additionalEntropy)
		{
			return 0;
		}

		/// <summary>Returns a string that represents the current <see cref="T:System.Globalization.CompareInfo" /> object.</summary>
		/// <returns>A string that represents the current <see cref="T:System.Globalization.CompareInfo" /> object.</returns>
		// Token: 0x060018B1 RID: 6321 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60018B1")]
		[Address(RVA = "0x3D7E50", Offset = "0x3D7250", VA = "0x103D7E50", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x060018B2 RID: 6322 RVA: 0x00010968 File Offset: 0x0000EB68
		[Token(Token = "0x170002ED")]
		private static bool UseManagedCollation
		{
			[Token(Token = "0x60018B2")]
			[Address(RVA = "0x3D7F80", Offset = "0x3D7380", VA = "0x103D7F80")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060018B3 RID: 6323 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60018B3")]
		[Address(RVA = "0x3D70A0", Offset = "0x3D64A0", VA = "0x103D70A0")]
		private SimpleCollator GetCollator()
		{
			return null;
		}

		// Token: 0x060018B4 RID: 6324 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60018B4")]
		[Address(RVA = "0x3D6E20", Offset = "0x3D6220", VA = "0x103D6E20")]
		private SortKey CreateSortKeyCore(string source, CompareOptions options)
		{
			return null;
		}

		// Token: 0x060018B5 RID: 6325 RVA: 0x00010980 File Offset: 0x0000EB80
		[Token(Token = "0x60018B5")]
		[Address(RVA = "0x3D81C0", Offset = "0x3D75C0", VA = "0x103D81C0")]
		private int internal_index_switch(string s1, int sindex, int count, string s2, CompareOptions opt, bool first)
		{
			return 0;
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x00010998 File Offset: 0x0000EB98
		[Token(Token = "0x60018B6")]
		[Address(RVA = "0x3D80D0", Offset = "0x3D74D0", VA = "0x103D80D0")]
		private int internal_compare_switch(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options)
		{
			return 0;
		}

		// Token: 0x060018B7 RID: 6327 RVA: 0x000109B0 File Offset: 0x0000EBB0
		[Token(Token = "0x60018B7")]
		[Address(RVA = "0x3D80A0", Offset = "0x3D74A0", VA = "0x103D80A0")]
		private int internal_compare_managed(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options)
		{
			return 0;
		}

		// Token: 0x060018B8 RID: 6328 RVA: 0x000109C8 File Offset: 0x0000EBC8
		[Token(Token = "0x60018B8")]
		[Address(RVA = "0x3D8160", Offset = "0x3D7560", VA = "0x103D8160")]
		private int internal_index_managed(string s1, int sindex, int count, string s2, CompareOptions opt, bool first)
		{
			return 0;
		}

		// Token: 0x060018B9 RID: 6329 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018B9")]
		[Address(RVA = "0x3D7F00", Offset = "0x3D7300", VA = "0x103D7F00")]
		private void assign_sortkey(object key, string source, CompareOptions options)
		{
		}

		// Token: 0x060018BA RID: 6330 RVA: 0x000109E0 File Offset: 0x0000EBE0
		[Token(Token = "0x60018BA")]
		[Address(RVA = "0x3D8070", Offset = "0x3D7470", VA = "0x103D8070")]
		private int internal_compare(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options)
		{
			return 0;
		}

		// Token: 0x060018BB RID: 6331 RVA: 0x000109F8 File Offset: 0x0000EBF8
		[Token(Token = "0x60018BB")]
		[Address(RVA = "0x3D8130", Offset = "0x3D7530", VA = "0x103D8130")]
		private int internal_index(string source, int sindex, int count, string value, CompareOptions options, bool first)
		{
			return 0;
		}

		// Token: 0x060018BC RID: 6332 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018BC")]
		[Address(RVA = "0x3D7ED0", Offset = "0x3D72D0", VA = "0x103D7ED0")]
		internal CompareInfo()
		{
		}

		// Token: 0x04000CFE RID: 3326
		[Token(Token = "0x4000CFE")]
		private const CompareOptions ValidIndexMaskOffFlags = ~(CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace | CompareOptions.IgnoreSymbols | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth);

		// Token: 0x04000CFF RID: 3327
		[Token(Token = "0x4000CFF")]
		private const CompareOptions ValidCompareMaskOffFlags = ~(CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace | CompareOptions.IgnoreSymbols | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth | CompareOptions.StringSort);

		// Token: 0x04000D00 RID: 3328
		[Token(Token = "0x4000D00")]
		private const CompareOptions ValidHashCodeOfStringMaskOffFlags = ~(CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace | CompareOptions.IgnoreSymbols | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth);

		// Token: 0x04000D01 RID: 3329
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000D01")]
		[OptionalField]
		private string m_name;

		// Token: 0x04000D02 RID: 3330
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000D02")]
		[NonSerialized]
		private string m_sortName;

		// Token: 0x04000D03 RID: 3331
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000D03")]
		[OptionalField]
		private int win32LCID;

		// Token: 0x04000D04 RID: 3332
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000D04")]
		private int culture;

		// Token: 0x04000D05 RID: 3333
		[Token(Token = "0x4000D05")]
		private const int LINGUISTIC_IGNORECASE = 16;

		// Token: 0x04000D06 RID: 3334
		[Token(Token = "0x4000D06")]
		private const int NORM_IGNORECASE = 1;

		// Token: 0x04000D07 RID: 3335
		[Token(Token = "0x4000D07")]
		private const int NORM_IGNOREKANATYPE = 65536;

		// Token: 0x04000D08 RID: 3336
		[Token(Token = "0x4000D08")]
		private const int LINGUISTIC_IGNOREDIACRITIC = 32;

		// Token: 0x04000D09 RID: 3337
		[Token(Token = "0x4000D09")]
		private const int NORM_IGNORENONSPACE = 2;

		// Token: 0x04000D0A RID: 3338
		[Token(Token = "0x4000D0A")]
		private const int NORM_IGNORESYMBOLS = 4;

		// Token: 0x04000D0B RID: 3339
		[Token(Token = "0x4000D0B")]
		private const int NORM_IGNOREWIDTH = 131072;

		// Token: 0x04000D0C RID: 3340
		[Token(Token = "0x4000D0C")]
		private const int SORT_STRINGSORT = 4096;

		// Token: 0x04000D0D RID: 3341
		[Token(Token = "0x4000D0D")]
		private const int COMPARE_OPTIONS_ORDINAL = 1073741824;

		// Token: 0x04000D0E RID: 3342
		[Token(Token = "0x4000D0E")]
		internal const int NORM_LINGUISTIC_CASING = 134217728;

		// Token: 0x04000D0F RID: 3343
		[Token(Token = "0x4000D0F")]
		private const int RESERVED_FIND_ASCII_STRING = 536870912;

		// Token: 0x04000D10 RID: 3344
		[Token(Token = "0x4000D10")]
		private const int SORT_VERSION_WHIDBEY = 4096;

		// Token: 0x04000D11 RID: 3345
		[Token(Token = "0x4000D11")]
		private const int SORT_VERSION_V4 = 393473;

		// Token: 0x04000D12 RID: 3346
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000D12")]
		[OptionalField]
		private SortVersion m_SortVersion;

		// Token: 0x04000D13 RID: 3347
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000D13")]
		[NonSerialized]
		private SimpleCollator collator;

		// Token: 0x04000D14 RID: 3348
		[Token(Token = "0x4000D14")]
		private static Dictionary<string, SimpleCollator> collators;

		// Token: 0x04000D15 RID: 3349
		[Token(Token = "0x4000D15")]
		private static bool managedCollation;

		// Token: 0x04000D16 RID: 3350
		[Token(Token = "0x4000D16")]
		private static bool managedCollationChecked;
	}
}
