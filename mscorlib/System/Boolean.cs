using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a Boolean (<see langword="true" /> or <see langword="false" />) value.</summary>
	// Token: 0x020000B8 RID: 184
	[Token(Token = "0x20000B8")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public struct Boolean : IComparable, IConvertible, IComparable<bool>, IEquatable<bool>
	{
		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A hash code for the current <see cref="T:System.Boolean" />.</returns>
		// Token: 0x06000504 RID: 1284 RVA: 0x000041A0 File Offset: 0x000023A0
		[Token(Token = "0x6000504")]
		[Address(RVA = "0x995A00", Offset = "0x994E00", VA = "0x10995A00", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Converts the value of this instance to its equivalent string representation (either "True" or "False").</summary>
		/// <returns>"True" (the value of the <see cref="F:System.Boolean.TrueString" /> property) if the value of this instance is <see langword="true" />, or "False" (the value of the <see cref="F:System.Boolean.FalseString" /> property) if the value of this instance is <see langword="false" />.</returns>
		// Token: 0x06000505 RID: 1285 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000505")]
		[Address(RVA = "0x996140", Offset = "0x995540", VA = "0x10996140", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Converts the value of this instance to its equivalent string representation (either "True" or "False").</summary>
		/// <param name="provider">(Reserved) An <see cref="T:System.IFormatProvider" /> object.</param>
		/// <returns>
		///   <see cref="F:System.Boolean.TrueString" /> if the value of this instance is <see langword="true" />, or <see cref="F:System.Boolean.FalseString" /> if the value of this instance is <see langword="false" />.</returns>
		// Token: 0x06000506 RID: 1286 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000506")]
		[Address(RVA = "0x996100", Offset = "0x995500", VA = "0x10996100", Slot = "20")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare to this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is a <see cref="T:System.Boolean" /> and has the same value as this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000507 RID: 1287 RVA: 0x000041B8 File Offset: 0x000023B8
		[Token(Token = "0x6000507")]
		[Address(RVA = "0x995980", Offset = "0x994D80", VA = "0x10995980", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether this instance is equal to a specified <see cref="T:System.Boolean" /> object.</summary>
		/// <param name="obj">A <see cref="T:System.Boolean" /> value to compare to this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> has the same value as this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000508 RID: 1288 RVA: 0x000041D0 File Offset: 0x000023D0
		[Token(Token = "0x6000508")]
		[Address(RVA = "0x9959F0", Offset = "0x994DF0", VA = "0x109959F0", Slot = "23")]
		public bool Equals(bool obj)
		{
			return default(bool);
		}

		/// <summary>Compares this instance to a specified object and returns an integer that indicates their relationship to one another.</summary>
		/// <param name="obj">An object to compare to this instance, or <see langword="null" />.</param>
		/// <returns>A signed integer that indicates the relative order of this instance and <paramref name="obj" />.  
		///   Return Value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///   This instance is <see langword="false" /> and <paramref name="obj" /> is <see langword="true" />.  
		///
		///   Zero  
		///
		///   This instance and <paramref name="obj" /> are equal (either both are <see langword="true" /> or both are <see langword="false" />).  
		///
		///   Greater than zero  
		///
		///   This instance is <see langword="true" /> and <paramref name="obj" /> is <see langword="false" />.  
		///
		///  -or-  
		///
		///  <paramref name="obj" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="obj" /> is not a <see cref="T:System.Boolean" />.</exception>
		// Token: 0x06000509 RID: 1289 RVA: 0x000041E8 File Offset: 0x000023E8
		[Token(Token = "0x6000509")]
		[Address(RVA = "0x9958C0", Offset = "0x994CC0", VA = "0x109958C0", Slot = "4")]
		public int CompareTo(object obj)
		{
			return 0;
		}

		/// <summary>Compares this instance to a specified <see cref="T:System.Boolean" /> object and returns an integer that indicates their relationship to one another.</summary>
		/// <param name="value">A <see cref="T:System.Boolean" /> object to compare to this instance.</param>
		/// <returns>A signed integer that indicates the relative values of this instance and <paramref name="value" />.  
		///   Return Value  
		///
		///   Condition  
		///
		///   Less than zero  
		///
		///   This instance is <see langword="false" /> and <paramref name="value" /> is <see langword="true" />.  
		///
		///   Zero  
		///
		///   This instance and <paramref name="value" /> are equal (either both are <see langword="true" /> or both are <see langword="false" />).  
		///
		///   Greater than zero  
		///
		///   This instance is <see langword="true" /> and <paramref name="value" /> is <see langword="false" />.</returns>
		// Token: 0x0600050A RID: 1290 RVA: 0x00004200 File Offset: 0x00002400
		[Token(Token = "0x600050A")]
		[Address(RVA = "0x9958A0", Offset = "0x994CA0", VA = "0x109958A0", Slot = "22")]
		public int CompareTo(bool value)
		{
			return 0;
		}

		/// <summary>Converts the specified string representation of a logical value to its <see cref="T:System.Boolean" /> equivalent.</summary>
		/// <param name="value">A string containing the value to convert.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is equivalent to <see cref="F:System.Boolean.TrueString" />; <see langword="false" /> if <paramref name="value" /> is equivalent to <see cref="F:System.Boolean.FalseString" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="value" /> is not equivalent to <see cref="F:System.Boolean.TrueString" /> or <see cref="F:System.Boolean.FalseString" />.</exception>
		// Token: 0x0600050B RID: 1291 RVA: 0x00004218 File Offset: 0x00002418
		[Token(Token = "0x600050B")]
		[Address(RVA = "0x995A10", Offset = "0x994E10", VA = "0x10995A10")]
		public static bool Parse(string value)
		{
			return default(bool);
		}

		/// <summary>Tries to convert the specified string representation of a logical value to its <see cref="T:System.Boolean" /> equivalent. A return value indicates whether the conversion succeeded or failed.</summary>
		/// <param name="value">A string containing the value to convert.</param>
		/// <param name="result">When this method returns, if the conversion succeeded, contains <see langword="true" /> if <paramref name="value" /> is equal to <see cref="F:System.Boolean.TrueString" /> or <see langword="false" /> if <paramref name="value" /> is equal to <see cref="F:System.Boolean.FalseString" />. If the conversion failed, contains <see langword="false" />. The conversion fails if <paramref name="value" /> is <see langword="null" /> or is not equal to the value of either the <see cref="F:System.Boolean.TrueString" /> or <see cref="F:System.Boolean.FalseString" /> field.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> was converted successfully; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600050C RID: 1292 RVA: 0x00004230 File Offset: 0x00002430
		[Token(Token = "0x600050C")]
		[Address(RVA = "0x996290", Offset = "0x995690", VA = "0x10996290")]
		public static bool TryParse(string value, out bool result)
		{
			return default(bool);
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600050D")]
		[Address(RVA = "0x996180", Offset = "0x995580", VA = "0x10996180")]
		private static string TrimWhiteSpaceAndNull(string value)
		{
			return null;
		}

		/// <summary>Returns the type code for the <see cref="T:System.Boolean" /> value type.</summary>
		/// <returns>The enumerated constant <see cref="F:System.TypeCode.Boolean" />.</returns>
		// Token: 0x0600050E RID: 1294 RVA: 0x00004248 File Offset: 0x00002448
		[Token(Token = "0x600050E")]
		[Address(RVA = "0x212720", Offset = "0x211B20", VA = "0x10212720", Slot = "5")]
		public TypeCode GetTypeCode()
		{
			return TypeCode.Empty;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToBoolean(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>
		///   <see langword="true" /> or <see langword="false" />.</returns>
		// Token: 0x0600050F RID: 1295 RVA: 0x00004260 File Offset: 0x00002460
		[Token(Token = "0x600050F")]
		[Address(RVA = "0x995AE0", Offset = "0x994EE0", VA = "0x10995AE0", Slot = "6")]
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return default(bool);
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>This conversion is not supported. No value is returned.</returns>
		/// <exception cref="T:System.InvalidCastException">You attempt to convert a <see cref="T:System.Boolean" /> value to a <see cref="T:System.Char" /> value. This conversion is not supported.</exception>
		// Token: 0x06000510 RID: 1296 RVA: 0x00004278 File Offset: 0x00002478
		[Token(Token = "0x6000510")]
		[Address(RVA = "0x995B50", Offset = "0x994F50", VA = "0x10995B50", Slot = "7")]
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return '\0';
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>1 if this instance is <see langword="true" />; otherwise, 0.</returns>
		// Token: 0x06000511 RID: 1297 RVA: 0x00004290 File Offset: 0x00002490
		[Token(Token = "0x6000511")]
		[Address(RVA = "0x995EA0", Offset = "0x9952A0", VA = "0x10995EA0", Slot = "8")]
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToByte(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>1 if the value of this instance is <see langword="true" />; otherwise, 0.</returns>
		// Token: 0x06000512 RID: 1298 RVA: 0x000042A8 File Offset: 0x000024A8
		[Token(Token = "0x6000512")]
		[Address(RVA = "0x995AF0", Offset = "0x994EF0", VA = "0x10995AF0", Slot = "9")]
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>1 if this instance is <see langword="true" />; otherwise, 0.</returns>
		// Token: 0x06000513 RID: 1299 RVA: 0x000042C0 File Offset: 0x000024C0
		[Token(Token = "0x6000513")]
		[Address(RVA = "0x995D80", Offset = "0x995180", VA = "0x10995D80", Slot = "10")]
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt16(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>1 if this instance is <see langword="true" />; otherwise, 0.</returns>
		// Token: 0x06000514 RID: 1300 RVA: 0x000042D8 File Offset: 0x000024D8
		[Token(Token = "0x6000514")]
		[Address(RVA = "0x995FE0", Offset = "0x9953E0", VA = "0x10995FE0", Slot = "11")]
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>1 if this instance is <see langword="true" />; otherwise, 0.</returns>
		// Token: 0x06000515 RID: 1301 RVA: 0x000042F0 File Offset: 0x000024F0
		[Token(Token = "0x6000515")]
		[Address(RVA = "0x995DE0", Offset = "0x9951E0", VA = "0x10995DE0", Slot = "12")]
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt32(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>1 if this instance is <see langword="true" />; otherwise, 0.</returns>
		// Token: 0x06000516 RID: 1302 RVA: 0x00004308 File Offset: 0x00002508
		[Token(Token = "0x6000516")]
		[Address(RVA = "0x996040", Offset = "0x995440", VA = "0x10996040", Slot = "13")]
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return 0U;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>1 if this instance is <see langword="true" />; otherwise, 0.</returns>
		// Token: 0x06000517 RID: 1303 RVA: 0x00004320 File Offset: 0x00002520
		[Token(Token = "0x6000517")]
		[Address(RVA = "0x995E40", Offset = "0x995240", VA = "0x10995E40", Slot = "14")]
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return 0L;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt64(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>1 if this instance is <see langword="true" />; otherwise, 0.</returns>
		// Token: 0x06000518 RID: 1304 RVA: 0x00004338 File Offset: 0x00002538
		[Token(Token = "0x6000518")]
		[Address(RVA = "0x9960A0", Offset = "0x9954A0", VA = "0x109960A0", Slot = "15")]
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return 0UL;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSingle(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>1 if this instance is <see langword="true" />; otherwise, 0.</returns>
		// Token: 0x06000519 RID: 1305 RVA: 0x00004350 File Offset: 0x00002550
		[Token(Token = "0x6000519")]
		[Address(RVA = "0x995F00", Offset = "0x995300", VA = "0x10995F00", Slot = "16")]
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return 0f;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDouble(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>1 if this instance is <see langword="true" />; otherwise, 0.</returns>
		// Token: 0x0600051A RID: 1306 RVA: 0x00004368 File Offset: 0x00002568
		[Token(Token = "0x600051A")]
		[Address(RVA = "0x995D20", Offset = "0x995120", VA = "0x10995D20", Slot = "17")]
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return 0.0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDecimal(System.IFormatProvider)" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>1 if this instance is <see langword="true" />; otherwise, 0.</returns>
		// Token: 0x0600051B RID: 1307 RVA: 0x00004380 File Offset: 0x00002580
		[Token(Token = "0x600051B")]
		[Address(RVA = "0x995CB0", Offset = "0x9950B0", VA = "0x10995CB0", Slot = "18")]
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return 0m;
		}

		/// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
		/// <param name="provider">This parameter is ignored.</param>
		/// <returns>This conversion is not supported. No value is returned.</returns>
		/// <exception cref="T:System.InvalidCastException">You attempt to convert a <see cref="T:System.Boolean" /> value to a <see cref="T:System.DateTime" /> value. This conversion is not supported.</exception>
		// Token: 0x0600051C RID: 1308 RVA: 0x00004398 File Offset: 0x00002598
		[Token(Token = "0x600051C")]
		[Address(RVA = "0x995C00", Offset = "0x995000", VA = "0x10995C00", Slot = "19")]
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			return default(DateTime);
		}

		/// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToType(System.Type,System.IFormatProvider)" />.</summary>
		/// <param name="type">The desired type.</param>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> implementation that supplies culture-specific information about the format of the returned value.</param>
		/// <returns>An object of the specified type, with a value that is equivalent to the value of this <see langword="Boolean" /> object.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The requested type conversion is not supported.</exception>
		// Token: 0x0600051D RID: 1309 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600051D")]
		[Address(RVA = "0x995F60", Offset = "0x995360", VA = "0x10995F60", Slot = "21")]
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600051E")]
		[Address(RVA = "0x996480", Offset = "0x995880", VA = "0x10996480")]
		static Boolean()
		{
		}

		// Token: 0x04000209 RID: 521
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000209")]
		private bool m_value;

		// Token: 0x0400020A RID: 522
		[Token(Token = "0x400020A")]
		internal const int True = 1;

		// Token: 0x0400020B RID: 523
		[Token(Token = "0x400020B")]
		internal const int False = 0;

		// Token: 0x0400020C RID: 524
		[Token(Token = "0x400020C")]
		internal const string TrueLiteral = "True";

		// Token: 0x0400020D RID: 525
		[Token(Token = "0x400020D")]
		internal const string FalseLiteral = "False";

		/// <summary>Represents the Boolean value <see langword="true" /> as a string. This field is read-only.</summary>
		// Token: 0x0400020E RID: 526
		[Token(Token = "0x400020E")]
		public static readonly string TrueString;

		/// <summary>Represents the Boolean value <see langword="false" /> as a string. This field is read-only.</summary>
		// Token: 0x0400020F RID: 527
		[Token(Token = "0x400020F")]
		public static readonly string FalseString;
	}
}
