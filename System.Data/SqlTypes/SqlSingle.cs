using System;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Data.SqlTypes
{
	/// <summary>Represents a floating point number within the range of -3.40E +38 through 3.40E +38 to be stored in or retrieved from a database.</summary>
	// Token: 0x020000AA RID: 170
	[Token(Token = "0x20000AA")]
	[Attribute(Name = "XmlSchemaProviderAttribute", RVA = "0x42D60", Offset = "0x42160")]
	[Serializable]
	public struct SqlSingle : INullable, IComparable, IXmlSerializable
	{
		// Token: 0x060009C5 RID: 2501 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60009C5")]
		[Address(RVA = "0x248AC0", Offset = "0x247EC0", VA = "0x10248AC0")]
		private SqlSingle(bool fNull)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</summary>
		/// <param name="value">A floating point number which will be used as the <see cref="P:System.Data.SqlTypes.SqlSingle.Value" /> of the new <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</param>
		// Token: 0x060009C6 RID: 2502 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60009C6")]
		[Address(RVA = "0x24D110", Offset = "0x24C510", VA = "0x1024D110")]
		public SqlSingle(float value)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure using the supplied double parameter.</summary>
		/// <param name="value">A double value which will be used as the <see cref="P:System.Data.SqlTypes.SqlSingle.Value" /> of the new <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</param>
		// Token: 0x060009C7 RID: 2503 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60009C7")]
		[Address(RVA = "0x24D190", Offset = "0x24C590", VA = "0x1024D190")]
		public SqlSingle(double value)
		{
		}

		/// <summary>Indicates whether this <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure is null.</summary>
		/// <returns>
		///   <see langword="true" /> if null. Otherwise, <see langword="false" />.</returns>
		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060009C8 RID: 2504 RVA: 0x00006344 File Offset: 0x00004544
		[Token(Token = "0x17000160")]
		public bool IsNull
		{
			[Token(Token = "0x60009C8")]
			[Address(RVA = "0x2458F0", Offset = "0x244CF0", VA = "0x102458F0", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the value of this <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure. This property is read-only.</summary>
		/// <returns>A floating point value in the range -3.40E+38 through 3.40E+38.</returns>
		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x0000635C File Offset: 0x0000455C
		[Token(Token = "0x17000161")]
		public float Value
		{
			[Token(Token = "0x60009C9")]
			[Address(RVA = "0x24D1C0", Offset = "0x24C5C0", VA = "0x1024D1C0")]
			get
			{
				return 0f;
			}
		}

		/// <summary>Converts the specified floating point value to <see cref="T:System.Data.SqlTypes.SqlSingle" />.</summary>
		/// <param name="x">The float value to be converted to <see cref="T:System.Data.SqlTypes.SqlSingle" />.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure that contains the value of the specified float.</returns>
		// Token: 0x060009CA RID: 2506 RVA: 0x00006374 File Offset: 0x00004574
		[Token(Token = "0x60009CA")]
		[Address(RVA = "0x24D860", Offset = "0x24CC60", VA = "0x1024D860")]
		public static implicit operator SqlSingle(float x)
		{
			return default(SqlSingle);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure to <see cref="T:System.String" />.</summary>
		/// <returns>A <see langword="String" /> object representing the value of this <see cref="T:System.Data.SqlTypes.SqlSingle" />.</returns>
		// Token: 0x060009CB RID: 2507 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009CB")]
		[Address(RVA = "0x24D000", Offset = "0x24C400", VA = "0x1024D000", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Negates the <see cref="P:System.Data.SqlTypes.SqlSingle.Value" /> of the specified <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure that contains the negated value.</returns>
		// Token: 0x060009CC RID: 2508 RVA: 0x0000638C File Offset: 0x0000458C
		[Token(Token = "0x60009CC")]
		[Address(RVA = "0x24DD40", Offset = "0x24D140", VA = "0x1024DD40")]
		public static SqlSingle operator -(SqlSingle x)
		{
			return default(SqlSingle);
		}

		/// <summary>Computes the sum of the two specified <see cref="T:System.Data.SqlTypes.SqlSingle" /> structures.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure that contains the sum of the two specified <see cref="T:System.Data.SqlTypes.SqlSingle" /> structures.</returns>
		// Token: 0x060009CD RID: 2509 RVA: 0x000063A4 File Offset: 0x000045A4
		[Token(Token = "0x60009CD")]
		[Address(RVA = "0x24D220", Offset = "0x24C620", VA = "0x1024D220")]
		public static SqlSingle operator +(SqlSingle x, SqlSingle y)
		{
			return default(SqlSingle);
		}

		/// <summary>Subtracts the second <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure from the first.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure that contains the results of the subtraction.</returns>
		// Token: 0x060009CE RID: 2510 RVA: 0x000063BC File Offset: 0x000045BC
		[Token(Token = "0x60009CE")]
		[Address(RVA = "0x24DC40", Offset = "0x24D040", VA = "0x1024DC40")]
		public static SqlSingle operator -(SqlSingle x, SqlSingle y)
		{
			return default(SqlSingle);
		}

		/// <summary>Computes the product of the two specified <see cref="T:System.Data.SqlTypes.SqlSingle" /> structures.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure that contains the product of the multiplication.</returns>
		// Token: 0x060009CF RID: 2511 RVA: 0x000063D4 File Offset: 0x000045D4
		[Token(Token = "0x60009CF")]
		[Address(RVA = "0x24DB40", Offset = "0x24CF40", VA = "0x1024DB40")]
		public static SqlSingle operator *(SqlSingle x, SqlSingle y)
		{
			return default(SqlSingle);
		}

		/// <summary>Divides the first <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure by the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure that contains the results of the division.</returns>
		// Token: 0x060009D0 RID: 2512 RVA: 0x000063EC File Offset: 0x000045EC
		[Token(Token = "0x60009D0")]
		[Address(RVA = "0x24D320", Offset = "0x24C720", VA = "0x1024D320")]
		public static SqlSingle operator /(SqlSingle x, SqlSingle y)
		{
			return default(SqlSingle);
		}

		/// <summary>This implicit operator converts the <see cref="T:System.Data.SqlTypes.SqlByte" /> parameter to <see cref="T:System.Data.SqlTypes.SqlSingle" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlByte" /> to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure whose <see cref="P:System.Data.SqlTypes.SqlSingle.Value" /> property equals the <see cref="P:System.Data.SqlTypes.SqlByte.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlByte" /> parameter.</returns>
		// Token: 0x060009D1 RID: 2513 RVA: 0x00006404 File Offset: 0x00004604
		[Token(Token = "0x60009D1")]
		[Address(RVA = "0x24D650", Offset = "0x24CA50", VA = "0x1024D650")]
		public static implicit operator SqlSingle(SqlByte x)
		{
			return default(SqlSingle);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlInt16" /> parameter to <see cref="T:System.Data.SqlTypes.SqlSingle" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure whose <see cref="P:System.Data.SqlTypes.SqlSingle.Value" /> is equal to the <see cref="P:System.Data.SqlTypes.SqlInt16.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlInt16" /> parameter.</returns>
		// Token: 0x060009D2 RID: 2514 RVA: 0x0000641C File Offset: 0x0000461C
		[Token(Token = "0x60009D2")]
		[Address(RVA = "0x24D950", Offset = "0x24CD50", VA = "0x1024D950")]
		public static implicit operator SqlSingle(SqlInt16 x)
		{
			return default(SqlSingle);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure to <see cref="T:System.Data.SqlTypes.SqlSingle" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure whose <see cref="P:System.Data.SqlTypes.SqlSingle.Value" /> is equal to the <see cref="P:System.Data.SqlTypes.SqlInt32.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlInt32" /> parameter.</returns>
		// Token: 0x060009D3 RID: 2515 RVA: 0x00006434 File Offset: 0x00004634
		[Token(Token = "0x60009D3")]
		[Address(RVA = "0x24D700", Offset = "0x24CB00", VA = "0x1024D700")]
		public static implicit operator SqlSingle(SqlInt32 x)
		{
			return default(SqlSingle);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlInt64" /> parameter to <see cref="T:System.Data.SqlTypes.SqlSingle" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure whose <see cref="P:System.Data.SqlTypes.SqlSingle.Value" /> is equal to the <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlInt64" /> parameter.</returns>
		// Token: 0x060009D4 RID: 2516 RVA: 0x0000644C File Offset: 0x0000464C
		[Token(Token = "0x60009D4")]
		[Address(RVA = "0x24D7B0", Offset = "0x24CBB0", VA = "0x1024D7B0")]
		public static implicit operator SqlSingle(SqlInt64 x)
		{
			return default(SqlSingle);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure to <see cref="T:System.Data.SqlTypes.SqlSingle" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure whose <see cref="P:System.Data.SqlTypes.SqlSingle.Value" /> is equal to the <see cref="P:System.Data.SqlTypes.SqlMoney.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlMoney" /> parameter.</returns>
		// Token: 0x060009D5 RID: 2517 RVA: 0x00006464 File Offset: 0x00004664
		[Token(Token = "0x60009D5")]
		[Address(RVA = "0x24DA00", Offset = "0x24CE00", VA = "0x1024DA00")]
		public static implicit operator SqlSingle(SqlMoney x)
		{
			return default(SqlSingle);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameter to <see cref="T:System.Data.SqlTypes.SqlSingle" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure whose <see cref="P:System.Data.SqlTypes.SqlSingle.Value" /> is equal to the <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameter.</returns>
		// Token: 0x060009D6 RID: 2518 RVA: 0x0000647C File Offset: 0x0000467C
		[Token(Token = "0x60009D6")]
		[Address(RVA = "0x24D8A0", Offset = "0x24CCA0", VA = "0x1024D8A0")]
		public static implicit operator SqlSingle(SqlDecimal x)
		{
			return default(SqlSingle);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlDouble" /> parameter to <see cref="T:System.Data.SqlTypes.SqlSingle" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlDouble" /> parameter to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure whose <see cref="P:System.Data.SqlTypes.SqlSingle.Value" /> is equal to the <see cref="P:System.Data.SqlTypes.SqlDouble.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlDouble" /> parameter.</returns>
		// Token: 0x060009D7 RID: 2519 RVA: 0x00006494 File Offset: 0x00004694
		[Token(Token = "0x60009D7")]
		[Address(RVA = "0x24D500", Offset = "0x24C900", VA = "0x1024D500")]
		public static explicit operator SqlSingle(SqlDouble x)
		{
			return default(SqlSingle);
		}

		/// <summary>Performs a logical comparison of the two SqlSingle parameters to determine whether they are equal.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the two instances are equal or <see cref="F:System.Data.SqlTypes.SqlBoolean.False" /> if the two instances are not equal. If either instance of <see cref="T:System.Data.SqlTypes.SqlSingle" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x060009D8 RID: 2520 RVA: 0x000064AC File Offset: 0x000046AC
		[Token(Token = "0x60009D8")]
		[Address(RVA = "0x24D460", Offset = "0x24C860", VA = "0x1024D460")]
		public static SqlBoolean operator ==(SqlSingle x, SqlSingle y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlSingle" /> parameters to determine whether the first is less than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlSingle" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x060009D9 RID: 2521 RVA: 0x000064C4 File Offset: 0x000046C4
		[Token(Token = "0x60009D9")]
		[Address(RVA = "0x24DAA0", Offset = "0x24CEA0", VA = "0x1024DAA0")]
		public static SqlBoolean operator <(SqlSingle x, SqlSingle y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlSingle" /> operands to determine whether the first is greater than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is greater than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlSingle" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x060009DA RID: 2522 RVA: 0x000064DC File Offset: 0x000046DC
		[Token(Token = "0x60009DA")]
		[Address(RVA = "0x24D5B0", Offset = "0x24C9B0", VA = "0x1024D5B0")]
		public static SqlBoolean operator >(SqlSingle x, SqlSingle y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlSingle" /> parameters to determine whether the first is less than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlSingle" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x060009DB RID: 2523 RVA: 0x000064F4 File Offset: 0x000046F4
		[Token(Token = "0x60009DB")]
		[Address(RVA = "0x24CCE0", Offset = "0x24C0E0", VA = "0x1024CCE0")]
		public static SqlBoolean LessThan(SqlSingle x, SqlSingle y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlSingle" /> operands to determine whether the first is greater than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is greater than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlSingle" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x060009DC RID: 2524 RVA: 0x0000650C File Offset: 0x0000470C
		[Token(Token = "0x60009DC")]
		[Address(RVA = "0x24CC80", Offset = "0x24C080", VA = "0x1024CC80")]
		public static SqlBoolean GreaterThan(SqlSingle x, SqlSingle y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure to <see cref="T:System.Data.SqlTypes.SqlDouble" />.</summary>
		/// <returns>A new <see langword="SqlDouble" /> equal to the value of this <see cref="T:System.Data.SqlTypes.SqlSingle" />.</returns>
		// Token: 0x060009DD RID: 2525 RVA: 0x00006524 File Offset: 0x00004724
		[Token(Token = "0x60009DD")]
		[Address(RVA = "0x24CF00", Offset = "0x24C300", VA = "0x1024CF00")]
		public SqlDouble ToSqlDouble()
		{
			return default(SqlDouble);
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlSingle" /> instance to the supplied <see cref="T:System.Object" /> and returns an indication of their relative values.</summary>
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
		///  The object is a null reference (<see langword="Nothing" /> in Visual Basic)</returns>
		// Token: 0x060009DE RID: 2526 RVA: 0x0000653C File Offset: 0x0000473C
		[Token(Token = "0x60009DE")]
		[Address(RVA = "0x24C960", Offset = "0x24BD60", VA = "0x1024C960", Slot = "5")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlSingle" /> instance to the supplied <see cref="T:System.Data.SqlTypes.SqlSingle" /> and returns an indication of their relative values.</summary>
		/// <param name="value">The <see cref="T:System.Data.SqlTypes.SqlSingle" /> to be compared.</param>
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
		// Token: 0x060009DF RID: 2527 RVA: 0x00006554 File Offset: 0x00004754
		[Token(Token = "0x60009DF")]
		[Address(RVA = "0x24C830", Offset = "0x24BC30", VA = "0x1024C830")]
		public int CompareTo(SqlSingle value)
		{
			return 0;
		}

		/// <summary>Compares the supplied object parameter to the <see cref="P:System.Data.SqlTypes.SqlSingle.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlSingle" /> object.</summary>
		/// <param name="value">The object to be compared.</param>
		/// <returns>
		///   <see langword="true" /> if the object is an instance of <see cref="T:System.Data.SqlTypes.SqlSingle" /> and the two are equal. Otherwise, <see langword="false" />.</returns>
		// Token: 0x060009E0 RID: 2528 RVA: 0x0000656C File Offset: 0x0000476C
		[Token(Token = "0x60009E0")]
		[Address(RVA = "0x24CA50", Offset = "0x24BE50", VA = "0x1024CA50", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Gets the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060009E1 RID: 2529 RVA: 0x00006584 File Offset: 0x00004784
		[Token(Token = "0x60009E1")]
		[Address(RVA = "0x24CBB0", Offset = "0x24BFB0", VA = "0x1024CBB0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>An <see langword="XmlSchema" />.</returns>
		// Token: 0x060009E2 RID: 2530 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009E2")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="reader">
		///   <see langword="XmlReader" />
		/// </param>
		// Token: 0x060009E3 RID: 2531 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60009E3")]
		[Address(RVA = "0x24CD40", Offset = "0x24C140", VA = "0x1024CD40", Slot = "7")]
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="writer">
		///   <see langword="XmlWriter" />
		/// </param>
		// Token: 0x060009E4 RID: 2532 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60009E4")]
		[Address(RVA = "0x24CE40", Offset = "0x24C240", VA = "0x1024CE40", Slot = "8")]
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="schemaSet">A <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</param>
		/// <returns>A <see langword="string" /> value that indicates the XSD of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</returns>
		// Token: 0x060009E5 RID: 2533 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009E5")]
		[Address(RVA = "0x24CC30", Offset = "0x24C030", VA = "0x1024CC30")]
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return null;
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60009E6")]
		[Address(RVA = "0x24D030", Offset = "0x24C430", VA = "0x1024D030")]
		static SqlSingle()
		{
		}

		// Token: 0x040003CA RID: 970
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003CA")]
		private bool _fNotNull;

		// Token: 0x040003CB RID: 971
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40003CB")]
		private float _value;

		/// <summary>Represents a <see cref="T:System.DBNull" /> that can be assigned to this instance of the <see cref="T:System.Data.SqlTypes.SqlSingle" /> structure.</summary>
		// Token: 0x040003CC RID: 972
		[Token(Token = "0x40003CC")]
		public static readonly SqlSingle Null;

		/// <summary>Represents the zero value that can be assigned to the <see cref="P:System.Data.SqlTypes.SqlSingle.Value" /> property of an instance of the <see cref="T:System.Data.SqlTypes.SqlSingle" /> class.</summary>
		// Token: 0x040003CD RID: 973
		[Token(Token = "0x40003CD")]
		public static readonly SqlSingle Zero;

		/// <summary>Represents the minimum value that can be assigned to <see cref="P:System.Data.SqlTypes.SqlSingle.Value" /> property of an instance of the <see cref="T:System.Data.SqlTypes.SqlSingle" /> class.</summary>
		// Token: 0x040003CE RID: 974
		[Token(Token = "0x40003CE")]
		public static readonly SqlSingle MinValue;

		/// <summary>Represents the maximum value that can be assigned to the <see cref="P:System.Data.SqlTypes.SqlSingle.Value" /> property of an instance of the <see cref="T:System.Data.SqlTypes.SqlSingle" /> class.</summary>
		// Token: 0x040003CF RID: 975
		[Token(Token = "0x40003CF")]
		public static readonly SqlSingle MaxValue;
	}
}
