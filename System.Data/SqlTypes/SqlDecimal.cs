using System;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Data.SqlTypes
{
	/// <summary>Represents a numeric value between - 10^38 +1 and 10^38 - 1, with fixed precision and scale.</summary>
	// Token: 0x020000A3 RID: 163
	[Token(Token = "0x20000A3")]
	[Attribute(Name = "XmlSchemaProviderAttribute", RVA = "0x42D60", Offset = "0x42160")]
	[Serializable]
	public struct SqlDecimal : INullable, IComparable, IXmlSerializable
	{
		// Token: 0x060008C3 RID: 2243 RVA: 0x00005264 File Offset: 0x00003464
		[Token(Token = "0x60008C3")]
		[Address(RVA = "0x4DE870", Offset = "0x4DDC70", VA = "0x104DE870")]
		private byte CalculatePrecision()
		{
			return 0;
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x0000527C File Offset: 0x0000347C
		[Token(Token = "0x60008C4")]
		[Address(RVA = "0x4E1920", Offset = "0x4E0D20", VA = "0x104E1920")]
		private bool VerifyPrecision(byte precision)
		{
			return default(bool);
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008C5")]
		[Address(RVA = "0x4E2680", Offset = "0x4E1A80", VA = "0x104E2680")]
		private SqlDecimal(bool fNull)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure using the supplied <see cref="T:System.Decimal" /> value.</summary>
		/// <param name="value">The <see cref="T:System.Decimal" /> value to be stored as a <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		// Token: 0x060008C6 RID: 2246 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008C6")]
		[Address(RVA = "0x4E2330", Offset = "0x4E1730", VA = "0x104E2330")]
		public SqlDecimal(decimal value)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure using the supplied integer value.</summary>
		/// <param name="value">The supplied integer value which will the used as the value of the new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		// Token: 0x060008C7 RID: 2247 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008C7")]
		[Address(RVA = "0x4E25A0", Offset = "0x4E19A0", VA = "0x104E25A0")]
		public SqlDecimal(int value)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure using the supplied long integer value.</summary>
		/// <param name="value">The supplied long integer value which will the used as the value of the new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		// Token: 0x060008C8 RID: 2248 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008C8")]
		[Address(RVA = "0x4E24A0", Offset = "0x4E18A0", VA = "0x104E24A0")]
		public SqlDecimal(long value)
		{
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008C9")]
		[Address(RVA = "0x4E2130", Offset = "0x4E1530", VA = "0x104E2130")]
		private SqlDecimal(uint[] rglData, byte bLen, byte bPrec, byte bScale, bool fPositive)
		{
		}

		/// <summary>Indicates whether this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure is null.</summary>
		/// <returns>
		///   <see langword="true" /> if this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure is null. Otherwise, <see langword="false" />.</returns>
		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060008CA RID: 2250 RVA: 0x00005294 File Offset: 0x00003494
		[Token(Token = "0x1700014F")]
		public bool IsNull
		{
			[Token(Token = "0x60008CA")]
			[Address(RVA = "0x4E27D0", Offset = "0x4E1BD0", VA = "0x104E27D0", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the value of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure. This property is read-only.</summary>
		/// <returns>A number in the range -79,228,162,514,264,337,593,543,950,335 through 79,228,162,514,162,514,264,337,593,543,950,335.</returns>
		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060008CB RID: 2251 RVA: 0x000052AC File Offset: 0x000034AC
		[Token(Token = "0x17000150")]
		public decimal Value
		{
			[Token(Token = "0x60008CB")]
			[Address(RVA = "0x4E2930", Offset = "0x4E1D30", VA = "0x104E2930")]
			get
			{
				return 0m;
			}
		}

		/// <summary>Indicates whether the <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> of this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure is greater than zero.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> is assigned to null. Otherwise, <see langword="false" />.</returns>
		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060008CC RID: 2252 RVA: 0x000052C4 File Offset: 0x000034C4
		[Token(Token = "0x17000151")]
		public bool IsPositive
		{
			[Token(Token = "0x60008CC")]
			[Address(RVA = "0x4E2830", Offset = "0x4E1C30", VA = "0x104E2830")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008CD")]
		[Address(RVA = "0x4E0E60", Offset = "0x4E0260", VA = "0x104E0E60")]
		private void SetPositive()
		{
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008CE")]
		[Address(RVA = "0x4E0EC0", Offset = "0x4E02C0", VA = "0x104E0EC0")]
		private void SetSignBit(bool fPositive)
		{
		}

		/// <summary>Gets the number of decimal places to which <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> is resolved.</summary>
		/// <returns>The number of decimal places to which the <see langword="Value" /> property is resolved.</returns>
		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x000052DC File Offset: 0x000034DC
		[Token(Token = "0x17000152")]
		public byte Scale
		{
			[Token(Token = "0x60008CF")]
			[Address(RVA = "0x4E28D0", Offset = "0x4E1CD0", VA = "0x104E28D0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the binary representation of this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure as an array of integers.</summary>
		/// <returns>An array of integers that contains the binary representation of this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</returns>
		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060008D0 RID: 2256 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000153")]
		public int[] Data
		{
			[Token(Token = "0x60008D0")]
			[Address(RVA = "0x4E26F0", Offset = "0x4E1AF0", VA = "0x104E26F0")]
			get
			{
				return null;
			}
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to <see cref="T:System.String" />.</summary>
		/// <returns>A new <see cref="T:System.String" /> object that contains the string representation of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure's <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property.</returns>
		// Token: 0x060008D1 RID: 2257 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008D1")]
		[Address(RVA = "0x4E1650", Offset = "0x4E0A50", VA = "0x104E1650", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Converts the <see cref="T:System.String" /> representation of a number to its <see cref="T:System.Data.SqlTypes.SqlDecimal" /> equivalent.</summary>
		/// <param name="s">The <see langword="String" /> to be parsed.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> equivalent to the value that is contained in the specified <see cref="T:System.String" />.</returns>
		// Token: 0x060008D2 RID: 2258 RVA: 0x000052F4 File Offset: 0x000034F4
		[Token(Token = "0x60008D2")]
		[Address(RVA = "0x4E0940", Offset = "0x4DFD40", VA = "0x104E0940")]
		public static SqlDecimal Parse(string s)
		{
			return default(SqlDecimal);
		}

		/// <summary>Returns the a double equal to the contents of the <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property of this instance.</summary>
		/// <returns>The decimal representation of the <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property.</returns>
		// Token: 0x060008D3 RID: 2259 RVA: 0x0000530C File Offset: 0x0000350C
		[Token(Token = "0x60008D3")]
		[Address(RVA = "0x4E1330", Offset = "0x4E0730", VA = "0x104E1330")]
		public double ToDouble()
		{
			return 0.0;
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x00005324 File Offset: 0x00003524
		[Token(Token = "0x60008D4")]
		[Address(RVA = "0x4E1250", Offset = "0x4E0650", VA = "0x104E1250")]
		private decimal ToDecimal()
		{
			return 0m;
		}

		/// <summary>Converts the <see cref="T:System.Decimal" /> value to <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</summary>
		/// <param name="x">The <see cref="T:System.Decimal" /> value to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property equals the value of the <see langword="Decimal" /> parameter.</returns>
		// Token: 0x060008D5 RID: 2261 RVA: 0x0000533C File Offset: 0x0000353C
		[Token(Token = "0x60008D5")]
		[Address(RVA = "0x4E3770", Offset = "0x4E2B70", VA = "0x104E3770")]
		public static implicit operator SqlDecimal(decimal x)
		{
			return default(SqlDecimal);
		}

		/// <summary>Converts the supplied <see cref="T:System.Int64" /> structure to <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</summary>
		/// <param name="x">The <see cref="T:System.Int64" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property equals the value of the <see cref="T:System.Int64" /> parameter.</returns>
		// Token: 0x060008D6 RID: 2262 RVA: 0x00005354 File Offset: 0x00003554
		[Token(Token = "0x60008D6")]
		[Address(RVA = "0x4E3910", Offset = "0x4E2D10", VA = "0x104E3910")]
		public static implicit operator SqlDecimal(long x)
		{
			return default(SqlDecimal);
		}

		/// <summary>The unary minus operator negates the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameter.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to be negated.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose value contains the results of the negation.</returns>
		// Token: 0x060008D7 RID: 2263 RVA: 0x0000536C File Offset: 0x0000356C
		[Token(Token = "0x60008D7")]
		[Address(RVA = "0x4E4610", Offset = "0x4E3A10", VA = "0x104E4610")]
		public static SqlDecimal operator -(SqlDecimal x)
		{
			return default(SqlDecimal);
		}

		/// <summary>Calculates the sum of the two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> operators.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property contains the sum.</returns>
		// Token: 0x060008D8 RID: 2264 RVA: 0x00005384 File Offset: 0x00003584
		[Token(Token = "0x60008D8")]
		[Address(RVA = "0x4E2960", Offset = "0x4E1D60", VA = "0x104E2960")]
		public static SqlDecimal operator +(SqlDecimal x, SqlDecimal y)
		{
			return default(SqlDecimal);
		}

		/// <summary>Calculates the results of subtracting the second <see cref="T:System.Data.SqlTypes.SqlDecimal" /> operand from the first.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose Value property contains the results of the subtraction.</returns>
		// Token: 0x060008D9 RID: 2265 RVA: 0x0000539C File Offset: 0x0000359C
		[Token(Token = "0x60008D9")]
		[Address(RVA = "0x4E4470", Offset = "0x4E3870", VA = "0x104E4470")]
		public static SqlDecimal operator -(SqlDecimal x, SqlDecimal y)
		{
			return default(SqlDecimal);
		}

		/// <summary>The multiplication operator computes the product of the two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> parameters.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property contains the product of the multiplication.</returns>
		// Token: 0x060008DA RID: 2266 RVA: 0x000053B4 File Offset: 0x000035B4
		[Token(Token = "0x60008DA")]
		[Address(RVA = "0x4E3AE0", Offset = "0x4E2EE0", VA = "0x104E3AE0")]
		public static SqlDecimal operator *(SqlDecimal x, SqlDecimal y)
		{
			return default(SqlDecimal);
		}

		/// <summary>The division operator calculates the results of dividing the first <see cref="T:System.Data.SqlTypes.SqlDecimal" /> operand by the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property contains the results of the division.</returns>
		// Token: 0x060008DB RID: 2267 RVA: 0x000053CC File Offset: 0x000035CC
		[Token(Token = "0x60008DB")]
		[Address(RVA = "0x4E2F40", Offset = "0x4E2340", VA = "0x104E2F40")]
		public static SqlDecimal operator /(SqlDecimal x, SqlDecimal y)
		{
			return default(SqlDecimal);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlByte" /> structure to <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlByte" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property equals the <see cref="P:System.Data.SqlTypes.SqlByte.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlByte" /> parameter.</returns>
		// Token: 0x060008DC RID: 2268 RVA: 0x000053E4 File Offset: 0x000035E4
		[Token(Token = "0x60008DC")]
		[Address(RVA = "0x4E3860", Offset = "0x4E2C60", VA = "0x104E3860")]
		public static implicit operator SqlDecimal(SqlByte x)
		{
			return default(SqlDecimal);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure to <see cref="T:System.Data.SqlTypes.SqlDecimal" /></summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlInt16" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property equals the <see cref="P:System.Data.SqlTypes.SqlInt16.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlInt16" /> parameter.</returns>
		// Token: 0x060008DD RID: 2269 RVA: 0x000053FC File Offset: 0x000035FC
		[Token(Token = "0x60008DD")]
		[Address(RVA = "0x4E3620", Offset = "0x4E2A20", VA = "0x104E3620")]
		public static implicit operator SqlDecimal(SqlInt16 x)
		{
			return default(SqlDecimal);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure to <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlInt32" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property is equal to the <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlInt32" /> parameter.</returns>
		// Token: 0x060008DE RID: 2270 RVA: 0x00005414 File Offset: 0x00003614
		[Token(Token = "0x60008DE")]
		[Address(RVA = "0x4E36D0", Offset = "0x4E2AD0", VA = "0x104E36D0")]
		public static implicit operator SqlDecimal(SqlInt32 x)
		{
			return default(SqlDecimal);
		}

		/// <summary>Converts the supplied <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure to SqlDecimal.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> equals the <see cref="P:System.Data.SqlTypes.SqlInt64.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlInt64" /> parameter.</returns>
		// Token: 0x060008DF RID: 2271 RVA: 0x0000542C File Offset: 0x0000362C
		[Token(Token = "0x60008DF")]
		[Address(RVA = "0x4E3960", Offset = "0x4E2D60", VA = "0x104E3960")]
		public static implicit operator SqlDecimal(SqlInt64 x)
		{
			return default(SqlDecimal);
		}

		/// <summary>Converts the <see cref="T:System.Data.SqlTypes.SqlMoney" /> operand to <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</summary>
		/// <param name="x">The <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure to be converted.</param>
		/// <returns>A new <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure whose <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> equals the <see cref="P:System.Data.SqlTypes.SqlMoney.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlMoney" /> parameter.</returns>
		// Token: 0x060008E0 RID: 2272 RVA: 0x00005444 File Offset: 0x00003644
		[Token(Token = "0x60008E0")]
		[Address(RVA = "0x4E37A0", Offset = "0x4E2BA0", VA = "0x104E37A0")]
		public static implicit operator SqlDecimal(SqlMoney x)
		{
			return default(SqlDecimal);
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008E1")]
		[Address(RVA = "0x4E1B40", Offset = "0x4E0F40", VA = "0x104E1B40")]
		private static void ZeroToMaxLen(uint[] rgulData, int cUI4sCur)
		{
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x0000545C File Offset: 0x0000365C
		[Token(Token = "0x60008E2")]
		[Address(RVA = "0x4DF4B0", Offset = "0x4DE8B0", VA = "0x104DF4B0")]
		private bool FZero()
		{
			return default(bool);
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x00005474 File Offset: 0x00003674
		[Token(Token = "0x60008E3")]
		[Address(RVA = "0x4DF420", Offset = "0x4DE820", VA = "0x104DF420")]
		private bool FGt10_38()
		{
			return default(bool);
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x0000548C File Offset: 0x0000368C
		[Token(Token = "0x60008E4")]
		[Address(RVA = "0x4DF460", Offset = "0x4DE860", VA = "0x104DF460")]
		private bool FGt10_38(uint[] rglData)
		{
			return default(bool);
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x000054A4 File Offset: 0x000036A4
		[Token(Token = "0x60008E5")]
		[Address(RVA = "0x4DE260", Offset = "0x4DD660", VA = "0x104DE260")]
		private static byte BGetPrecUI4(uint value)
		{
			return 0;
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x000054BC File Offset: 0x000036BC
		[Token(Token = "0x60008E6")]
		[Address(RVA = "0x4DE420", Offset = "0x4DD820", VA = "0x104DE420")]
		private static byte BGetPrecUI8(ulong dwlVal)
		{
			return 0;
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008E7")]
		[Address(RVA = "0x4DDD40", Offset = "0x4DD140", VA = "0x104DDD40")]
		private void AddULong(uint ulAdd)
		{
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008E8")]
		[Address(RVA = "0x4E06F0", Offset = "0x4DFAF0", VA = "0x104E06F0")]
		private void MultByULong(uint uiMultiplier)
		{
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x000054D4 File Offset: 0x000036D4
		[Token(Token = "0x60008E9")]
		[Address(RVA = "0x4DF000", Offset = "0x4DE400", VA = "0x104DF000")]
		private uint DivByULong(uint iDivisor)
		{
			return 0U;
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008EA")]
		[Address(RVA = "0x4DDF80", Offset = "0x4DD380", VA = "0x104DDF80")]
		internal void AdjustScale(int digits, bool fRound)
		{
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x000054EC File Offset: 0x000036EC
		[Token(Token = "0x60008EB")]
		[Address(RVA = "0x4DF690", Offset = "0x4DEA90", VA = "0x104DF690")]
		private int LAbsCmp(SqlDecimal snumOp)
		{
			return 0;
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008EC")]
		[Address(RVA = "0x4E0550", Offset = "0x4DF950", VA = "0x104E0550")]
		private static void MpMove(uint[] rgulS, int ciulS, uint[] rgulD, out int ciulD)
		{
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008ED")]
		[Address(RVA = "0x4E06B0", Offset = "0x4DFAB0", VA = "0x104E06B0")]
		private static void MpSet(uint[] rgulD, out int ciulD, uint iulN)
		{
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008EE")]
		[Address(RVA = "0x4E0670", Offset = "0x4DFA70", VA = "0x104E0670")]
		private static void MpNormalize(uint[] rgulU, ref int ciulU)
		{
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008EF")]
		[Address(RVA = "0x4E05B0", Offset = "0x4DF9B0", VA = "0x104E05B0")]
		private static void MpMul1(uint[] piulD, ref int ciulD, uint iulX)
		{
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008F0")]
		[Address(RVA = "0x4DF8B0", Offset = "0x4DECB0", VA = "0x104DF8B0")]
		private static void MpDiv1(uint[] rgulU, ref int ciulU, uint iulD, out uint iulR)
		{
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x00005504 File Offset: 0x00003704
		[Token(Token = "0x60008F1")]
		[Address(RVA = "0x4DEFF0", Offset = "0x4DE3F0", VA = "0x104DEFF0")]
		internal static ulong DWL(uint lo, uint hi)
		{
			return 0UL;
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x0000551C File Offset: 0x0000371C
		[Token(Token = "0x60008F2")]
		[Address(RVA = "0x3DFAA0", Offset = "0x3DEEA0", VA = "0x103DFAA0")]
		private static uint HI(ulong x)
		{
			return 0U;
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x00005534 File Offset: 0x00003734
		[Token(Token = "0x60008F3")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
		private static uint LO(ulong x)
		{
			return 0U;
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008F4")]
		[Address(RVA = "0x4DF990", Offset = "0x4DED90", VA = "0x104DF990")]
		private static void MpDiv(uint[] rgulU, int ciulU, uint[] rgulD, int ciulD, uint[] rgulQ, out int ciulQ, uint[] rgulR, out int ciulR)
		{
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x0000554C File Offset: 0x0000374C
		[Token(Token = "0x60008F5")]
		[Address(RVA = "0x4DEB40", Offset = "0x4DDF40", VA = "0x104DEB40")]
		private EComparison CompareNm(SqlDecimal snumOp)
		{
			return EComparison.LT;
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60008F6")]
		[Address(RVA = "0x4DEA80", Offset = "0x4DDE80", VA = "0x104DEA80")]
		private static void CheckValidPrecScale(byte bPrec, byte bScale)
		{
		}

		/// <summary>Performs a logical comparison of the two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> operands to determine whether they are equal.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the two instances are equal or <see cref="F:System.Data.SqlTypes.SqlBoolean.False" /> if the two instances are not equal. If either instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x060008F7 RID: 2295 RVA: 0x00005564 File Offset: 0x00003764
		[Token(Token = "0x60008F7")]
		[Address(RVA = "0x4E3460", Offset = "0x4E2860", VA = "0x104E3460")]
		public static SqlBoolean operator ==(SqlDecimal x, SqlDecimal y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Performs a logical comparison of two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structures to determine whether the first is less than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x060008F8 RID: 2296 RVA: 0x0000557C File Offset: 0x0000377C
		[Token(Token = "0x60008F8")]
		[Address(RVA = "0x4E3A00", Offset = "0x4E2E00", VA = "0x104E3A00")]
		public static SqlBoolean operator <(SqlDecimal x, SqlDecimal y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Performs a logical comparison of two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structures to determine whether the first is greater than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x060008F9 RID: 2297 RVA: 0x00005594 File Offset: 0x00003794
		[Token(Token = "0x60008F9")]
		[Address(RVA = "0x4E3540", Offset = "0x4E2940", VA = "0x104E3540")]
		public static SqlBoolean operator >(SqlDecimal x, SqlDecimal y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Performs a logical comparison of two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structures to determine whether the first is less than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x060008FA RID: 2298 RVA: 0x000055AC File Offset: 0x000037AC
		[Token(Token = "0x60008FA")]
		[Address(RVA = "0x4DF840", Offset = "0x4DEC40", VA = "0x104DF840")]
		public static SqlBoolean LessThan(SqlDecimal x, SqlDecimal y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Performs a logical comparison of two <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structures to determine whether the first is greater than the second.</summary>
		/// <param name="x">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <param name="y">A <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</param>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlBoolean" /> that is <see cref="F:System.Data.SqlTypes.SqlBoolean.True" /> if the first instance is less than the second instance. Otherwise, <see cref="F:System.Data.SqlTypes.SqlBoolean.False" />. If either instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" /> is null, the <see cref="P:System.Data.SqlTypes.SqlBoolean.Value" /> of the <see cref="T:System.Data.SqlTypes.SqlBoolean" /> will be <see cref="F:System.Data.SqlTypes.SqlBoolean.Null" />.</returns>
		// Token: 0x060008FB RID: 2299 RVA: 0x000055C4 File Offset: 0x000037C4
		[Token(Token = "0x60008FB")]
		[Address(RVA = "0x4DF620", Offset = "0x4DEA20", VA = "0x104DF620")]
		public static SqlBoolean GreaterThan(SqlDecimal x, SqlDecimal y)
		{
			return default(SqlBoolean);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to <see cref="T:System.Data.SqlTypes.SqlDouble" />.</summary>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlDouble" /> structure with the same value as this instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</returns>
		// Token: 0x060008FC RID: 2300 RVA: 0x000055DC File Offset: 0x000037DC
		[Token(Token = "0x60008FC")]
		[Address(RVA = "0x4E14D0", Offset = "0x4E08D0", VA = "0x104E14D0")]
		public SqlDouble ToSqlDouble()
		{
			return default(SqlDouble);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to <see cref="T:System.Data.SqlTypes.SqlInt64" />.</summary>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlInt64" /> structure with the same value as this instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</returns>
		// Token: 0x060008FD RID: 2301 RVA: 0x000055F4 File Offset: 0x000037F4
		[Token(Token = "0x60008FD")]
		[Address(RVA = "0x4E1550", Offset = "0x4E0950", VA = "0x104E1550")]
		public SqlInt64 ToSqlInt64()
		{
			return default(SqlInt64);
		}

		/// <summary>Converts this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure to <see cref="T:System.Data.SqlTypes.SqlMoney" />.</summary>
		/// <returns>A <see cref="T:System.Data.SqlTypes.SqlMoney" /> structure with the same value as this instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" />.</returns>
		// Token: 0x060008FE RID: 2302 RVA: 0x0000560C File Offset: 0x0000380C
		[Token(Token = "0x60008FE")]
		[Address(RVA = "0x4E15D0", Offset = "0x4E09D0", VA = "0x104E15D0")]
		public SqlMoney ToSqlMoney()
		{
			return default(SqlMoney);
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x00005624 File Offset: 0x00003824
		[Token(Token = "0x60008FF")]
		[Address(RVA = "0x4DEA70", Offset = "0x4DDE70", VA = "0x104DEA70")]
		private static char ChFromDigit(uint uiDigit)
		{
			return '\0';
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000900")]
		[Address(RVA = "0x4E0FD0", Offset = "0x4E03D0", VA = "0x104E0FD0")]
		private void StoreFromWorkingArray(uint[] rguiData)
		{
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000901")]
		[Address(RVA = "0x4E0F50", Offset = "0x4E0350", VA = "0x104E0F50")]
		private void SetToZero()
		{
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> instance to the supplied <see cref="T:System.Object" /> and returns an indication of their relative values.</summary>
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
		// Token: 0x06000902 RID: 2306 RVA: 0x0000563C File Offset: 0x0000383C
		[Token(Token = "0x6000902")]
		[Address(RVA = "0x4DED70", Offset = "0x4DE170", VA = "0x104DED70", Slot = "5")]
		public int CompareTo(object value)
		{
			return 0;
		}

		/// <summary>Compares this <see cref="T:System.Data.SqlTypes.SqlDecimal" /> instance to the supplied <see cref="T:System.Data.SqlTypes.SqlDecimal" /> object and returns an indication of their relative values.</summary>
		/// <param name="value">The <see cref="T:System.Data.SqlTypes.SqlDecimal" /> to be compared.</param>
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
		// Token: 0x06000903 RID: 2307 RVA: 0x00005654 File Offset: 0x00003854
		[Token(Token = "0x6000903")]
		[Address(RVA = "0x4DEE70", Offset = "0x4DE270", VA = "0x104DEE70")]
		public int CompareTo(SqlDecimal value)
		{
			return 0;
		}

		/// <summary>Compares the supplied <see cref="T:System.Object" /> parameter to the <see cref="P:System.Data.SqlTypes.SqlDecimal.Value" /> property of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> instance.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to be compared.</param>
		/// <returns>
		///   <see langword="true" /> if object is an instance of <see cref="T:System.Data.SqlTypes.SqlDecimal" /> and the two are equal. Otherwise, <see langword="false" />.</returns>
		// Token: 0x06000904 RID: 2308 RVA: 0x0000566C File Offset: 0x0000386C
		[Token(Token = "0x6000904")]
		[Address(RVA = "0x4DF220", Offset = "0x4DE620", VA = "0x104DF220", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000905 RID: 2309 RVA: 0x00005684 File Offset: 0x00003884
		[Token(Token = "0x6000905")]
		[Address(RVA = "0x4DF4D0", Offset = "0x4DE8D0", VA = "0x104DF4D0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>An <see langword="XmlSchema" />.</returns>
		// Token: 0x06000906 RID: 2310 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000906")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="reader">
		///   <see langword="XmlReader" />
		/// </param>
		// Token: 0x06000907 RID: 2311 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000907")]
		[Address(RVA = "0x4E1050", Offset = "0x4E0450", VA = "0x104E1050", Slot = "7")]
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="writer">
		///   <see langword="XmlWriter" />
		/// </param>
		// Token: 0x06000908 RID: 2312 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000908")]
		[Address(RVA = "0x4E11C0", Offset = "0x4E05C0", VA = "0x104E11C0", Slot = "8")]
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="schemaSet">A <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</param>
		/// <returns>A <see langword="string" /> value that indicates the XSD of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</returns>
		// Token: 0x06000909 RID: 2313 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000909")]
		[Address(RVA = "0x4DF5D0", Offset = "0x4DE9D0", VA = "0x104DF5D0")]
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return null;
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600090A")]
		[Address(RVA = "0x4E1BF0", Offset = "0x4E0FF0", VA = "0x104E1BF0")]
		static SqlDecimal()
		{
		}

		// Token: 0x04000362 RID: 866
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000362")]
		internal byte _bStatus;

		// Token: 0x04000363 RID: 867
		[FieldOffset(Offset = "0x1")]
		[Token(Token = "0x4000363")]
		internal byte _bLen;

		// Token: 0x04000364 RID: 868
		[FieldOffset(Offset = "0x2")]
		[Token(Token = "0x4000364")]
		internal byte _bPrec;

		// Token: 0x04000365 RID: 869
		[FieldOffset(Offset = "0x3")]
		[Token(Token = "0x4000365")]
		internal byte _bScale;

		// Token: 0x04000366 RID: 870
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000366")]
		internal uint _data1;

		// Token: 0x04000367 RID: 871
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000367")]
		internal uint _data2;

		// Token: 0x04000368 RID: 872
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000368")]
		internal uint _data3;

		// Token: 0x04000369 RID: 873
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000369")]
		internal uint _data4;

		// Token: 0x0400036A RID: 874
		[Token(Token = "0x400036A")]
		private static readonly byte s_NUMERIC_MAX_PRECISION;

		/// <summary>A constant representing the largest possible value for the <see cref="P:System.Data.SqlTypes.SqlDecimal.Precision" /> property.</summary>
		// Token: 0x0400036B RID: 875
		[Token(Token = "0x400036B")]
		public static readonly byte MaxPrecision;

		/// <summary>A constant representing the maximum value for the <see cref="P:System.Data.SqlTypes.SqlDecimal.Scale" /> property.</summary>
		// Token: 0x0400036C RID: 876
		[Token(Token = "0x400036C")]
		public static readonly byte MaxScale;

		// Token: 0x0400036D RID: 877
		[Token(Token = "0x400036D")]
		private static readonly byte s_bNullMask;

		// Token: 0x0400036E RID: 878
		[Token(Token = "0x400036E")]
		private static readonly byte s_bIsNull;

		// Token: 0x0400036F RID: 879
		[Token(Token = "0x400036F")]
		private static readonly byte s_bNotNull;

		// Token: 0x04000370 RID: 880
		[Token(Token = "0x4000370")]
		private static readonly byte s_bReverseNullMask;

		// Token: 0x04000371 RID: 881
		[Token(Token = "0x4000371")]
		private static readonly byte s_bSignMask;

		// Token: 0x04000372 RID: 882
		[Token(Token = "0x4000372")]
		private static readonly byte s_bPositive;

		// Token: 0x04000373 RID: 883
		[Token(Token = "0x4000373")]
		private static readonly byte s_bNegative;

		// Token: 0x04000374 RID: 884
		[Token(Token = "0x4000374")]
		private static readonly byte s_bReverseSignMask;

		// Token: 0x04000375 RID: 885
		[Token(Token = "0x4000375")]
		private static readonly uint s_uiZero;

		// Token: 0x04000376 RID: 886
		[Token(Token = "0x4000376")]
		private static readonly int s_cNumeMax;

		// Token: 0x04000377 RID: 887
		[Token(Token = "0x4000377")]
		private static readonly long s_lInt32Base;

		// Token: 0x04000378 RID: 888
		[Token(Token = "0x4000378")]
		private static readonly ulong s_ulInt32Base;

		// Token: 0x04000379 RID: 889
		[Token(Token = "0x4000379")]
		private static readonly ulong s_ulInt32BaseForMod;

		// Token: 0x0400037A RID: 890
		[Token(Token = "0x400037A")]
		internal static readonly ulong s_llMax;

		// Token: 0x0400037B RID: 891
		[Token(Token = "0x400037B")]
		private static readonly uint s_ulBase10;

		// Token: 0x0400037C RID: 892
		[Token(Token = "0x400037C")]
		private static readonly double s_DUINT_BASE;

		// Token: 0x0400037D RID: 893
		[Token(Token = "0x400037D")]
		private static readonly double s_DUINT_BASE2;

		// Token: 0x0400037E RID: 894
		[Token(Token = "0x400037E")]
		private static readonly double s_DUINT_BASE3;

		// Token: 0x0400037F RID: 895
		[Token(Token = "0x400037F")]
		private static readonly double s_DMAX_NUME;

		// Token: 0x04000380 RID: 896
		[Token(Token = "0x4000380")]
		private static readonly uint s_DBL_DIG;

		// Token: 0x04000381 RID: 897
		[Token(Token = "0x4000381")]
		private static readonly byte s_cNumeDivScaleMin;

		// Token: 0x04000382 RID: 898
		[Token(Token = "0x4000382")]
		private static readonly uint[] s_rgulShiftBase;

		// Token: 0x04000383 RID: 899
		[Token(Token = "0x4000383")]
		private static readonly uint[] s_decimalHelpersLo;

		// Token: 0x04000384 RID: 900
		[Token(Token = "0x4000384")]
		private static readonly uint[] s_decimalHelpersMid;

		// Token: 0x04000385 RID: 901
		[Token(Token = "0x4000385")]
		private static readonly uint[] s_decimalHelpersHi;

		// Token: 0x04000386 RID: 902
		[Token(Token = "0x4000386")]
		private static readonly uint[] s_decimalHelpersHiHi;

		// Token: 0x04000387 RID: 903
		[Token(Token = "0x4000387")]
		private static readonly byte[] s_rgCLenFromPrec;

		// Token: 0x04000388 RID: 904
		[Token(Token = "0x4000388")]
		private static readonly uint s_ulT1;

		// Token: 0x04000389 RID: 905
		[Token(Token = "0x4000389")]
		private static readonly uint s_ulT2;

		// Token: 0x0400038A RID: 906
		[Token(Token = "0x400038A")]
		private static readonly uint s_ulT3;

		// Token: 0x0400038B RID: 907
		[Token(Token = "0x400038B")]
		private static readonly uint s_ulT4;

		// Token: 0x0400038C RID: 908
		[Token(Token = "0x400038C")]
		private static readonly uint s_ulT5;

		// Token: 0x0400038D RID: 909
		[Token(Token = "0x400038D")]
		private static readonly uint s_ulT6;

		// Token: 0x0400038E RID: 910
		[Token(Token = "0x400038E")]
		private static readonly uint s_ulT7;

		// Token: 0x0400038F RID: 911
		[Token(Token = "0x400038F")]
		private static readonly uint s_ulT8;

		// Token: 0x04000390 RID: 912
		[Token(Token = "0x4000390")]
		private static readonly uint s_ulT9;

		// Token: 0x04000391 RID: 913
		[Token(Token = "0x4000391")]
		private static readonly ulong s_dwlT10;

		// Token: 0x04000392 RID: 914
		[Token(Token = "0x4000392")]
		private static readonly ulong s_dwlT11;

		// Token: 0x04000393 RID: 915
		[Token(Token = "0x4000393")]
		private static readonly ulong s_dwlT12;

		// Token: 0x04000394 RID: 916
		[Token(Token = "0x4000394")]
		private static readonly ulong s_dwlT13;

		// Token: 0x04000395 RID: 917
		[Token(Token = "0x4000395")]
		private static readonly ulong s_dwlT14;

		// Token: 0x04000396 RID: 918
		[Token(Token = "0x4000396")]
		private static readonly ulong s_dwlT15;

		// Token: 0x04000397 RID: 919
		[Token(Token = "0x4000397")]
		private static readonly ulong s_dwlT16;

		// Token: 0x04000398 RID: 920
		[Token(Token = "0x4000398")]
		private static readonly ulong s_dwlT17;

		// Token: 0x04000399 RID: 921
		[Token(Token = "0x4000399")]
		private static readonly ulong s_dwlT18;

		// Token: 0x0400039A RID: 922
		[Token(Token = "0x400039A")]
		private static readonly ulong s_dwlT19;

		/// <summary>Represents a <see cref="T:System.DBNull" /> that can be assigned to this instance of the <see cref="T:System.Data.SqlTypes.SqlDecimal" /> class.</summary>
		// Token: 0x0400039B RID: 923
		[Token(Token = "0x400039B")]
		public static readonly SqlDecimal Null;

		/// <summary>A constant representing the minimum value for a <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</summary>
		// Token: 0x0400039C RID: 924
		[Token(Token = "0x400039C")]
		public static readonly SqlDecimal MinValue;

		/// <summary>A constant representing the maximum value of a <see cref="T:System.Data.SqlTypes.SqlDecimal" /> structure.</summary>
		// Token: 0x0400039D RID: 925
		[Token(Token = "0x400039D")]
		public static readonly SqlDecimal MaxValue;
	}
}
