using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Converts a base data type to another base data type.</summary>
	// Token: 0x020000C9 RID: 201
	[Token(Token = "0x20000C9")]
	public static class Convert
	{
		/// <summary>Returns the <see cref="T:System.TypeCode" /> for the specified object.</summary>
		/// <param name="value">An object that implements the <see cref="T:System.IConvertible" /> interface.</param>
		/// <returns>The <see cref="T:System.TypeCode" /> for <paramref name="value" />, or <see cref="F:System.TypeCode.Empty" /> if <paramref name="value" /> is <see langword="null" />.</returns>
		// Token: 0x060005A6 RID: 1446 RVA: 0x00004CE0 File Offset: 0x00002EE0
		[Token(Token = "0x60005A6")]
		[Address(RVA = "0x727540", Offset = "0x726940", VA = "0x10727540")]
		public static TypeCode GetTypeCode(object value)
		{
			return TypeCode.Empty;
		}

		/// <summary>Returns an object of the specified type whose value is equivalent to the specified object. A parameter supplies culture-specific formatting information.</summary>
		/// <param name="value">An object that implements the <see cref="T:System.IConvertible" /> interface.</param>
		/// <param name="typeCode">The type of object to return.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>An object whose underlying type is <paramref name="typeCode" /> and whose value is equivalent to <paramref name="value" />.  
		///  -or-  
		///  A null reference (<see langword="Nothing" /> in Visual Basic), if <paramref name="value" /> is <see langword="null" /> and <paramref name="typeCode" /> is <see cref="F:System.TypeCode.Empty" />, <see cref="F:System.TypeCode.String" />, or <see cref="F:System.TypeCode.Object" />.</returns>
		/// <exception cref="T:System.InvalidCastException">This conversion is not supported.  
		///  -or-  
		///  <paramref name="value" /> is <see langword="null" /> and <paramref name="typeCode" /> specifies a value type.  
		///  -or-  
		///  <paramref name="value" /> does not implement the <see cref="T:System.IConvertible" /> interface.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not in a format for the <paramref name="typeCode" /> type recognized by <paramref name="provider" />.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is out of the range of the <paramref name="typeCode" /> type.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="typeCode" /> is invalid.</exception>
		// Token: 0x060005A7 RID: 1447 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60005A7")]
		[Address(RVA = "0x725150", Offset = "0x724550", VA = "0x10725150")]
		public static object ChangeType(object value, TypeCode typeCode, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60005A8")]
		[Address(RVA = "0x726340", Offset = "0x725740", VA = "0x10726340")]
		internal static object DefaultToType(IConvertible value, Type targetType, IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Returns an object of the specified type whose value is equivalent to the specified object. A parameter supplies culture-specific formatting information.</summary>
		/// <param name="value">An object that implements the <see cref="T:System.IConvertible" /> interface.</param>
		/// <param name="conversionType">The type of object to return.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>An object whose type is <paramref name="conversionType" /> and whose value is equivalent to <paramref name="value" />.  
		///  -or-  
		///  <paramref name="value" />, if the <see cref="T:System.Type" /> of <paramref name="value" /> and <paramref name="conversionType" /> are equal.  
		///  -or-  
		///  A null reference (<see langword="Nothing" /> in Visual Basic), if <paramref name="value" /> is <see langword="null" /> and <paramref name="conversionType" /> is not a value type.</returns>
		/// <exception cref="T:System.InvalidCastException">This conversion is not supported.  
		///  -or-  
		///  <paramref name="value" /> is <see langword="null" /> and <paramref name="conversionType" /> is a value type.  
		///  -or-  
		///  <paramref name="value" /> does not implement the <see cref="T:System.IConvertible" /> interface.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not in a format for <paramref name="conversionType" /> recognized by <paramref name="provider" />.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is out of the range of <paramref name="conversionType" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="conversionType" /> is <see langword="null" />.</exception>
		// Token: 0x060005A9 RID: 1449 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60005A9")]
		[Address(RVA = "0x725580", Offset = "0x724980", VA = "0x10725580")]
		public static object ChangeType(object value, Type conversionType, IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the value of the specified object to an equivalent Boolean value, using the specified culture-specific formatting information.</summary>
		/// <param name="value">An object that implements the <see cref="T:System.IConvertible" /> interface, or <see langword="null" />.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>
		///   <see langword="true" /> or <see langword="false" />, which reflects the value returned by invoking the <see cref="M:System.IConvertible.ToBoolean(System.IFormatProvider)" /> method for the underlying type of <paramref name="value" />. If <paramref name="value" /> is <see langword="null" />, the method returns <see langword="false" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is a string that does not equal <see cref="F:System.Boolean.TrueString" /> or <see cref="F:System.Boolean.FalseString" />.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> does not implement the <see cref="T:System.IConvertible" /> interface.  
		/// -or-  
		/// The conversion of <paramref name="value" /> to a <see cref="T:System.Boolean" /> is not supported.</exception>
		// Token: 0x060005AA RID: 1450 RVA: 0x00004CF8 File Offset: 0x00002EF8
		[Token(Token = "0x60005AA")]
		[Address(RVA = "0x727DB0", Offset = "0x7271B0", VA = "0x10727DB0")]
		public static bool ToBoolean(object value, IFormatProvider provider)
		{
			return default(bool);
		}

		/// <summary>Converts the value of the specified 8-bit signed integer to an equivalent Boolean value.</summary>
		/// <param name="value">The 8-bit signed integer to convert.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is not zero; otherwise, <see langword="false" />.</returns>
		// Token: 0x060005AB RID: 1451 RVA: 0x00004D10 File Offset: 0x00002F10
		[Token(Token = "0x60005AB")]
		[Address(RVA = "0x727E90", Offset = "0x727290", VA = "0x10727E90")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static bool ToBoolean(sbyte value)
		{
			return default(bool);
		}

		/// <summary>Converts the value of the specified 8-bit unsigned integer to an equivalent Boolean value.</summary>
		/// <param name="value">The 8-bit unsigned integer to convert.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is not zero; otherwise, <see langword="false" />.</returns>
		// Token: 0x060005AC RID: 1452 RVA: 0x00004D28 File Offset: 0x00002F28
		[Token(Token = "0x60005AC")]
		[Address(RVA = "0x727E90", Offset = "0x727290", VA = "0x10727E90")]
		public static bool ToBoolean(byte value)
		{
			return default(bool);
		}

		/// <summary>Converts the value of the specified 16-bit signed integer to an equivalent Boolean value.</summary>
		/// <param name="value">The 16-bit signed integer to convert.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is not zero; otherwise, <see langword="false" />.</returns>
		// Token: 0x060005AD RID: 1453 RVA: 0x00004D40 File Offset: 0x00002F40
		[Token(Token = "0x60005AD")]
		[Address(RVA = "0x727CE0", Offset = "0x7270E0", VA = "0x10727CE0")]
		public static bool ToBoolean(short value)
		{
			return default(bool);
		}

		/// <summary>Converts the value of the specified 16-bit unsigned integer to an equivalent Boolean value.</summary>
		/// <param name="value">The 16-bit unsigned integer to convert.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is not zero; otherwise, <see langword="false" />.</returns>
		// Token: 0x060005AE RID: 1454 RVA: 0x00004D58 File Offset: 0x00002F58
		[Token(Token = "0x60005AE")]
		[Address(RVA = "0x727CE0", Offset = "0x7270E0", VA = "0x10727CE0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static bool ToBoolean(ushort value)
		{
			return default(bool);
		}

		/// <summary>Converts the value of the specified 32-bit signed integer to an equivalent Boolean value.</summary>
		/// <param name="value">The 32-bit signed integer to convert.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is not zero; otherwise, <see langword="false" />.</returns>
		// Token: 0x060005AF RID: 1455 RVA: 0x00004D70 File Offset: 0x00002F70
		[Token(Token = "0x60005AF")]
		[Address(RVA = "0x727D10", Offset = "0x727110", VA = "0x10727D10")]
		public static bool ToBoolean(int value)
		{
			return default(bool);
		}

		/// <summary>Converts the value of the specified 32-bit unsigned integer to an equivalent Boolean value.</summary>
		/// <param name="value">The 32-bit unsigned integer to convert.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is not zero; otherwise, <see langword="false" />.</returns>
		// Token: 0x060005B0 RID: 1456 RVA: 0x00004D88 File Offset: 0x00002F88
		[Token(Token = "0x60005B0")]
		[Address(RVA = "0x727D10", Offset = "0x727110", VA = "0x10727D10")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static bool ToBoolean(uint value)
		{
			return default(bool);
		}

		/// <summary>Converts the value of the specified 64-bit signed integer to an equivalent Boolean value.</summary>
		/// <param name="value">The 64-bit signed integer to convert.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is not zero; otherwise, <see langword="false" />.</returns>
		// Token: 0x060005B1 RID: 1457 RVA: 0x00004DA0 File Offset: 0x00002FA0
		[Token(Token = "0x60005B1")]
		[Address(RVA = "0x727D90", Offset = "0x727190", VA = "0x10727D90")]
		public static bool ToBoolean(long value)
		{
			return default(bool);
		}

		/// <summary>Converts the value of the specified 64-bit unsigned integer to an equivalent Boolean value.</summary>
		/// <param name="value">The 64-bit unsigned integer to convert.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is not zero; otherwise, <see langword="false" />.</returns>
		// Token: 0x060005B2 RID: 1458 RVA: 0x00004DB8 File Offset: 0x00002FB8
		[Token(Token = "0x60005B2")]
		[Address(RVA = "0x727D90", Offset = "0x727190", VA = "0x10727D90")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static bool ToBoolean(ulong value)
		{
			return default(bool);
		}

		/// <summary>Converts the specified string representation of a logical value to its Boolean equivalent, using the specified culture-specific formatting information.</summary>
		/// <param name="value">A string that contains the value of either <see cref="F:System.Boolean.TrueString" /> or <see cref="F:System.Boolean.FalseString" />.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information. This parameter is ignored.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> equals <see cref="F:System.Boolean.TrueString" />, or <see langword="false" /> if <paramref name="value" /> equals <see cref="F:System.Boolean.FalseString" /> or <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not equal to <see cref="F:System.Boolean.TrueString" /> or <see cref="F:System.Boolean.FalseString" />.</exception>
		// Token: 0x060005B3 RID: 1459 RVA: 0x00004DD0 File Offset: 0x00002FD0
		[Token(Token = "0x60005B3")]
		[Address(RVA = "0x727E30", Offset = "0x727230", VA = "0x10727E30")]
		public static bool ToBoolean(string value, IFormatProvider provider)
		{
			return default(bool);
		}

		/// <summary>Converts the value of the specified single-precision floating-point number to an equivalent Boolean value.</summary>
		/// <param name="value">The single-precision floating-point number to convert.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is not zero; otherwise, <see langword="false" />.</returns>
		// Token: 0x060005B4 RID: 1460 RVA: 0x00004DE8 File Offset: 0x00002FE8
		[Token(Token = "0x60005B4")]
		[Address(RVA = "0x727EA0", Offset = "0x7272A0", VA = "0x10727EA0")]
		public static bool ToBoolean(float value)
		{
			return default(bool);
		}

		/// <summary>Converts the value of the specified double-precision floating-point number to an equivalent Boolean value.</summary>
		/// <param name="value">The double-precision floating-point number to convert.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is not zero; otherwise, <see langword="false" />.</returns>
		// Token: 0x060005B5 RID: 1461 RVA: 0x00004E00 File Offset: 0x00003000
		[Token(Token = "0x60005B5")]
		[Address(RVA = "0x727CF0", Offset = "0x7270F0", VA = "0x10727CF0")]
		public static bool ToBoolean(double value)
		{
			return default(bool);
		}

		/// <summary>Converts the value of the specified decimal number to an equivalent Boolean value.</summary>
		/// <param name="value">The number to convert.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is not zero; otherwise, <see langword="false" />.</returns>
		// Token: 0x060005B6 RID: 1462 RVA: 0x00004E18 File Offset: 0x00003018
		[Token(Token = "0x60005B6")]
		[Address(RVA = "0x727D20", Offset = "0x727120", VA = "0x10727D20")]
		public static bool ToBoolean(decimal value)
		{
			return default(bool);
		}

		/// <summary>Converts the value of the specified object to its equivalent Unicode character, using the specified culture-specific formatting information.</summary>
		/// <param name="value">An object that implements the <see cref="T:System.IConvertible" /> interface.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A Unicode character that is equivalent to <paramref name="value" />, or <see cref="F:System.Char.MinValue" /> if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is a null string.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> does not implement the <see cref="T:System.IConvertible" /> interface.  
		/// -or-  
		/// The conversion of <paramref name="value" /> to a <see cref="T:System.Char" /> is not supported.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.Char.MinValue" /> or greater than <see cref="F:System.Char.MaxValue" />.</exception>
		// Token: 0x060005B7 RID: 1463 RVA: 0x00004E30 File Offset: 0x00003030
		[Token(Token = "0x60005B7")]
		[Address(RVA = "0x728870", Offset = "0x727C70", VA = "0x10728870")]
		public static char ToChar(object value, IFormatProvider provider)
		{
			return '\0';
		}

		/// <summary>Converts the value of the specified 8-bit signed integer to its equivalent Unicode character.</summary>
		/// <param name="value">The 8-bit signed integer to convert.</param>
		/// <returns>A Unicode character that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.Char.MinValue" />.</exception>
		// Token: 0x060005B8 RID: 1464 RVA: 0x00004E48 File Offset: 0x00003048
		[Token(Token = "0x60005B8")]
		[Address(RVA = "0x728710", Offset = "0x727B10", VA = "0x10728710")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static char ToChar(sbyte value)
		{
			return '\0';
		}

		/// <summary>Converts the value of the specified 8-bit unsigned integer to its equivalent Unicode character.</summary>
		/// <param name="value">The 8-bit unsigned integer to convert.</param>
		/// <returns>A Unicode character that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x060005B9 RID: 1465 RVA: 0x00004E60 File Offset: 0x00003060
		[Token(Token = "0x60005B9")]
		[Address(RVA = "0x728690", Offset = "0x727A90", VA = "0x10728690")]
		public static char ToChar(byte value)
		{
			return '\0';
		}

		/// <summary>Converts the value of the specified 16-bit signed integer to its equivalent Unicode character.</summary>
		/// <param name="value">The 16-bit signed integer to convert.</param>
		/// <returns>A Unicode character that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.Char.MinValue" />.</exception>
		// Token: 0x060005BA RID: 1466 RVA: 0x00004E78 File Offset: 0x00003078
		[Token(Token = "0x60005BA")]
		[Address(RVA = "0x7288F0", Offset = "0x727CF0", VA = "0x107288F0")]
		public static char ToChar(short value)
		{
			return '\0';
		}

		/// <summary>Converts the value of the specified 16-bit unsigned integer to its equivalent Unicode character.</summary>
		/// <param name="value">The 16-bit unsigned integer to convert.</param>
		/// <returns>A Unicode character that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x060005BB RID: 1467 RVA: 0x00004E90 File Offset: 0x00003090
		[Token(Token = "0x60005BB")]
		[Address(RVA = "0x728680", Offset = "0x727A80", VA = "0x10728680")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static char ToChar(ushort value)
		{
			return '\0';
		}

		/// <summary>Converts the value of the specified 32-bit signed integer to its equivalent Unicode character.</summary>
		/// <param name="value">The 32-bit signed integer to convert.</param>
		/// <returns>A Unicode character that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.Char.MinValue" /> or greater than <see cref="F:System.Char.MaxValue" />.</exception>
		// Token: 0x060005BC RID: 1468 RVA: 0x00004EA8 File Offset: 0x000030A8
		[Token(Token = "0x60005BC")]
		[Address(RVA = "0x728780", Offset = "0x727B80", VA = "0x10728780")]
		public static char ToChar(int value)
		{
			return '\0';
		}

		/// <summary>Converts the value of the specified 32-bit unsigned integer to its equivalent Unicode character.</summary>
		/// <param name="value">The 32-bit unsigned integer to convert.</param>
		/// <returns>A Unicode character that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Char.MaxValue" />.</exception>
		// Token: 0x060005BD RID: 1469 RVA: 0x00004EC0 File Offset: 0x000030C0
		[Token(Token = "0x60005BD")]
		[Address(RVA = "0x7286A0", Offset = "0x727AA0", VA = "0x107286A0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static char ToChar(uint value)
		{
			return '\0';
		}

		/// <summary>Converts the value of the specified 64-bit signed integer to its equivalent Unicode character.</summary>
		/// <param name="value">The 64-bit signed integer to convert.</param>
		/// <returns>A Unicode character that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.Char.MinValue" /> or greater than <see cref="F:System.Char.MaxValue" />.</exception>
		// Token: 0x060005BE RID: 1470 RVA: 0x00004ED8 File Offset: 0x000030D8
		[Token(Token = "0x60005BE")]
		[Address(RVA = "0x7287F0", Offset = "0x727BF0", VA = "0x107287F0")]
		public static char ToChar(long value)
		{
			return '\0';
		}

		/// <summary>Converts the value of the specified 64-bit unsigned integer to its equivalent Unicode character.</summary>
		/// <param name="value">The 64-bit unsigned integer to convert.</param>
		/// <returns>A Unicode character that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Char.MaxValue" />.</exception>
		// Token: 0x060005BF RID: 1471 RVA: 0x00004EF0 File Offset: 0x000030F0
		[Token(Token = "0x60005BF")]
		[Address(RVA = "0x728A10", Offset = "0x727E10", VA = "0x10728A10")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static char ToChar(ulong value)
		{
			return '\0';
		}

		/// <summary>Converts the first character of a specified string to a Unicode character.</summary>
		/// <param name="value">A string of length 1.</param>
		/// <returns>A Unicode character that is equivalent to the first and only character in <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">The length of <paramref name="value" /> is not 1.</exception>
		// Token: 0x060005C0 RID: 1472 RVA: 0x00004F08 File Offset: 0x00003108
		[Token(Token = "0x60005C0")]
		[Address(RVA = "0x728A80", Offset = "0x727E80", VA = "0x10728A80")]
		public static char ToChar(string value)
		{
			return '\0';
		}

		/// <summary>Converts the first character of a specified string to a Unicode character, using specified culture-specific formatting information.</summary>
		/// <param name="value">A string of length 1 or <see langword="null" />.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information. This parameter is ignored.</param>
		/// <returns>A Unicode character that is equivalent to the first and only character in <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">The length of <paramref name="value" /> is not 1.</exception>
		// Token: 0x060005C1 RID: 1473 RVA: 0x00004F20 File Offset: 0x00003120
		[Token(Token = "0x60005C1")]
		[Address(RVA = "0x728960", Offset = "0x727D60", VA = "0x10728960")]
		public static char ToChar(string value, IFormatProvider provider)
		{
			return '\0';
		}

		/// <summary>Converts the value of the specified object to an 8-bit signed integer, using the specified culture-specific formatting information.</summary>
		/// <param name="value">An object that implements the <see cref="T:System.IConvertible" /> interface.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>An 8-bit signed integer that is equivalent to <paramref name="value" />, or zero if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not in an appropriate format.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> does not implement the <see cref="T:System.IConvertible" /> interface.  
		/// -or-  
		/// The conversion is not supported.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.SByte.MinValue" /> or greater than <see cref="F:System.SByte.MaxValue" />.</exception>
		// Token: 0x060005C2 RID: 1474 RVA: 0x00004F38 File Offset: 0x00003138
		[Token(Token = "0x60005C2")]
		[Address(RVA = "0x72A6F0", Offset = "0x729AF0", VA = "0x1072A6F0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static sbyte ToSByte(object value, IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>Converts the specified Boolean value to the equivalent 8-bit signed integer.</summary>
		/// <param name="value">The Boolean value to convert.</param>
		/// <returns>The number 1 if <paramref name="value" /> is <see langword="true" />; otherwise, 0.</returns>
		// Token: 0x060005C3 RID: 1475 RVA: 0x00004F50 File Offset: 0x00003150
		[Token(Token = "0x60005C3")]
		[Address(RVA = "0x727F30", Offset = "0x727330", VA = "0x10727F30")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static sbyte ToSByte(bool value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified Unicode character to the equivalent 8-bit signed integer.</summary>
		/// <param name="value">The Unicode character to convert.</param>
		/// <returns>An 8-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.SByte.MaxValue" />.</exception>
		// Token: 0x060005C4 RID: 1476 RVA: 0x00004F68 File Offset: 0x00003168
		[Token(Token = "0x60005C4")]
		[Address(RVA = "0x72A600", Offset = "0x729A00", VA = "0x1072A600")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static sbyte ToSByte(char value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 8-bit unsigned integer to the equivalent 8-bit signed integer.</summary>
		/// <param name="value">The 8-bit unsigned integer to convert.</param>
		/// <returns>An 8-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.SByte.MaxValue" />.</exception>
		// Token: 0x060005C5 RID: 1477 RVA: 0x00004F80 File Offset: 0x00003180
		[Token(Token = "0x60005C5")]
		[Address(RVA = "0x72A9F0", Offset = "0x729DF0", VA = "0x1072A9F0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static sbyte ToSByte(byte value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 16-bit signed integer to the equivalent 8-bit signed integer.</summary>
		/// <param name="value">The 16-bit signed integer to convert.</param>
		/// <returns>An 8-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.SByte.MaxValue" /> or less than <see cref="F:System.SByte.MinValue" />.</exception>
		// Token: 0x060005C6 RID: 1478 RVA: 0x00004F98 File Offset: 0x00003198
		[Token(Token = "0x60005C6")]
		[Address(RVA = "0x72AB00", Offset = "0x729F00", VA = "0x1072AB00")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static sbyte ToSByte(short value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 16-bit unsigned integer to the equivalent 8-bit signed integer.</summary>
		/// <param name="value">The 16-bit unsigned integer to convert.</param>
		/// <returns>An 8-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.SByte.MaxValue" />.</exception>
		// Token: 0x060005C7 RID: 1479 RVA: 0x00004FB0 File Offset: 0x000031B0
		[Token(Token = "0x60005C7")]
		[Address(RVA = "0x72A8A0", Offset = "0x729CA0", VA = "0x1072A8A0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static sbyte ToSByte(ushort value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 32-bit signed integer to an equivalent 8-bit signed integer.</summary>
		/// <param name="value">The 32-bit signed integer to convert.</param>
		/// <returns>An 8-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.SByte.MaxValue" /> or less than <see cref="F:System.SByte.MinValue" />.</exception>
		// Token: 0x060005C8 RID: 1480 RVA: 0x00004FC8 File Offset: 0x000031C8
		[Token(Token = "0x60005C8")]
		[Address(RVA = "0x72A980", Offset = "0x729D80", VA = "0x1072A980")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static sbyte ToSByte(int value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 32-bit unsigned integer to an equivalent 8-bit signed integer.</summary>
		/// <param name="value">The 32-bit unsigned integer to convert.</param>
		/// <returns>An 8-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.SByte.MaxValue" /> or less than <see cref="F:System.SByte.MinValue" />.</exception>
		// Token: 0x060005C9 RID: 1481 RVA: 0x00004FE0 File Offset: 0x000031E0
		[Token(Token = "0x60005C9")]
		[Address(RVA = "0x72A830", Offset = "0x729C30", VA = "0x1072A830")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static sbyte ToSByte(uint value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 64-bit signed integer to an equivalent 8-bit signed integer.</summary>
		/// <param name="value">The 64-bit signed integer to convert.</param>
		/// <returns>An 8-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.SByte.MaxValue" /> or less than <see cref="F:System.SByte.MinValue" />.</exception>
		// Token: 0x060005CA RID: 1482 RVA: 0x00004FF8 File Offset: 0x000031F8
		[Token(Token = "0x60005CA")]
		[Address(RVA = "0x72A670", Offset = "0x729A70", VA = "0x1072A670")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static sbyte ToSByte(long value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 64-bit unsigned integer to an equivalent 8-bit signed integer.</summary>
		/// <param name="value">The 64-bit unsigned integer to convert.</param>
		/// <returns>An 8-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.SByte.MaxValue" /> or less than <see cref="F:System.SByte.MinValue" />.</exception>
		// Token: 0x060005CB RID: 1483 RVA: 0x00005010 File Offset: 0x00003210
		[Token(Token = "0x60005CB")]
		[Address(RVA = "0x72A910", Offset = "0x729D10", VA = "0x1072A910")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static sbyte ToSByte(ulong value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified single-precision floating-point number to an equivalent 8-bit signed integer.</summary>
		/// <param name="value">The single-precision floating-point number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 8-bit signed integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.SByte.MaxValue" /> or less than <see cref="F:System.SByte.MinValue" />.</exception>
		// Token: 0x060005CC RID: 1484 RVA: 0x00005028 File Offset: 0x00003228
		[Token(Token = "0x60005CC")]
		[Address(RVA = "0x72AB70", Offset = "0x729F70", VA = "0x1072AB70")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static sbyte ToSByte(float value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified double-precision floating-point number to an equivalent 8-bit signed integer.</summary>
		/// <param name="value">The double-precision floating-point number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 8-bit signed integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.SByte.MaxValue" /> or less than <see cref="F:System.SByte.MinValue" />.</exception>
		// Token: 0x060005CD RID: 1485 RVA: 0x00005040 File Offset: 0x00003240
		[Token(Token = "0x60005CD")]
		[Address(RVA = "0x72A770", Offset = "0x729B70", VA = "0x1072A770")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static sbyte ToSByte(double value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified decimal number to an equivalent 8-bit signed integer.</summary>
		/// <param name="value">The decimal number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 8-bit signed integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.SByte.MaxValue" /> or less than <see cref="F:System.SByte.MinValue" />.</exception>
		// Token: 0x060005CE RID: 1486 RVA: 0x00005058 File Offset: 0x00003258
		[Token(Token = "0x60005CE")]
		[Address(RVA = "0x72AA60", Offset = "0x729E60", VA = "0x1072AA60")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static sbyte ToSByte(decimal value)
		{
			return 0;
		}

		/// <summary>Converts the specified string representation of a number to an equivalent 8-bit signed integer, using the specified culture-specific formatting information.</summary>
		/// <param name="value">A string that contains the number to convert.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>An 8-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> does not consist of an optional sign followed by a sequence of digits (0 through 9).</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.SByte.MinValue" /> or greater than <see cref="F:System.SByte.MaxValue" />.</exception>
		// Token: 0x060005CF RID: 1487 RVA: 0x00005070 File Offset: 0x00003270
		[Token(Token = "0x60005CF")]
		[Address(RVA = "0x72AAE0", Offset = "0x729EE0", VA = "0x1072AAE0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static sbyte ToSByte(string value, IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified object to an 8-bit unsigned integer, using the specified culture-specific formatting information.</summary>
		/// <param name="value">An object that implements the <see cref="T:System.IConvertible" /> interface.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>An 8-bit unsigned integer that is equivalent to <paramref name="value" />, or zero if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not in the property format for a <see cref="T:System.Byte" /> value.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> does not implement <see cref="T:System.IConvertible" />.  
		/// -or-  
		/// Conversion from <paramref name="value" /> to the <see cref="T:System.Byte" /> type is not supported.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.Byte.MinValue" /> or greater than <see cref="F:System.Byte.MaxValue" />.</exception>
		// Token: 0x060005D0 RID: 1488 RVA: 0x00005088 File Offset: 0x00003288
		[Token(Token = "0x60005D0")]
		[Address(RVA = "0x728170", Offset = "0x727570", VA = "0x10728170")]
		public static byte ToByte(object value, IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>Converts the specified Boolean value to the equivalent 8-bit unsigned integer.</summary>
		/// <param name="value">The Boolean value to convert.</param>
		/// <returns>The number 1 if <paramref name="value" /> is <see langword="true" />; otherwise, 0.</returns>
		// Token: 0x060005D1 RID: 1489 RVA: 0x000050A0 File Offset: 0x000032A0
		[Token(Token = "0x60005D1")]
		[Address(RVA = "0x727F30", Offset = "0x727330", VA = "0x10727F30")]
		public static byte ToByte(bool value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified Unicode character to the equivalent 8-bit unsigned integer.</summary>
		/// <param name="value">The Unicode character to convert.</param>
		/// <returns>An 8-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is greater than <see cref="F:System.Byte.MaxValue" />.</exception>
		// Token: 0x060005D2 RID: 1490 RVA: 0x000050B8 File Offset: 0x000032B8
		[Token(Token = "0x60005D2")]
		[Address(RVA = "0x7285B0", Offset = "0x7279B0", VA = "0x107285B0")]
		public static byte ToByte(char value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 8-bit signed integer to an equivalent 8-bit unsigned integer.</summary>
		/// <param name="value">The 8-bit signed integer to be converted.</param>
		/// <returns>An 8-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.Byte.MinValue" />.</exception>
		// Token: 0x060005D3 RID: 1491 RVA: 0x000050D0 File Offset: 0x000032D0
		[Token(Token = "0x60005D3")]
		[Address(RVA = "0x7281F0", Offset = "0x7275F0", VA = "0x107281F0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static byte ToByte(sbyte value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 16-bit signed integer to an equivalent 8-bit unsigned integer.</summary>
		/// <param name="value">The 16-bit signed integer to convert.</param>
		/// <returns>An 8-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.Byte.MinValue" /> or greater than <see cref="F:System.Byte.MaxValue" />.</exception>
		// Token: 0x060005D4 RID: 1492 RVA: 0x000050E8 File Offset: 0x000032E8
		[Token(Token = "0x60005D4")]
		[Address(RVA = "0x727EC0", Offset = "0x7272C0", VA = "0x10727EC0")]
		public static byte ToByte(short value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 16-bit unsigned integer to an equivalent 8-bit unsigned integer.</summary>
		/// <param name="value">The 16-bit unsigned integer to convert.</param>
		/// <returns>An 8-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Byte.MaxValue" />.</exception>
		// Token: 0x060005D5 RID: 1493 RVA: 0x00005100 File Offset: 0x00003300
		[Token(Token = "0x60005D5")]
		[Address(RVA = "0x727F40", Offset = "0x727340", VA = "0x10727F40")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static byte ToByte(ushort value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 32-bit signed integer to an equivalent 8-bit unsigned integer.</summary>
		/// <param name="value">The 32-bit signed integer to convert.</param>
		/// <returns>An 8-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.Byte.MinValue" /> or greater than <see cref="F:System.Byte.MaxValue" />.</exception>
		// Token: 0x060005D6 RID: 1494 RVA: 0x00005118 File Offset: 0x00003318
		[Token(Token = "0x60005D6")]
		[Address(RVA = "0x728520", Offset = "0x727920", VA = "0x10728520")]
		public static byte ToByte(int value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 32-bit unsigned integer to an equivalent 8-bit unsigned integer.</summary>
		/// <param name="value">The 32-bit unsigned integer to convert.</param>
		/// <returns>An 8-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Byte.MaxValue" />.</exception>
		// Token: 0x060005D7 RID: 1495 RVA: 0x00005130 File Offset: 0x00003330
		[Token(Token = "0x60005D7")]
		[Address(RVA = "0x727FB0", Offset = "0x7273B0", VA = "0x10727FB0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static byte ToByte(uint value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 64-bit signed integer to an equivalent 8-bit unsigned integer.</summary>
		/// <param name="value">The 64-bit signed integer to convert.</param>
		/// <returns>An 8-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than <see cref="F:System.Byte.MinValue" /> or greater than <see cref="F:System.Byte.MaxValue" />.</exception>
		// Token: 0x060005D8 RID: 1496 RVA: 0x00005148 File Offset: 0x00003348
		[Token(Token = "0x60005D8")]
		[Address(RVA = "0x728020", Offset = "0x727420", VA = "0x10728020")]
		public static byte ToByte(long value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 64-bit unsigned integer to an equivalent 8-bit unsigned integer.</summary>
		/// <param name="value">The 64-bit unsigned integer to convert.</param>
		/// <returns>An 8-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Byte.MaxValue" />.</exception>
		// Token: 0x060005D9 RID: 1497 RVA: 0x00005160 File Offset: 0x00003360
		[Token(Token = "0x60005D9")]
		[Address(RVA = "0x7283A0", Offset = "0x7277A0", VA = "0x107283A0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static byte ToByte(ulong value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified single-precision floating-point number to an equivalent 8-bit unsigned integer.</summary>
		/// <param name="value">A single-precision floating-point number.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 8-bit unsigned integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Byte.MaxValue" /> or less than <see cref="F:System.Byte.MinValue" />.</exception>
		// Token: 0x060005DA RID: 1498 RVA: 0x00005178 File Offset: 0x00003378
		[Token(Token = "0x60005DA")]
		[Address(RVA = "0x728410", Offset = "0x727810", VA = "0x10728410")]
		public static byte ToByte(float value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified double-precision floating-point number to an equivalent 8-bit unsigned integer.</summary>
		/// <param name="value">The double-precision floating-point number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 8-bit unsigned integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Byte.MaxValue" /> or less than <see cref="F:System.Byte.MinValue" />.</exception>
		// Token: 0x060005DB RID: 1499 RVA: 0x00005190 File Offset: 0x00003390
		[Token(Token = "0x60005DB")]
		[Address(RVA = "0x728260", Offset = "0x727660", VA = "0x10728260")]
		public static byte ToByte(double value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified decimal number to an equivalent 8-bit unsigned integer.</summary>
		/// <param name="value">The number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 8-bit unsigned integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Byte.MaxValue" /> or less than <see cref="F:System.Byte.MinValue" />.</exception>
		// Token: 0x060005DC RID: 1500 RVA: 0x000051A8 File Offset: 0x000033A8
		[Token(Token = "0x60005DC")]
		[Address(RVA = "0x728320", Offset = "0x727720", VA = "0x10728320")]
		public static byte ToByte(decimal value)
		{
			return 0;
		}

		/// <summary>Converts the specified string representation of a number to an equivalent 8-bit unsigned integer.</summary>
		/// <param name="value">A string that contains the number to convert.</param>
		/// <returns>An 8-bit unsigned integer that is equivalent to <paramref name="value" />, or zero if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> does not consist of an optional sign followed by a sequence of digits (0 through 9).</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.Byte.MinValue" /> or greater than <see cref="F:System.Byte.MaxValue" />.</exception>
		// Token: 0x060005DD RID: 1501 RVA: 0x000051C0 File Offset: 0x000033C0
		[Token(Token = "0x60005DD")]
		[Address(RVA = "0x728620", Offset = "0x727A20", VA = "0x10728620")]
		public static byte ToByte(string value)
		{
			return 0;
		}

		/// <summary>Converts the specified string representation of a number to an equivalent 8-bit unsigned integer, using specified culture-specific formatting information.</summary>
		/// <param name="value">A string that contains the number to convert.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>An 8-bit unsigned integer that is equivalent to <paramref name="value" />, or zero if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> does not consist of an optional sign followed by a sequence of digits (0 through 9).</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.Byte.MinValue" /> or greater than <see cref="F:System.Byte.MaxValue" />.</exception>
		// Token: 0x060005DE RID: 1502 RVA: 0x000051D8 File Offset: 0x000033D8
		[Token(Token = "0x60005DE")]
		[Address(RVA = "0x728590", Offset = "0x727990", VA = "0x10728590")]
		public static byte ToByte(string value, IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified object to a 16-bit signed integer, using the specified culture-specific formatting information.</summary>
		/// <param name="value">An object that implements the <see cref="T:System.IConvertible" /> interface.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A 16-bit signed integer that is equivalent to <paramref name="value" />, or zero if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not in an appropriate format for an <see cref="T:System.Int16" /> type.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> does not implement <see cref="T:System.IConvertible" />.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.Int16.MinValue" /> or greater than <see cref="F:System.Int16.MaxValue" />.</exception>
		// Token: 0x060005DF RID: 1503 RVA: 0x000051F0 File Offset: 0x000033F0
		[Token(Token = "0x60005DF")]
		[Address(RVA = "0x7298A0", Offset = "0x728CA0", VA = "0x107298A0")]
		public static short ToInt16(object value, IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>Converts the specified Boolean value to the equivalent 16-bit signed integer.</summary>
		/// <param name="value">The Boolean value to convert.</param>
		/// <returns>The number 1 if <paramref name="value" /> is <see langword="true" />; otherwise, 0.</returns>
		// Token: 0x060005E0 RID: 1504 RVA: 0x00005208 File Offset: 0x00003408
		[Token(Token = "0x60005E0")]
		[Address(RVA = "0x729B60", Offset = "0x728F60", VA = "0x10729B60")]
		public static short ToInt16(bool value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified Unicode character to the equivalent 16-bit signed integer.</summary>
		/// <param name="value">The Unicode character to convert.</param>
		/// <returns>A 16-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Int16.MaxValue" />.</exception>
		// Token: 0x060005E1 RID: 1505 RVA: 0x00005220 File Offset: 0x00003420
		[Token(Token = "0x60005E1")]
		[Address(RVA = "0x729920", Offset = "0x728D20", VA = "0x10729920")]
		public static short ToInt16(char value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 8-bit signed integer to the equivalent 16-bit signed integer.</summary>
		/// <param name="value">The 8-bit signed integer to convert.</param>
		/// <returns>A 8-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x060005E2 RID: 1506 RVA: 0x00005238 File Offset: 0x00003438
		[Token(Token = "0x60005E2")]
		[Address(RVA = "0x729710", Offset = "0x728B10", VA = "0x10729710")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static short ToInt16(sbyte value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 8-bit unsigned integer to the equivalent 16-bit signed integer.</summary>
		/// <param name="value">The 8-bit unsigned integer to convert.</param>
		/// <returns>A 16-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x060005E3 RID: 1507 RVA: 0x00005250 File Offset: 0x00003450
		[Token(Token = "0x60005E3")]
		[Address(RVA = "0x728690", Offset = "0x727A90", VA = "0x10728690")]
		public static short ToInt16(byte value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 16-bit unsigned integer to the equivalent 16-bit signed integer.</summary>
		/// <param name="value">The 16-bit unsigned integer to convert.</param>
		/// <returns>A 16-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Int16.MaxValue" />.</exception>
		// Token: 0x060005E4 RID: 1508 RVA: 0x00005268 File Offset: 0x00003468
		[Token(Token = "0x60005E4")]
		[Address(RVA = "0x729720", Offset = "0x728B20", VA = "0x10729720")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static short ToInt16(ushort value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 32-bit signed integer to an equivalent 16-bit signed integer.</summary>
		/// <param name="value">The 32-bit signed integer to convert.</param>
		/// <returns>The 16-bit signed integer equivalent of <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Int16.MaxValue" /> or less than <see cref="F:System.Int16.MinValue" />.</exception>
		// Token: 0x060005E5 RID: 1509 RVA: 0x00005280 File Offset: 0x00003480
		[Token(Token = "0x60005E5")]
		[Address(RVA = "0x729530", Offset = "0x728930", VA = "0x10729530")]
		public static short ToInt16(int value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 32-bit unsigned integer to an equivalent 16-bit signed integer.</summary>
		/// <param name="value">The 32-bit unsigned integer to convert.</param>
		/// <returns>A 16-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Int16.MaxValue" />.</exception>
		// Token: 0x060005E6 RID: 1510 RVA: 0x00005298 File Offset: 0x00003498
		[Token(Token = "0x60005E6")]
		[Address(RVA = "0x729B80", Offset = "0x728F80", VA = "0x10729B80")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static short ToInt16(uint value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 64-bit signed integer to an equivalent 16-bit signed integer.</summary>
		/// <param name="value">The 64-bit signed integer to convert.</param>
		/// <returns>A 16-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Int16.MaxValue" /> or less than <see cref="F:System.Int16.MinValue" />.</exception>
		// Token: 0x060005E7 RID: 1511 RVA: 0x000052B0 File Offset: 0x000034B0
		[Token(Token = "0x60005E7")]
		[Address(RVA = "0x729670", Offset = "0x728A70", VA = "0x10729670")]
		public static short ToInt16(long value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 64-bit unsigned integer to an equivalent 16-bit signed integer.</summary>
		/// <param name="value">The 64-bit unsigned integer to convert.</param>
		/// <returns>A 16-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Int16.MaxValue" />.</exception>
		// Token: 0x060005E8 RID: 1512 RVA: 0x000052C8 File Offset: 0x000034C8
		[Token(Token = "0x60005E8")]
		[Address(RVA = "0x729A10", Offset = "0x728E10", VA = "0x10729A10")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static short ToInt16(ulong value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified single-precision floating-point number to an equivalent 16-bit signed integer.</summary>
		/// <param name="value">The single-precision floating-point number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 16-bit signed integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Int16.MaxValue" /> or less than <see cref="F:System.Int16.MinValue" />.</exception>
		// Token: 0x060005E9 RID: 1513 RVA: 0x000052E0 File Offset: 0x000034E0
		[Token(Token = "0x60005E9")]
		[Address(RVA = "0x729790", Offset = "0x728B90", VA = "0x10729790")]
		public static short ToInt16(float value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified double-precision floating-point number to an equivalent 16-bit signed integer.</summary>
		/// <param name="value">The double-precision floating-point number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 16-bit signed integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Int16.MaxValue" /> or less than <see cref="F:System.Int16.MinValue" />.</exception>
		// Token: 0x060005EA RID: 1514 RVA: 0x000052F8 File Offset: 0x000034F8
		[Token(Token = "0x60005EA")]
		[Address(RVA = "0x7295A0", Offset = "0x7289A0", VA = "0x107295A0")]
		public static short ToInt16(double value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified decimal number to an equivalent 16-bit signed integer.</summary>
		/// <param name="value">The decimal number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 16-bit signed integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Int16.MaxValue" /> or less than <see cref="F:System.Int16.MinValue" />.</exception>
		// Token: 0x060005EB RID: 1515 RVA: 0x00005310 File Offset: 0x00003510
		[Token(Token = "0x60005EB")]
		[Address(RVA = "0x729990", Offset = "0x728D90", VA = "0x10729990")]
		public static short ToInt16(decimal value)
		{
			return 0;
		}

		/// <summary>Converts the specified string representation of a number to an equivalent 16-bit signed integer, using the specified culture-specific formatting information.</summary>
		/// <param name="value">A string that contains the number to convert.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A 16-bit signed integer that is equivalent to the number in <paramref name="value" />, or 0 (zero) if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> does not consist of an optional sign followed by a sequence of digits (0 through 9).</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.Int16.MinValue" /> or greater than <see cref="F:System.Int16.MaxValue" />.</exception>
		// Token: 0x060005EC RID: 1516 RVA: 0x00005328 File Offset: 0x00003528
		[Token(Token = "0x60005EC")]
		[Address(RVA = "0x7296F0", Offset = "0x728AF0", VA = "0x107296F0")]
		public static short ToInt16(string value, IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified object to a 16-bit unsigned integer, using the specified culture-specific formatting information.</summary>
		/// <param name="value">An object that implements the <see cref="T:System.IConvertible" /> interface.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A 16-bit unsigned integer that is equivalent to <paramref name="value" />, or zero if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not in an appropriate format.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> does not implement the  <see cref="T:System.IConvertible" /> interface.  
		/// -or-  
		/// The conversion is not supported.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.UInt16.MinValue" /> or greater than <see cref="F:System.UInt16.MaxValue" />.</exception>
		// Token: 0x060005ED RID: 1517 RVA: 0x00005340 File Offset: 0x00003540
		[Token(Token = "0x60005ED")]
		[Address(RVA = "0x72B3D0", Offset = "0x72A7D0", VA = "0x1072B3D0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ushort ToUInt16(object value, IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>Converts the specified Boolean value to the equivalent 16-bit unsigned integer.</summary>
		/// <param name="value">The Boolean value to convert.</param>
		/// <returns>The number 1 if <paramref name="value" /> is <see langword="true" />; otherwise, 0.</returns>
		// Token: 0x060005EE RID: 1518 RVA: 0x00005358 File Offset: 0x00003558
		[Token(Token = "0x60005EE")]
		[Address(RVA = "0x729B60", Offset = "0x728F60", VA = "0x10729B60")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ushort ToUInt16(bool value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified Unicode character to the equivalent 16-bit unsigned integer.</summary>
		/// <param name="value">The Unicode character to convert.</param>
		/// <returns>The 16-bit unsigned integer equivalent to <paramref name="value" />.</returns>
		// Token: 0x060005EF RID: 1519 RVA: 0x00005370 File Offset: 0x00003570
		[Token(Token = "0x60005EF")]
		[Address(RVA = "0x728680", Offset = "0x727A80", VA = "0x10728680")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ushort ToUInt16(char value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 8-bit signed integer to the equivalent 16-bit unsigned integer.</summary>
		/// <param name="value">The 8-bit signed integer to convert.</param>
		/// <returns>A 16-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than zero.</exception>
		// Token: 0x060005F0 RID: 1520 RVA: 0x00005388 File Offset: 0x00003588
		[Token(Token = "0x60005F0")]
		[Address(RVA = "0x72B1E0", Offset = "0x72A5E0", VA = "0x1072B1E0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ushort ToUInt16(sbyte value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 8-bit unsigned integer to the equivalent 16-bit unsigned integer.</summary>
		/// <param name="value">The 8-bit unsigned integer to convert.</param>
		/// <returns>A 16-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x060005F1 RID: 1521 RVA: 0x000053A0 File Offset: 0x000035A0
		[Token(Token = "0x60005F1")]
		[Address(RVA = "0x728690", Offset = "0x727A90", VA = "0x10728690")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ushort ToUInt16(byte value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 16-bit signed integer to the equivalent 16-bit unsigned integer.</summary>
		/// <param name="value">The 16-bit signed integer to convert.</param>
		/// <returns>A 16-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than zero.</exception>
		// Token: 0x060005F2 RID: 1522 RVA: 0x000053B8 File Offset: 0x000035B8
		[Token(Token = "0x60005F2")]
		[Address(RVA = "0x72B250", Offset = "0x72A650", VA = "0x1072B250")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ushort ToUInt16(short value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 32-bit signed integer to an equivalent 16-bit unsigned integer.</summary>
		/// <param name="value">The 32-bit signed integer to convert.</param>
		/// <returns>A 16-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than zero or greater than <see cref="F:System.UInt16.MaxValue" />.</exception>
		// Token: 0x060005F3 RID: 1523 RVA: 0x000053D0 File Offset: 0x000035D0
		[Token(Token = "0x60005F3")]
		[Address(RVA = "0x72B2C0", Offset = "0x72A6C0", VA = "0x1072B2C0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ushort ToUInt16(int value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 32-bit unsigned integer to an equivalent 16-bit unsigned integer.</summary>
		/// <param name="value">The 32-bit unsigned integer to convert.</param>
		/// <returns>A 16-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.UInt16.MaxValue" />.</exception>
		// Token: 0x060005F4 RID: 1524 RVA: 0x000053E8 File Offset: 0x000035E8
		[Token(Token = "0x60005F4")]
		[Address(RVA = "0x72B170", Offset = "0x72A570", VA = "0x1072B170")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ushort ToUInt16(uint value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 64-bit signed integer to an equivalent 16-bit unsigned integer.</summary>
		/// <param name="value">The 64-bit signed integer to convert.</param>
		/// <returns>A 16-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than zero or greater than <see cref="F:System.UInt16.MaxValue" />.</exception>
		// Token: 0x060005F5 RID: 1525 RVA: 0x00005400 File Offset: 0x00003600
		[Token(Token = "0x60005F5")]
		[Address(RVA = "0x72B330", Offset = "0x72A730", VA = "0x1072B330")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ushort ToUInt16(long value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 64-bit unsigned integer to an equivalent 16-bit unsigned integer.</summary>
		/// <param name="value">The 64-bit unsigned integer to convert.</param>
		/// <returns>A 16-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.UInt16.MaxValue" />.</exception>
		// Token: 0x060005F6 RID: 1526 RVA: 0x00005418 File Offset: 0x00003618
		[Token(Token = "0x60005F6")]
		[Address(RVA = "0x72B510", Offset = "0x72A910", VA = "0x1072B510")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ushort ToUInt16(ulong value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified single-precision floating-point number to an equivalent 16-bit unsigned integer.</summary>
		/// <param name="value">The single-precision floating-point number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 16-bit unsigned integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than zero or greater than <see cref="F:System.UInt16.MaxValue" />.</exception>
		// Token: 0x060005F7 RID: 1527 RVA: 0x00005430 File Offset: 0x00003630
		[Token(Token = "0x60005F7")]
		[Address(RVA = "0x72B060", Offset = "0x72A460", VA = "0x1072B060")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ushort ToUInt16(float value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified double-precision floating-point number to an equivalent 16-bit unsigned integer.</summary>
		/// <param name="value">The double-precision floating-point number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 16-bit unsigned integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than zero or greater than <see cref="F:System.UInt16.MaxValue" />.</exception>
		// Token: 0x060005F8 RID: 1528 RVA: 0x00005448 File Offset: 0x00003648
		[Token(Token = "0x60005F8")]
		[Address(RVA = "0x72B450", Offset = "0x72A850", VA = "0x1072B450")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ushort ToUInt16(double value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified decimal number to an equivalent 16-bit unsigned integer.</summary>
		/// <param name="value">The decimal number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 16-bit unsigned integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than zero or greater than <see cref="F:System.UInt16.MaxValue" />.</exception>
		// Token: 0x060005F9 RID: 1529 RVA: 0x00005460 File Offset: 0x00003660
		[Token(Token = "0x60005F9")]
		[Address(RVA = "0x72AFE0", Offset = "0x72A3E0", VA = "0x1072AFE0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ushort ToUInt16(decimal value)
		{
			return 0;
		}

		/// <summary>Converts the specified string representation of a number to an equivalent 16-bit unsigned integer, using the specified culture-specific formatting information.</summary>
		/// <param name="value">A string that contains the number to convert.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A 16-bit unsigned integer that is equivalent to the number in <paramref name="value" />, or 0 (zero) if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> does not consist of an optional sign followed by a sequence of digits (0 through 9).</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.UInt16.MinValue" /> or greater than <see cref="F:System.UInt16.MaxValue" />.</exception>
		// Token: 0x060005FA RID: 1530 RVA: 0x00005478 File Offset: 0x00003678
		[Token(Token = "0x60005FA")]
		[Address(RVA = "0x72B3B0", Offset = "0x72A7B0", VA = "0x1072B3B0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ushort ToUInt16(string value, IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified object to a 32-bit signed integer.</summary>
		/// <param name="value">An object that implements the <see cref="T:System.IConvertible" /> interface, or <see langword="null" />.</param>
		/// <returns>A 32-bit signed integer equivalent to <paramref name="value" />, or zero if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not in an appropriate format.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> does not implement the  <see cref="T:System.IConvertible" /> interface.  
		/// -or-  
		/// The conversion is not supported.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.Int32.MinValue" /> or greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x060005FB RID: 1531 RVA: 0x00005490 File Offset: 0x00003690
		[Token(Token = "0x60005FB")]
		[Address(RVA = "0x72A060", Offset = "0x729460", VA = "0x1072A060")]
		public static int ToInt32(object value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified object to a 32-bit signed integer, using the specified culture-specific formatting information.</summary>
		/// <param name="value">An object that implements the <see cref="T:System.IConvertible" /> interface.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A 32-bit signed integer that is equivalent to <paramref name="value" />, or zero if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not in an appropriate format.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> does not implement <see cref="T:System.IConvertible" />.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.Int32.MinValue" /> or greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x060005FC RID: 1532 RVA: 0x000054A8 File Offset: 0x000036A8
		[Token(Token = "0x60005FC")]
		[Address(RVA = "0x729E40", Offset = "0x729240", VA = "0x10729E40")]
		public static int ToInt32(object value, IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>Converts the specified Boolean value to the equivalent 32-bit signed integer.</summary>
		/// <param name="value">The Boolean value to convert.</param>
		/// <returns>The number 1 if <paramref name="value" /> is <see langword="true" />; otherwise, 0.</returns>
		// Token: 0x060005FD RID: 1533 RVA: 0x000054C0 File Offset: 0x000036C0
		[Token(Token = "0x60005FD")]
		[Address(RVA = "0x729CE0", Offset = "0x7290E0", VA = "0x10729CE0")]
		public static int ToInt32(bool value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified Unicode character to the equivalent 32-bit signed integer.</summary>
		/// <param name="value">The Unicode character to convert.</param>
		/// <returns>A 32-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x060005FE RID: 1534 RVA: 0x000054D8 File Offset: 0x000036D8
		[Token(Token = "0x60005FE")]
		[Address(RVA = "0x729EC0", Offset = "0x7292C0", VA = "0x10729EC0")]
		public static int ToInt32(char value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 8-bit unsigned integer to the equivalent 32-bit signed integer.</summary>
		/// <param name="value">The 8-bit unsigned integer to convert.</param>
		/// <returns>A 32-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x060005FF RID: 1535 RVA: 0x000054F0 File Offset: 0x000036F0
		[Token(Token = "0x60005FF")]
		[Address(RVA = "0x728690", Offset = "0x727A90", VA = "0x10728690")]
		public static int ToInt32(byte value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 16-bit signed integer to an equivalent 32-bit signed integer.</summary>
		/// <param name="value">The 16-bit signed integer to convert.</param>
		/// <returns>A 32-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000600 RID: 1536 RVA: 0x00005508 File Offset: 0x00003708
		[Token(Token = "0x6000600")]
		[Address(RVA = "0x72A030", Offset = "0x729430", VA = "0x1072A030")]
		public static int ToInt32(short value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 16-bit unsigned integer to the equivalent 32-bit signed integer.</summary>
		/// <param name="value">The 16-bit unsigned integer to convert.</param>
		/// <returns>A 32-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000601 RID: 1537 RVA: 0x00005520 File Offset: 0x00003720
		[Token(Token = "0x6000601")]
		[Address(RVA = "0x729EC0", Offset = "0x7292C0", VA = "0x10729EC0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static int ToInt32(ushort value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 32-bit unsigned integer to an equivalent 32-bit signed integer.</summary>
		/// <param name="value">The 32-bit unsigned integer to convert.</param>
		/// <returns>A 32-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x06000602 RID: 1538 RVA: 0x00005538 File Offset: 0x00003738
		[Token(Token = "0x6000602")]
		[Address(RVA = "0x729F60", Offset = "0x729360", VA = "0x10729F60")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static int ToInt32(uint value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 64-bit signed integer to an equivalent 32-bit signed integer.</summary>
		/// <param name="value">The 64-bit signed integer to convert.</param>
		/// <returns>A 32-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Int32.MaxValue" /> or less than <see cref="F:System.Int32.MinValue" />.</exception>
		// Token: 0x06000603 RID: 1539 RVA: 0x00005550 File Offset: 0x00003750
		[Token(Token = "0x6000603")]
		[Address(RVA = "0x729DC0", Offset = "0x7291C0", VA = "0x10729DC0")]
		public static int ToInt32(long value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified 64-bit unsigned integer to an equivalent 32-bit signed integer.</summary>
		/// <param name="value">The 64-bit unsigned integer to convert.</param>
		/// <returns>A 32-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x06000604 RID: 1540 RVA: 0x00005568 File Offset: 0x00003768
		[Token(Token = "0x6000604")]
		[Address(RVA = "0x729D50", Offset = "0x729150", VA = "0x10729D50")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static int ToInt32(ulong value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified single-precision floating-point number to an equivalent 32-bit signed integer.</summary>
		/// <param name="value">The single-precision floating-point number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 32-bit signed integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Int32.MaxValue" /> or less than <see cref="F:System.Int32.MinValue" />.</exception>
		// Token: 0x06000605 RID: 1541 RVA: 0x00005580 File Offset: 0x00003780
		[Token(Token = "0x6000605")]
		[Address(RVA = "0x729FD0", Offset = "0x7293D0", VA = "0x10729FD0")]
		public static int ToInt32(float value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified double-precision floating-point number to an equivalent 32-bit signed integer.</summary>
		/// <param name="value">The double-precision floating-point number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 32-bit signed integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Int32.MaxValue" /> or less than <see cref="F:System.Int32.MinValue" />.</exception>
		// Token: 0x06000606 RID: 1542 RVA: 0x00005598 File Offset: 0x00003798
		[Token(Token = "0x6000606")]
		[Address(RVA = "0x729BF0", Offset = "0x728FF0", VA = "0x10729BF0")]
		public static int ToInt32(double value)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified decimal number to an equivalent 32-bit signed integer.</summary>
		/// <param name="value">The decimal number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 32-bit signed integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Int32.MaxValue" /> or less than <see cref="F:System.Int32.MinValue" />.</exception>
		// Token: 0x06000607 RID: 1543 RVA: 0x000055B0 File Offset: 0x000037B0
		[Token(Token = "0x6000607")]
		[Address(RVA = "0x729CF0", Offset = "0x7290F0", VA = "0x10729CF0")]
		public static int ToInt32(decimal value)
		{
			return 0;
		}

		/// <summary>Converts the specified string representation of a number to an equivalent 32-bit signed integer, using the specified culture-specific formatting information.</summary>
		/// <param name="value">A string that contains the number to convert.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A 32-bit signed integer that is equivalent to the number in <paramref name="value" />, or 0 (zero) if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> does not consist of an optional sign followed by a sequence of digits (0 through 9).</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.Int32.MinValue" /> or greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x06000608 RID: 1544 RVA: 0x000055C8 File Offset: 0x000037C8
		[Token(Token = "0x6000608")]
		[Address(RVA = "0x72A040", Offset = "0x729440", VA = "0x1072A040")]
		public static int ToInt32(string value, IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>Converts the value of the specified object to a 32-bit unsigned integer.</summary>
		/// <param name="value">An object that implements the <see cref="T:System.IConvertible" /> interface, or <see langword="null" />.</param>
		/// <returns>A 32-bit unsigned integer that is equivalent to <paramref name="value" />, or 0 (zero) if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not in an appropriate format.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> does not implement the <see cref="T:System.IConvertible" /> interface.  
		/// -or-  
		/// The conversion is not supported.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.UInt32.MinValue" /> or greater than <see cref="F:System.UInt32.MaxValue" />.</exception>
		// Token: 0x06000609 RID: 1545 RVA: 0x000055E0 File Offset: 0x000037E0
		[Token(Token = "0x6000609")]
		[Address(RVA = "0x72B760", Offset = "0x72AB60", VA = "0x1072B760")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint ToUInt32(object value)
		{
			return 0U;
		}

		/// <summary>Converts the value of the specified object to a 32-bit unsigned integer, using the specified culture-specific formatting information.</summary>
		/// <param name="value">An object that implements the <see cref="T:System.IConvertible" /> interface.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A 32-bit unsigned integer that is equivalent to <paramref name="value" />, or zero if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not in an appropriate format.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> does not implement the <see cref="T:System.IConvertible" /> interface.  
		/// -or-  
		/// The conversion is not supported.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.UInt32.MinValue" /> or greater than <see cref="F:System.UInt32.MaxValue" />.</exception>
		// Token: 0x0600060A RID: 1546 RVA: 0x000055F8 File Offset: 0x000037F8
		[Token(Token = "0x600060A")]
		[Address(RVA = "0x72B930", Offset = "0x72AD30", VA = "0x1072B930")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint ToUInt32(object value, IFormatProvider provider)
		{
			return 0U;
		}

		/// <summary>Converts the specified Boolean value to the equivalent 32-bit unsigned integer.</summary>
		/// <param name="value">The Boolean value to convert.</param>
		/// <returns>The number 1 if <paramref name="value" /> is <see langword="true" />; otherwise, 0.</returns>
		// Token: 0x0600060B RID: 1547 RVA: 0x00005610 File Offset: 0x00003810
		[Token(Token = "0x600060B")]
		[Address(RVA = "0x729CE0", Offset = "0x7290E0", VA = "0x10729CE0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint ToUInt32(bool value)
		{
			return 0U;
		}

		/// <summary>Converts the value of the specified Unicode character to the equivalent 32-bit unsigned integer.</summary>
		/// <param name="value">The Unicode character to convert.</param>
		/// <returns>A 32-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x0600060C RID: 1548 RVA: 0x00005628 File Offset: 0x00003828
		[Token(Token = "0x600060C")]
		[Address(RVA = "0x729EC0", Offset = "0x7292C0", VA = "0x10729EC0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint ToUInt32(char value)
		{
			return 0U;
		}

		/// <summary>Converts the value of the specified 8-bit signed integer to the equivalent 32-bit unsigned integer.</summary>
		/// <param name="value">The 8-bit signed integer to convert.</param>
		/// <returns>A 32-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than zero.</exception>
		// Token: 0x0600060D RID: 1549 RVA: 0x00005640 File Offset: 0x00003840
		[Token(Token = "0x600060D")]
		[Address(RVA = "0x72B7E0", Offset = "0x72ABE0", VA = "0x1072B7E0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint ToUInt32(sbyte value)
		{
			return 0U;
		}

		/// <summary>Converts the value of the specified 8-bit unsigned integer to the equivalent 32-bit unsigned integer.</summary>
		/// <param name="value">The 8-bit unsigned integer to convert.</param>
		/// <returns>A 32-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x0600060E RID: 1550 RVA: 0x00005658 File Offset: 0x00003858
		[Token(Token = "0x600060E")]
		[Address(RVA = "0x728690", Offset = "0x727A90", VA = "0x10728690")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint ToUInt32(byte value)
		{
			return 0U;
		}

		/// <summary>Converts the value of the specified 16-bit signed integer to the equivalent 32-bit unsigned integer.</summary>
		/// <param name="value">The 16-bit signed integer to convert.</param>
		/// <returns>A 32-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than zero.</exception>
		// Token: 0x0600060F RID: 1551 RVA: 0x00005670 File Offset: 0x00003870
		[Token(Token = "0x600060F")]
		[Address(RVA = "0x72BA80", Offset = "0x72AE80", VA = "0x1072BA80")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint ToUInt32(short value)
		{
			return 0U;
		}

		/// <summary>Converts the value of the specified 16-bit unsigned integer to the equivalent 32-bit unsigned integer.</summary>
		/// <param name="value">The 16-bit unsigned integer to convert.</param>
		/// <returns>A 32-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000610 RID: 1552 RVA: 0x00005688 File Offset: 0x00003888
		[Token(Token = "0x6000610")]
		[Address(RVA = "0x729EC0", Offset = "0x7292C0", VA = "0x10729EC0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint ToUInt32(ushort value)
		{
			return 0U;
		}

		/// <summary>Converts the value of the specified 32-bit signed integer to an equivalent 32-bit unsigned integer.</summary>
		/// <param name="value">The 32-bit signed integer to convert.</param>
		/// <returns>A 32-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than zero.</exception>
		// Token: 0x06000611 RID: 1553 RVA: 0x000056A0 File Offset: 0x000038A0
		[Token(Token = "0x6000611")]
		[Address(RVA = "0x72B8C0", Offset = "0x72ACC0", VA = "0x1072B8C0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint ToUInt32(int value)
		{
			return 0U;
		}

		/// <summary>Converts the value of the specified 64-bit signed integer to an equivalent 32-bit unsigned integer.</summary>
		/// <param name="value">The 64-bit signed integer to convert.</param>
		/// <returns>A 32-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than zero or greater than <see cref="F:System.UInt32.MaxValue" />.</exception>
		// Token: 0x06000612 RID: 1554 RVA: 0x000056B8 File Offset: 0x000038B8
		[Token(Token = "0x6000612")]
		[Address(RVA = "0x72BB10", Offset = "0x72AF10", VA = "0x1072BB10")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint ToUInt32(long value)
		{
			return 0U;
		}

		/// <summary>Converts the value of the specified 64-bit unsigned integer to an equivalent 32-bit unsigned integer.</summary>
		/// <param name="value">The 64-bit unsigned integer to convert.</param>
		/// <returns>A 32-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.UInt32.MaxValue" />.</exception>
		// Token: 0x06000613 RID: 1555 RVA: 0x000056D0 File Offset: 0x000038D0
		[Token(Token = "0x6000613")]
		[Address(RVA = "0x72B850", Offset = "0x72AC50", VA = "0x1072B850")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint ToUInt32(ulong value)
		{
			return 0U;
		}

		/// <summary>Converts the value of the specified single-precision floating-point number to an equivalent 32-bit unsigned integer.</summary>
		/// <param name="value">The single-precision floating-point number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 32-bit unsigned integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than zero or greater than <see cref="F:System.UInt32.MaxValue" />.</exception>
		// Token: 0x06000614 RID: 1556 RVA: 0x000056E8 File Offset: 0x000038E8
		[Token(Token = "0x6000614")]
		[Address(RVA = "0x72BB90", Offset = "0x72AF90", VA = "0x1072BB90")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint ToUInt32(float value)
		{
			return 0U;
		}

		/// <summary>Converts the value of the specified double-precision floating-point number to an equivalent 32-bit unsigned integer.</summary>
		/// <param name="value">The double-precision floating-point number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 32-bit unsigned integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than zero or greater than <see cref="F:System.UInt32.MaxValue" />.</exception>
		// Token: 0x06000615 RID: 1557 RVA: 0x00005700 File Offset: 0x00003900
		[Token(Token = "0x6000615")]
		[Address(RVA = "0x72B9B0", Offset = "0x72ADB0", VA = "0x1072B9B0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint ToUInt32(double value)
		{
			return 0U;
		}

		/// <summary>Converts the value of the specified decimal number to an equivalent 32-bit unsigned integer.</summary>
		/// <param name="value">The decimal number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 32-bit unsigned integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than zero or greater than <see cref="F:System.UInt32.MaxValue" />.</exception>
		// Token: 0x06000616 RID: 1558 RVA: 0x00005718 File Offset: 0x00003918
		[Token(Token = "0x6000616")]
		[Address(RVA = "0x72B650", Offset = "0x72AA50", VA = "0x1072B650")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint ToUInt32(decimal value)
		{
			return 0U;
		}

		/// <summary>Converts the specified string representation of a number to an equivalent 32-bit unsigned integer, using the specified culture-specific formatting information.</summary>
		/// <param name="value">A string that contains the number to convert.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A 32-bit unsigned integer that is equivalent to the number in <paramref name="value" />, or 0 (zero) if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> does not consist of an optional sign followed by a sequence of digits (0 through 9).</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.UInt32.MinValue" /> or greater than <see cref="F:System.UInt32.MaxValue" />.</exception>
		// Token: 0x06000617 RID: 1559 RVA: 0x00005730 File Offset: 0x00003930
		[Token(Token = "0x6000617")]
		[Address(RVA = "0x72BAF0", Offset = "0x72AEF0", VA = "0x1072BAF0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint ToUInt32(string value, IFormatProvider provider)
		{
			return 0U;
		}

		/// <summary>Converts the value of the specified object to a 64-bit signed integer, using the specified culture-specific formatting information.</summary>
		/// <param name="value">An object that implements the <see cref="T:System.IConvertible" /> interface.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A 64-bit signed integer that is equivalent to <paramref name="value" />, or zero if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not in an appropriate format.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> does not implement the <see cref="T:System.IConvertible" /> interface.  
		/// -or-  
		/// The conversion is not supported.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.Int64.MinValue" /> or greater than <see cref="F:System.Int64.MaxValue" />.</exception>
		// Token: 0x06000618 RID: 1560 RVA: 0x00005748 File Offset: 0x00003948
		[Token(Token = "0x6000618")]
		[Address(RVA = "0x72A490", Offset = "0x729890", VA = "0x1072A490")]
		public static long ToInt64(object value, IFormatProvider provider)
		{
			return 0L;
		}

		/// <summary>Converts the specified Boolean value to the equivalent 64-bit signed integer.</summary>
		/// <param name="value">The Boolean value to convert.</param>
		/// <returns>The number 1 if <paramref name="value" /> is <see langword="true" />; otherwise, 0.</returns>
		// Token: 0x06000619 RID: 1561 RVA: 0x00005760 File Offset: 0x00003960
		[Token(Token = "0x6000619")]
		[Address(RVA = "0x72A1A0", Offset = "0x7295A0", VA = "0x1072A1A0")]
		public static long ToInt64(bool value)
		{
			return 0L;
		}

		/// <summary>Converts the value of the specified Unicode character to the equivalent 64-bit signed integer.</summary>
		/// <param name="value">The Unicode character to convert.</param>
		/// <returns>A 64-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x0600061A RID: 1562 RVA: 0x00005778 File Offset: 0x00003978
		[Token(Token = "0x600061A")]
		[Address(RVA = "0x72A510", Offset = "0x729910", VA = "0x1072A510")]
		public static long ToInt64(char value)
		{
			return 0L;
		}

		/// <summary>Converts the value of the specified 8-bit signed integer to the equivalent 64-bit signed integer.</summary>
		/// <param name="value">The 8-bit signed integer to convert.</param>
		/// <returns>A 64-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x0600061B RID: 1563 RVA: 0x00005790 File Offset: 0x00003990
		[Token(Token = "0x600061B")]
		[Address(RVA = "0x72A520", Offset = "0x729920", VA = "0x1072A520")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static long ToInt64(sbyte value)
		{
			return 0L;
		}

		/// <summary>Converts the value of the specified 8-bit unsigned integer to the equivalent 64-bit signed integer.</summary>
		/// <param name="value">The 8-bit unsigned integer to convert.</param>
		/// <returns>A 64-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x0600061C RID: 1564 RVA: 0x000057A8 File Offset: 0x000039A8
		[Token(Token = "0x600061C")]
		[Address(RVA = "0x72A1A0", Offset = "0x7295A0", VA = "0x1072A1A0")]
		public static long ToInt64(byte value)
		{
			return 0L;
		}

		/// <summary>Converts the value of the specified 16-bit signed integer to an equivalent 64-bit signed integer.</summary>
		/// <param name="value">The 16-bit signed integer to convert.</param>
		/// <returns>A 64-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x0600061D RID: 1565 RVA: 0x000057C0 File Offset: 0x000039C0
		[Token(Token = "0x600061D")]
		[Address(RVA = "0x72A0E0", Offset = "0x7294E0", VA = "0x1072A0E0")]
		public static long ToInt64(short value)
		{
			return 0L;
		}

		/// <summary>Converts the value of the specified 16-bit unsigned integer to the equivalent 64-bit signed integer.</summary>
		/// <param name="value">The 16-bit unsigned integer to convert.</param>
		/// <returns>A 64-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x0600061E RID: 1566 RVA: 0x000057D8 File Offset: 0x000039D8
		[Token(Token = "0x600061E")]
		[Address(RVA = "0x72A510", Offset = "0x729910", VA = "0x1072A510")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static long ToInt64(ushort value)
		{
			return 0L;
		}

		/// <summary>Converts the value of the specified 32-bit signed integer to an equivalent 64-bit signed integer.</summary>
		/// <param name="value">The 32-bit signed integer to convert.</param>
		/// <returns>A 64-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x0600061F RID: 1567 RVA: 0x000057F0 File Offset: 0x000039F0
		[Token(Token = "0x600061F")]
		[Address(RVA = "0x72A1B0", Offset = "0x7295B0", VA = "0x1072A1B0")]
		public static long ToInt64(int value)
		{
			return 0L;
		}

		/// <summary>Converts the value of the specified 32-bit unsigned integer to an equivalent 64-bit signed integer.</summary>
		/// <param name="value">The 32-bit unsigned integer to convert.</param>
		/// <returns>A 64-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000620 RID: 1568 RVA: 0x00005808 File Offset: 0x00003A08
		[Token(Token = "0x6000620")]
		[Address(RVA = "0x3E67B0", Offset = "0x3E5BB0", VA = "0x103E67B0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static long ToInt64(uint value)
		{
			return 0L;
		}

		/// <summary>Converts the value of the specified 64-bit unsigned integer to an equivalent 64-bit signed integer.</summary>
		/// <param name="value">The 64-bit unsigned integer to convert.</param>
		/// <returns>A 64-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Int64.MaxValue" />.</exception>
		// Token: 0x06000621 RID: 1569 RVA: 0x00005820 File Offset: 0x00003A20
		[Token(Token = "0x6000621")]
		[Address(RVA = "0x72A0F0", Offset = "0x7294F0", VA = "0x1072A0F0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static long ToInt64(ulong value)
		{
			return 0L;
		}

		/// <summary>Converts the value of the specified single-precision floating-point number to an equivalent 64-bit signed integer.</summary>
		/// <param name="value">The single-precision floating-point number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 64-bit signed integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Int64.MaxValue" /> or less than <see cref="F:System.Int64.MinValue" />.</exception>
		// Token: 0x06000622 RID: 1570 RVA: 0x00005838 File Offset: 0x00003A38
		[Token(Token = "0x6000622")]
		[Address(RVA = "0x72A2C0", Offset = "0x7296C0", VA = "0x1072A2C0")]
		public static long ToInt64(float value)
		{
			return 0L;
		}

		/// <summary>Converts the value of the specified double-precision floating-point number to an equivalent 64-bit signed integer.</summary>
		/// <param name="value">The double-precision floating-point number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 64-bit signed integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Int64.MaxValue" /> or less than <see cref="F:System.Int64.MinValue" />.</exception>
		// Token: 0x06000623 RID: 1571 RVA: 0x00005850 File Offset: 0x00003A50
		[Token(Token = "0x6000623")]
		[Address(RVA = "0x72A1C0", Offset = "0x7295C0", VA = "0x1072A1C0")]
		public static long ToInt64(double value)
		{
			return 0L;
		}

		/// <summary>Converts the value of the specified decimal number to an equivalent 64-bit signed integer.</summary>
		/// <param name="value">The decimal number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 64-bit signed integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Int64.MaxValue" /> or less than <see cref="F:System.Int64.MinValue" />.</exception>
		// Token: 0x06000624 RID: 1572 RVA: 0x00005868 File Offset: 0x00003A68
		[Token(Token = "0x6000624")]
		[Address(RVA = "0x72A240", Offset = "0x729640", VA = "0x1072A240")]
		public static long ToInt64(decimal value)
		{
			return 0L;
		}

		/// <summary>Converts the specified string representation of a number to an equivalent 64-bit signed integer.</summary>
		/// <param name="value">A string that contains a number to convert.</param>
		/// <returns>A 64-bit signed integer that is equivalent to the number in <paramref name="value" />, or 0 (zero) if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> does not consist of an optional sign followed by a sequence of digits (0 through 9).</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.Int64.MinValue" /> or greater than <see cref="F:System.Int64.MaxValue" />.</exception>
		// Token: 0x06000625 RID: 1573 RVA: 0x00005880 File Offset: 0x00003A80
		[Token(Token = "0x6000625")]
		[Address(RVA = "0x72A420", Offset = "0x729820", VA = "0x1072A420")]
		public static long ToInt64(string value)
		{
			return 0L;
		}

		/// <summary>Converts the specified string representation of a number to an equivalent 64-bit signed integer, using the specified culture-specific formatting information.</summary>
		/// <param name="value">A string that contains the number to convert.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A 64-bit signed integer that is equivalent to the number in <paramref name="value" />, or 0 (zero) if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> does not consist of an optional sign followed by a sequence of digits (0 through 9).</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.Int64.MinValue" /> or greater than <see cref="F:System.Int64.MaxValue" />.</exception>
		// Token: 0x06000626 RID: 1574 RVA: 0x00005898 File Offset: 0x00003A98
		[Token(Token = "0x6000626")]
		[Address(RVA = "0x72A170", Offset = "0x729570", VA = "0x1072A170")]
		public static long ToInt64(string value, IFormatProvider provider)
		{
			return 0L;
		}

		/// <summary>Converts the value of the specified object to a 64-bit unsigned integer, using the specified culture-specific formatting information.</summary>
		/// <param name="value">An object that implements the <see cref="T:System.IConvertible" /> interface.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A 64-bit unsigned integer that is equivalent to <paramref name="value" />, or zero if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not in an appropriate format.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> does not implement the <see cref="T:System.IConvertible" /> interface.  
		/// -or-  
		/// The conversion is not supported.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.UInt64.MinValue" /> or greater than <see cref="F:System.UInt64.MaxValue" />.</exception>
		// Token: 0x06000627 RID: 1575 RVA: 0x000058B0 File Offset: 0x00003AB0
		[Token(Token = "0x6000627")]
		[Address(RVA = "0x72BFD0", Offset = "0x72B3D0", VA = "0x1072BFD0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ulong ToUInt64(object value, IFormatProvider provider)
		{
			return 0UL;
		}

		/// <summary>Converts the specified Boolean value to the equivalent 64-bit unsigned integer.</summary>
		/// <param name="value">The Boolean value to convert.</param>
		/// <returns>The number 1 if <paramref name="value" /> is <see langword="true" />; otherwise, 0.</returns>
		// Token: 0x06000628 RID: 1576 RVA: 0x000058C8 File Offset: 0x00003AC8
		[Token(Token = "0x6000628")]
		[Address(RVA = "0x72BD80", Offset = "0x72B180", VA = "0x1072BD80")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ulong ToUInt64(bool value)
		{
			return 0UL;
		}

		/// <summary>Converts the value of the specified Unicode character to the equivalent 64-bit unsigned integer.</summary>
		/// <param name="value">The Unicode character to convert.</param>
		/// <returns>A 64-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000629 RID: 1577 RVA: 0x000058E0 File Offset: 0x00003AE0
		[Token(Token = "0x6000629")]
		[Address(RVA = "0x72A510", Offset = "0x729910", VA = "0x1072A510")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ulong ToUInt64(char value)
		{
			return 0UL;
		}

		/// <summary>Converts the value of the specified 8-bit signed integer to the equivalent 64-bit unsigned integer.</summary>
		/// <param name="value">The 8-bit signed integer to convert.</param>
		/// <returns>A 64-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than zero.</exception>
		// Token: 0x0600062A RID: 1578 RVA: 0x000058F8 File Offset: 0x00003AF8
		[Token(Token = "0x600062A")]
		[Address(RVA = "0x72BCA0", Offset = "0x72B0A0", VA = "0x1072BCA0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ulong ToUInt64(sbyte value)
		{
			return 0UL;
		}

		/// <summary>Converts the value of the specified 8-bit unsigned integer to the equivalent 64-bit unsigned integer.</summary>
		/// <param name="value">The 8-bit unsigned integer to convert.</param>
		/// <returns>A 64-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x0600062B RID: 1579 RVA: 0x00005910 File Offset: 0x00003B10
		[Token(Token = "0x600062B")]
		[Address(RVA = "0x72A1A0", Offset = "0x7295A0", VA = "0x1072A1A0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ulong ToUInt64(byte value)
		{
			return 0UL;
		}

		/// <summary>Converts the value of the specified 16-bit signed integer to the equivalent 64-bit unsigned integer.</summary>
		/// <param name="value">The 16-bit signed integer to convert.</param>
		/// <returns>A 64-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than zero.</exception>
		// Token: 0x0600062C RID: 1580 RVA: 0x00005928 File Offset: 0x00003B28
		[Token(Token = "0x600062C")]
		[Address(RVA = "0x72BEE0", Offset = "0x72B2E0", VA = "0x1072BEE0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ulong ToUInt64(short value)
		{
			return 0UL;
		}

		/// <summary>Converts the value of the specified 16-bit unsigned integer to the equivalent 64-bit unsigned integer.</summary>
		/// <param name="value">The 16-bit unsigned integer to convert.</param>
		/// <returns>A 64-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x0600062D RID: 1581 RVA: 0x00005940 File Offset: 0x00003B40
		[Token(Token = "0x600062D")]
		[Address(RVA = "0x72A510", Offset = "0x729910", VA = "0x1072A510")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ulong ToUInt64(ushort value)
		{
			return 0UL;
		}

		/// <summary>Converts the value of the specified 32-bit signed integer to an equivalent 64-bit unsigned integer.</summary>
		/// <param name="value">The 32-bit signed integer to convert.</param>
		/// <returns>A 64-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than zero.</exception>
		// Token: 0x0600062E RID: 1582 RVA: 0x00005958 File Offset: 0x00003B58
		[Token(Token = "0x600062E")]
		[Address(RVA = "0x72BD10", Offset = "0x72B110", VA = "0x1072BD10")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ulong ToUInt64(int value)
		{
			return 0UL;
		}

		/// <summary>Converts the value of the specified 32-bit unsigned integer to an equivalent 64-bit unsigned integer.</summary>
		/// <param name="value">The 32-bit unsigned integer to convert.</param>
		/// <returns>A 64-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x0600062F RID: 1583 RVA: 0x00005970 File Offset: 0x00003B70
		[Token(Token = "0x600062F")]
		[Address(RVA = "0x3E67B0", Offset = "0x3E5BB0", VA = "0x103E67B0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ulong ToUInt64(uint value)
		{
			return 0UL;
		}

		/// <summary>Converts the value of the specified 64-bit signed integer to an equivalent 64-bit unsigned integer.</summary>
		/// <param name="value">The 64-bit signed integer to convert.</param>
		/// <returns>A 64-bit unsigned integer that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than zero.</exception>
		// Token: 0x06000630 RID: 1584 RVA: 0x00005988 File Offset: 0x00003B88
		[Token(Token = "0x6000630")]
		[Address(RVA = "0x72C120", Offset = "0x72B520", VA = "0x1072C120")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ulong ToUInt64(long value)
		{
			return 0UL;
		}

		/// <summary>Converts the value of the specified single-precision floating-point number to an equivalent 64-bit unsigned integer.</summary>
		/// <param name="value">The single-precision floating-point number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 64-bit unsigned integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than zero or greater than <see cref="F:System.UInt64.MaxValue" />.</exception>
		// Token: 0x06000631 RID: 1585 RVA: 0x000059A0 File Offset: 0x00003BA0
		[Token(Token = "0x6000631")]
		[Address(RVA = "0x72C050", Offset = "0x72B450", VA = "0x1072C050")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ulong ToUInt64(float value)
		{
			return 0UL;
		}

		/// <summary>Converts the value of the specified double-precision floating-point number to an equivalent 64-bit unsigned integer.</summary>
		/// <param name="value">The double-precision floating-point number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 64-bit unsigned integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than zero or greater than <see cref="F:System.UInt64.MaxValue" />.</exception>
		// Token: 0x06000632 RID: 1586 RVA: 0x000059B8 File Offset: 0x00003BB8
		[Token(Token = "0x6000632")]
		[Address(RVA = "0x72BF50", Offset = "0x72B350", VA = "0x1072BF50")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ulong ToUInt64(double value)
		{
			return 0UL;
		}

		/// <summary>Converts the value of the specified decimal number to an equivalent 64-bit unsigned integer.</summary>
		/// <param name="value">The decimal number to convert.</param>
		/// <returns>
		///   <paramref name="value" />, rounded to the nearest 64-bit unsigned integer. If <paramref name="value" /> is halfway between two whole numbers, the even number is returned; that is, 4.5 is converted to 4, and 5.5 is converted to 6.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is less than zero or greater than <see cref="F:System.UInt64.MaxValue" />.</exception>
		// Token: 0x06000633 RID: 1587 RVA: 0x000059D0 File Offset: 0x00003BD0
		[Token(Token = "0x6000633")]
		[Address(RVA = "0x72BDA0", Offset = "0x72B1A0", VA = "0x1072BDA0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ulong ToUInt64(decimal value)
		{
			return 0UL;
		}

		/// <summary>Converts the specified string representation of a number to an equivalent 64-bit unsigned integer, using the specified culture-specific formatting information.</summary>
		/// <param name="value">A string that contains the number to convert.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A 64-bit unsigned integer that is equivalent to the number in <paramref name="value" />, or 0 (zero) if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> does not consist of an optional sign followed by a sequence of digits (0 through 9).</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.UInt64.MinValue" /> or greater than <see cref="F:System.UInt64.MaxValue" />.</exception>
		// Token: 0x06000634 RID: 1588 RVA: 0x000059E8 File Offset: 0x00003BE8
		[Token(Token = "0x6000634")]
		[Address(RVA = "0x72BE20", Offset = "0x72B220", VA = "0x1072BE20")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ulong ToUInt64(string value, IFormatProvider provider)
		{
			return 0UL;
		}

		/// <summary>Converts the value of the specified object to an single-precision floating-point number, using the specified culture-specific formatting information.</summary>
		/// <param name="value">An object that implements the <see cref="T:System.IConvertible" /> interface.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A single-precision floating-point number that is equivalent to <paramref name="value" />, or zero if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not in an appropriate format.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> does not implement <see cref="T:System.IConvertible" />.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.Single.MinValue" /> or greater than <see cref="F:System.Single.MaxValue" />.</exception>
		// Token: 0x06000635 RID: 1589 RVA: 0x00005A00 File Offset: 0x00003C00
		[Token(Token = "0x6000635")]
		[Address(RVA = "0x72ADF0", Offset = "0x72A1F0", VA = "0x1072ADF0")]
		public static float ToSingle(object value, IFormatProvider provider)
		{
			return 0f;
		}

		/// <summary>Converts the value of the specified 8-bit signed integer to the equivalent single-precision floating-point number.</summary>
		/// <param name="value">The 8-bit signed integer to convert.</param>
		/// <returns>An 8-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000636 RID: 1590 RVA: 0x00005A18 File Offset: 0x00003C18
		[Token(Token = "0x6000636")]
		[Address(RVA = "0x72AD30", Offset = "0x72A130", VA = "0x1072AD30")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static float ToSingle(sbyte value)
		{
			return 0f;
		}

		/// <summary>Converts the value of the specified 8-bit unsigned integer to the equivalent single-precision floating-point number.</summary>
		/// <param name="value">The 8-bit unsigned integer to convert.</param>
		/// <returns>A single-precision floating-point number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000637 RID: 1591 RVA: 0x00005A30 File Offset: 0x00003C30
		[Token(Token = "0x6000637")]
		[Address(RVA = "0x72AC80", Offset = "0x72A080", VA = "0x1072AC80")]
		public static float ToSingle(byte value)
		{
			return 0f;
		}

		/// <summary>Converts the value of the specified 16-bit signed integer to an equivalent single-precision floating-point number.</summary>
		/// <param name="value">The 16-bit signed integer to convert.</param>
		/// <returns>A single-precision floating-point number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000638 RID: 1592 RVA: 0x00005A48 File Offset: 0x00003C48
		[Token(Token = "0x6000638")]
		[Address(RVA = "0x72ACC0", Offset = "0x72A0C0", VA = "0x1072ACC0")]
		public static float ToSingle(short value)
		{
			return 0f;
		}

		/// <summary>Converts the value of the specified 16-bit unsigned integer to the equivalent single-precision floating-point number.</summary>
		/// <param name="value">The 16-bit unsigned integer to convert.</param>
		/// <returns>A single-precision floating-point number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000639 RID: 1593 RVA: 0x00005A60 File Offset: 0x00003C60
		[Token(Token = "0x6000639")]
		[Address(RVA = "0x72AE90", Offset = "0x72A290", VA = "0x1072AE90")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static float ToSingle(ushort value)
		{
			return 0f;
		}

		/// <summary>Converts the value of the specified 32-bit signed integer to an equivalent single-precision floating-point number.</summary>
		/// <param name="value">The 32-bit signed integer to convert.</param>
		/// <returns>A single-precision floating-point number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x0600063A RID: 1594 RVA: 0x00005A78 File Offset: 0x00003C78
		[Token(Token = "0x600063A")]
		[Address(RVA = "0x72ACE0", Offset = "0x72A0E0", VA = "0x1072ACE0")]
		public static float ToSingle(int value)
		{
			return 0f;
		}

		/// <summary>Converts the value of the specified 32-bit unsigned integer to an equivalent single-precision floating-point number.</summary>
		/// <param name="value">The 32-bit unsigned integer to convert.</param>
		/// <returns>A single-precision floating-point number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x0600063B RID: 1595 RVA: 0x00005A90 File Offset: 0x00003C90
		[Token(Token = "0x600063B")]
		[Address(RVA = "0x72AD50", Offset = "0x72A150", VA = "0x1072AD50")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static float ToSingle(uint value)
		{
			return 0f;
		}

		/// <summary>Converts the value of the specified 64-bit signed integer to an equivalent single-precision floating-point number.</summary>
		/// <param name="value">The 64-bit signed integer to convert.</param>
		/// <returns>A single-precision floating-point number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x0600063C RID: 1596 RVA: 0x00005AA8 File Offset: 0x00003CA8
		[Token(Token = "0x600063C")]
		[Address(RVA = "0x72ACA0", Offset = "0x72A0A0", VA = "0x1072ACA0")]
		public static float ToSingle(long value)
		{
			return 0f;
		}

		/// <summary>Converts the value of the specified 64-bit unsigned integer to an equivalent single-precision floating-point number.</summary>
		/// <param name="value">The 64-bit unsigned integer to convert.</param>
		/// <returns>A single-precision floating-point number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x0600063D RID: 1597 RVA: 0x00005AC0 File Offset: 0x00003CC0
		[Token(Token = "0x600063D")]
		[Address(RVA = "0x72AE70", Offset = "0x72A270", VA = "0x1072AE70")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static float ToSingle(ulong value)
		{
			return 0f;
		}

		/// <summary>Converts the value of the specified double-precision floating-point number to an equivalent single-precision floating-point number.</summary>
		/// <param name="value">The double-precision floating-point number to convert.</param>
		/// <returns>A single-precision floating-point number that is equivalent to <paramref name="value" />.  
		///  <paramref name="value" /> is rounded using rounding to nearest. For example, when rounded to two decimals, the value 2.345 becomes 2.34 and the value 2.355 becomes 2.36.</returns>
		// Token: 0x0600063E RID: 1598 RVA: 0x00005AD8 File Offset: 0x00003CD8
		[Token(Token = "0x600063E")]
		[Address(RVA = "0x72ADE0", Offset = "0x72A1E0", VA = "0x1072ADE0")]
		public static float ToSingle(double value)
		{
			return 0f;
		}

		/// <summary>Converts the value of the specified decimal number to an equivalent single-precision floating-point number.</summary>
		/// <param name="value">The decimal number to convert.</param>
		/// <returns>A single-precision floating-point number that is equivalent to <paramref name="value" />.  
		///  <paramref name="value" /> is rounded using rounding to nearest. For example, when rounded to two decimals, the value 2.345 becomes 2.34 and the value 2.355 becomes 2.36.</returns>
		// Token: 0x0600063F RID: 1599 RVA: 0x00005AF0 File Offset: 0x00003CF0
		[Token(Token = "0x600063F")]
		[Address(RVA = "0x72AD80", Offset = "0x72A180", VA = "0x1072AD80")]
		public static float ToSingle(decimal value)
		{
			return 0f;
		}

		/// <summary>Converts the specified string representation of a number to an equivalent single-precision floating-point number, using the specified culture-specific formatting information.</summary>
		/// <param name="value">A string that contains the number to convert.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A single-precision floating-point number that is equivalent to the number in <paramref name="value" />, or 0 (zero) if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not a number in a valid format.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.Single.MinValue" /> or greater than <see cref="F:System.Single.MaxValue" />.</exception>
		// Token: 0x06000640 RID: 1600 RVA: 0x00005B08 File Offset: 0x00003D08
		[Token(Token = "0x6000640")]
		[Address(RVA = "0x72AD00", Offset = "0x72A100", VA = "0x1072AD00")]
		public static float ToSingle(string value, IFormatProvider provider)
		{
			return 0f;
		}

		/// <summary>Converts the specified Boolean value to the equivalent single-precision floating-point number.</summary>
		/// <param name="value">The Boolean value to convert.</param>
		/// <returns>The number 1 if <paramref name="value" /> is <see langword="true" />; otherwise, 0.</returns>
		// Token: 0x06000641 RID: 1601 RVA: 0x00005B20 File Offset: 0x00003D20
		[Token(Token = "0x6000641")]
		[Address(RVA = "0x72AC80", Offset = "0x72A080", VA = "0x1072AC80")]
		public static float ToSingle(bool value)
		{
			return 0f;
		}

		/// <summary>Converts the value of the specified object to an double-precision floating-point number, using the specified culture-specific formatting information.</summary>
		/// <param name="value">An object that implements the <see cref="T:System.IConvertible" /> interface.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A double-precision floating-point number that is equivalent to <paramref name="value" />, or zero if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not in an appropriate format for a <see cref="T:System.Double" /> type.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> does not implement the <see cref="T:System.IConvertible" /> interface.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.Double.MinValue" /> or greater than <see cref="F:System.Double.MaxValue" />.</exception>
		// Token: 0x06000642 RID: 1602 RVA: 0x00005B38 File Offset: 0x00003D38
		[Token(Token = "0x6000642")]
		[Address(RVA = "0x7292D0", Offset = "0x7286D0", VA = "0x107292D0")]
		public static double ToDouble(object value, IFormatProvider provider)
		{
			return 0.0;
		}

		/// <summary>Converts the value of the specified 8-bit signed integer to the equivalent double-precision floating-point number.</summary>
		/// <param name="value">The 8-bit signed integer to convert.</param>
		/// <returns>The 8-bit signed integer that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000643 RID: 1603 RVA: 0x00005B50 File Offset: 0x00003D50
		[Token(Token = "0x6000643")]
		[Address(RVA = "0x729370", Offset = "0x728770", VA = "0x10729370")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static double ToDouble(sbyte value)
		{
			return 0.0;
		}

		/// <summary>Converts the value of the specified 8-bit unsigned integer to the equivalent double-precision floating-point number.</summary>
		/// <param name="value">The 8-bit unsigned integer to convert.</param>
		/// <returns>The double-precision floating-point number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000644 RID: 1604 RVA: 0x00005B68 File Offset: 0x00003D68
		[Token(Token = "0x6000644")]
		[Address(RVA = "0x729510", Offset = "0x728910", VA = "0x10729510")]
		public static double ToDouble(byte value)
		{
			return 0.0;
		}

		/// <summary>Converts the value of the specified 16-bit signed integer to an equivalent double-precision floating-point number.</summary>
		/// <param name="value">The 16-bit signed integer to convert.</param>
		/// <returns>A double-precision floating-point number equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000645 RID: 1605 RVA: 0x00005B80 File Offset: 0x00003D80
		[Token(Token = "0x6000645")]
		[Address(RVA = "0x729440", Offset = "0x728840", VA = "0x10729440")]
		public static double ToDouble(short value)
		{
			return 0.0;
		}

		/// <summary>Converts the value of the specified 16-bit unsigned integer to the equivalent double-precision floating-point number.</summary>
		/// <param name="value">The 16-bit unsigned integer to convert.</param>
		/// <returns>A double-precision floating-point number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000646 RID: 1606 RVA: 0x00005B98 File Offset: 0x00003D98
		[Token(Token = "0x6000646")]
		[Address(RVA = "0x729390", Offset = "0x728790", VA = "0x10729390")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static double ToDouble(ushort value)
		{
			return 0.0;
		}

		/// <summary>Converts the value of the specified 32-bit signed integer to an equivalent double-precision floating-point number.</summary>
		/// <param name="value">The 32-bit signed integer to convert.</param>
		/// <returns>A double-precision floating-point number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000647 RID: 1607 RVA: 0x00005BB0 File Offset: 0x00003DB0
		[Token(Token = "0x6000647")]
		[Address(RVA = "0x729490", Offset = "0x728890", VA = "0x10729490")]
		public static double ToDouble(int value)
		{
			return 0.0;
		}

		/// <summary>Converts the value of the specified 32-bit unsigned integer to an equivalent double-precision floating-point number.</summary>
		/// <param name="value">The 32-bit unsigned integer to convert.</param>
		/// <returns>A double-precision floating-point number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000648 RID: 1608 RVA: 0x00005BC8 File Offset: 0x00003DC8
		[Token(Token = "0x6000648")]
		[Address(RVA = "0x729460", Offset = "0x728860", VA = "0x10729460")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static double ToDouble(uint value)
		{
			return 0.0;
		}

		/// <summary>Converts the value of the specified 64-bit signed integer to an equivalent double-precision floating-point number.</summary>
		/// <param name="value">The 64-bit signed integer to convert.</param>
		/// <returns>A double-precision floating-point number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000649 RID: 1609 RVA: 0x00005BE0 File Offset: 0x00003DE0
		[Token(Token = "0x6000649")]
		[Address(RVA = "0x7293B0", Offset = "0x7287B0", VA = "0x107293B0")]
		public static double ToDouble(long value)
		{
			return 0.0;
		}

		/// <summary>Converts the value of the specified 64-bit unsigned integer to an equivalent double-precision floating-point number.</summary>
		/// <param name="value">The 64-bit unsigned integer to convert.</param>
		/// <returns>A double-precision floating-point number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x0600064A RID: 1610 RVA: 0x00005BF8 File Offset: 0x00003DF8
		[Token(Token = "0x600064A")]
		[Address(RVA = "0x729350", Offset = "0x728750", VA = "0x10729350")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static double ToDouble(ulong value)
		{
			return 0.0;
		}

		/// <summary>Converts the value of the specified single-precision floating-point number to an equivalent double-precision floating-point number.</summary>
		/// <param name="value">The single-precision floating-point number.</param>
		/// <returns>A double-precision floating-point number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x0600064B RID: 1611 RVA: 0x00005C10 File Offset: 0x00003E10
		[Token(Token = "0x600064B")]
		[Address(RVA = "0x7293D0", Offset = "0x7287D0", VA = "0x107293D0")]
		public static double ToDouble(float value)
		{
			return 0.0;
		}

		/// <summary>Converts the value of the specified decimal number to an equivalent double-precision floating-point number.</summary>
		/// <param name="value">The decimal number to convert.</param>
		/// <returns>A double-precision floating-point number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x0600064C RID: 1612 RVA: 0x00005C28 File Offset: 0x00003E28
		[Token(Token = "0x600064C")]
		[Address(RVA = "0x7294B0", Offset = "0x7288B0", VA = "0x107294B0")]
		public static double ToDouble(decimal value)
		{
			return 0.0;
		}

		/// <summary>Converts the specified string representation of a number to an equivalent double-precision floating-point number, using the specified culture-specific formatting information.</summary>
		/// <param name="value">A string that contains the number to convert.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A double-precision floating-point number that is equivalent to the number in <paramref name="value" />, or 0 (zero) if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not a number in a valid format.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.Double.MinValue" /> or greater than <see cref="F:System.Double.MaxValue" />.</exception>
		// Token: 0x0600064D RID: 1613 RVA: 0x00005C40 File Offset: 0x00003E40
		[Token(Token = "0x600064D")]
		[Address(RVA = "0x7293E0", Offset = "0x7287E0", VA = "0x107293E0")]
		public static double ToDouble(string value, IFormatProvider provider)
		{
			return 0.0;
		}

		/// <summary>Converts the specified Boolean value to the equivalent double-precision floating-point number.</summary>
		/// <param name="value">The Boolean value to convert.</param>
		/// <returns>The number 1 if <paramref name="value" /> is <see langword="true" />; otherwise, 0.</returns>
		// Token: 0x0600064E RID: 1614 RVA: 0x00005C58 File Offset: 0x00003E58
		[Token(Token = "0x600064E")]
		[Address(RVA = "0x729510", Offset = "0x728910", VA = "0x10729510")]
		public static double ToDouble(bool value)
		{
			return 0.0;
		}

		/// <summary>Converts the value of the specified object to an equivalent decimal number, using the specified culture-specific formatting information.</summary>
		/// <param name="value">An object that implements the <see cref="T:System.IConvertible" /> interface.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A decimal number that is equivalent to <paramref name="value" />, or 0 (zero) if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not in an appropriate format for a <see cref="T:System.Decimal" /> type.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> does not implement the <see cref="T:System.IConvertible" /> interface.  
		/// -or-  
		/// The conversion is not supported.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.Decimal.MinValue" /> or greater than <see cref="F:System.Decimal.MaxValue" />.</exception>
		// Token: 0x0600064F RID: 1615 RVA: 0x00005C70 File Offset: 0x00003E70
		[Token(Token = "0x600064F")]
		[Address(RVA = "0x729000", Offset = "0x728400", VA = "0x10729000")]
		public static decimal ToDecimal(object value, IFormatProvider provider)
		{
			return 0m;
		}

		/// <summary>Converts the value of the specified 8-bit signed integer to the equivalent decimal number.</summary>
		/// <param name="value">The 8-bit signed integer to convert.</param>
		/// <returns>A decimal number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000650 RID: 1616 RVA: 0x00005C88 File Offset: 0x00003E88
		[Token(Token = "0x6000650")]
		[Address(RVA = "0x728E30", Offset = "0x728230", VA = "0x10728E30")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static decimal ToDecimal(sbyte value)
		{
			return 0m;
		}

		/// <summary>Converts the value of the specified 8-bit unsigned integer to the equivalent decimal number.</summary>
		/// <param name="value">The 8-bit unsigned integer to convert.</param>
		/// <returns>The decimal number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000651 RID: 1617 RVA: 0x00005CA0 File Offset: 0x00003EA0
		[Token(Token = "0x6000651")]
		[Address(RVA = "0x728D70", Offset = "0x728170", VA = "0x10728D70")]
		public static decimal ToDecimal(byte value)
		{
			return 0m;
		}

		/// <summary>Converts the value of the specified 16-bit signed integer to an equivalent decimal number.</summary>
		/// <param name="value">The 16-bit signed integer to convert.</param>
		/// <returns>A decimal number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000652 RID: 1618 RVA: 0x00005CB8 File Offset: 0x00003EB8
		[Token(Token = "0x6000652")]
		[Address(RVA = "0x7290C0", Offset = "0x7284C0", VA = "0x107290C0")]
		public static decimal ToDecimal(short value)
		{
			return 0m;
		}

		/// <summary>Converts the value of the specified 16-bit unsigned integer to an equivalent decimal number.</summary>
		/// <param name="value">The 16-bit unsigned integer to convert.</param>
		/// <returns>The decimal number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000653 RID: 1619 RVA: 0x00005CD0 File Offset: 0x00003ED0
		[Token(Token = "0x6000653")]
		[Address(RVA = "0x729270", Offset = "0x728670", VA = "0x10729270")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static decimal ToDecimal(ushort value)
		{
			return 0m;
		}

		/// <summary>Converts the value of the specified 32-bit signed integer to an equivalent decimal number.</summary>
		/// <param name="value">The 32-bit signed integer to convert.</param>
		/// <returns>A decimal number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000654 RID: 1620 RVA: 0x00005CE8 File Offset: 0x00003EE8
		[Token(Token = "0x6000654")]
		[Address(RVA = "0x728E90", Offset = "0x728290", VA = "0x10728E90")]
		public static decimal ToDecimal(int value)
		{
			return 0m;
		}

		/// <summary>Converts the value of the specified 32-bit unsigned integer to an equivalent decimal number.</summary>
		/// <param name="value">The 32-bit unsigned integer to convert.</param>
		/// <returns>A decimal number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000655 RID: 1621 RVA: 0x00005D00 File Offset: 0x00003F00
		[Token(Token = "0x6000655")]
		[Address(RVA = "0x728DD0", Offset = "0x7281D0", VA = "0x10728DD0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static decimal ToDecimal(uint value)
		{
			return 0m;
		}

		/// <summary>Converts the value of the specified 64-bit signed integer to an equivalent decimal number.</summary>
		/// <param name="value">The 64-bit signed integer to convert.</param>
		/// <returns>A decimal number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000656 RID: 1622 RVA: 0x00005D18 File Offset: 0x00003F18
		[Token(Token = "0x6000656")]
		[Address(RVA = "0x729120", Offset = "0x728520", VA = "0x10729120")]
		public static decimal ToDecimal(long value)
		{
			return 0m;
		}

		/// <summary>Converts the value of the specified 64-bit unsigned integer to an equivalent decimal number.</summary>
		/// <param name="value">The 64-bit unsigned integer to convert.</param>
		/// <returns>A decimal number that is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000657 RID: 1623 RVA: 0x00005D30 File Offset: 0x00003F30
		[Token(Token = "0x6000657")]
		[Address(RVA = "0x728F90", Offset = "0x728390", VA = "0x10728F90")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static decimal ToDecimal(ulong value)
		{
			return 0m;
		}

		/// <summary>Converts the value of the specified single-precision floating-point number to the equivalent decimal number.</summary>
		/// <param name="value">The single-precision floating-point number to convert.</param>
		/// <returns>A decimal number that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Decimal.MaxValue" /> or less than <see cref="F:System.Decimal.MinValue" />.</exception>
		// Token: 0x06000658 RID: 1624 RVA: 0x00005D48 File Offset: 0x00003F48
		[Token(Token = "0x6000658")]
		[Address(RVA = "0x728D00", Offset = "0x728100", VA = "0x10728D00")]
		public static decimal ToDecimal(float value)
		{
			return 0m;
		}

		/// <summary>Converts the value of the specified double-precision floating-point number to an equivalent decimal number.</summary>
		/// <param name="value">The double-precision floating-point number to convert.</param>
		/// <returns>A decimal number that is equivalent to <paramref name="value" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> is greater than <see cref="F:System.Decimal.MaxValue" /> or less than <see cref="F:System.Decimal.MinValue" />.</exception>
		// Token: 0x06000659 RID: 1625 RVA: 0x00005D60 File Offset: 0x00003F60
		[Token(Token = "0x6000659")]
		[Address(RVA = "0x729200", Offset = "0x728600", VA = "0x10729200")]
		public static decimal ToDecimal(double value)
		{
			return 0m;
		}

		/// <summary>Converts the specified string representation of a number to an equivalent decimal number, using the specified culture-specific formatting information.</summary>
		/// <param name="value">A string that contains a number to convert.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>A decimal number that is equivalent to the number in <paramref name="value" />, or 0 (zero) if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not a number in a valid format.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> represents a number that is less than <see cref="F:System.Decimal.MinValue" /> or greater than <see cref="F:System.Decimal.MaxValue" />.</exception>
		// Token: 0x0600065A RID: 1626 RVA: 0x00005D78 File Offset: 0x00003F78
		[Token(Token = "0x600065A")]
		[Address(RVA = "0x728EF0", Offset = "0x7282F0", VA = "0x10728EF0")]
		public static decimal ToDecimal(string value, IFormatProvider provider)
		{
			return 0m;
		}

		/// <summary>Converts the specified Boolean value to the equivalent decimal number.</summary>
		/// <param name="value">The Boolean value to convert.</param>
		/// <returns>The number 1 if <paramref name="value" /> is <see langword="true" />; otherwise, 0.</returns>
		// Token: 0x0600065B RID: 1627 RVA: 0x00005D90 File Offset: 0x00003F90
		[Token(Token = "0x600065B")]
		[Address(RVA = "0x729190", Offset = "0x728590", VA = "0x10729190")]
		public static decimal ToDecimal(bool value)
		{
			return 0m;
		}

		/// <summary>Converts the value of the specified object to a <see cref="T:System.DateTime" /> object, using the specified culture-specific formatting information.</summary>
		/// <param name="value">An object that implements the <see cref="T:System.IConvertible" /> interface.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The date and time equivalent of the value of <paramref name="value" />, or the date and time equivalent of <see cref="F:System.DateTime.MinValue" /> if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not a valid date and time value.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> does not implement the <see cref="T:System.IConvertible" /> interface.  
		/// -or-  
		/// The conversion is not supported.</exception>
		// Token: 0x0600065C RID: 1628 RVA: 0x00005DA8 File Offset: 0x00003FA8
		[Token(Token = "0x600065C")]
		[Address(RVA = "0x728B60", Offset = "0x727F60", VA = "0x10728B60")]
		public static DateTime ToDateTime(object value, IFormatProvider provider)
		{
			return default(DateTime);
		}

		/// <summary>Converts the specified string representation of a number to an equivalent date and time, using the specified culture-specific formatting information.</summary>
		/// <param name="value">A string that contains a date and time to convert.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The date and time equivalent of the value of <paramref name="value" />, or the date and time equivalent of <see cref="F:System.DateTime.MinValue" /> if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not a properly formatted date and time string.</exception>
		// Token: 0x0600065D RID: 1629 RVA: 0x00005DC0 File Offset: 0x00003FC0
		[Token(Token = "0x600065D")]
		[Address(RVA = "0x728C10", Offset = "0x728010", VA = "0x10728C10")]
		public static DateTime ToDateTime(string value, IFormatProvider provider)
		{
			return default(DateTime);
		}

		/// <summary>Converts the value of the specified object to its equivalent string representation using the specified culture-specific formatting information.</summary>
		/// <param name="value">An object that supplies the value to convert, or <see langword="null" />.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of <paramref name="value" />, or <see cref="F:System.String.Empty" /> if <paramref name="value" /> is an object whose value is <see langword="null" />. If <paramref name="value" /> is <see langword="null" />, the method returns <see langword="null" />.</returns>
		// Token: 0x0600065E RID: 1630 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600065E")]
		[Address(RVA = "0x72AED0", Offset = "0x72A2D0", VA = "0x1072AED0")]
		public static string ToString(object value, IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the value of the specified Unicode character to its equivalent string representation, using the specified culture-specific formatting information.</summary>
		/// <param name="value">The Unicode character to convert.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information. This parameter is ignored.</param>
		/// <returns>The string representation of <paramref name="value" />.</returns>
		// Token: 0x0600065F RID: 1631 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600065F")]
		[Address(RVA = "0x72AFC0", Offset = "0x72A3C0", VA = "0x1072AFC0")]
		public static string ToString(char value, IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the value of the specified 32-bit signed integer to its equivalent string representation, using the specified culture-specific formatting information.</summary>
		/// <param name="value">The 32-bit signed integer to convert.</param>
		/// <param name="provider">An object that supplies culture-specific formatting information.</param>
		/// <returns>The string representation of <paramref name="value" />.</returns>
		// Token: 0x06000660 RID: 1632 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000660")]
		[Address(RVA = "0x72AEB0", Offset = "0x72A2B0", VA = "0x1072AEB0")]
		public static string ToString(int value, IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Converts the string representation of a number in a specified base to an equivalent 8-bit unsigned integer.</summary>
		/// <param name="value">A string that contains the number to convert.</param>
		/// <param name="fromBase">The base of the number in <paramref name="value" />, which must be 2, 8, 10, or 16.</param>
		/// <returns>An 8-bit unsigned integer that is equivalent to the number in <paramref name="value" />, or 0 (zero) if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="fromBase" /> is not 2, 8, 10, or 16.  
		/// -or-  
		/// <paramref name="value" />, which represents a non-base 10 unsigned number, is prefixed with a negative sign.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="value" /> is <see cref="F:System.String.Empty" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> contains a character that is not a valid digit in the base specified by <paramref name="fromBase" />. The exception message indicates that there are no digits to convert if the first character in <paramref name="value" /> is invalid; otherwise, the message indicates that <paramref name="value" /> contains invalid trailing characters.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" />, which represents a base 10 unsigned number, is prefixed with a negative sign.  
		/// -or-  
		/// <paramref name="value" /> represents a number that is less than <see cref="F:System.Byte.MinValue" /> or greater than <see cref="F:System.Byte.MaxValue" />.</exception>
		// Token: 0x06000661 RID: 1633 RVA: 0x00005DD8 File Offset: 0x00003FD8
		[Token(Token = "0x6000661")]
		[Address(RVA = "0x7280A0", Offset = "0x7274A0", VA = "0x107280A0")]
		public static byte ToByte(string value, int fromBase)
		{
			return 0;
		}

		/// <summary>Converts the string representation of a number in a specified base to an equivalent 8-bit signed integer.</summary>
		/// <param name="value">A string that contains the number to convert.</param>
		/// <param name="fromBase">The base of the number in <paramref name="value" />, which must be 2, 8, 10, or 16.</param>
		/// <returns>An 8-bit signed integer that is equivalent to the number in <paramref name="value" />, or 0 (zero) if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="fromBase" /> is not 2, 8, 10, or 16.  
		/// -or-  
		/// <paramref name="value" />, which represents a non-base 10 signed number, is prefixed with a negative sign.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="value" /> is <see cref="F:System.String.Empty" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> contains a character that is not a valid digit in the base specified by <paramref name="fromBase" />. The exception message indicates that there are no digits to convert if the first character in <paramref name="value" /> is invalid; otherwise, the message indicates that <paramref name="value" /> contains invalid trailing characters.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" />, which represents a non-base 10 signed number, is prefixed with a negative sign.  
		/// -or-  
		/// <paramref name="value" /> represents a number that is less than <see cref="F:System.SByte.MinValue" /> or greater than <see cref="F:System.SByte.MaxValue" />.</exception>
		// Token: 0x06000662 RID: 1634 RVA: 0x00005DF0 File Offset: 0x00003FF0
		[Token(Token = "0x6000662")]
		[Address(RVA = "0x72A530", Offset = "0x729930", VA = "0x1072A530")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static sbyte ToSByte(string value, int fromBase)
		{
			return 0;
		}

		/// <summary>Converts the string representation of a number in a specified base to an equivalent 16-bit signed integer.</summary>
		/// <param name="value">A string that contains the number to convert.</param>
		/// <param name="fromBase">The base of the number in <paramref name="value" />, which must be 2, 8, 10, or 16.</param>
		/// <returns>A 16-bit signed integer that is equivalent to the number in <paramref name="value" />, or 0 (zero) if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="fromBase" /> is not 2, 8, 10, or 16.  
		/// -or-  
		/// <paramref name="value" />, which represents a non-base 10 signed number, is prefixed with a negative sign.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="value" /> is <see cref="F:System.String.Empty" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> contains a character that is not a valid digit in the base specified by <paramref name="fromBase" />. The exception message indicates that there are no digits to convert if the first character in <paramref name="value" /> is invalid; otherwise, the message indicates that <paramref name="value" /> contains invalid trailing characters.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" />, which represents a non-base 10 signed number, is prefixed with a negative sign.  
		/// -or-  
		/// <paramref name="value" /> represents a number that is less than <see cref="F:System.Int16.MinValue" /> or greater than <see cref="F:System.Int16.MaxValue" />.</exception>
		// Token: 0x06000663 RID: 1635 RVA: 0x00005E08 File Offset: 0x00004008
		[Token(Token = "0x6000663")]
		[Address(RVA = "0x729A80", Offset = "0x728E80", VA = "0x10729A80")]
		public static short ToInt16(string value, int fromBase)
		{
			return 0;
		}

		/// <summary>Converts the string representation of a number in a specified base to an equivalent 16-bit unsigned integer.</summary>
		/// <param name="value">A string that contains the number to convert.</param>
		/// <param name="fromBase">The base of the number in <paramref name="value" />, which must be 2, 8, 10, or 16.</param>
		/// <returns>A 16-bit unsigned integer that is equivalent to the number in <paramref name="value" />, or 0 (zero) if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="fromBase" /> is not 2, 8, 10, or 16.  
		/// -or-  
		/// <paramref name="value" />, which represents a non-base 10 unsigned number, is prefixed with a negative sign.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="value" /> is <see cref="F:System.String.Empty" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> contains a character that is not a valid digit in the base specified by <paramref name="fromBase" />. The exception message indicates that there are no digits to convert if the first character in <paramref name="value" /> is invalid; otherwise, the message indicates that <paramref name="value" /> contains invalid trailing characters.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" />, which represents a non-base 10 unsigned number, is prefixed with a negative sign.  
		/// -or-  
		/// <paramref name="value" /> represents a number that is less than <see cref="F:System.UInt16.MinValue" /> or greater than <see cref="F:System.UInt16.MaxValue" />.</exception>
		// Token: 0x06000664 RID: 1636 RVA: 0x00005E20 File Offset: 0x00004020
		[Token(Token = "0x6000664")]
		[Address(RVA = "0x72B580", Offset = "0x72A980", VA = "0x1072B580")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ushort ToUInt16(string value, int fromBase)
		{
			return 0;
		}

		/// <summary>Converts the string representation of a number in a specified base to an equivalent 32-bit signed integer.</summary>
		/// <param name="value">A string that contains the number to convert.</param>
		/// <param name="fromBase">The base of the number in <paramref name="value" />, which must be 2, 8, 10, or 16.</param>
		/// <returns>A 32-bit signed integer that is equivalent to the number in <paramref name="value" />, or 0 (zero) if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="fromBase" /> is not 2, 8, 10, or 16.  
		/// -or-  
		/// <paramref name="value" />, which represents a non-base 10 signed number, is prefixed with a negative sign.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="value" /> is <see cref="F:System.String.Empty" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> contains a character that is not a valid digit in the base specified by <paramref name="fromBase" />. The exception message indicates that there are no digits to convert if the first character in <paramref name="value" /> is invalid; otherwise, the message indicates that <paramref name="value" /> contains invalid trailing characters.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" />, which represents a non-base 10 signed number, is prefixed with a negative sign.  
		/// -or-  
		/// <paramref name="value" /> represents a number that is less than <see cref="F:System.Int32.MinValue" /> or greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x06000665 RID: 1637 RVA: 0x00005E38 File Offset: 0x00004038
		[Token(Token = "0x6000665")]
		[Address(RVA = "0x729ED0", Offset = "0x7292D0", VA = "0x10729ED0")]
		public static int ToInt32(string value, int fromBase)
		{
			return 0;
		}

		/// <summary>Converts the string representation of a number in a specified base to an equivalent 32-bit unsigned integer.</summary>
		/// <param name="value">A string that contains the number to convert.</param>
		/// <param name="fromBase">The base of the number in <paramref name="value" />, which must be 2, 8, 10, or 16.</param>
		/// <returns>A 32-bit unsigned integer that is equivalent to the number in <paramref name="value" />, or 0 (zero) if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="fromBase" /> is not 2, 8, 10, or 16.  
		/// -or-  
		/// <paramref name="value" />, which represents a non-base 10 unsigned number, is prefixed with a negative sign.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="value" /> is <see cref="F:System.String.Empty" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> contains a character that is not a valid digit in the base specified by <paramref name="fromBase" />. The exception message indicates that there are no digits to convert if the first character in <paramref name="value" /> is invalid; otherwise, the message indicates that <paramref name="value" /> contains invalid trailing characters.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" />, which represents a non-base 10 unsigned number, is prefixed with a negative sign.  
		/// -or-  
		/// <paramref name="value" /> represents a number that is less than <see cref="F:System.UInt32.MinValue" /> or greater than <see cref="F:System.UInt32.MaxValue" />.</exception>
		// Token: 0x06000666 RID: 1638 RVA: 0x00005E50 File Offset: 0x00004050
		[Token(Token = "0x6000666")]
		[Address(RVA = "0x72B6D0", Offset = "0x72AAD0", VA = "0x1072B6D0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint ToUInt32(string value, int fromBase)
		{
			return 0U;
		}

		/// <summary>Converts the string representation of a number in a specified base to an equivalent 64-bit signed integer.</summary>
		/// <param name="value">A string that contains the number to convert.</param>
		/// <param name="fromBase">The base of the number in <paramref name="value" />, which must be 2, 8, 10, or 16.</param>
		/// <returns>A 64-bit signed integer that is equivalent to the number in <paramref name="value" />, or 0 (zero) if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="fromBase" /> is not 2, 8, 10, or 16.  
		/// -or-  
		/// <paramref name="value" />, which represents a non-base 10 signed number, is prefixed with a negative sign.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="value" /> is <see cref="F:System.String.Empty" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> contains a character that is not a valid digit in the base specified by <paramref name="fromBase" />. The exception message indicates that there are no digits to convert if the first character in <paramref name="value" /> is invalid; otherwise, the message indicates that <paramref name="value" /> contains invalid trailing characters.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" />, which represents a non-base 10 signed number, is prefixed with a negative sign.  
		/// -or-  
		/// <paramref name="value" /> represents a number that is less than <see cref="F:System.Int64.MinValue" /> or greater than <see cref="F:System.Int64.MaxValue" />.</exception>
		// Token: 0x06000667 RID: 1639 RVA: 0x00005E68 File Offset: 0x00004068
		[Token(Token = "0x6000667")]
		[Address(RVA = "0x72A390", Offset = "0x729790", VA = "0x1072A390")]
		public static long ToInt64(string value, int fromBase)
		{
			return 0L;
		}

		/// <summary>Converts the string representation of a number in a specified base to an equivalent 64-bit unsigned integer.</summary>
		/// <param name="value">A string that contains the number to convert.</param>
		/// <param name="fromBase">The base of the number in <paramref name="value" />, which must be 2, 8, 10, or 16.</param>
		/// <returns>A 64-bit unsigned integer that is equivalent to the number in <paramref name="value" />, or 0 (zero) if <paramref name="value" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="fromBase" /> is not 2, 8, 10, or 16.  
		/// -or-  
		/// <paramref name="value" />, which represents a non-base 10 unsigned number, is prefixed with a negative sign.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="value" /> is <see cref="F:System.String.Empty" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> contains a character that is not a valid digit in the base specified by <paramref name="fromBase" />. The exception message indicates that there are no digits to convert if the first character in <paramref name="value" /> is invalid; otherwise, the message indicates that <paramref name="value" /> contains invalid trailing characters.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" />, which represents a non-base 10 unsigned number, is prefixed with a negative sign.  
		/// -or-  
		/// <paramref name="value" /> represents a number that is less than <see cref="F:System.UInt64.MinValue" /> or greater than <see cref="F:System.UInt64.MaxValue" />.</exception>
		// Token: 0x06000668 RID: 1640 RVA: 0x00005E80 File Offset: 0x00004080
		[Token(Token = "0x6000668")]
		[Address(RVA = "0x72BE50", Offset = "0x72B250", VA = "0x1072BE50")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ulong ToUInt64(string value, int fromBase)
		{
			return 0UL;
		}

		/// <summary>Converts an array of 8-bit unsigned integers to its equivalent string representation that is encoded with base-64 digits.</summary>
		/// <param name="inArray">An array of 8-bit unsigned integers.</param>
		/// <returns>The string representation, in base 64, of the contents of <paramref name="inArray" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="inArray" /> is <see langword="null" />.</exception>
		// Token: 0x06000669 RID: 1641 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000669")]
		[Address(RVA = "0x727B60", Offset = "0x726F60", VA = "0x10727B60")]
		public static string ToBase64String(byte[] inArray)
		{
			return null;
		}

		/// <summary>Converts a subset of an array of 8-bit unsigned integers to its equivalent string representation that is encoded with base-64 digits. Parameters specify the subset as an offset in the input array, and the number of elements in the array to convert.</summary>
		/// <param name="inArray">An array of 8-bit unsigned integers.</param>
		/// <param name="offset">An offset in <paramref name="inArray" />.</param>
		/// <param name="length">The number of elements of <paramref name="inArray" /> to convert.</param>
		/// <returns>The string representation in base 64 of <paramref name="length" /> elements of <paramref name="inArray" />, starting at position <paramref name="offset" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="inArray" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="length" /> is negative.  
		/// -or-  
		/// <paramref name="offset" /> plus <paramref name="length" /> is greater than the length of <paramref name="inArray" />.</exception>
		// Token: 0x0600066A RID: 1642 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600066A")]
		[Address(RVA = "0x727B00", Offset = "0x726F00", VA = "0x10727B00")]
		public static string ToBase64String(byte[] inArray, int offset, int length)
		{
			return null;
		}

		/// <summary>Converts a subset of an array of 8-bit unsigned integers to its equivalent string representation that is encoded with base-64 digits. Parameters specify the subset as an offset in the input array, the number of elements in the array to convert, and whether to insert line breaks in the return value.</summary>
		/// <param name="inArray">An array of 8-bit unsigned integers.</param>
		/// <param name="offset">An offset in <paramref name="inArray" />.</param>
		/// <param name="length">The number of elements of <paramref name="inArray" /> to convert.</param>
		/// <param name="options">
		///   <see cref="F:System.Base64FormattingOptions.InsertLineBreaks" /> to insert a line break every 76 characters, or <see cref="F:System.Base64FormattingOptions.None" /> to not insert line breaks.</param>
		/// <returns>The string representation in base 64 of <paramref name="length" /> elements of <paramref name="inArray" />, starting at position <paramref name="offset" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="inArray" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="length" /> is negative.  
		/// -or-  
		/// <paramref name="offset" /> plus <paramref name="length" /> is greater than the length of <paramref name="inArray" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="options" /> is not a valid <see cref="T:System.Base64FormattingOptions" /> value.</exception>
		// Token: 0x0600066B RID: 1643 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600066B")]
		[Address(RVA = "0x7278B0", Offset = "0x726CB0", VA = "0x107278B0")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public static string ToBase64String(byte[] inArray, int offset, int length, Base64FormattingOptions options)
		{
			return null;
		}

		/// <summary>Converts a subset of an 8-bit unsigned integer array to an equivalent subset of a Unicode character array encoded with base-64 digits. Parameters specify the subsets as offsets in the input and output arrays, and the number of elements in the input array to convert.</summary>
		/// <param name="inArray">An input array of 8-bit unsigned integers.</param>
		/// <param name="offsetIn">A position within <paramref name="inArray" />.</param>
		/// <param name="length">The number of elements of <paramref name="inArray" /> to convert.</param>
		/// <param name="outArray">An output array of Unicode characters.</param>
		/// <param name="offsetOut">A position within <paramref name="outArray" />.</param>
		/// <returns>A 32-bit signed integer containing the number of bytes in <paramref name="outArray" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="inArray" /> or <paramref name="outArray" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offsetIn" />, <paramref name="offsetOut" />, or <paramref name="length" /> is negative.  
		/// -or-  
		/// <paramref name="offsetIn" /> plus <paramref name="length" /> is greater than the length of <paramref name="inArray" />.  
		/// -or-  
		/// <paramref name="offsetOut" /> plus the number of elements to return is greater than the length of <paramref name="outArray" />.</exception>
		// Token: 0x0600066C RID: 1644 RVA: 0x00005E98 File Offset: 0x00004098
		[Token(Token = "0x600066C")]
		[Address(RVA = "0x7275A0", Offset = "0x7269A0", VA = "0x107275A0")]
		public static int ToBase64CharArray(byte[] inArray, int offsetIn, int length, char[] outArray, int offsetOut)
		{
			return 0;
		}

		/// <summary>Converts a subset of an 8-bit unsigned integer array to an equivalent subset of a Unicode character array encoded with base-64 digits. Parameters specify the subsets as offsets in the input and output arrays, the number of elements in the input array to convert, and whether line breaks are inserted in the output array.</summary>
		/// <param name="inArray">An input array of 8-bit unsigned integers.</param>
		/// <param name="offsetIn">A position within <paramref name="inArray" />.</param>
		/// <param name="length">The number of elements of <paramref name="inArray" /> to convert.</param>
		/// <param name="outArray">An output array of Unicode characters.</param>
		/// <param name="offsetOut">A position within <paramref name="outArray" />.</param>
		/// <param name="options">
		///   <see cref="F:System.Base64FormattingOptions.InsertLineBreaks" /> to insert a line break every 76 characters, or <see cref="F:System.Base64FormattingOptions.None" /> to not insert line breaks.</param>
		/// <returns>A 32-bit signed integer containing the number of bytes in <paramref name="outArray" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="inArray" /> or <paramref name="outArray" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offsetIn" />, <paramref name="offsetOut" />, or <paramref name="length" /> is negative.  
		/// -or-  
		/// <paramref name="offsetIn" /> plus <paramref name="length" /> is greater than the length of <paramref name="inArray" />.  
		/// -or-  
		/// <paramref name="offsetOut" /> plus the number of elements to return is greater than the length of <paramref name="outArray" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="options" /> is not a valid <see cref="T:System.Base64FormattingOptions" /> value.</exception>
		// Token: 0x0600066D RID: 1645 RVA: 0x00005EB0 File Offset: 0x000040B0
		[Token(Token = "0x600066D")]
		[Address(RVA = "0x727600", Offset = "0x726A00", VA = "0x10727600")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public static int ToBase64CharArray(byte[] inArray, int offsetIn, int length, char[] outArray, int offsetOut, Base64FormattingOptions options)
		{
			return 0;
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x00005EC8 File Offset: 0x000040C8
		[Token(Token = "0x600066E")]
		[Address(RVA = "0x726100", Offset = "0x725500", VA = "0x10726100")]
		private unsafe static int ConvertToBase64Array(char* outChars, byte* inData, int offset, int length, bool insertLineBreaks)
		{
			return 0;
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x00005EE0 File Offset: 0x000040E0
		[Token(Token = "0x600066F")]
		[Address(RVA = "0x727BF0", Offset = "0x726FF0", VA = "0x10727BF0")]
		private static int ToBase64_CalculateAndValidateOutputLength(int inputLength, bool insertLineBreaks)
		{
			return 0;
		}

		/// <summary>Converts the specified string, which encodes binary data as base-64 digits, to an equivalent 8-bit unsigned integer array.</summary>
		/// <param name="s">The string to convert.</param>
		/// <returns>An array of 8-bit unsigned integers that is equivalent to <paramref name="s" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">The length of <paramref name="s" />, ignoring white-space characters, is not zero or a multiple of 4.  
		///  -or-  
		///  The format of <paramref name="s" /> is invalid. <paramref name="s" /> contains a non-base-64 character, more than two padding characters, or a non-white space-character among the padding characters.</exception>
		// Token: 0x06000670 RID: 1648 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000670")]
		[Address(RVA = "0x7271E0", Offset = "0x7265E0", VA = "0x107271E0")]
		public static byte[] FromBase64String(string s)
		{
			return null;
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000671")]
		[Address(RVA = "0x727060", Offset = "0x726460", VA = "0x10727060")]
		private unsafe static byte[] FromBase64CharPtr(char* inputPtr, int inputLength)
		{
			return null;
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x00005EF8 File Offset: 0x000040F8
		[Token(Token = "0x6000672")]
		[Address(RVA = "0x727340", Offset = "0x726740", VA = "0x10727340")]
		private unsafe static int FromBase64_Decode(char* startInputPtr, int inputLength, byte* startDestPtr, int destLength)
		{
			return 0;
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x00005F10 File Offset: 0x00004110
		[Token(Token = "0x6000673")]
		[Address(RVA = "0x727280", Offset = "0x726680", VA = "0x10727280")]
		private unsafe static int FromBase64_ComputeResultLength(char* inputPtr, int inputLength)
		{
			return 0;
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000674")]
		[Address(RVA = "0x72C190", Offset = "0x72B590", VA = "0x1072C190")]
		static Convert()
		{
		}

		// Token: 0x040002D1 RID: 721
		[Token(Token = "0x40002D1")]
		internal static readonly RuntimeType[] ConvertTypes;

		// Token: 0x040002D2 RID: 722
		[Token(Token = "0x40002D2")]
		private static readonly RuntimeType EnumType;

		// Token: 0x040002D3 RID: 723
		[Token(Token = "0x40002D3")]
		internal static readonly char[] base64Table;

		/// <summary>A constant that represents a database column that is absent of data; that is, database null.</summary>
		// Token: 0x040002D4 RID: 724
		[Token(Token = "0x40002D4")]
		public static readonly object DBNull;
	}
}
