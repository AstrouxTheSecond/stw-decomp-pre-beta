using System;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Data.SqlTypes
{
	/// <summary>Represents a 32-bit signed integer to be stored in or retrieved from a database.</summary>
	// Token: 0x020000A7 RID: 167
	[Token(Token = "0x20000A7")]
	[Attribute(Name = "XmlSchemaProviderAttribute", RVA = "0x42D60", Offset = "0x42160")]
	[Serializable]
	public struct SqlInt32 : INullable, IComparable, IXmlSerializable
	{
		// Token: 0x0600095C RID: 2396 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600095C")]
		[Address(RVA = "0x248AC0", Offset = "0x247EC0", VA = "0x10248AC0")]
		private SqlInt32(bool fNull)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure using the supplied integer value.</summary>
		/// <param name="value">The integer to be converted.</param>
		// Token: 0x0600095D RID: 2397 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600095D")]
		[Address(RVA = "0x248AE0", Offset = "0x247EE0", VA = "0x10248AE0")]
		public SqlInt32(int value)
		{
		}

		/// <summary>Indicates whether this <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure is null.</summary>
		/// <returns>This property is <see langword="true" /> if <see cref="P:System.Data.SqlTypes.SqlInt32.Value" /> is null. Otherwise, <see langword="false" />.</returns>
		// Token: 0x1700015A RID: 346
		// (get) Token: 0x0600095E RID: 2398 RVA: 0x00005BF4 File Offset: 0x00003DF4
		[Token(Token = "0x1700015A")]
		public bool IsNull
		{
			[Token(Token = "0x600095E")]
			[Address(RVA = "0x2458F0", Offset = "0x244CF0", VA = "0x102458F0", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the value of this <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure. This property is read-only.</summary>
		/// <returns>An integer representing the value of this <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure.</returns>
		/// <exception cref="T:System.Data.SqlTypes.SqlNullValueException">The property contains <see cref="F:System.Data.SqlTypes.SqlInt32.Null" />.</exception>
		// Token: 0x1700015B RID: 347
		// (get) Token: 0x0600095F RID: 2399 RVA: 0x00005C0C File Offset: 0x00003E0C
		[Token(Token = "0x1700015B")]
		public int Value
		{
			[Token(Token = "0x600095F")]
			[Address(RVA = "0x248B00", Offset = "0x247F00", VA = "0x10248B00")]
			get
			{
				return 0;
			}
		}

		/// <summary>Converts the supplied integer to <see cref="T:System.Data.SqlTypes.SqlInt32" />.</summary>
		/// <param name="x">An integer value.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure whose Value property is equal to the integer parameter.</returns>
		// Token: 0x06000960 RID: 2400 RVA: 0x00005C24 File Offset: 0x00003E24
		[Token(Token = "0x6000960")]
		[Address(RVA = "0x249080", Offset = "0x248480", VA = "0x10249080")]
		public static implicit operator SqlInt32(int x)
		{
			return default(SqlInt32);
		}

		/// <summary>Converts a <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure to a <see cref="T:System.String" />.</summary>
		/// <returns>A <see cref="T:System.String" /> structure equal to the value of this <see cref="T:System.Data.SqlTypes.SqlInt32" />.</returns>
		// Token: 0x06000961 RID: 2401 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000961")]
		[Address(RVA = "0x2489C0", Offset = "0x247DC0", VA = "0x102489C0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Negates the <see cref="P:System.Data.SqlTypes.SqlInt32.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlInt32" /> operand.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure that contains the negated value.</returns>
		// Token: 0x06000962 RID: 2402 RVA: 0x00005C3C File Offset: 0x00003E3C
		[Token(Token = "0x6000962")]
		[Address(RVA = "0x249340", Offset = "0x248740", VA = "0x10249340")]
		public static SqlInt32 operator -(SqlInt32 x)
		{
			return default(SqlInt32);
		}

		/// <summary>Computes the sum of the two specified <see cref="T:System.Data.SqlTypes.SqlInt32" /> structures.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure whose <see cref="P:System.Data.SqlTypes.SqlInt32.Value" /> property contains the sum of the specified <see cref="T:System.Data.SqlTypes.SqlInt32" /> structures.</returns>
		// Token: 0x06000963 RID: 2403 RVA: 0x00005C54 File Offset: 0x00003E54
		[Token(Token = "0x6000963")]
		[Address(RVA = "0x248B60", Offset = "0x247F60", VA = "0x10248B60")]
		public static SqlInt32 operator +(SqlInt32 x, SqlInt32 y)
		{
			return default(SqlInt32);
		}

		/// <summary>Subtracts the second <see cref="T:System.Data.SqlTypes.SqlInt32" /> parameter from the first.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure whose <see cref="P:System.Data.SqlTypes.SqlInt32.Value" /> property contains the results of the subtraction.</returns>
		// Token: 0x06000964 RID: 2404 RVA: 0x00005C6C File Offset: 0x00003E6C
		[Token(Token = "0x6000964")]
		[Address(RVA = "0x249240", Offset = "0x248640", VA = "0x10249240")]
		public static SqlInt32 operator -(SqlInt32 x, SqlInt32 y)
		{
			return default(SqlInt32);
		}

		/// <summary>Computes the product of the two <see cref="T:System.Data.SqlTypes.SqlInt32" /> parameters.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure whose <see cref="P:System.Data.SqlTypes.SqlInt32.Value" /> contains the product of the two parameters.</returns>
		// Token: 0x06000965 RID: 2405 RVA: 0x00005C84 File Offset: 0x00003E84
		[Token(Token = "0x6000965")]
		[Address(RVA = "0x249120", Offset = "0x248520", VA = "0x10249120")]
		public static SqlInt32 operator *(SqlInt32 x, SqlInt32 y)
		{
			return default(SqlInt32);
		}

		/// <summary>Divides the first <see cref="T:System.Data.SqlTypes.SqlInt32" /> parameter from the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlInt32" /> whose <see cref="P:System.Data.SqlTypes.SqlInt32.Value" /> property contains the results of the division.</returns>
		// Token: 0x06000966 RID: 2406 RVA: 0x00005C9C File Offset: 0x00003E9C
		[Token(Token = "0x6000966")]
		[Address(RVA = "0x248C50", Offset = "0x248050", VA = "0x10248C50")]
		public static SqlInt32 operator /(SqlInt32 x, SqlInt32 y)
		{
			return default(SqlInt32);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlByte" /> property to <see cref="T:System.Data.SqlTypes.SqlInt32" />.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure whose <see cref="P:System.Data.SqlTypes.SqlInt32.Value" /> property equals the <see cref="P:System.Data.SqlTypes.SqlByte.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlByte" /> parameter.</returns>
		// Token: 0x06000967 RID: 2407 RVA: 0x00005CB4 File Offset: 0x00003EB4
		[Token(Token = "0x6000967")]
		[Address(RVA = "0x248F50", Offset = "0x248350", VA = "0x10248F50")]
		public static implicit operator SqlInt32(SqlByte x)
		{
			return default(SqlInt32);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlInt16" /> to <see cref="T:System.Data.SqlTypes.SqlInt32" />.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure whose <see cref="P:System.Data.SqlTypes.SqlInt32.Value" /> property equals the <see cref="P:System.Data.SqlTypes.SqlInt16.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlInt16" /> parameter.</returns>
		// Token: 0x06000968 RID: 2408 RVA: 0x00005CCC File Offset: 0x00003ECC
		[Token(Token = "0x6000968")]
		[Address(RVA = "0x248FF0", Offset = "0x2483F0", VA = "0x10248FF0")]
		public static implicit operator SqlInt32(SqlInt16 x)
		{
			return default(SqlInt32);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlInt64" /> to <see cref="T:System.Data.SqlTypes.SqlInt32" />.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure whose <see cref="P:System.Data.SqlTypes.SqlInt32.Value" /> property equals the <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> property of the <see langword="SqlInt64" /> parameter.</returns>
		// Token: 0x06000969 RID: 2409 RVA: 0x00005CE4 File Offset: 0x00003EE4
		[Token(Token = "0x6000969")]
		[Address(RVA = "0x248DF0", Offset = "0x2481F0", VA = "0x10248DF0")]
		public static explicit operator SqlInt32(SqlInt64 x)
		{
			return default(SqlInt32);
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x00005CFC File Offset: 0x00003EFC
		[Token(Token = "0x600096A")]
		[Address(RVA = "0x2485E0", Offset = "0x2479E0", VA = "0x102485E0")]
		private static bool SameSignInt(int x, int y)
		{
			return default(bool);
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlInt32" /> parameters to determine whether they are equal.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the two instances are equal or <see cref="F:System.Data.SqlTypes.SqlBoolean.False" /> if the two instances are not equal. If either instance of <see cref="T:System.Data.SqlTypes.SqlInt32" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600096B RID: 2411 RVA: 0x00005D14 File Offset: 0x00003F14
		[Token(Token = "0x600096B")]
		[Address(RVA = "0x248D70", Offset = "0x248170", VA = "0x10248D70")]
		public static SqlBoolean operator ==(SqlInt32 x, SqlInt32 y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares the two <see cref="T:System.Data.SqlTypes.SqlInt32" /> parameters to determine whether the first is less than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlInt32" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600096C RID: 2412 RVA: 0x00005D2C File Offset: 0x00003F2C
		[Token(Token = "0x600096C")]
		[Address(RVA = "0x2490A0", Offset = "0x2484A0", VA = "0x102490A0")]
		public static SqlBoolean operator <(SqlInt32 x, SqlInt32 y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares the two <see cref="T:System.Data.SqlTypes.SqlInt32" /> parameters to determine whether the first is greater than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is greater than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlInt32" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600096D RID: 2413 RVA: 0x00005D44 File Offset: 0x00003F44
		[Token(Token = "0x600096D")]
		[Address(RVA = "0x248ED0", Offset = "0x2482D0", VA = "0x10248ED0")]
		public static SqlBoolean operator >(SqlInt32 x, SqlInt32 y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares the two <see cref="T:System.Data.SqlTypes.SqlInt32" /> parameters to determine whether the first is less than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlInt32" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600096E RID: 2414 RVA: 0x00005D5C File Offset: 0x00003F5C
		[Token(Token = "0x600096E")]
		[Address(RVA = "0x248580", Offset = "0x247980", VA = "0x10248580")]
		public static SqlBoolean LessThan(SqlInt32 x, SqlInt32 y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares the two <see cref="T:System.Data.SqlTypes.SqlInt32" /> parameters to determine whether the first is greater than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is greater than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlInt32" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600096F RID: 2415 RVA: 0x00005D74 File Offset: 0x00003F74
		[Token(Token = "0x600096F")]
		[Address(RVA = "0x248520", Offset = "0x247920", VA = "0x10248520")]
		public static SqlBoolean GreaterThan(SqlInt32 x, SqlInt32 y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure to <see cref="T:System.Data.SqlTypes.SqlDouble" />.</summary>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure equal to the value of this <see cref="T:System.Data.SqlTypes.SqlInt32" />.</returns>
		// Token: 0x06000970 RID: 2416 RVA: 0x00005D8C File Offset: 0x00003F8C
		[Token(Token = "0x6000970")]
		[Address(RVA = "0x2487B0", Offset = "0x247BB0", VA = "0x102487B0")]
		public SqlDouble ToSqlDouble()
		{
			return default(SqlDouble);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure to <see cref="T:System.Data.SqlTypes.SqlInt64" />.</summary>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure equal to the value of this <see cref="T:System.Data.SqlTypes.SqlInt32" />.</returns>
		// Token: 0x06000971 RID: 2417 RVA: 0x00005DA4 File Offset: 0x00003FA4
		[Token(Token = "0x6000971")]
		[Address(RVA = "0x2488B0", Offset = "0x247CB0", VA = "0x102488B0")]
		public SqlInt64 ToSqlInt64()
		{
			return default(SqlInt64);
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlInt32" /> instance to the supplied <see cref="T:System.Object" /> and returns an indication of their relative values.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to be compared.</param>
		/// <returns>A signed number that indicates the relative values of the instance and the object.  
		///   Return value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///   This instance is less than the object.  
		///
		///   Zero  
		///
		///   This instance is the same as the object.  
		///
		///   Greater than zero  
		///
		///   This instance is greater than the object  
		///
		///  -or-  
		///
		///  The object is a null reference (<see langword="Nothing" /> in Visual Basic).</returns>
		// Token: 0x06000972 RID: 2418 RVA: 0x00005DBC File Offset: 0x00003FBC
		[Token(Token = "0x6000972")]
		[Address(RVA = "0x248100", Offset = "0x247500", VA = "0x10248100", Slot = "5")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlInt32" /> instance to the supplied <see cref="T:System.Data.SqlTypes.SqlInt32" /> and returns an indication of their relative values.</summary>
		/// <param name="value">The <see cref="T:System.Data.SqlTypes.SqlInt32" /> to be compared.</param>
		/// <returns>A signed number that indicates the relative values of the instance and the object.  
		///   Return value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///   This instance is less than the object.  
		///
		///   Zero  
		///
		///   This instance is the same as the object.  
		///
		///   Greater than zero  
		///
		///   This instance is greater than the object  
		///
		///  -or-  
		///
		///  The object is a null reference (<see langword="Nothing" /> in Visual Basic)</returns>
		// Token: 0x06000973 RID: 2419 RVA: 0x00005DD4 File Offset: 0x00003FD4
		[Token(Token = "0x6000973")]
		[Address(RVA = "0x2481F0", Offset = "0x2475F0", VA = "0x102481F0")]
		public int CompareTo(SqlInt32 value)
		{
			return 0;
		}

		/// <summary>Compares the supplied object parameter to the <see cref="P:System.Data.SqlTypes.SqlInt32.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlInt32" /> object.</summary>
		/// <param name="value">The object to be compared.</param>
		/// <returns>
		///   <see langword="true" /> if object is an instance of <see cref="T:System.Data.SqlTypes.SqlInt32" /> and the two are equal; otherwise <see langword="false" />.</returns>
		// Token: 0x06000974 RID: 2420 RVA: 0x00005DEC File Offset: 0x00003FEC
		[Token(Token = "0x6000974")]
		[Address(RVA = "0x248320", Offset = "0x247720", VA = "0x10248320", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000975 RID: 2421 RVA: 0x00005E04 File Offset: 0x00004004
		[Token(Token = "0x6000975")]
		[Address(RVA = "0x248460", Offset = "0x247860", VA = "0x10248460", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>An <see langword="XmlSchema" />.</returns>
		// Token: 0x06000976 RID: 2422 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000976")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="reader">
		///   <see langword="XmlReader" />
		/// </param>
		// Token: 0x06000977 RID: 2423 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000977")]
		[Address(RVA = "0x248600", Offset = "0x247A00", VA = "0x10248600", Slot = "7")]
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="writer">
		///   <see langword="XmlWriter" />
		/// </param>
		// Token: 0x06000978 RID: 2424 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000978")]
		[Address(RVA = "0x248700", Offset = "0x247B00", VA = "0x10248700", Slot = "8")]
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="schemaSet">An <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</param>
		/// <returns>A <see langword="string" /> value that indicates the XSD of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</returns>
		// Token: 0x06000979 RID: 2425 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000979")]
		[Address(RVA = "0x2484D0", Offset = "0x2478D0", VA = "0x102484D0")]
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return null;
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600097A")]
		[Address(RVA = "0x2489F0", Offset = "0x247DF0", VA = "0x102489F0")]
		static SqlInt32()
		{
		}

		// Token: 0x040003AF RID: 943
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003AF")]
		private bool m_fNotNull;

		// Token: 0x040003B0 RID: 944
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40003B0")]
		private int m_value;

		// Token: 0x040003B1 RID: 945
		[Token(Token = "0x40003B1")]
		private static readonly long s_iIntMin;

		// Token: 0x040003B2 RID: 946
		[Token(Token = "0x40003B2")]
		private static readonly long s_lBitNotIntMax;

		/// <summary>Represents a <see cref="T:System.DBNull" /> that can be assigned to this instance of the <see cref="T:System.Data.SqlTypes.SqlInt32" /> class.</summary>
		// Token: 0x040003B3 RID: 947
		[Token(Token = "0x40003B3")]
		public static readonly SqlInt32 Null;

		/// <summary>Represents a zero value that can be assigned to the <see cref="P:System.Data.SqlTypes.SqlInt32.Value" /> property of an instance of the <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure.</summary>
		// Token: 0x040003B4 RID: 948
		[Token(Token = "0x40003B4")]
		public static readonly SqlInt32 Zero;

		/// <summary>A constant representing the smallest possible value of a <see cref="T:System.Data.SqlTypes.SqlInt32" />.</summary>
		// Token: 0x040003B5 RID: 949
		[Token(Token = "0x40003B5")]
		public static readonly SqlInt32 MinValue;

		/// <summary>A constant representing the largest possible value of a <see cref="T:System.Data.SqlTypes.SqlInt32" />.</summary>
		// Token: 0x040003B6 RID: 950
		[Token(Token = "0x40003B6")]
		public static readonly SqlInt32 MaxValue;
	}
}
