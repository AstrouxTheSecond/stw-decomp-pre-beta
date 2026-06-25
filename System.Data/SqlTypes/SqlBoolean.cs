using System;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Data.SqlTypes
{
	/// <summary>Represents an integer value that is either 1 or 0 to be stored in or retrieved from a database.</summary>
	// Token: 0x0200009D RID: 157
	[Token(Token = "0x200009D")]
	[Attribute(Name = "XmlSchemaProviderAttribute", RVA = "0x42D60", Offset = "0x42160")]
	[Serializable]
	public struct SqlBoolean : INullable, IComparable, IXmlSerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure using the supplied Boolean value.</summary>
		/// <param name="value">The value for the new <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure; either <see langword="true" /> or <see langword="false" />.</param>
		// Token: 0x06000852 RID: 2130 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000852")]
		[Address(RVA = "0x4D9E20", Offset = "0x4D9220", VA = "0x104D9E20")]
		public SqlBoolean(bool value)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure using the specified integer value.</summary>
		/// <param name="value">The integer whose value is to be used for the new <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure.</param>
		// Token: 0x06000853 RID: 2131 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000853")]
		[Address(RVA = "0x4D9E00", Offset = "0x4D9200", VA = "0x104D9E00")]
		public SqlBoolean(int value)
		{
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000854")]
		[Address(RVA = "0x4D9E30", Offset = "0x4D9230", VA = "0x104D9E30")]
		private SqlBoolean(int value, bool fNull)
		{
		}

		/// <summary>Indicates whether this <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure is null.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure is null; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000855 RID: 2133 RVA: 0x00004CDC File Offset: 0x00002EDC
		[Token(Token = "0x1700013A")]
		public bool IsNull
		{
			[Token(Token = "0x6000855")]
			[Address(RVA = "0x2458F0", Offset = "0x244CF0", VA = "0x102458F0", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure's value. This property is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Data.SqlTypes.SqlNullValueException">The property is set to null.</exception>
		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000856 RID: 2134 RVA: 0x00004CF4 File Offset: 0x00002EF4
		[Token(Token = "0x1700013B")]
		public bool Value
		{
			[Token(Token = "0x6000856")]
			[Address(RVA = "0x4D9ED0", Offset = "0x4D92D0", VA = "0x104D9ED0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value that indicates whether the current <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" />.</summary>
		/// <returns>
		///   <see langword="true" /> if <see langword="Value" /> is <see langword="true" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000857 RID: 2135 RVA: 0x00004D0C File Offset: 0x00002F0C
		[Token(Token = "0x1700013C")]
		public bool IsTrue
		{
			[Token(Token = "0x6000857")]
			[Address(RVA = "0x4D9EC0", Offset = "0x4D92C0", VA = "0x104D9EC0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Indicates whether the current <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> is <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />.</summary>
		/// <returns>
		///   <see langword="true" /> if <see langword="Value" /> is <see langword="False" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000858 RID: 2136 RVA: 0x00004D24 File Offset: 0x00002F24
		[Token(Token = "0x1700013D")]
		public bool IsFalse
		{
			[Token(Token = "0x6000858")]
			[Address(RVA = "0x4D9EB0", Offset = "0x4D92B0", VA = "0x104D9EB0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Converts the supplied byte value to a <see cref="T:System.Data.SqlTypes.SqlBoolean" />.</summary>
		/// <param name="x">A byte value to be converted to <see cref="T:System.Data.SqlTypes.SqlBoolean" />.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> value that contains 0 or 1.</returns>
		// Token: 0x06000859 RID: 2137 RVA: 0x00004D3C File Offset: 0x00002F3C
		[Token(Token = "0x6000859")]
		[Address(RVA = "0x4DA130", Offset = "0x4D9530", VA = "0x104DA130")]
		public static implicit operator SqlBoolean(bool x)
		{
			return default(SqlBoolean);
		}

		/// <summary>The true operator can be used to test the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> to determine whether it is true.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure to be tested.</param>
		/// <returns>
		///   <see langword="true" /> if the supplied parameter is <see cref="T:System.Data.SqlTypes.SqlBoolean" /> is <see langword="true" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600085A RID: 2138 RVA: 0x00004D54 File Offset: 0x00002F54
		[Token(Token = "0x600085A")]
		[Address(RVA = "0x4DA140", Offset = "0x4D9540", VA = "0x104DA140")]
		public static bool operator true(SqlBoolean x)
		{
			return default(bool);
		}

		/// <summary>Computes the bitwise AND operation of two specified <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structures.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure.</param>
		/// <returns>The result of the logical AND operation.</returns>
		// Token: 0x0600085B RID: 2139 RVA: 0x00004D6C File Offset: 0x00002F6C
		[Token(Token = "0x600085B")]
		[Address(RVA = "0x4D9F30", Offset = "0x4D9330", VA = "0x104D9F30")]
		public static SqlBoolean operator &(SqlBoolean x, SqlBoolean y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Computes the bitwise OR of its operands.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure.</param>
		/// <returns>The results of the logical OR operation.</returns>
		// Token: 0x0600085C RID: 2140 RVA: 0x00004D84 File Offset: 0x00002F84
		[Token(Token = "0x600085C")]
		[Address(RVA = "0x4DA000", Offset = "0x4D9400", VA = "0x104DA000")]
		public static SqlBoolean operator |(SqlBoolean x, SqlBoolean y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Gets the value of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure as a byte.</summary>
		/// <returns>A byte representing the value of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure.</returns>
		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x00004D9C File Offset: 0x00002F9C
		[Token(Token = "0x1700013E")]
		public byte ByteValue
		{
			[Token(Token = "0x600085D")]
			[Address(RVA = "0x4D9E50", Offset = "0x4D9250", VA = "0x104D9E50")]
			get
			{
				return 0;
			}
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure to a string.</summary>
		/// <returns>A string that contains the value of the <see cref="T:System.Data.SqlTypes.SqlBoolean" />. If the value is null, the string will contain "null".</returns>
		// Token: 0x0600085E RID: 2142 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600085E")]
		[Address(RVA = "0x4D9D50", Offset = "0x4D9150", VA = "0x104D9D50", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Compares two instances of <see cref="T:System.Data.SqlTypes.SqlBoolean" /> for equality.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlBoolean" />.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlBoolean" />.</param>
		/// <returns>
		///   <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the two instances are equal or <see cref="F:System.Data.SqlTypes.SqlBoolean.False" /> if the two instances are not equal. If either instance of <see cref="T:System.Data.SqlTypes.SqlBoolean" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600085F RID: 2143 RVA: 0x00004DB4 File Offset: 0x00002FB4
		[Token(Token = "0x600085F")]
		[Address(RVA = "0x4DA0C0", Offset = "0x4D94C0", VA = "0x104DA0C0")]
		public static SqlBoolean operator ==(SqlBoolean x, SqlBoolean y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Computes the bitwise AND operation of two specified <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structures.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure.</param>
		/// <returns>The result of the logical AND operation.</returns>
		// Token: 0x06000860 RID: 2144 RVA: 0x00004DCC File Offset: 0x00002FCC
		[Token(Token = "0x6000860")]
		[Address(RVA = "0x4D96C0", Offset = "0x4D8AC0", VA = "0x104D96C0")]
		public static SqlBoolean And(SqlBoolean x, SqlBoolean y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Performs a bitwise OR operation on the two specified <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structures.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure whose Value is the result of the bitwise OR operation.</returns>
		// Token: 0x06000861 RID: 2145 RVA: 0x00004DE4 File Offset: 0x00002FE4
		[Token(Token = "0x6000861")]
		[Address(RVA = "0x4D9AC0", Offset = "0x4D8EC0", VA = "0x104D9AC0")]
		public static SqlBoolean Or(SqlBoolean x, SqlBoolean y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure to a specified object and returns an indication of their relative values.</summary>
		/// <param name="value">An object to compare, or a null reference (<see langword="Nothing" /> in Visual Basic).</param>
		/// <returns>A signed number that indicates the relative values of the instance and value.  
		///   Value  
		///
		///   Description  
		///
		///   A negative integer  
		///
		///   This instance is less than <paramref name="value" />.  
		///
		///   Zero  
		///
		///   This instance is equal to <paramref name="value" />.  
		///
		///   A positive integer  
		///
		///   This instance is greater than <paramref name="value" />.  
		///
		///  -or-  
		///
		///  <paramref name="value" /> is a null reference (<see langword="Nothing" /> in Visual Basic).</returns>
		// Token: 0x06000862 RID: 2146 RVA: 0x00004DFC File Offset: 0x00002FFC
		[Token(Token = "0x6000862")]
		[Address(RVA = "0x4D97B0", Offset = "0x4D8BB0", VA = "0x104D97B0", Slot = "5")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlBoolean" /> object to the supplied <see cref="T:System.Data.SqlTypes.SqlBoolean" /> object and returns an indication of their relative values.</summary>
		/// <param name="value">A <see cref="T:System.Data.SqlTypes.SqlBoolean" /><see cref="T:System.Data.SqlTypes.SqlBoolean" /> object to compare, or a null reference (<see langword="Nothing" /> in Visual Basic).</param>
		/// <returns>A signed number that indicates the relative values of the instance and value.  
		///   Value  
		///
		///   Description  
		///
		///   A negative integer  
		///
		///   This instance is less than <paramref name="value" />.  
		///
		///   Zero  
		///
		///   This instance is equal to <paramref name="value" />.  
		///
		///   A positive integer  
		///
		///   This instance is greater than <paramref name="value" />.  
		///
		///  -or-  
		///
		///  <paramref name="value" /> is a null reference (<see langword="Nothing" /> in Visual Basic).</returns>
		// Token: 0x06000863 RID: 2147 RVA: 0x00004E14 File Offset: 0x00003014
		[Token(Token = "0x6000863")]
		[Address(RVA = "0x4D98A0", Offset = "0x4D8CA0", VA = "0x104D98A0")]
		public int CompareTo(SqlBoolean value)
		{
			return 0;
		}

		/// <summary>Compares the supplied object parameter to the <see cref="T:System.Data.SqlTypes.SqlBoolean" />.</summary>
		/// <param name="value">The object to be compared.</param>
		/// <returns>
		///   <see langword="true" /> if object is an instance of <see cref="T:System.Data.SqlTypes.SqlBoolean" /> and the two are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000864 RID: 2148 RVA: 0x00004E2C File Offset: 0x0000302C
		[Token(Token = "0x6000864")]
		[Address(RVA = "0x4D9910", Offset = "0x4D8D10", VA = "0x104D9910", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000865 RID: 2149 RVA: 0x00004E44 File Offset: 0x00003044
		[Token(Token = "0x6000865")]
		[Address(RVA = "0x4D9A40", Offset = "0x4D8E40", VA = "0x104D9A40", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>An <see langword="XmlSchema" />.</returns>
		// Token: 0x06000866 RID: 2150 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000866")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="reader">
		///   <see langword="XmlReader" />
		/// </param>
		// Token: 0x06000867 RID: 2151 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000867")]
		[Address(RVA = "0x4D9BC0", Offset = "0x4D8FC0", VA = "0x104D9BC0", Slot = "7")]
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="writer">
		///   <see langword="XmlWriter" />
		/// </param>
		// Token: 0x06000868 RID: 2152 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000868")]
		[Address(RVA = "0x4D9CC0", Offset = "0x4D90C0", VA = "0x104D9CC0", Slot = "8")]
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="schemaSet">A <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</param>
		/// <returns>A <see langword="string" /> value that indicates the XSD of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</returns>
		// Token: 0x06000869 RID: 2153 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000869")]
		[Address(RVA = "0x4D9A70", Offset = "0x4D8E70", VA = "0x104D9A70")]
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return null;
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600086A")]
		[Address(RVA = "0x4D9DA0", Offset = "0x4D91A0", VA = "0x104D9DA0")]
		static SqlBoolean()
		{
		}

		// Token: 0x0400032A RID: 810
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400032A")]
		private byte m_value;

		/// <summary>Represents a true value that can be assigned to the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> property of an instance of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure.</summary>
		// Token: 0x0400032B RID: 811
		[Token(Token = "0x400032B")]
		public static readonly SqlBoolean True;

		/// <summary>Represents a false value that can be assigned to the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> property of an instance of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure.</summary>
		// Token: 0x0400032C RID: 812
		[Token(Token = "0x400032C")]
		public static readonly SqlBoolean False;

		/// <summary>Represents <see cref="T:System.DBNull" /> that can be assigned to this instance of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure.</summary>
		// Token: 0x0400032D RID: 813
		[Token(Token = "0x400032D")]
		public static readonly SqlBoolean Null;

		/// <summary>Represents a zero value that can be assigned to the <see cref="P:System.Data.SqlTypes.SqlBoolean.ByteValue" /> property of an instance of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure.</summary>
		// Token: 0x0400032E RID: 814
		[Token(Token = "0x400032E")]
		public static readonly SqlBoolean Zero;

		/// <summary>Represents a one value that can be assigned to the <see cref="P:System.Data.SqlTypes.SqlBoolean.ByteValue" /> property of an instance of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> structure.</summary>
		// Token: 0x0400032F RID: 815
		[Token(Token = "0x400032F")]
		public static readonly SqlBoolean One;
	}
}
