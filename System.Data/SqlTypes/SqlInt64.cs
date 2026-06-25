using System;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Data.SqlTypes
{
	/// <summary>Represents a 64-bit signed integer to be stored in or retrieved from a database.</summary>
	// Token: 0x020000A8 RID: 168
	[Token(Token = "0x20000A8")]
	[Attribute(Name = "XmlSchemaProviderAttribute", RVA = "0x42D60", Offset = "0x42160")]
	[Serializable]
	public struct SqlInt64 : INullable, IComparable, IXmlSerializable
	{
		// Token: 0x0600097B RID: 2427 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600097B")]
		[Address(RVA = "0x24A000", Offset = "0x249400", VA = "0x1024A000")]
		private SqlInt64(bool fNull)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure using the supplied long integer.</summary>
		/// <param name="value">A long integer.</param>
		// Token: 0x0600097C RID: 2428 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600097C")]
		[Address(RVA = "0x24A020", Offset = "0x249420", VA = "0x1024A020")]
		public SqlInt64(long value)
		{
		}

		/// <summary>Gets a Boolean value that indicates whether this <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure is null.</summary>
		/// <returns>
		///   <see langword="true" /> if null. Otherwise, <see langword="false" />.</returns>
		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600097D RID: 2429 RVA: 0x00005E1C File Offset: 0x0000401C
		[Token(Token = "0x1700015C")]
		public bool IsNull
		{
			[Token(Token = "0x600097D")]
			[Address(RVA = "0x2458F0", Offset = "0x244CF0", VA = "0x102458F0", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the value of this <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure. This property is read-only.</summary>
		/// <returns>A long integer representing the value of this <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</returns>
		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600097E RID: 2430 RVA: 0x00005E34 File Offset: 0x00004034
		[Token(Token = "0x1700015D")]
		public long Value
		{
			[Token(Token = "0x600097E")]
			[Address(RVA = "0x24A040", Offset = "0x249440", VA = "0x1024A040")]
			get
			{
				return 0L;
			}
		}

		/// <summary>Converts the long parameter to <see cref="T:System.Data.SqlTypes.SqlInt64" />.</summary>
		/// <param name="x">A long integer value.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure whose <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> equals the value of the long parameter.</returns>
		// Token: 0x0600097F RID: 2431 RVA: 0x00005E4C File Offset: 0x0000404C
		[Token(Token = "0x600097F")]
		[Address(RVA = "0x24A790", Offset = "0x249B90", VA = "0x1024A790")]
		public static implicit operator SqlInt64(long x)
		{
			return default(SqlInt64);
		}

		/// <summary>Converts this instance of <see cref="T:System.Data.SqlTypes.SqlInt64" /> to <see cref="T:System.String" />.</summary>
		/// <returns>A <see cref="T:System.String" /> representing the value of this <see cref="T:System.Data.SqlTypes.SqlInt64" />.</returns>
		// Token: 0x06000980 RID: 2432 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000980")]
		[Address(RVA = "0x249F00", Offset = "0x249300", VA = "0x10249F00", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>The unary minus operator negates the <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlInt64" /> operand.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure whose <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> is equal to the negated <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlInt64" /> parameter.</returns>
		// Token: 0x06000981 RID: 2433 RVA: 0x00005E64 File Offset: 0x00004064
		[Token(Token = "0x6000981")]
		[Address(RVA = "0x24ACE0", Offset = "0x24A0E0", VA = "0x1024ACE0")]
		public static SqlInt64 operator -(SqlInt64 x)
		{
			return default(SqlInt64);
		}

		/// <summary>Computes the sum of the two <see cref="T:System.Data.SqlTypes.SqlInt64" /> parameters.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure whose <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> is equal to the sum of the two <see cref="T:System.Data.SqlTypes.SqlInt64" /> parameters.</returns>
		// Token: 0x06000982 RID: 2434 RVA: 0x00005E7C File Offset: 0x0000407C
		[Token(Token = "0x6000982")]
		[Address(RVA = "0x24A0A0", Offset = "0x2494A0", VA = "0x1024A0A0")]
		public static SqlInt64 operator +(SqlInt64 x, SqlInt64 y)
		{
			return default(SqlInt64);
		}

		/// <summary>Subtracts the second <see cref="T:System.Data.SqlTypes.SqlInt64" /> parameter from the first.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure whose <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> property equals the results of the subtraction operation.</returns>
		// Token: 0x06000983 RID: 2435 RVA: 0x00005E94 File Offset: 0x00004094
		[Token(Token = "0x6000983")]
		[Address(RVA = "0x24ABA0", Offset = "0x249FA0", VA = "0x1024ABA0")]
		public static SqlInt64 operator -(SqlInt64 x, SqlInt64 y)
		{
			return default(SqlInt64);
		}

		/// <summary>Computes the product of the two <see cref="T:System.Data.SqlTypes.SqlInt64" /> parameters.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure whose <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> is equal to the product of the two <see cref="T:System.Data.SqlTypes.SqlInt64" /> parameters.</returns>
		// Token: 0x06000984 RID: 2436 RVA: 0x00005EAC File Offset: 0x000040AC
		[Token(Token = "0x6000984")]
		[Address(RVA = "0x24A960", Offset = "0x249D60", VA = "0x1024A960")]
		public static SqlInt64 operator *(SqlInt64 x, SqlInt64 y)
		{
			return default(SqlInt64);
		}

		/// <summary>Divides the first <see cref="T:System.Data.SqlTypes.SqlInt64" /> parameter by the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure whose <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> property contains the results of the division operation.</returns>
		// Token: 0x06000985 RID: 2437 RVA: 0x00005EC4 File Offset: 0x000040C4
		[Token(Token = "0x6000985")]
		[Address(RVA = "0x24A1E0", Offset = "0x2495E0", VA = "0x1024A1E0")]
		public static SqlInt64 operator /(SqlInt64 x, SqlInt64 y)
		{
			return default(SqlInt64);
		}

		/// <summary>Computes the remainder after dividing the first <see cref="T:System.Data.SqlTypes.SqlInt64" /> parameter by the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure whose <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> property contains the remainder.</returns>
		// Token: 0x06000986 RID: 2438 RVA: 0x00005EDC File Offset: 0x000040DC
		[Token(Token = "0x6000986")]
		[Address(RVA = "0x24A850", Offset = "0x249C50", VA = "0x1024A850")]
		public static SqlInt64 operator %(SqlInt64 x, SqlInt64 y)
		{
			return default(SqlInt64);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlByte" /> parameter to <see cref="T:System.Data.SqlTypes.SqlInt64" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlByte" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure whose <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> property equals the <see cref="P:System.Data.SqlTypes.SqlByte.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlByte" /> parameter.</returns>
		// Token: 0x06000987 RID: 2439 RVA: 0x00005EF4 File Offset: 0x000040F4
		[Token(Token = "0x6000987")]
		[Address(RVA = "0x24A5D0", Offset = "0x2499D0", VA = "0x1024A5D0")]
		public static implicit operator SqlInt64(SqlByte x)
		{
			return default(SqlInt64);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlInt16" /> parameter to <see cref="T:System.Data.SqlTypes.SqlInt64" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure whose <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> property equals the <see cref="P:System.Data.SqlTypes.SqlInt16.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlInt16" /> parameter.</returns>
		// Token: 0x06000988 RID: 2440 RVA: 0x00005F0C File Offset: 0x0000410C
		[Token(Token = "0x6000988")]
		[Address(RVA = "0x24A6F0", Offset = "0x249AF0", VA = "0x1024A6F0")]
		public static implicit operator SqlInt64(SqlInt16 x)
		{
			return default(SqlInt64);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlInt32" /> parameter to <see cref="T:System.Data.SqlTypes.SqlInt64" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure whose <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> property equals the <see cref="P:System.Data.SqlTypes.SqlInt32.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlInt32" /> parameter.</returns>
		// Token: 0x06000989 RID: 2441 RVA: 0x00005F24 File Offset: 0x00004124
		[Token(Token = "0x6000989")]
		[Address(RVA = "0x24A660", Offset = "0x249A60", VA = "0x1024A660")]
		public static implicit operator SqlInt64(SqlInt32 x)
		{
			return default(SqlInt64);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameter to <see cref="T:System.Data.SqlTypes.SqlInt64" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure whose <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> is equal to the integer part of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameter.</returns>
		// Token: 0x0600098A RID: 2442 RVA: 0x00005F3C File Offset: 0x0000413C
		[Token(Token = "0x600098A")]
		[Address(RVA = "0x24A380", Offset = "0x249780", VA = "0x1024A380")]
		public static explicit operator SqlInt64(SqlDecimal x)
		{
			return default(SqlInt64);
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x00005F54 File Offset: 0x00004154
		[Token(Token = "0x600098B")]
		[Address(RVA = "0x2498D0", Offset = "0x248CD0", VA = "0x102498D0")]
		private static bool SameSignLong(long x, long y)
		{
			return default(bool);
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlInt64" /> parameters to determine whether they are equal.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the two instances are equal or <see cref="F:System.Data.SqlTypes.SqlBoolean.False" /> if the two instances are not equal. If either instance of <see cref="T:System.Data.SqlTypes.SqlInt64" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600098C RID: 2444 RVA: 0x00005F6C File Offset: 0x0000416C
		[Token(Token = "0x600098C")]
		[Address(RVA = "0x24A2F0", Offset = "0x2496F0", VA = "0x1024A2F0")]
		public static SqlBoolean operator ==(SqlInt64 x, SqlInt64 y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Performs a logical comparison on the two <see cref="T:System.Data.SqlTypes.SqlInt64" /> parameters to determine whether the first is less than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlInt64" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600098D RID: 2445 RVA: 0x00005F84 File Offset: 0x00004184
		[Token(Token = "0x600098D")]
		[Address(RVA = "0x24A7B0", Offset = "0x249BB0", VA = "0x1024A7B0")]
		public static SqlBoolean operator <(SqlInt64 x, SqlInt64 y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlInt64" /> parameters to determine whether the first is greater than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is greater than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlInt64" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600098E RID: 2446 RVA: 0x00005F9C File Offset: 0x0000419C
		[Token(Token = "0x600098E")]
		[Address(RVA = "0x24A530", Offset = "0x249930", VA = "0x1024A530")]
		public static SqlBoolean operator >(SqlInt64 x, SqlInt64 y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Performs a logical comparison on the two <see cref="T:System.Data.SqlTypes.SqlInt64" /> parameters to determine whether the first is less than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlInt64" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x0600098F RID: 2447 RVA: 0x00005FB4 File Offset: 0x000041B4
		[Token(Token = "0x600098F")]
		[Address(RVA = "0x249860", Offset = "0x248C60", VA = "0x10249860")]
		public static SqlBoolean LessThan(SqlInt64 x, SqlInt64 y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlInt64" /> parameters to determine whether the first is greater than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is greater than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlInt64" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x06000990 RID: 2448 RVA: 0x00005FCC File Offset: 0x000041CC
		[Token(Token = "0x6000990")]
		[Address(RVA = "0x2497F0", Offset = "0x248BF0", VA = "0x102497F0")]
		public static SqlBoolean GreaterThan(SqlInt64 x, SqlInt64 y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure to <see cref="T:System.Data.SqlTypes.SqlByte" />.</summary>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlByte" /> structure whose <see langword="Value" /> equals the <see langword="Value" /> of this <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</returns>
		// Token: 0x06000991 RID: 2449 RVA: 0x00005FE4 File Offset: 0x000041E4
		[Token(Token = "0x6000991")]
		[Address(RVA = "0x249AB0", Offset = "0x248EB0", VA = "0x10249AB0")]
		public SqlByte ToSqlByte()
		{
			return default(SqlByte);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure to <see cref="T:System.Data.SqlTypes.SqlDouble" />.</summary>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDouble" /> equal to the value of this <see cref="T:System.Data.SqlTypes.SqlInt64" />.</returns>
		// Token: 0x06000992 RID: 2450 RVA: 0x00005FFC File Offset: 0x000041FC
		[Token(Token = "0x6000992")]
		[Address(RVA = "0x249BA0", Offset = "0x248FA0", VA = "0x10249BA0")]
		public SqlDouble ToSqlDouble()
		{
			return default(SqlDouble);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure to <see cref="T:System.Data.SqlTypes.SqlInt16" />.</summary>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlInt16" /> equal to the value of this <see cref="T:System.Data.SqlTypes.SqlInt64" />.</returns>
		// Token: 0x06000993 RID: 2451 RVA: 0x00006014 File Offset: 0x00004214
		[Token(Token = "0x6000993")]
		[Address(RVA = "0x249CA0", Offset = "0x2490A0", VA = "0x10249CA0")]
		public SqlInt16 ToSqlInt16()
		{
			return default(SqlInt16);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure to <see cref="T:System.Data.SqlTypes.SqlInt32" />.</summary>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlInt64" /> equal to the value of this <see cref="T:System.Data.SqlTypes.SqlInt64" />.</returns>
		// Token: 0x06000994 RID: 2452 RVA: 0x0000602C File Offset: 0x0000422C
		[Token(Token = "0x6000994")]
		[Address(RVA = "0x249DD0", Offset = "0x2491D0", VA = "0x10249DD0")]
		public SqlInt32 ToSqlInt32()
		{
			return default(SqlInt32);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure to <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</summary>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> equal to the value of this <see cref="T:System.Data.SqlTypes.SqlInt64" />.</returns>
		// Token: 0x06000995 RID: 2453 RVA: 0x00006044 File Offset: 0x00004244
		[Token(Token = "0x6000995")]
		[Address(RVA = "0x249B20", Offset = "0x248F20", VA = "0x10249B20")]
		public SqlDecimal ToSqlDecimal()
		{
			return default(SqlDecimal);
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlInt64" /> instance to the supplied <see cref="T:System.Object" /> and returns an indication of their relative values.</summary>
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
		// Token: 0x06000996 RID: 2454 RVA: 0x0000605C File Offset: 0x0000425C
		[Token(Token = "0x6000996")]
		[Address(RVA = "0x2493C0", Offset = "0x2487C0", VA = "0x102493C0", Slot = "5")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlInt64" /> instance to the supplied <see cref="T:System.Data.SqlTypes.SqlInt64" /> and returns an indication of their relative values.</summary>
		/// <param name="value">The <see cref="T:System.Data.SqlTypes.SqlInt64" /> to be compared.</param>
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
		// Token: 0x06000997 RID: 2455 RVA: 0x00006074 File Offset: 0x00004274
		[Token(Token = "0x6000997")]
		[Address(RVA = "0x2494B0", Offset = "0x2488B0", VA = "0x102494B0")]
		public int CompareTo(SqlInt64 value)
		{
			return 0;
		}

		/// <summary>Compares the supplied object parameter to the <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlInt64" /> object.</summary>
		/// <param name="value">The object to be compared.</param>
		/// <returns>
		///   <see langword="true" /> if object is an instance of <see cref="T:System.Data.SqlTypes.SqlInt64" /> and the two are equal; otherwise <see langword="false" />.</returns>
		// Token: 0x06000998 RID: 2456 RVA: 0x0000608C File Offset: 0x0000428C
		[Token(Token = "0x6000998")]
		[Address(RVA = "0x249600", Offset = "0x248A00", VA = "0x10249600", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000999 RID: 2457 RVA: 0x000060A4 File Offset: 0x000042A4
		[Token(Token = "0x6000999")]
		[Address(RVA = "0x249760", Offset = "0x248B60", VA = "0x10249760", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>An <see langword="XmlSchema" />.</returns>
		// Token: 0x0600099A RID: 2458 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600099A")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="reader">
		///   <see langword="XmlReader" />
		/// </param>
		// Token: 0x0600099B RID: 2459 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600099B")]
		[Address(RVA = "0x249900", Offset = "0x248D00", VA = "0x10249900", Slot = "7")]
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="writer">
		///   <see langword="XmlWriter" />
		/// </param>
		// Token: 0x0600099C RID: 2460 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600099C")]
		[Address(RVA = "0x249A00", Offset = "0x248E00", VA = "0x10249A00", Slot = "8")]
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="schemaSet">An <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</param>
		/// <returns>A <see langword="string" /> that indicates the XSD of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</returns>
		// Token: 0x0600099D RID: 2461 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600099D")]
		[Address(RVA = "0x2497A0", Offset = "0x248BA0", VA = "0x102497A0")]
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return null;
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600099E")]
		[Address(RVA = "0x249F30", Offset = "0x249330", VA = "0x10249F30")]
		static SqlInt64()
		{
		}

		// Token: 0x040003B7 RID: 951
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003B7")]
		private bool m_fNotNull;

		// Token: 0x040003B8 RID: 952
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003B8")]
		private long m_value;

		// Token: 0x040003B9 RID: 953
		[Token(Token = "0x40003B9")]
		private static readonly long s_lLowIntMask;

		// Token: 0x040003BA RID: 954
		[Token(Token = "0x40003BA")]
		private static readonly long s_lHighIntMask;

		/// <summary>Represents a <see cref="T:System.DBNull" /> that can be assigned to this instance of the <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</summary>
		// Token: 0x040003BB RID: 955
		[Token(Token = "0x40003BB")]
		public static readonly SqlInt64 Null;

		/// <summary>Represents a zero value that can be assigned to the <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> property of an instance of the <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</summary>
		// Token: 0x040003BC RID: 956
		[Token(Token = "0x40003BC")]
		public static readonly SqlInt64 Zero;

		/// <summary>A constant representing the smallest possible value for a <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</summary>
		// Token: 0x040003BD RID: 957
		[Token(Token = "0x40003BD")]
		public static readonly SqlInt64 MinValue;

		/// <summary>A constant representing the largest possible value for a <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure.</summary>
		// Token: 0x040003BE RID: 958
		[Token(Token = "0x40003BE")]
		public static readonly SqlInt64 MaxValue;
	}
}
