using System;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Data.SqlTypes
{
	/// <summary>Represents a currency value ranging from -2 63 (or -922,337,203,685,477.5808) to 2 63 -1 (or +922,337,203,685,477.5807) with an accuracy to a ten-thousandth of currency unit to be stored in or retrieved from a database.</summary>
	// Token: 0x020000A9 RID: 169
	[Token(Token = "0x20000A9")]
	[Attribute(Name = "XmlSchemaProviderAttribute", RVA = "0x42D60", Offset = "0x42160")]
	[Serializable]
	public struct SqlMoney : INullable, IComparable, IXmlSerializable
	{
		// Token: 0x0600099F RID: 2463 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600099F")]
		[Address(RVA = "0x24A000", Offset = "0x249400", VA = "0x1024A000")]
		private SqlMoney(bool fNull)
		{
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60009A0")]
		[Address(RVA = "0x24A020", Offset = "0x249420", VA = "0x1024A020")]
		internal SqlMoney(long value, int ignored)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlMoney" /> class with the specified integer value.</summary>
		/// <param name="value">The monetary value to initialize.</param>
		// Token: 0x060009A1 RID: 2465 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60009A1")]
		[Address(RVA = "0x24B8C0", Offset = "0x24ACC0", VA = "0x1024B8C0")]
		public SqlMoney(int value)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlMoney" /> class with the specified long integer value.</summary>
		/// <param name="value">The monetary value to initialize.</param>
		// Token: 0x060009A2 RID: 2466 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60009A2")]
		[Address(RVA = "0x24B930", Offset = "0x24AD30", VA = "0x1024B930")]
		public SqlMoney(long value)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlMoney" /> class with the specified <see cref="T:System.Decimal" /> value.</summary>
		/// <param name="value">The monetary value to initialize.</param>
		// Token: 0x060009A3 RID: 2467 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60009A3")]
		[Address(RVA = "0x24BA30", Offset = "0x24AE30", VA = "0x1024BA30")]
		public SqlMoney(decimal value)
		{
		}

		/// <summary>Returns a Boolean value that indicates whether this <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure is null.</summary>
		/// <returns>
		///   <see langword="true" /> if null. Otherwise, <see langword="false" />.</returns>
		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x000060BC File Offset: 0x000042BC
		[Token(Token = "0x1700015E")]
		public bool IsNull
		{
			[Token(Token = "0x60009A4")]
			[Address(RVA = "0x2458F0", Offset = "0x244CF0", VA = "0x102458F0", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the monetary value of an instance of the <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure. This property is read-only.</summary>
		/// <returns>The monetary value of an instance of the <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure.</returns>
		/// <exception cref="T:System.Data.SqlTypes.SqlNullValueException">The property is set to null.</exception>
		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x000060D4 File Offset: 0x000042D4
		[Token(Token = "0x1700015F")]
		public decimal Value
		{
			[Token(Token = "0x60009A5")]
			[Address(RVA = "0x24BB70", Offset = "0x24AF70", VA = "0x1024BB70")]
			get
			{
				return 0m;
			}
		}

		/// <summary>Converts the Value of this instance of <see cref="T:System.Data.SqlTypes.SqlMoney" /> as a <see cref="T:System.Decimal" /> structure.</summary>
		/// <returns>A <see cref="T:System.Decimal" /> structure whose value equals the <see cref="P:System.Data.SqlTypes.SqlMoney.Value" /> property of this <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure.</returns>
		// Token: 0x060009A6 RID: 2470 RVA: 0x000060EC File Offset: 0x000042EC
		[Token(Token = "0x60009A6")]
		[Address(RVA = "0x24B460", Offset = "0x24A860", VA = "0x1024B460")]
		public decimal ToDecimal()
		{
			return 0m;
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure to a <see cref="T:System.Double" />.</summary>
		/// <returns>A double with a value equal to this <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure.</returns>
		// Token: 0x060009A7 RID: 2471 RVA: 0x00006104 File Offset: 0x00004304
		[Token(Token = "0x60009A7")]
		[Address(RVA = "0x24B520", Offset = "0x24A920", VA = "0x1024B520")]
		public double ToDouble()
		{
			return 0.0;
		}

		/// <summary>Converts the <see cref="T:System.Decimal" /> parameter to <see cref="T:System.Data.SqlTypes.SqlMoney" />.</summary>
		/// <param name="x">The <see cref="T:System.Decimal" /> value to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure whose <see cref="P:System.Data.SqlTypes.SqlMoney.Value" /> equals the value of the <see cref="T:System.Decimal" /> parameter.</returns>
		// Token: 0x060009A8 RID: 2472 RVA: 0x0000611C File Offset: 0x0000431C
		[Token(Token = "0x60009A8")]
		[Address(RVA = "0x24C360", Offset = "0x24B760", VA = "0x1024C360")]
		public static implicit operator SqlMoney(decimal x)
		{
			return default(SqlMoney);
		}

		/// <summary>This implicit operator converts the supplied <see cref="T:System.Int64" /> parameter to <see cref="T:System.Data.SqlTypes.SqlMoney" />.</summary>
		/// <param name="x">The <see cref="T:System.Int64" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure whose <see cref="P:System.Data.SqlTypes.SqlMoney.Value" /> property is equal to the value of the <see cref="T:System.Int64" /> parameter.</returns>
		// Token: 0x060009A9 RID: 2473 RVA: 0x00006134 File Offset: 0x00004334
		[Token(Token = "0x60009A9")]
		[Address(RVA = "0x24C1D0", Offset = "0x24B5D0", VA = "0x1024C1D0")]
		public static implicit operator SqlMoney(long x)
		{
			return default(SqlMoney);
		}

		/// <summary>Converts this instance of <see cref="T:System.Data.SqlTypes.SqlMoney" /> to string.</summary>
		/// <returns>A string whose value is the string representation of the value of this <see cref="T:System.Data.SqlTypes.SqlMoney" />.</returns>
		// Token: 0x060009AA RID: 2474 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009AA")]
		[Address(RVA = "0x24B720", Offset = "0x24AB20", VA = "0x1024B720", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>The unary minus operator negates the <see cref="T:System.Data.SqlTypes.SqlMoney" /> parameter.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure to be negated.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure whose <see cref="P:System.Data.SqlTypes.SqlMoney.Value" /> contains the results of the negation.</returns>
		// Token: 0x060009AB RID: 2475 RVA: 0x0000614C File Offset: 0x0000434C
		[Token(Token = "0x60009AB")]
		[Address(RVA = "0x24C6F0", Offset = "0x24BAF0", VA = "0x1024C6F0")]
		public static SqlMoney operator -(SqlMoney x)
		{
			return default(SqlMoney);
		}

		/// <summary>Calculates the sum of the two <see cref="T:System.Data.SqlTypes.SqlMoney" /> parameters.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlMoney" /> stucture whose <see cref="P:System.Data.SqlTypes.SqlMoney.Value" /> contains the sum of the two <see cref="T:System.Data.SqlTypes.SqlMoney" /> parameters.</returns>
		// Token: 0x060009AC RID: 2476 RVA: 0x00006164 File Offset: 0x00004364
		[Token(Token = "0x60009AC")]
		[Address(RVA = "0x24BBE0", Offset = "0x24AFE0", VA = "0x1024BBE0")]
		public static SqlMoney operator +(SqlMoney x, SqlMoney y)
		{
			return default(SqlMoney);
		}

		/// <summary>The subtraction operator subtracts the second <see cref="T:System.Data.SqlTypes.SqlMoney" /> parameter from the first.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure that contains the results of the subtraction.</returns>
		// Token: 0x060009AD RID: 2477 RVA: 0x0000617C File Offset: 0x0000437C
		[Token(Token = "0x60009AD")]
		[Address(RVA = "0x24C540", Offset = "0x24B940", VA = "0x1024C540")]
		public static SqlMoney operator -(SqlMoney x, SqlMoney y)
		{
			return default(SqlMoney);
		}

		/// <summary>The multiplicaion operator calculates the product of the two <see cref="T:System.Data.SqlTypes.SqlMoney" /> parameters.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure whose <see cref="P:System.Data.SqlTypes.SqlMoney.Value" /> contains the product of the multiplication.</returns>
		// Token: 0x060009AE RID: 2478 RVA: 0x00006194 File Offset: 0x00004394
		[Token(Token = "0x60009AE")]
		[Address(RVA = "0x24C430", Offset = "0x24B830", VA = "0x1024C430")]
		public static SqlMoney operator *(SqlMoney x, SqlMoney y)
		{
			return default(SqlMoney);
		}

		/// <summary>The division operator divides the first <see cref="T:System.Data.SqlTypes.SqlMoney" /> parameter by the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure whose <see cref="P:System.Data.SqlTypes.SqlMoney.Value" /> contains the results of the division.</returns>
		// Token: 0x060009AF RID: 2479 RVA: 0x000061AC File Offset: 0x000043AC
		[Token(Token = "0x60009AF")]
		[Address(RVA = "0x24BDA0", Offset = "0x24B1A0", VA = "0x1024BDA0")]
		public static SqlMoney operator /(SqlMoney x, SqlMoney y)
		{
			return default(SqlMoney);
		}

		/// <summary>This implicit operator converts the supplied <see cref="T:System.Data.SqlTypes.SqlByte" /> parameter to <see cref="T:System.Data.SqlTypes.SqlMoney" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlByte" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure whose <see cref="P:System.Data.SqlTypes.SqlMoney.Value" /> property is equal to the <see cref="P:System.Data.SqlTypes.SqlByte.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlByte" /> parameter.</returns>
		// Token: 0x060009B0 RID: 2480 RVA: 0x000061C4 File Offset: 0x000043C4
		[Token(Token = "0x60009B0")]
		[Address(RVA = "0x24C0A0", Offset = "0x24B4A0", VA = "0x1024C0A0")]
		public static implicit operator SqlMoney(SqlByte x)
		{
			return default(SqlMoney);
		}

		/// <summary>This implicit operator converts the supplied <see cref="T:System.Data.SqlTypes.SqlInt16" /> parameter to <see cref="T:System.Data.SqlTypes.SqlMoney" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure whose <see cref="P:System.Data.SqlTypes.SqlMoney.Value" /> property equals the <see cref="P:System.Data.SqlTypes.SqlInt16.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlInt16" /> parameter.</returns>
		// Token: 0x060009B1 RID: 2481 RVA: 0x000061DC File Offset: 0x000043DC
		[Token(Token = "0x60009B1")]
		[Address(RVA = "0x24C130", Offset = "0x24B530", VA = "0x1024C130")]
		public static implicit operator SqlMoney(SqlInt16 x)
		{
			return default(SqlMoney);
		}

		/// <summary>This implicit operator converts the supplied <see cref="T:System.Data.SqlTypes.SqlInt32" /> parameter to <see cref="T:System.Data.SqlTypes.SqlMoney" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure whose <see cref="P:System.Data.SqlTypes.SqlMoney.Value" /> property equals the <see cref="P:System.Data.SqlTypes.SqlInt32.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlInt32" /> parameter.</returns>
		// Token: 0x060009B2 RID: 2482 RVA: 0x000061F4 File Offset: 0x000043F4
		[Token(Token = "0x60009B2")]
		[Address(RVA = "0x24C220", Offset = "0x24B620", VA = "0x1024C220")]
		public static implicit operator SqlMoney(SqlInt32 x)
		{
			return default(SqlMoney);
		}

		/// <summary>This implicit operator converts the supplied <see cref="T:System.Data.SqlTypes.SqlInt64" /> parameter to <see cref="T:System.Data.SqlTypes.SqlMoney" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure whose <see cref="P:System.Data.SqlTypes.SqlMoney.Value" /> property equals the <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlInt64" /> parameter.</returns>
		// Token: 0x060009B3 RID: 2483 RVA: 0x0000620C File Offset: 0x0000440C
		[Token(Token = "0x60009B3")]
		[Address(RVA = "0x24C2C0", Offset = "0x24B6C0", VA = "0x1024C2C0")]
		public static implicit operator SqlMoney(SqlInt64 x)
		{
			return default(SqlMoney);
		}

		/// <summary>This operator converts the supplied <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameter to <see cref="T:System.Data.SqlTypes.SqlMoney" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure whose <see cref="P:System.Data.SqlTypes.SqlMoney.Value" /> property equals the <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameter.</returns>
		// Token: 0x060009B4 RID: 2484 RVA: 0x00006224 File Offset: 0x00004424
		[Token(Token = "0x60009B4")]
		[Address(RVA = "0x24BF40", Offset = "0x24B340", VA = "0x1024BF40")]
		public static explicit operator SqlMoney(SqlDecimal x)
		{
			return default(SqlMoney);
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlMoney" /> parameters to determine whether they are equal.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the two instances are equal or <see cref="F:System.Data.SqlTypes.SqlBoolean.False" /> if the two instances are not equal. If either instance of <see cref="T:System.Data.SqlTypes.SqlMoney" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x060009B5 RID: 2485 RVA: 0x0000623C File Offset: 0x0000443C
		[Token(Token = "0x60009B5")]
		[Address(RVA = "0x24BEB0", Offset = "0x24B2B0", VA = "0x1024BEB0")]
		public static SqlBoolean operator ==(SqlMoney x, SqlMoney y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlMoney" /> parameters to determine whether the first is less than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlMoney" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x060009B6 RID: 2486 RVA: 0x00006254 File Offset: 0x00004454
		[Token(Token = "0x60009B6")]
		[Address(RVA = "0x24C390", Offset = "0x24B790", VA = "0x1024C390")]
		public static SqlBoolean operator <(SqlMoney x, SqlMoney y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlMoney" /> parameters to determine whether the first is greater than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is greater than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlMoney" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x060009B7 RID: 2487 RVA: 0x0000626C File Offset: 0x0000446C
		[Token(Token = "0x60009B7")]
		[Address(RVA = "0x24C000", Offset = "0x24B400", VA = "0x1024C000")]
		public static SqlBoolean operator >(SqlMoney x, SqlMoney y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlMoney" /> parameters to determine whether the first is less than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlMoney" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x060009B8 RID: 2488 RVA: 0x00006284 File Offset: 0x00004484
		[Token(Token = "0x60009B8")]
		[Address(RVA = "0x24B1F0", Offset = "0x24A5F0", VA = "0x1024B1F0")]
		public static SqlBoolean LessThan(SqlMoney x, SqlMoney y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlMoney" /> parameters to determine whether the first is greater than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is greater than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlMoney" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x060009B9 RID: 2489 RVA: 0x0000629C File Offset: 0x0000449C
		[Token(Token = "0x60009B9")]
		[Address(RVA = "0x24B180", Offset = "0x24A580", VA = "0x1024B180")]
		public static SqlBoolean GreaterThan(SqlMoney x, SqlMoney y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure to <see cref="T:System.Data.SqlTypes.SqlDouble" />.</summary>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDouble" /> equal to the value of this <see cref="T:System.Data.SqlTypes.SqlMoney" />.</returns>
		// Token: 0x060009BA RID: 2490 RVA: 0x000062B4 File Offset: 0x000044B4
		[Token(Token = "0x60009BA")]
		[Address(RVA = "0x24B620", Offset = "0x24AA20", VA = "0x1024B620")]
		public SqlDouble ToSqlDouble()
		{
			return default(SqlDouble);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure to <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</summary>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> equal to the value of this <see cref="T:System.Data.SqlTypes.SqlMoney" />.</returns>
		// Token: 0x060009BB RID: 2491 RVA: 0x000062CC File Offset: 0x000044CC
		[Token(Token = "0x60009BB")]
		[Address(RVA = "0x24B5A0", Offset = "0x24A9A0", VA = "0x1024B5A0")]
		public SqlDecimal ToSqlDecimal()
		{
			return default(SqlDecimal);
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlMoney" /> instance to the supplied <see cref="T:System.Object" /> and returns an indication of their relative values.</summary>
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
		// Token: 0x060009BC RID: 2492 RVA: 0x000062E4 File Offset: 0x000044E4
		[Token(Token = "0x60009BC")]
		[Address(RVA = "0x24AEB0", Offset = "0x24A2B0", VA = "0x1024AEB0", Slot = "5")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlMoney" /> instance to the supplied <see cref="T:System.Data.SqlTypes.SqlMoney" /> and returns an indication of their relative values.</summary>
		/// <param name="value">The <see cref="T:System.Data.SqlTypes.SqlMoney" /> to be compared.</param>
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
		// Token: 0x060009BD RID: 2493 RVA: 0x000062FC File Offset: 0x000044FC
		[Token(Token = "0x60009BD")]
		[Address(RVA = "0x24AD60", Offset = "0x24A160", VA = "0x1024AD60")]
		public int CompareTo(SqlMoney value)
		{
			return 0;
		}

		/// <summary>Compares the supplied object parameter to the <see cref="P:System.Data.SqlTypes.SqlMoney.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlMoney" /> object.</summary>
		/// <param name="value">The object to be compared.</param>
		/// <returns>
		///   <see langword="true" /> if the object is an instance of <see cref="T:System.Data.SqlTypes.SqlMoney" /> and the two are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x060009BE RID: 2494 RVA: 0x00006314 File Offset: 0x00004514
		[Token(Token = "0x60009BE")]
		[Address(RVA = "0x24AFA0", Offset = "0x24A3A0", VA = "0x1024AFA0", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Gets the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060009BF RID: 2495 RVA: 0x0000632C File Offset: 0x0000452C
		[Token(Token = "0x60009BF")]
		[Address(RVA = "0x24B100", Offset = "0x24A500", VA = "0x1024B100", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>An <see langword="XmlSchema" />.</returns>
		// Token: 0x060009C0 RID: 2496 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009C0")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="reader">
		///   <see langword="XmlReader" />
		/// </param>
		// Token: 0x060009C1 RID: 2497 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60009C1")]
		[Address(RVA = "0x24B260", Offset = "0x24A660", VA = "0x1024B260", Slot = "7")]
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="writer">
		///   <see langword="XmlWriter" />
		/// </param>
		// Token: 0x060009C2 RID: 2498 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60009C2")]
		[Address(RVA = "0x24B390", Offset = "0x24A790", VA = "0x1024B390", Slot = "8")]
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="schemaSet">An <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</param>
		/// <returns>A <see langword="string" /> that indicates the XSD of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</returns>
		// Token: 0x060009C3 RID: 2499 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009C3")]
		[Address(RVA = "0x24B130", Offset = "0x24A530", VA = "0x1024B130")]
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return null;
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60009C4")]
		[Address(RVA = "0x24B790", Offset = "0x24AB90", VA = "0x1024B790")]
		static SqlMoney()
		{
		}

		// Token: 0x040003BF RID: 959
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003BF")]
		private bool _fNotNull;

		// Token: 0x040003C0 RID: 960
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003C0")]
		private long _value;

		// Token: 0x040003C1 RID: 961
		[Token(Token = "0x40003C1")]
		internal static readonly int s_iMoneyScale;

		// Token: 0x040003C2 RID: 962
		[Token(Token = "0x40003C2")]
		private static readonly long s_lTickBase;

		// Token: 0x040003C3 RID: 963
		[Token(Token = "0x40003C3")]
		private static readonly double s_dTickBase;

		// Token: 0x040003C4 RID: 964
		[Token(Token = "0x40003C4")]
		private static readonly long s_minLong;

		// Token: 0x040003C5 RID: 965
		[Token(Token = "0x40003C5")]
		private static readonly long s_maxLong;

		/// <summary>Represents a <see cref="T:System.DBNull" /> that can be assigned to this instance of the <see cref="T:System.Data.SqlTypes.SqlMoney" /> class.</summary>
		// Token: 0x040003C6 RID: 966
		[Token(Token = "0x40003C6")]
		public static readonly SqlMoney Null;

		/// <summary>Represents the zero value that can be assigned to the <see cref="P:System.Data.SqlTypes.SqlMoney.Value" /> property of an instance of the <see cref="T:System.Data.SqlTypes.SqlMoney" /> class.</summary>
		// Token: 0x040003C7 RID: 967
		[Token(Token = "0x40003C7")]
		public static readonly SqlMoney Zero;

		/// <summary>Represents the minimum value that can be assigned to <see cref="P:System.Data.SqlTypes.SqlMoney.Value" /> property of an instance of the <see cref="T:System.Data.SqlTypes.SqlMoney" /> class.</summary>
		// Token: 0x040003C8 RID: 968
		[Token(Token = "0x40003C8")]
		public static readonly SqlMoney MinValue;

		/// <summary>Represents the maximum value that can be assigned to the <see cref="P:System.Data.SqlTypes.SqlMoney.Value" /> property of an instance of the <see cref="T:System.Data.SqlTypes.SqlMoney" /> class.</summary>
		// Token: 0x040003C9 RID: 969
		[Token(Token = "0x40003C9")]
		public static readonly SqlMoney MaxValue;
	}
}
