using System;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Data.SqlTypes
{
	/// <summary>Represents an 8-bit unsigned integer, in the range of 0 through 255, to be stored in or retrieved from a database.</summary>
	// Token: 0x0200009E RID: 158
	[Token(Token = "0x200009E")]
	[Attribute(Name = "XmlSchemaProviderAttribute", RVA = "0x42D60", Offset = "0x42160")]
	[Serializable]
	public struct SqlByte : INullable, IComparable, IXmlSerializable
	{
		// Token: 0x0600086B RID: 2155 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600086B")]
		[Address(RVA = "0x4DA940", Offset = "0x4D9D40", VA = "0x104DA940")]
		private SqlByte(bool fNull)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlByte" /> structure using the specified byte value.</summary>
		/// <param name="value">A byte value to be stored in the <see cref="P:System.Data.SqlTypes.SqlByte.Value" /> property of the new <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</param>
		// Token: 0x0600086C RID: 2156 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600086C")]
		[Address(RVA = "0x4DA950", Offset = "0x4D9D50", VA = "0x104DA950")]
		public SqlByte(byte value)
		{
		}

		/// <summary>Gets a Boolean value that indicates whether this <see cref="T:System.Data.SqlTypes.SqlByte" /> structure is null.</summary>
		/// <returns>
		///   <see langword="true" /> if null. Otherwise, <see langword="false" />.</returns>
		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x00004E5C File Offset: 0x0000305C
		[Token(Token = "0x1700013F")]
		public bool IsNull
		{
			[Token(Token = "0x600086D")]
			[Address(RVA = "0x2458F0", Offset = "0x244CF0", VA = "0x102458F0", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the value of the <see cref="T:System.Data.SqlTypes.SqlByte" /> structure. This property is read-only</summary>
		/// <returns>The value of the <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</returns>
		// Token: 0x17000140 RID: 320
		// (get) Token: 0x0600086E RID: 2158 RVA: 0x00004E74 File Offset: 0x00003074
		[Token(Token = "0x17000140")]
		public byte Value
		{
			[Token(Token = "0x600086E")]
			[Address(RVA = "0x4DA970", Offset = "0x4D9D70", VA = "0x104DA970")]
			get
			{
				return 0;
			}
		}

		/// <summary>Converts the supplied byte value to a <see cref="T:System.Data.SqlTypes.SqlByte" />.</summary>
		/// <param name="x">A byte value to be converted to <see cref="T:System.Data.SqlTypes.SqlByte" />.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure whose <see cref="P:System.Data.SqlTypes.SqlByte.Value" /> property is equal to the supplied parameter.</returns>
		// Token: 0x0600086F RID: 2159 RVA: 0x00004E8C File Offset: 0x0000308C
		[Token(Token = "0x600086F")]
		[Address(RVA = "0x4DAD50", Offset = "0x4DA150", VA = "0x104DAD50")]
		public static implicit operator SqlByte(byte x)
		{
			return default(SqlByte);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlByte" /> structure to a <see cref="T:System.String" />.</summary>
		/// <returns>A string that contains the <see cref="P:System.Data.SqlTypes.SqlByte.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlByte" />. If the <see langword="Value" /> is null, the <see langword="String" /> will be a null string.</returns>
		// Token: 0x06000870 RID: 2160 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000870")]
		[Address(RVA = "0x4DA870", Offset = "0x4D9C70", VA = "0x104DA870", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Computes the sum of the two specified <see cref="T:System.Data.SqlTypes.SqlByte" /> structures.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlByte" /> whose <see cref="P:System.Data.SqlTypes.SqlByte.Value" /> property contains the sum of the two operands.</returns>
		// Token: 0x06000871 RID: 2161 RVA: 0x00004EA4 File Offset: 0x000030A4
		[Token(Token = "0x6000871")]
		[Address(RVA = "0x4DA9D0", Offset = "0x4D9DD0", VA = "0x104DA9D0")]
		public static SqlByte operator +(SqlByte x, SqlByte y)
		{
			return default(SqlByte);
		}

		/// <summary>Subtracts the second <see cref="T:System.Data.SqlTypes.SqlByte" /> operand from the first.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</param>
		/// <returns>The results of subtracting the second <see cref="T:System.Data.SqlTypes.SqlByte" /> operand from the first.</returns>
		// Token: 0x06000872 RID: 2162 RVA: 0x00004EBC File Offset: 0x000030BC
		[Token(Token = "0x6000872")]
		[Address(RVA = "0x4DAEC0", Offset = "0x4DA2C0", VA = "0x104DAEC0")]
		public static SqlByte operator -(SqlByte x, SqlByte y)
		{
			return default(SqlByte);
		}

		/// <summary>Computes the product of the two <see cref="T:System.Data.SqlTypes.SqlByte" /> operands.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlByte" /> structure whose <see cref="P:System.Data.SqlTypes.SqlByte.Value" /> property contains the product of the multiplication.</returns>
		// Token: 0x06000873 RID: 2163 RVA: 0x00004ED4 File Offset: 0x000030D4
		[Token(Token = "0x6000873")]
		[Address(RVA = "0x4DADE0", Offset = "0x4DA1E0", VA = "0x104DADE0")]
		public static SqlByte operator *(SqlByte x, SqlByte y)
		{
			return default(SqlByte);
		}

		/// <summary>Divides its first <see cref="T:System.Data.SqlTypes.SqlByte" /> operand by its second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlByte" /> structure whose <see cref="P:System.Data.SqlTypes.SqlByte.Value" /> property contains the results of the division.</returns>
		// Token: 0x06000874 RID: 2164 RVA: 0x00004EEC File Offset: 0x000030EC
		[Token(Token = "0x6000874")]
		[Address(RVA = "0x4DAAB0", Offset = "0x4D9EB0", VA = "0x104DAAB0")]
		public static SqlByte operator /(SqlByte x, SqlByte y)
		{
			return default(SqlByte);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlInt64" /> to <see cref="T:System.Data.SqlTypes.SqlByte" />.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure whose <see cref="P:System.Data.SqlTypes.SqlByte.Value" /> property is equal to the <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> of the <see langword="SqlInt64" /> parameter.</returns>
		// Token: 0x06000875 RID: 2165 RVA: 0x00004F04 File Offset: 0x00003104
		[Token(Token = "0x6000875")]
		[Address(RVA = "0x4DABE0", Offset = "0x4D9FE0", VA = "0x104DABE0")]
		public static explicit operator SqlByte(SqlInt64 x)
		{
			return default(SqlByte);
		}

		/// <summary>Performs a logical comparison of two <see cref="T:System.Data.SqlTypes.SqlByte" /> structures to determine whether they are equal.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the two instances are equal or <see cref="F:System.Data.SqlTypes.SqlBoolean.False" /> if the two instances are not equal. If either instance of <see cref="T:System.Data.SqlTypes.SqlByte" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x06000876 RID: 2166 RVA: 0x00004F1C File Offset: 0x0000311C
		[Token(Token = "0x6000876")]
		[Address(RVA = "0x4DAB70", Offset = "0x4D9F70", VA = "0x104DAB70")]
		public static SqlBoolean operator ==(SqlByte x, SqlByte y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares two instances of <see cref="T:System.Data.SqlTypes.SqlByte" /> to determine whether the first is less than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlByte" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x06000877 RID: 2167 RVA: 0x00004F34 File Offset: 0x00003134
		[Token(Token = "0x6000877")]
		[Address(RVA = "0x4DAD70", Offset = "0x4DA170", VA = "0x104DAD70")]
		public static SqlBoolean operator <(SqlByte x, SqlByte y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares two instances of <see cref="T:System.Data.SqlTypes.SqlByte" /> to determine whether the first is greater than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is greater than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlByte" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x06000878 RID: 2168 RVA: 0x00004F4C File Offset: 0x0000314C
		[Token(Token = "0x6000878")]
		[Address(RVA = "0x4DACE0", Offset = "0x4DA0E0", VA = "0x104DACE0")]
		public static SqlBoolean operator >(SqlByte x, SqlByte y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares two instances of <see cref="T:System.Data.SqlTypes.SqlByte" /> to determine whether the first is less than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlByte" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x06000879 RID: 2169 RVA: 0x00004F64 File Offset: 0x00003164
		[Token(Token = "0x6000879")]
		[Address(RVA = "0x4DA590", Offset = "0x4D9990", VA = "0x104DA590")]
		public static SqlBoolean LessThan(SqlByte x, SqlByte y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares two instances of <see cref="T:System.Data.SqlTypes.SqlByte" /> to determine whether the first is greater than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is greater than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlByte" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600087A RID: 2170 RVA: 0x00004F7C File Offset: 0x0000317C
		[Token(Token = "0x600087A")]
		[Address(RVA = "0x4DA540", Offset = "0x4D9940", VA = "0x104DA540")]
		public static SqlBoolean GreaterThan(SqlByte x, SqlByte y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlByte" /> structure to <see cref="T:System.Data.SqlTypes.SqlDouble" />.</summary>
		/// <returns>A <see langword="SqlDouble" /> structure with the same value as this <see cref="T:System.Data.SqlTypes.SqlByte" />.</returns>
		// Token: 0x0600087B RID: 2171 RVA: 0x00004F94 File Offset: 0x00003194
		[Token(Token = "0x600087B")]
		[Address(RVA = "0x4DA790", Offset = "0x4D9B90", VA = "0x104DA790")]
		public SqlDouble ToSqlDouble()
		{
			return default(SqlDouble);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlByte" /> structure to <see cref="T:System.Data.SqlTypes.SqlInt64" />.</summary>
		/// <returns>A <see langword="SqlInt64" /> structure who <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> equals the <see cref="P:System.Data.SqlTypes.SqlByte.Value" /> of this <see cref="T:System.Data.SqlTypes.SqlByte" />.</returns>
		// Token: 0x0600087C RID: 2172 RVA: 0x00004FAC File Offset: 0x000031AC
		[Token(Token = "0x600087C")]
		[Address(RVA = "0x4DA800", Offset = "0x4D9C00", VA = "0x104DA800")]
		public SqlInt64 ToSqlInt64()
		{
			return default(SqlInt64);
		}

		/// <summary>Compares this instance to the supplied <see cref="T:System.Object" /> and returns an indication of their relative values.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to be compared.</param>
		/// <returns>A signed number that indicates the relative values of the instance and the object.  
		///   Return Value  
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
		// Token: 0x0600087D RID: 2173 RVA: 0x00004FC4 File Offset: 0x000031C4
		[Token(Token = "0x600087D")]
		[Address(RVA = "0x4DA150", Offset = "0x4D9550", VA = "0x104DA150", Slot = "5")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this instance to the supplied <see cref="T:System.Data.SqlTypes.SqlByte" /> object and returns an indication of their relative values.</summary>
		/// <param name="value">The <see cref="T:System.Data.SqlTypes.SqlByte" /> object to be compared.</param>
		/// <returns>A signed number that indicates the relative values of the instance and the object.  
		///   Return Value  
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
		// Token: 0x0600087E RID: 2174 RVA: 0x00004FDC File Offset: 0x000031DC
		[Token(Token = "0x600087E")]
		[Address(RVA = "0x4DA240", Offset = "0x4D9640", VA = "0x104DA240")]
		public int CompareTo(SqlByte value)
		{
			return 0;
		}

		/// <summary>Compares the supplied <see cref="T:System.Object" /> parameter to the <see cref="P:System.Data.SqlTypes.SqlByte.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlByte" /> object.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to be compared.</param>
		/// <returns>
		///   <see langword="true" /> if object is an instance of <see cref="T:System.Data.SqlTypes.SqlByte" /> and the two are equal; otherwise <see langword="false" />.</returns>
		// Token: 0x0600087F RID: 2175 RVA: 0x00004FF4 File Offset: 0x000031F4
		[Token(Token = "0x600087F")]
		[Address(RVA = "0x4DA350", Offset = "0x4D9750", VA = "0x104DA350", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000880 RID: 2176 RVA: 0x0000500C File Offset: 0x0000320C
		[Token(Token = "0x6000880")]
		[Address(RVA = "0x4DA480", Offset = "0x4D9880", VA = "0x104DA480", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>An <see langword="XmlSchema" />.</returns>
		// Token: 0x06000881 RID: 2177 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000881")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="reader">
		///   <see langword="XmlReader" />
		/// </param>
		// Token: 0x06000882 RID: 2178 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000882")]
		[Address(RVA = "0x4DA5E0", Offset = "0x4D99E0", VA = "0x104DA5E0", Slot = "7")]
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="writer">
		///   <see langword="XmlWriter" />
		/// </param>
		// Token: 0x06000883 RID: 2179 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000883")]
		[Address(RVA = "0x4DA6E0", Offset = "0x4D9AE0", VA = "0x104DA6E0", Slot = "8")]
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="schemaSet">A <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</param>
		/// <returns>A <see langword="string" /> value that indicates the XSD of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</returns>
		// Token: 0x06000884 RID: 2180 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000884")]
		[Address(RVA = "0x4DA4F0", Offset = "0x4D98F0", VA = "0x104DA4F0")]
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return null;
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000885")]
		[Address(RVA = "0x4DA8B0", Offset = "0x4D9CB0", VA = "0x104DA8B0")]
		static SqlByte()
		{
		}

		// Token: 0x04000330 RID: 816
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000330")]
		private bool m_fNotNull;

		// Token: 0x04000331 RID: 817
		[FieldOffset(Offset = "0x1")]
		[Token(Token = "0x4000331")]
		private byte m_value;

		// Token: 0x04000332 RID: 818
		[Token(Token = "0x4000332")]
		private static readonly int s_iBitNotByteMax;

		/// <summary>Represents a <see cref="T:System.DBNull" /> that can be assigned to this instance of the <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</summary>
		// Token: 0x04000333 RID: 819
		[Token(Token = "0x4000333")]
		public static readonly SqlByte Null;

		/// <summary>Represents a zero value that can be assigned to the <see cref="P:System.Data.SqlTypes.SqlByte.Value" /> property of an instance of the <see cref="T:System.Data.SqlTypes.SqlByte" /> structure.</summary>
		// Token: 0x04000334 RID: 820
		[Token(Token = "0x4000334")]
		public static readonly SqlByte Zero;

		/// <summary>A constant representing the smallest possible value of a <see cref="T:System.Data.SqlTypes.SqlByte" />.</summary>
		// Token: 0x04000335 RID: 821
		[Token(Token = "0x4000335")]
		public static readonly SqlByte MinValue;

		/// <summary>A constant representing the largest possible value of a <see cref="T:System.Data.SqlTypes.SqlByte" />.</summary>
		// Token: 0x04000336 RID: 822
		[Token(Token = "0x4000336")]
		public static readonly SqlByte MaxValue;
	}
}
