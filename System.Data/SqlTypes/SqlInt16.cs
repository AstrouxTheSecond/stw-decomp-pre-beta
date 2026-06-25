using System;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Data.SqlTypes
{
	/// <summary>Represents a 16-bit signed integer to be stored in or retrieved from a database.</summary>
	// Token: 0x020000A6 RID: 166
	[Token(Token = "0x20000A6")]
	[Attribute(Name = "XmlSchemaProviderAttribute", RVA = "0x42D60", Offset = "0x42160")]
	[Serializable]
	public struct SqlInt16 : INullable, IComparable, IXmlSerializable
	{
		// Token: 0x0600093F RID: 2367 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600093F")]
		[Address(RVA = "0x247950", Offset = "0x246D50", VA = "0x10247950")]
		private SqlInt16(bool fNull)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure using the supplied short integer parameter.</summary>
		/// <param name="value">A short integer.</param>
		// Token: 0x06000940 RID: 2368 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000940")]
		[Address(RVA = "0x247970", Offset = "0x246D70", VA = "0x10247970")]
		public SqlInt16(short value)
		{
		}

		/// <summary>Indicates whether this <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure is null.</summary>
		/// <returns>
		///   <see langword="true" /> if null. Otherwise, <see langword="false" />. For more information, see Handling Null Values.</returns>
		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000941 RID: 2369 RVA: 0x000059FC File Offset: 0x00003BFC
		[Token(Token = "0x17000158")]
		public bool IsNull
		{
			[Token(Token = "0x6000941")]
			[Address(RVA = "0x2458F0", Offset = "0x244CF0", VA = "0x102458F0", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the value of this instance of <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure. This property is read-only.</summary>
		/// <returns>A short integer representing the value of this <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</returns>
		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000942 RID: 2370 RVA: 0x00005A14 File Offset: 0x00003C14
		[Token(Token = "0x17000159")]
		public short Value
		{
			[Token(Token = "0x6000942")]
			[Address(RVA = "0x247990", Offset = "0x246D90", VA = "0x10247990")]
			get
			{
				return 0;
			}
		}

		/// <summary>Converts the supplied short integer to <see cref="T:System.Data.SqlTypes.SqlInt16" />.</summary>
		/// <param name="x">A short integer value.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure with the same value as the specified short integer.</returns>
		// Token: 0x06000943 RID: 2371 RVA: 0x00005A2C File Offset: 0x00003C2C
		[Token(Token = "0x6000943")]
		[Address(RVA = "0x247E20", Offset = "0x247220", VA = "0x10247E20")]
		public static implicit operator SqlInt16(short x)
		{
			return default(SqlInt16);
		}

		/// <summary>Converts a <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure to <see cref="T:System.String" />.</summary>
		/// <returns>A <see cref="T:System.String" /> object representing the <see cref="P:System.Data.SqlTypes.SqlInt16.Value" /> of this instance of <see cref="T:System.Data.SqlTypes.SqlInt16" />.</returns>
		// Token: 0x06000944 RID: 2372 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000944")]
		[Address(RVA = "0x247880", Offset = "0x246C80", VA = "0x10247880", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>The unary minus operator negates the <see cref="P:System.Data.SqlTypes.SqlInt16.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlInt16" /> operand.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure that contains the negated value.</returns>
		// Token: 0x06000945 RID: 2373 RVA: 0x00005A44 File Offset: 0x00003C44
		[Token(Token = "0x6000945")]
		[Address(RVA = "0x248090", Offset = "0x247490", VA = "0x10248090")]
		public static SqlInt16 operator -(SqlInt16 x)
		{
			return default(SqlInt16);
		}

		/// <summary>Computes the sum of the two <see cref="T:System.Data.SqlTypes.SqlInt16" /> operands.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure whose <see cref="P:System.Data.SqlTypes.SqlInt16.Value" /> property contains the sum of the two <see cref="T:System.Data.SqlTypes.SqlInt16" /> operands.</returns>
		// Token: 0x06000946 RID: 2374 RVA: 0x00005A5C File Offset: 0x00003C5C
		[Token(Token = "0x6000946")]
		[Address(RVA = "0x2479F0", Offset = "0x246DF0", VA = "0x102479F0")]
		public static SqlInt16 operator +(SqlInt16 x, SqlInt16 y)
		{
			return default(SqlInt16);
		}

		/// <summary>Subtracts the second <see cref="T:System.Data.SqlTypes.SqlInt16" /> parameter from the first.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure whose <see cref="P:System.Data.SqlTypes.SqlInt16.Value" /> property contains the results of the subtraction.</returns>
		// Token: 0x06000947 RID: 2375 RVA: 0x00005A74 File Offset: 0x00003C74
		[Token(Token = "0x6000947")]
		[Address(RVA = "0x247FD0", Offset = "0x2473D0", VA = "0x10247FD0")]
		public static SqlInt16 operator -(SqlInt16 x, SqlInt16 y)
		{
			return default(SqlInt16);
		}

		/// <summary>Computes the product of the two <see cref="T:System.Data.SqlTypes.SqlInt16" /> parameters.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure whose <see cref="P:System.Data.SqlTypes.SqlInt16.Value" /> contains the product of the two parameters.</returns>
		// Token: 0x06000948 RID: 2376 RVA: 0x00005A8C File Offset: 0x00003C8C
		[Token(Token = "0x6000948")]
		[Address(RVA = "0x247EC0", Offset = "0x2472C0", VA = "0x10247EC0")]
		public static SqlInt16 operator *(SqlInt16 x, SqlInt16 y)
		{
			return default(SqlInt16);
		}

		/// <summary>Divides the first <see cref="T:System.Data.SqlTypes.SqlInt16" /> operand by the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlInt16" /> whose <see cref="P:System.Data.SqlTypes.SqlInt16.Value" /> property contains the results of the division.</returns>
		// Token: 0x06000949 RID: 2377 RVA: 0x00005AA4 File Offset: 0x00003CA4
		[Token(Token = "0x6000949")]
		[Address(RVA = "0x247AB0", Offset = "0x246EB0", VA = "0x10247AB0")]
		public static SqlInt16 operator /(SqlInt16 x, SqlInt16 y)
		{
			return default(SqlInt16);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlByte" /> structure to <see cref="T:System.Data.SqlTypes.SqlInt16" />.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure whose <see cref="P:System.Data.SqlTypes.SqlInt16.Value" /> property is equal to the <see cref="P:System.Data.SqlTypes.SqlByte.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlByte" /> parameter.</returns>
		// Token: 0x0600094A RID: 2378 RVA: 0x00005ABC File Offset: 0x00003CBC
		[Token(Token = "0x600094A")]
		[Address(RVA = "0x247D90", Offset = "0x247190", VA = "0x10247D90")]
		public static implicit operator SqlInt16(SqlByte x)
		{
			return default(SqlInt16);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure to <see cref="T:System.Data.SqlTypes.SqlInt16" />.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure whose <see cref="P:System.Data.SqlTypes.SqlInt16.Value" /> property is equal to the <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlInt64" /> parameter.</returns>
		// Token: 0x0600094B RID: 2379 RVA: 0x00005AD4 File Offset: 0x00003CD4
		[Token(Token = "0x600094B")]
		[Address(RVA = "0x247C30", Offset = "0x247030", VA = "0x10247C30")]
		public static explicit operator SqlInt16(SqlInt64 x)
		{
			return default(SqlInt16);
		}

		/// <summary>Performs a logical comparison of two <see cref="T:System.Data.SqlTypes.SqlInt16" /> structures to determine whether they are equal.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the two instances are equal or <see cref="F:System.Data.SqlTypes.SqlBoolean.False" /> if the two instances are not equal. If either instance of <see cref="T:System.Data.SqlTypes.SqlInt16" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600094C RID: 2380 RVA: 0x00005AEC File Offset: 0x00003CEC
		[Token(Token = "0x600094C")]
		[Address(RVA = "0x247BB0", Offset = "0x246FB0", VA = "0x10247BB0")]
		public static SqlBoolean operator ==(SqlInt16 x, SqlInt16 y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares two instances of <see cref="T:System.Data.SqlTypes.SqlInt16" /> to determine whether the first is less than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlInt16" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600094D RID: 2381 RVA: 0x00005B04 File Offset: 0x00003D04
		[Token(Token = "0x600094D")]
		[Address(RVA = "0x247E40", Offset = "0x247240", VA = "0x10247E40")]
		public static SqlBoolean operator <(SqlInt16 x, SqlInt16 y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares two instances of <see cref="T:System.Data.SqlTypes.SqlInt16" /> to determine whether the first is greater than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is greater than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlInt16" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600094E RID: 2382 RVA: 0x00005B1C File Offset: 0x00003D1C
		[Token(Token = "0x600094E")]
		[Address(RVA = "0x247D10", Offset = "0x247110", VA = "0x10247D10")]
		public static SqlBoolean operator >(SqlInt16 x, SqlInt16 y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares two instances of <see cref="T:System.Data.SqlTypes.SqlInt16" /> to determine whether the first is less than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlInt16" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600094F RID: 2383 RVA: 0x00005B34 File Offset: 0x00003D34
		[Token(Token = "0x600094F")]
		[Address(RVA = "0x247450", Offset = "0x246850", VA = "0x10247450")]
		public static SqlBoolean LessThan(SqlInt16 x, SqlInt16 y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares two instances of <see cref="T:System.Data.SqlTypes.SqlInt16" /> to determine whether the first is greater than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is greater than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlInt16" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x06000950 RID: 2384 RVA: 0x00005B4C File Offset: 0x00003D4C
		[Token(Token = "0x6000950")]
		[Address(RVA = "0x247400", Offset = "0x246800", VA = "0x10247400")]
		public static SqlBoolean GreaterThan(SqlInt16 x, SqlInt16 y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure to <see cref="T:System.Data.SqlTypes.SqlDouble" />.</summary>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure whose <see langword="Value" /> equals the value of this <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</returns>
		// Token: 0x06000951 RID: 2385 RVA: 0x00005B64 File Offset: 0x00003D64
		[Token(Token = "0x6000951")]
		[Address(RVA = "0x247650", Offset = "0x246A50", VA = "0x10247650")]
		public SqlDouble ToSqlDouble()
		{
			return default(SqlDouble);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure to <see cref="T:System.Data.SqlTypes.SqlInt64" />.</summary>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure whose <see langword="Value" /> equals the value of this <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</returns>
		// Token: 0x06000952 RID: 2386 RVA: 0x00005B7C File Offset: 0x00003D7C
		[Token(Token = "0x6000952")]
		[Address(RVA = "0x247770", Offset = "0x246B70", VA = "0x10247770")]
		public SqlInt64 ToSqlInt64()
		{
			return default(SqlInt64);
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlInt16" /> instance to the supplied <see cref="T:System.Object" /> and returns an indication of their relative values.</summary>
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
		///  object is a null reference (<see langword="Nothing" /> in Visual Basic)</returns>
		// Token: 0x06000953 RID: 2387 RVA: 0x00005B94 File Offset: 0x00003D94
		[Token(Token = "0x6000953")]
		[Address(RVA = "0x247100", Offset = "0x246500", VA = "0x10247100", Slot = "5")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlInt16" /> instance to the supplied <see cref="T:System.Data.SqlTypes.SqlInt16" /> and returns an indication of their relative values.</summary>
		/// <param name="value">The <see cref="T:System.Data.SqlTypes.SqlInt16" /> to be compared.</param>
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
		// Token: 0x06000954 RID: 2388 RVA: 0x00005BAC File Offset: 0x00003DAC
		[Token(Token = "0x6000954")]
		[Address(RVA = "0x246FE0", Offset = "0x2463E0", VA = "0x10246FE0")]
		public int CompareTo(SqlInt16 value)
		{
			return 0;
		}

		/// <summary>Compares the specified object to the <see cref="P:System.Data.SqlTypes.SqlInt16.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlInt16" /> object.</summary>
		/// <param name="value">The object to be compared.</param>
		/// <returns>
		///   <see langword="true" /> if object is an instance of <see cref="T:System.Data.SqlTypes.SqlInt16" /> and the two are equal; otherwise <see langword="false" />.</returns>
		// Token: 0x06000955 RID: 2389 RVA: 0x00005BC4 File Offset: 0x00003DC4
		[Token(Token = "0x6000955")]
		[Address(RVA = "0x2471F0", Offset = "0x2465F0", VA = "0x102471F0", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000956 RID: 2390 RVA: 0x00005BDC File Offset: 0x00003DDC
		[Token(Token = "0x6000956")]
		[Address(RVA = "0x247330", Offset = "0x246730", VA = "0x10247330", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>An XML schema consumed by .NET Framework.</returns>
		// Token: 0x06000957 RID: 2391 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000957")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="reader">
		///   <see langword="XmlReader" />
		/// </param>
		// Token: 0x06000958 RID: 2392 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000958")]
		[Address(RVA = "0x2474A0", Offset = "0x2468A0", VA = "0x102474A0", Slot = "7")]
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="writer">
		///   <see langword="XmlWriter" />
		/// </param>
		// Token: 0x06000959 RID: 2393 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000959")]
		[Address(RVA = "0x2475A0", Offset = "0x2469A0", VA = "0x102475A0", Slot = "8")]
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="schemaSet">An <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</param>
		/// <returns>A <see cref="T:System.String" /> value that indicates the XSD of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</returns>
		// Token: 0x0600095A RID: 2394 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600095A")]
		[Address(RVA = "0x2473B0", Offset = "0x2467B0", VA = "0x102473B0")]
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return null;
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600095B")]
		[Address(RVA = "0x2478B0", Offset = "0x246CB0", VA = "0x102478B0")]
		static SqlInt16()
		{
		}

		// Token: 0x040003A8 RID: 936
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003A8")]
		private bool m_fNotNull;

		// Token: 0x040003A9 RID: 937
		[FieldOffset(Offset = "0x2")]
		[Token(Token = "0x40003A9")]
		private short m_value;

		// Token: 0x040003AA RID: 938
		[Token(Token = "0x40003AA")]
		private static readonly int s_MASKI2;

		/// <summary>Represents a <see cref="T:System.DBNull" /> that can be assigned to this instance of the <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</summary>
		// Token: 0x040003AB RID: 939
		[Token(Token = "0x40003AB")]
		public static readonly SqlInt16 Null;

		/// <summary>Represents a zero value that can be assigned to the <see cref="P:System.Data.SqlTypes.SqlInt16.Value" /> property of an instance of the <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</summary>
		// Token: 0x040003AC RID: 940
		[Token(Token = "0x40003AC")]
		public static readonly SqlInt16 Zero;

		/// <summary>A constant representing the smallest possible value of a <see cref="T:System.Data.SqlTypes.SqlInt16" />.</summary>
		// Token: 0x040003AD RID: 941
		[Token(Token = "0x40003AD")]
		public static readonly SqlInt16 MinValue;

		/// <summary>A constant representing the largest possible value of a <see cref="T:System.Data.SqlTypes.SqlInt16" />.</summary>
		// Token: 0x040003AE RID: 942
		[Token(Token = "0x40003AE")]
		public static readonly SqlInt16 MaxValue;
	}
}
