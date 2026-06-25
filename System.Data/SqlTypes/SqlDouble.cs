using System;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Data.SqlTypes
{
	/// <summary>Represents a floating-point number within the range of -1.79E +308 through 1.79E +308 to be stored in or retrieved from a database.</summary>
	// Token: 0x020000A4 RID: 164
	[Token(Token = "0x20000A4")]
	[Attribute(Name = "XmlSchemaProviderAttribute", RVA = "0x42D60", Offset = "0x42160")]
	[Serializable]
	public struct SqlDouble : INullable, IComparable, IXmlSerializable
	{
		// Token: 0x0600090B RID: 2315 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600090B")]
		[Address(RVA = "0x2457E0", Offset = "0x244BE0", VA = "0x102457E0")]
		private SqlDouble(bool fNull)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure using the supplied double parameter to set the new <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure's <see cref="P:System.Data.SqlTypes.SqlDouble.Value" /> property.</summary>
		/// <param name="value">A double whose value will be used for the new <see cref="T:System.Data.SqlTypes.SqlDouble" />.</param>
		// Token: 0x0600090C RID: 2316 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600090C")]
		[Address(RVA = "0x245800", Offset = "0x244C00", VA = "0x10245800")]
		public SqlDouble(double value)
		{
		}

		/// <summary>Returns a Boolean value that indicates whether this <see cref="T:System.Data.SqlTypes.SqlDouble" /> instance is null.</summary>
		/// <returns>
		///   <see langword="true" /> if <see cref="P:System.Data.SqlTypes.SqlDouble.Value" /> is null. Otherwise, <see langword="false" />.</returns>
		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x0000569C File Offset: 0x0000389C
		[Token(Token = "0x17000154")]
		public bool IsNull
		{
			[Token(Token = "0x600090D")]
			[Address(RVA = "0x2458F0", Offset = "0x244CF0", VA = "0x102458F0", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the value of the <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure. This property is read-only.</summary>
		/// <returns>The value of the <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</returns>
		// Token: 0x17000155 RID: 341
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x000056B4 File Offset: 0x000038B4
		[Token(Token = "0x17000155")]
		public double Value
		{
			[Token(Token = "0x600090E")]
			[Address(RVA = "0x245900", Offset = "0x244D00", VA = "0x10245900")]
			get
			{
				return 0.0;
			}
		}

		/// <summary>Converts the supplied double value to a <see cref="T:System.Data.SqlTypes.SqlDouble" />.</summary>
		/// <param name="x">The double value to convert.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlDouble" /> with the same value as the specified double parameter.</returns>
		// Token: 0x0600090F RID: 2319 RVA: 0x000056CC File Offset: 0x000038CC
		[Token(Token = "0x600090F")]
		[Address(RVA = "0x246150", Offset = "0x245550", VA = "0x10246150")]
		public static implicit operator SqlDouble(double x)
		{
			return default(SqlDouble);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure to a string.</summary>
		/// <returns>A string representing the <see cref="P:System.Data.SqlTypes.SqlDouble.Value" /> of this <see cref="T:System.Data.SqlTypes.SqlDouble" />.</returns>
		// Token: 0x06000910 RID: 2320 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000910")]
		[Address(RVA = "0x2456D0", Offset = "0x244AD0", VA = "0x102456D0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Returns the negated value of the specified <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure that contains the negated value.</returns>
		// Token: 0x06000911 RID: 2321 RVA: 0x000056E4 File Offset: 0x000038E4
		[Token(Token = "0x6000911")]
		[Address(RVA = "0x246410", Offset = "0x245810", VA = "0x10246410")]
		public static SqlDouble operator -(SqlDouble x)
		{
			return default(SqlDouble);
		}

		/// <summary>The addition operator computes the sum of the two <see cref="T:System.Data.SqlTypes.SqlDouble" /> operands.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</param>
		/// <returns>The sum of the two <see cref="T:System.Data.SqlTypes.SqlDouble" /> operands.</returns>
		// Token: 0x06000912 RID: 2322 RVA: 0x000056FC File Offset: 0x000038FC
		[Token(Token = "0x6000912")]
		[Address(RVA = "0x245960", Offset = "0x244D60", VA = "0x10245960")]
		public static SqlDouble operator +(SqlDouble x, SqlDouble y)
		{
			return default(SqlDouble);
		}

		/// <summary>The subtraction operator the second <see cref="T:System.Data.SqlTypes.SqlDouble" /> operand from the first.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</param>
		/// <returns>The results of the subtraction operation.</returns>
		// Token: 0x06000913 RID: 2323 RVA: 0x00005714 File Offset: 0x00003914
		[Token(Token = "0x6000913")]
		[Address(RVA = "0x246310", Offset = "0x245710", VA = "0x10246310")]
		public static SqlDouble operator -(SqlDouble x, SqlDouble y)
		{
			return default(SqlDouble);
		}

		/// <summary>The multiplication operator computes the product of the two <see cref="T:System.Data.SqlTypes.SqlDouble" /> operands.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</param>
		/// <returns>The product of the two <see cref="T:System.Data.SqlTypes.SqlDouble" /> operands.</returns>
		// Token: 0x06000914 RID: 2324 RVA: 0x0000572C File Offset: 0x0000392C
		[Token(Token = "0x6000914")]
		[Address(RVA = "0x246210", Offset = "0x245610", VA = "0x10246210")]
		public static SqlDouble operator *(SqlDouble x, SqlDouble y)
		{
			return default(SqlDouble);
		}

		/// <summary>The division operator divides the first <see cref="T:System.Data.SqlTypes.SqlDouble" /> operand by the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure that contains the results of the division operation.</returns>
		// Token: 0x06000915 RID: 2325 RVA: 0x00005744 File Offset: 0x00003944
		[Token(Token = "0x6000915")]
		[Address(RVA = "0x245A60", Offset = "0x244E60", VA = "0x10245A60")]
		public static SqlDouble operator /(SqlDouble x, SqlDouble y)
		{
			return default(SqlDouble);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlByte" /> parameter to <see cref="T:System.Data.SqlTypes.SqlDouble" />.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDouble.Value" /> is equal to the <see cref="P:System.Data.SqlTypes.SqlByte.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlByte" /> parameter. If the <see cref="T:System.Data.SqlTypes.SqlByte" /> is <see cref="F:System.Data.SqlTypes.SqlByte.Null" />, the <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure will be <see cref="F:System.Data.SqlTypes.SqlDouble.Null" />.</returns>
		// Token: 0x06000916 RID: 2326 RVA: 0x0000575C File Offset: 0x0000395C
		[Token(Token = "0x6000916")]
		[Address(RVA = "0x245D70", Offset = "0x245170", VA = "0x10245D70")]
		public static implicit operator SqlDouble(SqlByte x)
		{
			return default(SqlDouble);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlInt16" /> parameter to <see cref="T:System.Data.SqlTypes.SqlDouble" />.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDouble.Value" /> is equal to the <see cref="P:System.Data.SqlTypes.SqlInt16.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlInt16" /> parameter. If the <see cref="T:System.Data.SqlTypes.SqlInt16" /> is <see cref="F:System.Data.SqlTypes.SqlInt16.Null" />, the <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure will be <see cref="F:System.Data.SqlTypes.SqlDouble.Null" />.</returns>
		// Token: 0x06000917 RID: 2327 RVA: 0x00005774 File Offset: 0x00003974
		[Token(Token = "0x6000917")]
		[Address(RVA = "0x245E10", Offset = "0x245210", VA = "0x10245E10")]
		public static implicit operator SqlDouble(SqlInt16 x)
		{
			return default(SqlDouble);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlInt32" /> parameter to <see cref="T:System.Data.SqlTypes.SqlDouble" />.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDouble" /> whose <see cref="P:System.Data.SqlTypes.SqlDouble.Value" /> is equal to the <see cref="P:System.Data.SqlTypes.SqlInt32.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlInt32" /> parameter. If the <see cref="T:System.Data.SqlTypes.SqlInt32" /> is <see cref="F:System.Data.SqlTypes.SqlInt32.Null" />, the <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure will be <see cref="F:System.Data.SqlTypes.SqlDouble.Null" />.</returns>
		// Token: 0x06000918 RID: 2328 RVA: 0x0000578C File Offset: 0x0000398C
		[Token(Token = "0x6000918")]
		[Address(RVA = "0x245CD0", Offset = "0x2450D0", VA = "0x10245CD0")]
		public static implicit operator SqlDouble(SqlInt32 x)
		{
			return default(SqlDouble);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlInt64" /> parameter to <see cref="T:System.Data.SqlTypes.SqlDouble" />.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDouble" /> whose <see cref="P:System.Data.SqlTypes.SqlDouble.Value" /> is equal to the <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlInt64" /> parameter. If the <see cref="T:System.Data.SqlTypes.SqlInt64" /> is <see cref="F:System.Data.SqlTypes.SqlInt64.Null" />, the <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure will be <see cref="F:System.Data.SqlTypes.SqlDouble.Null" />.</returns>
		// Token: 0x06000919 RID: 2329 RVA: 0x000057A4 File Offset: 0x000039A4
		[Token(Token = "0x6000919")]
		[Address(RVA = "0x246000", Offset = "0x245400", VA = "0x10246000")]
		public static implicit operator SqlDouble(SqlInt64 x)
		{
			return default(SqlDouble);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlSingle" /> parameter to <see cref="T:System.Data.SqlTypes.SqlDouble" />.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDouble.Value" /> is equal to the <see cref="P:System.Data.SqlTypes.SqlSingle.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlSingle" /> parameter. If the <see cref="T:System.Data.SqlTypes.SqlSingle" /> is <see cref="F:System.Data.SqlTypes.SqlSingle.Null" />, the <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure will be <see cref="F:System.Data.SqlTypes.SqlDouble.Null" />.</returns>
		// Token: 0x0600091A RID: 2330 RVA: 0x000057BC File Offset: 0x000039BC
		[Token(Token = "0x600091A")]
		[Address(RVA = "0x2460B0", Offset = "0x2454B0", VA = "0x102460B0")]
		public static implicit operator SqlDouble(SqlSingle x)
		{
			return default(SqlDouble);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlMoney" /> parameter to <see cref="T:System.Data.SqlTypes.SqlDouble" />.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDouble" /> whose <see cref="P:System.Data.SqlTypes.SqlDouble.Value" /> is equal to the <see cref="P:System.Data.SqlTypes.SqlMoney.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlMoney" /> parameter. If the <see cref="T:System.Data.SqlTypes.SqlMoney" /> is <see cref="F:System.Data.SqlTypes.SqlMoney.Null" />, the <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure will be <see cref="F:System.Data.SqlTypes.SqlDouble.Null" />.</returns>
		// Token: 0x0600091B RID: 2331 RVA: 0x000057D4 File Offset: 0x000039D4
		[Token(Token = "0x600091B")]
		[Address(RVA = "0x245EC0", Offset = "0x2452C0", VA = "0x10245EC0")]
		public static implicit operator SqlDouble(SqlMoney x)
		{
			return default(SqlDouble);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameter to <see cref="T:System.Data.SqlTypes.SqlDouble" />.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDouble.Value" /> is equal to the <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameter. If the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> is <see cref="F:System.Data.SqlTypes.SqlDecimal.Null" />, the <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure will be <see cref="F:System.Data.SqlTypes.SqlDouble.Null" />.</returns>
		// Token: 0x0600091C RID: 2332 RVA: 0x000057EC File Offset: 0x000039EC
		[Token(Token = "0x600091C")]
		[Address(RVA = "0x245F50", Offset = "0x245350", VA = "0x10245F50")]
		public static implicit operator SqlDouble(SqlDecimal x)
		{
			return default(SqlDouble);
		}

		/// <summary>Performs a logical comparison on two instances of <see cref="T:System.Data.SqlTypes.SqlDouble" /> to determine whether they are equal.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</param>
		/// <returns>
		///   <see langword="true" /> if the two values are equal. Otherwise, <see langword="false" />.</returns>
		// Token: 0x0600091D RID: 2333 RVA: 0x00005804 File Offset: 0x00003A04
		[Token(Token = "0x600091D")]
		[Address(RVA = "0x245BB0", Offset = "0x244FB0", VA = "0x10245BB0")]
		public static SqlBoolean operator ==(SqlDouble x, SqlDouble y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares two instances of <see cref="T:System.Data.SqlTypes.SqlDouble" /> to determine whether the first is less than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlDouble" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600091E RID: 2334 RVA: 0x0000581C File Offset: 0x00003A1C
		[Token(Token = "0x600091E")]
		[Address(RVA = "0x246180", Offset = "0x245580", VA = "0x10246180")]
		public static SqlBoolean operator <(SqlDouble x, SqlDouble y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares two instances of <see cref="T:System.Data.SqlTypes.SqlDouble" /> to determine whether the first is greater than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is greater than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlDouble" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600091F RID: 2335 RVA: 0x00005834 File Offset: 0x00003A34
		[Token(Token = "0x600091F")]
		[Address(RVA = "0x245C40", Offset = "0x245040", VA = "0x10245C40")]
		public static SqlBoolean operator >(SqlDouble x, SqlDouble y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares two instances of <see cref="T:System.Data.SqlTypes.SqlDouble" /> to determine whether the first is less than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlDouble" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x06000920 RID: 2336 RVA: 0x0000584C File Offset: 0x00003A4C
		[Token(Token = "0x6000920")]
		[Address(RVA = "0x2453A0", Offset = "0x2447A0", VA = "0x102453A0")]
		public static SqlBoolean LessThan(SqlDouble x, SqlDouble y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Compares two instances of <see cref="T:System.Data.SqlTypes.SqlDouble" /> to determine whether the first is greater than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is greater than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlDouble" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x06000921 RID: 2337 RVA: 0x00005864 File Offset: 0x00003A64
		[Token(Token = "0x6000921")]
		[Address(RVA = "0x245330", Offset = "0x244730", VA = "0x10245330")]
		public static SqlBoolean GreaterThan(SqlDouble x, SqlDouble y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure to <see cref="T:System.Data.SqlTypes.SqlSingle" />.</summary>
		/// <returns>A new <see langword="SqlSingle" /> structure whose <see cref="P:System.Data.SqlTypes.SqlSingle.Value" /> is equal to the <see cref="P:System.Data.SqlTypes.SqlDouble.Value" /> of this <see cref="T:System.Data.SqlTypes.SqlDouble" />.</returns>
		// Token: 0x06000922 RID: 2338 RVA: 0x0000587C File Offset: 0x00003A7C
		[Token(Token = "0x6000922")]
		[Address(RVA = "0x2455D0", Offset = "0x2449D0", VA = "0x102455D0")]
		public SqlSingle ToSqlSingle()
		{
			return default(SqlSingle);
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlDouble" /> instance to the supplied <see cref="T:System.Object" /> and returns an indication of their relative values.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to compare.</param>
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
		// Token: 0x06000923 RID: 2339 RVA: 0x00005894 File Offset: 0x00003A94
		[Token(Token = "0x6000923")]
		[Address(RVA = "0x244EC0", Offset = "0x2442C0", VA = "0x10244EC0", Slot = "5")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlDouble" /> instance to the supplied <see cref="T:System.Data.SqlTypes.SqlDouble" /> and returns an indication of their relative values.</summary>
		/// <param name="value">The <see cref="T:System.Data.SqlTypes.SqlDouble" /> to be compared.</param>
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
		// Token: 0x06000924 RID: 2340 RVA: 0x000058AC File Offset: 0x00003AAC
		[Token(Token = "0x6000924")]
		[Address(RVA = "0x244FB0", Offset = "0x2443B0", VA = "0x10244FB0")]
		public int CompareTo(SqlDouble value)
		{
			return 0;
		}

		/// <summary>Compares the supplied object parameter to the <see cref="P:System.Data.SqlTypes.SqlDateTime.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlDouble" /> object.</summary>
		/// <param name="value">The object to be compared.</param>
		/// <returns>
		///   <see langword="true" /> if the two values are equal. Otherwise, <see langword="false" />.</returns>
		// Token: 0x06000925 RID: 2341 RVA: 0x000058C4 File Offset: 0x00003AC4
		[Token(Token = "0x6000925")]
		[Address(RVA = "0x245100", Offset = "0x244500", VA = "0x10245100", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this <see cref="T:System.Data.SqlTypes.SqlDouble" /> structre.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000926 RID: 2342 RVA: 0x000058DC File Offset: 0x00003ADC
		[Token(Token = "0x6000926")]
		[Address(RVA = "0x245260", Offset = "0x244660", VA = "0x10245260", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>An XML schema consumed by .NET Framework.</returns>
		// Token: 0x06000927 RID: 2343 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000927")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="reader">A <see cref="T:System.Xml.XmlReader" />.</param>
		// Token: 0x06000928 RID: 2344 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000928")]
		[Address(RVA = "0x245410", Offset = "0x244810", VA = "0x10245410", Slot = "7")]
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="writer">A <see cref="T:System.Xml.XmlWriter" />.</param>
		// Token: 0x06000929 RID: 2345 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000929")]
		[Address(RVA = "0x245510", Offset = "0x244910", VA = "0x10245510", Slot = "8")]
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="schemaSet">An <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</param>
		/// <returns>A <see langword="string" /> value that indicates the XSD of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</returns>
		// Token: 0x0600092A RID: 2346 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600092A")]
		[Address(RVA = "0x2452E0", Offset = "0x2446E0", VA = "0x102452E0")]
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return null;
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600092B")]
		[Address(RVA = "0x245700", Offset = "0x244B00", VA = "0x10245700")]
		static SqlDouble()
		{
		}

		// Token: 0x0400039E RID: 926
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400039E")]
		private bool m_fNotNull;

		// Token: 0x0400039F RID: 927
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400039F")]
		private double m_value;

		/// <summary>Represents a <see cref="T:System.DBNull" /> that can be assigned to this instance of the <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</summary>
		// Token: 0x040003A0 RID: 928
		[Token(Token = "0x40003A0")]
		public static readonly SqlDouble Null;

		/// <summary>Represents a zero value that can be assigned to the <see cref="P:System.Data.SqlTypes.SqlDouble.Value" /> property of an instance of the <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</summary>
		// Token: 0x040003A1 RID: 929
		[Token(Token = "0x40003A1")]
		public static readonly SqlDouble Zero;

		/// <summary>A constant representing the minimum possible value of <see cref="T:System.Data.SqlTypes.SqlDouble" />.</summary>
		// Token: 0x040003A2 RID: 930
		[Token(Token = "0x40003A2")]
		public static readonly SqlDouble MinValue;

		/// <summary>A constant representing the maximum value for a <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure.</summary>
		// Token: 0x040003A3 RID: 931
		[Token(Token = "0x40003A3")]
		public static readonly SqlDouble MaxValue;
	}
}
