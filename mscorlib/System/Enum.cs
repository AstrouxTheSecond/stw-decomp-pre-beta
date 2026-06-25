using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Provides the base class for enumerations.</summary>
	// Token: 0x020000D8 RID: 216
	[Token(Token = "0x20000D8")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public abstract class Enum : ValueType, IComparable, IFormattable, IConvertible
	{
		// Token: 0x060007BB RID: 1979 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007BB")]
		[Address(RVA = "0x3D9ED0", Offset = "0x3D92D0", VA = "0x103D9ED0")]
		private static Enum.ValuesAndNames GetCachedValuesAndNames(RuntimeType enumType, bool getNames)
		{
			return null;
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007BC")]
		[Address(RVA = "0x3DAC40", Offset = "0x3DA040", VA = "0x103DAC40")]
		private static string InternalFormattedHexString(object value)
		{
			return null;
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007BD")]
		[Address(RVA = "0x3DAAC0", Offset = "0x3D9EC0", VA = "0x103DAAC0")]
		private static string InternalFormat(RuntimeType eT, object value)
		{
			return null;
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007BE")]
		[Address(RVA = "0x3DA790", Offset = "0x3D9B90", VA = "0x103DA790")]
		private static string InternalFlagsFormat(RuntimeType eT, object value)
		{
			return null;
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x00007560 File Offset: 0x00005760
		[Token(Token = "0x60007BF")]
		[Address(RVA = "0x3DD3B0", Offset = "0x3DC7B0", VA = "0x103DD3B0")]
		internal static ulong ToUInt64(object value)
		{
			return 0UL;
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x00007578 File Offset: 0x00005778
		[Token(Token = "0x60007C0")]
		[Address(RVA = "0x3DA770", Offset = "0x3D9B70", VA = "0x103DA770")]
		private static int InternalCompareTo(object o1, object o2)
		{
			return 0;
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007C1")]
		[Address(RVA = "0x3DB040", Offset = "0x3DA440", VA = "0x103DB040")]
		internal static RuntimeType InternalGetUnderlyingType(RuntimeType enumType)
		{
			return null;
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x00007590 File Offset: 0x00005790
		[Token(Token = "0x60007C2")]
		[Address(RVA = "0x3D9FE0", Offset = "0x3D93E0", VA = "0x103D9FE0")]
		private static bool GetEnumValuesAndNames(RuntimeType enumType, out ulong[] values, out string[] names)
		{
			return default(bool);
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007C3")]
		[Address(RVA = "0x3DA750", Offset = "0x3D9B50", VA = "0x103DA750")]
		private static object InternalBoxEnum(RuntimeType enumType, long value)
		{
			return null;
		}

		/// <summary>Converts the string representation of the name or numeric value of one or more enumerated constants to an equivalent enumerated object.</summary>
		/// <param name="enumType">An enumeration type.</param>
		/// <param name="value">A string containing the name or value to convert.</param>
		/// <returns>An object of type <paramref name="enumType" /> whose value is represented by <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="enumType" /> or <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="enumType" /> is not an <see cref="T:System.Enum" />.  
		/// -or-  
		/// <paramref name="value" /> is either an empty string or only contains white space.  
		/// -or-  
		/// <paramref name="value" /> is a name, but not one of the named constants defined for the enumeration.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is outside the range of the underlying type of <paramref name="enumType" />.</exception>
		// Token: 0x060007C4 RID: 1988 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007C4")]
		[Address(RVA = "0x3DB180", Offset = "0x3DA580", VA = "0x103DB180")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public static object Parse(Type enumType, string value)
		{
			return null;
		}

		/// <summary>Converts the string representation of the name or numeric value of one or more enumerated constants to an equivalent enumerated object. A parameter specifies whether the operation is case-insensitive.</summary>
		/// <param name="enumType">An enumeration type.</param>
		/// <param name="value">A string containing the name or value to convert.</param>
		/// <param name="ignoreCase">
		///   <see langword="true" /> to ignore case; <see langword="false" /> to regard case.</param>
		/// <returns>An object of type <paramref name="enumType" /> whose value is represented by <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="enumType" /> or <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="enumType" /> is not an <see cref="T:System.Enum" />.  
		/// -or-  
		/// <paramref name="value" /> is either an empty string ("") or only contains white space.  
		/// -or-  
		/// <paramref name="value" /> is a name, but not one of the named constants defined for the enumeration.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is outside the range of the underlying type of <paramref name="enumType" />.</exception>
		// Token: 0x060007C5 RID: 1989 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007C5")]
		[Address(RVA = "0x3DB290", Offset = "0x3DA690", VA = "0x103DB290")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public static object Parse(Type enumType, string value, bool ignoreCase)
		{
			return null;
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x000075A8 File Offset: 0x000057A8
		[Token(Token = "0x60007C6")]
		[Address(RVA = "0x3DD510", Offset = "0x3DC910", VA = "0x103DD510")]
		private static bool TryParseEnum(Type enumType, string value, bool ignoreCase, ref Enum.EnumResult parseResult)
		{
			return default(bool);
		}

		/// <summary>Returns the underlying type of the specified enumeration.</summary>
		/// <param name="enumType">The enumeration whose underlying type will be retrieved.</param>
		/// <returns>The underlying type of <paramref name="enumType" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="enumType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="enumType" /> is not an <see cref="T:System.Enum" />.</exception>
		// Token: 0x060007C7 RID: 1991 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007C7")]
		[Address(RVA = "0x3DA4C0", Offset = "0x3D98C0", VA = "0x103DA4C0")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public static Type GetUnderlyingType(Type enumType)
		{
			return null;
		}

		/// <summary>Retrieves an array of the values of the constants in a specified enumeration.</summary>
		/// <param name="enumType">An enumeration type.</param>
		/// <returns>An array that contains the values of the constants in <paramref name="enumType" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="enumType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="enumType" /> is not an <see cref="T:System.Enum" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The method is invoked by reflection in a reflection-only context,  
		///  -or-  
		///  <paramref name="enumType" /> is a type from an assembly loaded in a reflection-only context.</exception>
		// Token: 0x060007C8 RID: 1992 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007C8")]
		[Address(RVA = "0x3DA570", Offset = "0x3D9970", VA = "0x103DA570")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public static Array GetValues(Type enumType)
		{
			return null;
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007C9")]
		[Address(RVA = "0x3DB050", Offset = "0x3DA450", VA = "0x103DB050")]
		internal static ulong[] InternalGetValues(RuntimeType enumType)
		{
			return null;
		}

		/// <summary>Retrieves the name of the constant in the specified enumeration that has the specified value.</summary>
		/// <param name="enumType">An enumeration type.</param>
		/// <param name="value">The value of a particular enumerated constant in terms of its underlying type.</param>
		/// <returns>A string containing the name of the enumerated constant in <paramref name="enumType" /> whose value is <paramref name="value" />; or <see langword="null" /> if no such constant is found.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="enumType" /> or <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="enumType" /> is not an <see cref="T:System.Enum" />.  
		/// -or-  
		/// <paramref name="value" /> is neither of type <paramref name="enumType" /> nor does it have the same underlying type as <paramref name="enumType" />.</exception>
		// Token: 0x060007CA RID: 1994 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007CA")]
		[Address(RVA = "0x3DA010", Offset = "0x3D9410", VA = "0x103DA010")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public static string GetName(Type enumType, object value)
		{
			return null;
		}

		/// <summary>Retrieves an array of the names of the constants in a specified enumeration.</summary>
		/// <param name="enumType">An enumeration type.</param>
		/// <returns>A string array of the names of the constants in <paramref name="enumType" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="enumType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="enumType" /> parameter is not an <see cref="T:System.Enum" />.</exception>
		// Token: 0x060007CB RID: 1995 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007CB")]
		[Address(RVA = "0x3DA0C0", Offset = "0x3D94C0", VA = "0x103DA0C0")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public static string[] GetNames(Type enumType)
		{
			return null;
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007CC")]
		[Address(RVA = "0x3DAFE0", Offset = "0x3DA3E0", VA = "0x103DAFE0")]
		internal static string[] InternalGetNames(RuntimeType enumType)
		{
			return null;
		}

		/// <summary>Converts the specified object with an integer value to an enumeration member.</summary>
		/// <param name="enumType">The enumeration type to return.</param>
		/// <param name="value">The value convert to an enumeration member.</param>
		/// <returns>An enumeration object whose value is <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="enumType" /> or <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="enumType" /> is not an <see cref="T:System.Enum" />.  
		/// -or-  
		/// <paramref name="value" /> is not type <see cref="T:System.SByte" />, <see cref="T:System.Int16" />, <see cref="T:System.Int32" />, <see cref="T:System.Int64" />, <see cref="T:System.Byte" />, <see cref="T:System.UInt16" />, <see cref="T:System.UInt32" />, or <see cref="T:System.UInt64" />.</exception>
		// Token: 0x060007CD RID: 1997 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007CD")]
		[Address(RVA = "0x3DCAF0", Offset = "0x3DBEF0", VA = "0x103DCAF0")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public static object ToObject(Type enumType, object value)
		{
			return null;
		}

		/// <summary>Returns a Boolean telling whether a given integral value, or its name as a string, exists in a specified enumeration.</summary>
		/// <param name="enumType">An enumeration type.</param>
		/// <param name="value">The value or name of a constant in <paramref name="enumType" />.</param>
		/// <returns>
		///   <see langword="true" /> if a constant in <paramref name="enumType" /> has a value equal to <paramref name="value" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="enumType" /> or <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="enumType" /> is not an <see langword="Enum" />.  
		/// -or-  
		/// The type of <paramref name="value" /> is an enumeration, but it is not an enumeration of type <paramref name="enumType" />.  
		/// -or-  
		/// The type of <paramref name="value" /> is not an underlying type of <paramref name="enumType" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="value" /> is not type <see cref="T:System.SByte" />, <see cref="T:System.Int16" />, <see cref="T:System.Int32" />, <see cref="T:System.Int64" />, <see cref="T:System.Byte" />, <see cref="T:System.UInt16" />, <see cref="T:System.UInt32" />, or <see cref="T:System.UInt64" />, or <see cref="T:System.String" />.</exception>
		// Token: 0x060007CE RID: 1998 RVA: 0x000075C0 File Offset: 0x000057C0
		[Token(Token = "0x60007CE")]
		[Address(RVA = "0x3DB0D0", Offset = "0x3DA4D0", VA = "0x103DB0D0")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public static bool IsDefined(Type enumType, object value)
		{
			return default(bool);
		}

		/// <summary>Converts the specified value of a specified enumerated type to its equivalent string representation according to the specified format.</summary>
		/// <param name="enumType">The enumeration type of the value to convert.</param>
		/// <param name="value">The value to convert.</param>
		/// <param name="format">The output format to use.</param>
		/// <returns>A string representation of <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="enumType" />, <paramref name="value" />, or <paramref name="format" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="enumType" /> parameter is not an <see cref="T:System.Enum" /> type.  
		///  -or-  
		///  The <paramref name="value" /> is from an enumeration that differs in type from <paramref name="enumType" />.  
		///  -or-  
		///  The type of <paramref name="value" /> is not an underlying type of <paramref name="enumType" />.</exception>
		/// <exception cref="T:System.FormatException">The <paramref name="format" /> parameter contains an invalid value.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="format" /> equals "X", but the enumeration type is unknown.</exception>
		// Token: 0x060007CF RID: 1999 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007CF")]
		[Address(RVA = "0x3D99A0", Offset = "0x3D8DA0", VA = "0x103D99A0")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public static string Format(Type enumType, object value, string format)
		{
			return null;
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007D0")]
		[Address(RVA = "0x3DA560", Offset = "0x3D9960", VA = "0x103DA560")]
		private object get_value()
		{
			return null;
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007D1")]
		[Address(RVA = "0x3DA560", Offset = "0x3D9960", VA = "0x103DA560")]
		internal object GetValue()
		{
			return null;
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x000075D8 File Offset: 0x000057D8
		[Token(Token = "0x60007D2")]
		[Address(RVA = "0x3DB0B0", Offset = "0x3DA4B0", VA = "0x103DB0B0")]
		private bool InternalHasFlag(Enum flags)
		{
			return default(bool);
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x000075F0 File Offset: 0x000057F0
		[Token(Token = "0x60007D3")]
		[Address(RVA = "0x3DA000", Offset = "0x3D9400", VA = "0x103DA000")]
		private int get_hashcode()
		{
			return 0;
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare with this instance, or <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is an enumeration value of the same type and with the same underlying value as this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x060007D4 RID: 2004 RVA: 0x00007608 File Offset: 0x00005808
		[Token(Token = "0x60007D4")]
		[Address(RVA = "0x3D9990", Offset = "0x3D8D90", VA = "0x103D9990", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for the value of this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060007D5 RID: 2005 RVA: 0x00007620 File Offset: 0x00005820
		[Token(Token = "0x60007D5")]
		[Address(RVA = "0x3DA000", Offset = "0x3D9400", VA = "0x103DA000", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Converts the value of this instance to its equivalent string representation.</summary>
		/// <returns>The string representation of the value of this instance.</returns>
		// Token: 0x060007D6 RID: 2006 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007D6")]
		[Address(RVA = "0x3DD300", Offset = "0x3DC700", VA = "0x103DD300", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>This method overload is obsolete; use <see cref="M:System.Enum.ToString(System.String)" />.</summary>
		/// <param name="format">A format specification.</param>
		/// <param name="provider">(Obsolete.)</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="format" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> does not contain a valid format specification.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="format" /> equals "X", but the enumeration type is unknown.</exception>
		// Token: 0x060007D7 RID: 2007 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007D7")]
		[Address(RVA = "0x3DD2C0", Offset = "0x3DC6C0", VA = "0x103DD2C0", Slot = "5")]
		[Obsolete]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Compares this instance to a specified object and returns an indication of their relative values.</summary>
		/// <param name="target">An object to compare, or <see langword="null" />.</param>
		/// <returns>A signed number that indicates the relative values of this instance and <paramref name="target" />.  
		///   Value  
		///
		///   Meaning  
		///
		///   Less than zero  
		///
		///   The value of this instance is less than the value of <paramref name="target" />.  
		///
		///   Zero  
		///
		///   The value of this instance is equal to the value of <paramref name="target" />.  
		///
		///   Greater than zero  
		///
		///   The value of this instance is greater than the value of <paramref name="target" />.  
		///
		///  -or-  
		///
		///  <paramref name="target" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="target" /> and this instance are not the same type.</exception>
		/// <exception cref="T:System.InvalidOperationException">This instance is not type <see cref="T:System.SByte" />, <see cref="T:System.Int16" />, <see cref="T:System.Int32" />, <see cref="T:System.Int64" />, <see cref="T:System.Byte" />, <see cref="T:System.UInt16" />, <see cref="T:System.UInt32" />, or <see cref="T:System.UInt64" />.</exception>
		/// <exception cref="T:System.NullReferenceException">This instance is null.</exception>
		// Token: 0x060007D8 RID: 2008 RVA: 0x00007638 File Offset: 0x00005838
		[Token(Token = "0x60007D8")]
		[Address(RVA = "0x3D9820", Offset = "0x3D8C20", VA = "0x103D9820", Slot = "4")]
		public int CompareTo(object target)
		{
			return 0;
		}

		/// <summary>Converts the value of this instance to its equivalent string representation using the specified format.</summary>
		/// <param name="format">A format string.</param>
		/// <returns>The string representation of the value of this instance as specified by <paramref name="format" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="format" /> contains an invalid specification.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="format" /> equals "X", but the enumeration type is unknown.</exception>
		// Token: 0x060007D9 RID: 2009 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007D9")]
		[Address(RVA = "0x3DD0D0", Offset = "0x3DC4D0", VA = "0x103DD0D0")]
		public string ToString(string format)
		{
			return null;
		}

		/// <summary>This method overload is obsolete; use <see cref="M:System.Enum.ToString" />.</summary>
		/// <param name="provider">(obsolete)</param>
		/// <returns>The string representation of the value of this instance.</returns>
		// Token: 0x060007DA RID: 2010 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007DA")]
		[Address(RVA = "0x3DD2E0", Offset = "0x3DC6E0", VA = "0x103DD2E0", Slot = "21")]
		[Obsolete]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Determines whether one or more bit fields are set in the current instance.</summary>
		/// <param name="flag">An enumeration value.</param>
		/// <returns>
		///   <see langword="true" /> if the bit field or bit fields that are set in <paramref name="flag" /> are also set in the current instance; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="flag" /> is a different type than the current instance.</exception>
		// Token: 0x060007DB RID: 2011 RVA: 0x00007650 File Offset: 0x00005850
		[Token(Token = "0x60007DB")]
		[Address(RVA = "0x3DA610", Offset = "0x3D9A10", VA = "0x103DA610")]
		public bool HasFlag(Enum flag)
		{
			return default(bool);
		}

		/// <summary>Returns the type code of the underlying type of this enumeration member.</summary>
		/// <returns>The type code of the underlying type of this instance.</returns>
		/// <exception cref="T:System.InvalidOperationException">The enumeration type is unknown.</exception>
		// Token: 0x060007DC RID: 2012 RVA: 0x00007668 File Offset: 0x00005868
		[Token(Token = "0x60007DC")]
		[Address(RVA = "0x3DA160", Offset = "0x3D9560", VA = "0x103DA160", Slot = "6")]
		public TypeCode GetTypeCode()
		{
			return TypeCode.Empty;
		}

		/// <summary>Converts the current value to a Boolean value based on the underlying type.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>This member always throws an exception.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x060007DD RID: 2013 RVA: 0x00007680 File Offset: 0x00005880
		[Token(Token = "0x60007DD")]
		[Address(RVA = "0x3DB360", Offset = "0x3DA760", VA = "0x103DB360", Slot = "7")]
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return default(bool);
		}

		/// <summary>Converts the current value to a Unicode character based on the underlying type.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>This member always throws an exception.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x060007DE RID: 2014 RVA: 0x00007698 File Offset: 0x00005898
		[Token(Token = "0x60007DE")]
		[Address(RVA = "0x3DB480", Offset = "0x3DA880", VA = "0x103DB480", Slot = "8")]
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return '\0';
		}

		/// <summary>Converts the current value to an 8-bit signed integer based on the underlying type.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The converted value.</returns>
		// Token: 0x060007DF RID: 2015 RVA: 0x000076B0 File Offset: 0x000058B0
		[Token(Token = "0x60007DF")]
		[Address(RVA = "0x3DB8A0", Offset = "0x3DACA0", VA = "0x103DB8A0", Slot = "9")]
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>Converts the current value to an 8-bit unsigned integer based on the underlying type.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The converted value.</returns>
		// Token: 0x060007E0 RID: 2016 RVA: 0x000076C8 File Offset: 0x000058C8
		[Token(Token = "0x60007E0")]
		[Address(RVA = "0x3DB3F0", Offset = "0x3DA7F0", VA = "0x103DB3F0", Slot = "10")]
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>Converts the current value to a 16-bit signed integer based on the underlying type.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The converted value.</returns>
		// Token: 0x060007E1 RID: 2017 RVA: 0x000076E0 File Offset: 0x000058E0
		[Token(Token = "0x60007E1")]
		[Address(RVA = "0x3DB6F0", Offset = "0x3DAAF0", VA = "0x103DB6F0", Slot = "11")]
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>Converts the current value to a 16-bit unsigned integer based on the underlying type.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The converted value.</returns>
		// Token: 0x060007E2 RID: 2018 RVA: 0x000076F8 File Offset: 0x000058F8
		[Token(Token = "0x60007E2")]
		[Address(RVA = "0x3DBA10", Offset = "0x3DAE10", VA = "0x103DBA10", Slot = "12")]
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>Converts the current value to a 32-bit signed integer based on the underlying type.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The converted value.</returns>
		// Token: 0x060007E3 RID: 2019 RVA: 0x00007710 File Offset: 0x00005910
		[Token(Token = "0x60007E3")]
		[Address(RVA = "0x3DB780", Offset = "0x3DAB80", VA = "0x103DB780", Slot = "13")]
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>Converts the current value to a 32-bit unsigned integer based on the underlying type.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The converted value.</returns>
		// Token: 0x060007E4 RID: 2020 RVA: 0x00007728 File Offset: 0x00005928
		[Token(Token = "0x60007E4")]
		[Address(RVA = "0x3DBAA0", Offset = "0x3DAEA0", VA = "0x103DBAA0", Slot = "14")]
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return 0U;
		}

		/// <summary>Converts the current value to a 64-bit signed integer based on the underlying type.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The converted value.</returns>
		// Token: 0x060007E5 RID: 2021 RVA: 0x00007740 File Offset: 0x00005940
		[Token(Token = "0x60007E5")]
		[Address(RVA = "0x3DB810", Offset = "0x3DAC10", VA = "0x103DB810", Slot = "15")]
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return 0L;
		}

		/// <summary>Converts the current value to a 64-bit unsigned integer based on the underlying type.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The converted value.</returns>
		// Token: 0x060007E6 RID: 2022 RVA: 0x00007758 File Offset: 0x00005958
		[Token(Token = "0x60007E6")]
		[Address(RVA = "0x3DBB30", Offset = "0x3DAF30", VA = "0x103DBB30", Slot = "16")]
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return 0UL;
		}

		/// <summary>Converts the current value to a single-precision floating-point number based on the underlying type.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>This member always throws an exception.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x060007E7 RID: 2023 RVA: 0x00007770 File Offset: 0x00005970
		[Token(Token = "0x60007E7")]
		[Address(RVA = "0x3DB930", Offset = "0x3DAD30", VA = "0x103DB930", Slot = "17")]
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return 0f;
		}

		/// <summary>Converts the current value to a double-precision floating point number based on the underlying type.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>This member always throws an exception.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x060007E8 RID: 2024 RVA: 0x00007788 File Offset: 0x00005988
		[Token(Token = "0x60007E8")]
		[Address(RVA = "0x3DB660", Offset = "0x3DAA60", VA = "0x103DB660", Slot = "18")]
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return 0.0;
		}

		/// <summary>Converts the current value to a <see cref="T:System.Decimal" /> based on the underlying type.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>This member always throws an exception.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x060007E9 RID: 2025 RVA: 0x000077A0 File Offset: 0x000059A0
		[Token(Token = "0x60007E9")]
		[Address(RVA = "0x3DB5C0", Offset = "0x3DA9C0", VA = "0x103DB5C0", Slot = "19")]
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return 0m;
		}

		/// <summary>Converts the current value to a <see cref="T:System.DateTime" /> based on the underlying type.</summary>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>This member always throws an exception.</returns>
		/// <exception cref="T:System.InvalidCastException">In all cases.</exception>
		// Token: 0x060007EA RID: 2026 RVA: 0x000077B8 File Offset: 0x000059B8
		[Token(Token = "0x60007EA")]
		[Address(RVA = "0x3DB510", Offset = "0x3DA910", VA = "0x103DB510", Slot = "20")]
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			return default(DateTime);
		}

		/// <summary>Converts the current value to a specified type based on the underlying type.</summary>
		/// <param name="type">The type to convert to.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The converted value.</returns>
		// Token: 0x060007EB RID: 2027 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007EB")]
		[Address(RVA = "0x3DB9C0", Offset = "0x3DADC0", VA = "0x103DB9C0", Slot = "22")]
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the specified 8-bit signed integer value to an enumeration member.</summary>
		/// <param name="enumType">The enumeration type to return.</param>
		/// <param name="value">The value to convert to an enumeration member.</param>
		/// <returns>An instance of the enumeration set to <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="enumType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="enumType" /> is not an <see cref="T:System.Enum" />.</exception>
		// Token: 0x060007EC RID: 2028 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007EC")]
		[Address(RVA = "0x3DCF20", Offset = "0x3DC320", VA = "0x103DCF20")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x97E0", Offset = "0x8BE0")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x97E0", Offset = "0x8BE0")]
		public static object ToObject(Type enumType, sbyte value)
		{
			return null;
		}

		/// <summary>Converts the specified 16-bit signed integer to an enumeration member.</summary>
		/// <param name="enumType">The enumeration type to return.</param>
		/// <param name="value">The value to convert to an enumeration member.</param>
		/// <returns>An instance of the enumeration set to <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="enumType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="enumType" /> is not an <see cref="T:System.Enum" />.</exception>
		// Token: 0x060007ED RID: 2029 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007ED")]
		[Address(RVA = "0x3DC430", Offset = "0x3DB830", VA = "0x103DC430")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public static object ToObject(Type enumType, short value)
		{
			return null;
		}

		/// <summary>Converts the specified 32-bit signed integer to an enumeration member.</summary>
		/// <param name="enumType">The enumeration type to return.</param>
		/// <param name="value">The value to convert to an enumeration member.</param>
		/// <returns>An instance of the enumeration set to <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="enumType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="enumType" /> is not an <see cref="T:System.Enum" />.</exception>
		// Token: 0x060007EE RID: 2030 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007EE")]
		[Address(RVA = "0x3DC790", Offset = "0x3DBB90", VA = "0x103DC790")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public static object ToObject(Type enumType, int value)
		{
			return null;
		}

		/// <summary>Converts the specified 8-bit unsigned integer to an enumeration member.</summary>
		/// <param name="enumType">The enumeration type to return.</param>
		/// <param name="value">The value to convert to an enumeration member.</param>
		/// <returns>An instance of the enumeration set to <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="enumType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="enumType" /> is not an <see cref="T:System.Enum" />.</exception>
		// Token: 0x060007EF RID: 2031 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007EF")]
		[Address(RVA = "0x3DBF20", Offset = "0x3DB320", VA = "0x103DBF20")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public static object ToObject(Type enumType, byte value)
		{
			return null;
		}

		/// <summary>Converts the specified 16-bit unsigned integer value to an enumeration member.</summary>
		/// <param name="enumType">The enumeration type to return.</param>
		/// <param name="value">The value to convert to an enumeration member.</param>
		/// <returns>An instance of the enumeration set to <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="enumType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="enumType" /> is not an <see cref="T:System.Enum" />.</exception>
		// Token: 0x060007F0 RID: 2032 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007F0")]
		[Address(RVA = "0x3DC280", Offset = "0x3DB680", VA = "0x103DC280")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x26A50", Offset = "0x25E50")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x26A50", Offset = "0x25E50")]
		public static object ToObject(Type enumType, ushort value)
		{
			return null;
		}

		/// <summary>Converts the specified 32-bit unsigned integer value to an enumeration member.</summary>
		/// <param name="enumType">The enumeration type to return.</param>
		/// <param name="value">The value to convert to an enumeration member.</param>
		/// <returns>An instance of the enumeration set to <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="enumType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="enumType" /> is not an <see cref="T:System.Enum" />.</exception>
		// Token: 0x060007F1 RID: 2033 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007F1")]
		[Address(RVA = "0x3DBD70", Offset = "0x3DB170", VA = "0x103DBD70")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x26A50", Offset = "0x25E50")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x26A50", Offset = "0x25E50")]
		public static object ToObject(Type enumType, uint value)
		{
			return null;
		}

		/// <summary>Converts the specified 64-bit signed integer to an enumeration member.</summary>
		/// <param name="enumType">The enumeration type to return.</param>
		/// <param name="value">The value to convert to an enumeration member.</param>
		/// <returns>An instance of the enumeration set to <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="enumType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="enumType" /> is not an <see cref="T:System.Enum" />.</exception>
		// Token: 0x060007F2 RID: 2034 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007F2")]
		[Address(RVA = "0x3DC940", Offset = "0x3DBD40", VA = "0x103DC940")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public static object ToObject(Type enumType, long value)
		{
			return null;
		}

		/// <summary>Converts the specified 64-bit unsigned integer value to an enumeration member.</summary>
		/// <param name="enumType">The enumeration type to return.</param>
		/// <param name="value">The value to convert to an enumeration member.</param>
		/// <returns>An instance of the enumeration set to <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="enumType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="enumType" /> is not an <see cref="T:System.Enum" />.</exception>
		// Token: 0x060007F3 RID: 2035 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007F3")]
		[Address(RVA = "0x3DC0D0", Offset = "0x3DB4D0", VA = "0x103DC0D0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x97E0", Offset = "0x8BE0")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x97E0", Offset = "0x8BE0")]
		public static object ToObject(Type enumType, ulong value)
		{
			return null;
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007F4")]
		[Address(RVA = "0x3DC5E0", Offset = "0x3DB9E0", VA = "0x103DC5E0")]
		private static object ToObject(Type enumType, char value)
		{
			return null;
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007F5")]
		[Address(RVA = "0x3DBBC0", Offset = "0x3DAFC0", VA = "0x103DBBC0")]
		private static object ToObject(Type enumType, bool value)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Enum" /> class.</summary>
		// Token: 0x060007F6 RID: 2038 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007F6")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		protected Enum()
		{
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60007F7")]
		[Address(RVA = "0x3DDC30", Offset = "0x3DD030", VA = "0x103DDC30")]
		static Enum()
		{
		}

		// Token: 0x04000333 RID: 819
		[Token(Token = "0x4000333")]
		private static readonly char[] enumSeperatorCharArray;

		// Token: 0x04000334 RID: 820
		[Token(Token = "0x4000334")]
		private const string enumSeperator = ", ";

		// Token: 0x020000D9 RID: 217
		[Token(Token = "0x20000D9")]
		private enum ParseFailureKind
		{
			// Token: 0x04000336 RID: 822
			[Token(Token = "0x4000336")]
			None,
			// Token: 0x04000337 RID: 823
			[Token(Token = "0x4000337")]
			Argument,
			// Token: 0x04000338 RID: 824
			[Token(Token = "0x4000338")]
			ArgumentNull,
			// Token: 0x04000339 RID: 825
			[Token(Token = "0x4000339")]
			ArgumentWithParameter,
			// Token: 0x0400033A RID: 826
			[Token(Token = "0x400033A")]
			UnhandledException
		}

		// Token: 0x020000DA RID: 218
		[Token(Token = "0x20000DA")]
		private struct EnumResult
		{
			// Token: 0x060007F8 RID: 2040 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60007F8")]
			[Address(RVA = "0x3D9700", Offset = "0x3D8B00", VA = "0x103D9700")]
			internal void Init(bool canMethodThrow)
			{
			}

			// Token: 0x060007F9 RID: 2041 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60007F9")]
			[Address(RVA = "0x3D97B0", Offset = "0x3D8BB0", VA = "0x103D97B0")]
			internal void SetFailure(Exception unhandledException)
			{
			}

			// Token: 0x060007FA RID: 2042 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60007FA")]
			[Address(RVA = "0x3D97D0", Offset = "0x3D8BD0", VA = "0x103D97D0")]
			internal void SetFailure(Enum.ParseFailureKind failure, string failureParameter)
			{
			}

			// Token: 0x060007FB RID: 2043 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60007FB")]
			[Address(RVA = "0x3D9750", Offset = "0x3D8B50", VA = "0x103D9750")]
			internal void SetFailure(Enum.ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument)
			{
			}

			// Token: 0x060007FC RID: 2044 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60007FC")]
			[Address(RVA = "0x3D95D0", Offset = "0x3D89D0", VA = "0x103D95D0")]
			internal Exception GetEnumParseException()
			{
				return null;
			}

			// Token: 0x0400033B RID: 827
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400033B")]
			internal object parsedEnum;

			// Token: 0x0400033C RID: 828
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400033C")]
			internal bool canThrow;

			// Token: 0x0400033D RID: 829
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400033D")]
			internal Enum.ParseFailureKind m_failure;

			// Token: 0x0400033E RID: 830
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400033E")]
			internal string m_failureMessageID;

			// Token: 0x0400033F RID: 831
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400033F")]
			internal string m_failureParameter;

			// Token: 0x04000340 RID: 832
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000340")]
			internal object m_failureMessageFormatArgument;

			// Token: 0x04000341 RID: 833
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000341")]
			internal Exception m_innerException;
		}

		// Token: 0x020000DB RID: 219
		[Token(Token = "0x20000DB")]
		private class ValuesAndNames
		{
			// Token: 0x060007FD RID: 2045 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60007FD")]
			[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
			public ValuesAndNames(ulong[] values, string[] names)
			{
			}

			// Token: 0x04000342 RID: 834
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000342")]
			public ulong[] Values;

			// Token: 0x04000343 RID: 835
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000343")]
			public string[] Names;
		}
	}
}
