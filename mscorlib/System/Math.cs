using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Provides constants and static methods for trigonometric, logarithmic, and other common mathematical functions.</summary>
	// Token: 0x0200010F RID: 271
	[Token(Token = "0x200010F")]
	public static class Math
	{
		/// <summary>Returns the angle whose cosine is the specified number.</summary>
		/// <param name="d">A number representing a cosine, where <paramref name="d" /> must be greater than or equal to -1, but less than or equal to 1.</param>
		/// <returns>An angle, θ, measured in radians, such that 0 ≤θ≤π  
		///  -or-  
		///  <see cref="F:System.Double.NaN" /> if <paramref name="d" /> &lt; -1 or <paramref name="d" /> &gt; 1 or <paramref name="d" /> equals <see cref="F:System.Double.NaN" />.</returns>
		// Token: 0x06000979 RID: 2425 RVA: 0x00008A60 File Offset: 0x00006C60
		[Token(Token = "0x6000979")]
		[Address(RVA = "0x8314F0", Offset = "0x8308F0", VA = "0x108314F0")]
		public static double Acos(double d)
		{
			return 0.0;
		}

		/// <summary>Returns the angle whose tangent is the specified number.</summary>
		/// <param name="d">A number representing a tangent.</param>
		/// <returns>An angle, θ, measured in radians, such that -π/2 ≤θ≤π/2.  
		///  -or-  
		///  <see cref="F:System.Double.NaN" /> if <paramref name="d" /> equals <see cref="F:System.Double.NaN" />, -π/2 rounded to double precision (-1.5707963267949) if <paramref name="d" /> equals <see cref="F:System.Double.NegativeInfinity" />, or π/2 rounded to double precision (1.5707963267949) if <paramref name="d" /> equals <see cref="F:System.Double.PositiveInfinity" />.</returns>
		// Token: 0x0600097A RID: 2426 RVA: 0x00008A78 File Offset: 0x00006C78
		[Token(Token = "0x600097A")]
		[Address(RVA = "0x831520", Offset = "0x830920", VA = "0x10831520")]
		public static double Atan(double d)
		{
			return 0.0;
		}

		/// <summary>Returns the angle whose tangent is the quotient of two specified numbers.</summary>
		/// <param name="y">The y coordinate of a point.</param>
		/// <param name="x">The x coordinate of a point.</param>
		/// <returns>An angle, θ, measured in radians, such that -π≤θ≤π, and tan(θ) = <paramref name="y" /> / <paramref name="x" />, where (<paramref name="x" />, <paramref name="y" />) is a point in the Cartesian plane. Observe the following:  
		///
		/// For (<paramref name="x" />, <paramref name="y" />) in quadrant 1, 0 &lt; θ &lt; π/2.  
		///
		/// For (<paramref name="x" />, <paramref name="y" />) in quadrant 2, π/2 &lt; θ≤π.  
		///
		/// For (<paramref name="x" />, <paramref name="y" />) in quadrant 3, -π &lt; θ &lt; -π/2.  
		///
		/// For (<paramref name="x" />, <paramref name="y" />) in quadrant 4, -π/2 &lt; θ &lt; 0.  
		///
		///
		///  For points on the boundaries of the quadrants, the return value is the following:  
		///
		/// If y is 0 and x is not negative, θ = 0.  
		///
		/// If y is 0 and x is negative, θ = π.  
		///
		/// If y is positive and x is 0, θ = π/2.  
		///
		/// If y is negative and x is 0, θ = -π/2.  
		///
		/// If y is 0 and x is 0, θ = 0.  
		///
		///
		///  If <paramref name="x" /> or <paramref name="y" /> is <see cref="F:System.Double.NaN" />, or if <paramref name="x" /> and <paramref name="y" /> are either <see cref="F:System.Double.PositiveInfinity" /> or <see cref="F:System.Double.NegativeInfinity" />, the method returns <see cref="F:System.Double.NaN" />.</returns>
		// Token: 0x0600097B RID: 2427 RVA: 0x00008A90 File Offset: 0x00006C90
		[Token(Token = "0x600097B")]
		[Address(RVA = "0x831510", Offset = "0x830910", VA = "0x10831510")]
		public static double Atan2(double y, double x)
		{
			return 0.0;
		}

		/// <summary>Returns the smallest integral value that is greater than or equal to the specified double-precision floating-point number.</summary>
		/// <param name="a">A double-precision floating-point number.</param>
		/// <returns>The smallest integral value that is greater than or equal to <paramref name="a" />. If <paramref name="a" /> is equal to <see cref="F:System.Double.NaN" />, <see cref="F:System.Double.NegativeInfinity" />, or <see cref="F:System.Double.PositiveInfinity" />, that value is returned. Note that this method returns a <see cref="T:System.Double" /> instead of an integral type.</returns>
		// Token: 0x0600097C RID: 2428 RVA: 0x00008AA8 File Offset: 0x00006CA8
		[Token(Token = "0x600097C")]
		[Address(RVA = "0x831540", Offset = "0x830940", VA = "0x10831540")]
		public static double Ceiling(double a)
		{
			return 0.0;
		}

		/// <summary>Returns the cosine of the specified angle.</summary>
		/// <param name="d">An angle, measured in radians.</param>
		/// <returns>The cosine of <paramref name="d" />. If <paramref name="d" /> is equal to <see cref="F:System.Double.NaN" />, <see cref="F:System.Double.NegativeInfinity" />, or <see cref="F:System.Double.PositiveInfinity" />, this method returns <see cref="F:System.Double.NaN" />.</returns>
		// Token: 0x0600097D RID: 2429 RVA: 0x00008AC0 File Offset: 0x00006CC0
		[Token(Token = "0x600097D")]
		[Address(RVA = "0x831560", Offset = "0x830960", VA = "0x10831560")]
		public static double Cos(double d)
		{
			return 0.0;
		}

		/// <summary>Returns the largest integral value less than or equal to the specified double-precision floating-point number.</summary>
		/// <param name="d">A double-precision floating-point number.</param>
		/// <returns>The largest integral value less than or equal to <paramref name="d" />. If <paramref name="d" /> is equal to <see cref="F:System.Double.NaN" />, <see cref="F:System.Double.NegativeInfinity" />, or <see cref="F:System.Double.PositiveInfinity" />, that value is returned.</returns>
		// Token: 0x0600097E RID: 2430 RVA: 0x00008AD8 File Offset: 0x00006CD8
		[Token(Token = "0x600097E")]
		[Address(RVA = "0x8315A0", Offset = "0x8309A0", VA = "0x108315A0")]
		public static double Floor(double d)
		{
			return 0.0;
		}

		/// <summary>Returns the sine of the specified angle.</summary>
		/// <param name="a">An angle, measured in radians.</param>
		/// <returns>The sine of <paramref name="a" />. If <paramref name="a" /> is equal to <see cref="F:System.Double.NaN" />, <see cref="F:System.Double.NegativeInfinity" />, or <see cref="F:System.Double.PositiveInfinity" />, this method returns <see cref="F:System.Double.NaN" />.</returns>
		// Token: 0x0600097F RID: 2431 RVA: 0x00008AF0 File Offset: 0x00006CF0
		[Token(Token = "0x600097F")]
		[Address(RVA = "0x831CE0", Offset = "0x8310E0", VA = "0x10831CE0")]
		public static double Sin(double a)
		{
			return 0.0;
		}

		/// <summary>Returns the tangent of the specified angle.</summary>
		/// <param name="a">An angle, measured in radians.</param>
		/// <returns>The tangent of <paramref name="a" />. If <paramref name="a" /> is equal to <see cref="F:System.Double.NaN" />, <see cref="F:System.Double.NegativeInfinity" />, or <see cref="F:System.Double.PositiveInfinity" />, this method returns <see cref="F:System.Double.NaN" />.</returns>
		// Token: 0x06000980 RID: 2432 RVA: 0x00008B08 File Offset: 0x00006D08
		[Token(Token = "0x6000980")]
		[Address(RVA = "0x831D40", Offset = "0x831140", VA = "0x10831D40")]
		public static double Tan(double a)
		{
			return 0.0;
		}

		/// <summary>Rounds a double-precision floating-point value to the nearest integral value, and rounds midpoint values to the nearest even number.</summary>
		/// <param name="a">A double-precision floating-point number to be rounded.</param>
		/// <returns>The integer nearest <paramref name="a" />. If the fractional component of <paramref name="a" /> is halfway between two integers, one of which is even and the other odd, then the even number is returned. Note that this method returns a <see cref="T:System.Double" /> instead of an integral type.</returns>
		// Token: 0x06000981 RID: 2433 RVA: 0x00008B20 File Offset: 0x00006D20
		[Token(Token = "0x6000981")]
		[Address(RVA = "0x831B60", Offset = "0x830F60", VA = "0x10831B60")]
		public static double Round(double a)
		{
			return 0.0;
		}

		/// <summary>Rounds a decimal value to the nearest integral value, and rounds midpoint values to the nearest even number.</summary>
		/// <param name="d">A decimal number to be rounded.</param>
		/// <returns>The integer nearest the <paramref name="d" /> parameter. If the fractional component of <paramref name="d" /> is halfway between two integers, one of which is even and the other odd, the even number is returned. Note that this method returns a <see cref="T:System.Decimal" /> instead of an integral type.</returns>
		/// <exception cref="T:System.OverflowException">The result is outside the range of a <see cref="T:System.Decimal" />.</exception>
		// Token: 0x06000982 RID: 2434 RVA: 0x00008B38 File Offset: 0x00006D38
		[Token(Token = "0x6000982")]
		[Address(RVA = "0x831C70", Offset = "0x831070", VA = "0x10831C70")]
		public static decimal Round(decimal d)
		{
			return 0m;
		}

		/// <summary>Returns the square root of a specified number.</summary>
		/// <param name="d">The number whose square root is to be found.</param>
		/// <returns>One of the values in the following table.  
		///  <paramref name="d" /> parameter  
		///
		///   Return value  
		///
		///   Zero or positive  
		///
		///   The positive square root of <paramref name="d" />.  
		///
		///   Negative  
		///
		///  <see cref="F:System.Double.NaN" /> Equals <see cref="F:System.Double.NaN" /><see cref="F:System.Double.NaN" /> Equals <see cref="F:System.Double.PositiveInfinity" /><see cref="F:System.Double.PositiveInfinity" /></returns>
		// Token: 0x06000983 RID: 2435 RVA: 0x00008B50 File Offset: 0x00006D50
		[Token(Token = "0x6000983")]
		[Address(RVA = "0x831D00", Offset = "0x831100", VA = "0x10831D00")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static double Sqrt(double d)
		{
			return 0.0;
		}

		/// <summary>Returns the natural (base <see langword="e" />) logarithm of a specified number.</summary>
		/// <param name="d">The number whose logarithm is to be found.</param>
		/// <returns>One of the values in the following table.  
		///  <paramref name="d" /> parameter  
		///
		///   Return value  
		///
		///   Positive  
		///
		///   The natural logarithm of <paramref name="d" />; that is, ln <paramref name="d" />, or log e <paramref name="d" /> Zero  
		///
		///  <see cref="F:System.Double.NegativeInfinity" /> Negative  
		///
		///  <see cref="F:System.Double.NaN" /> Equal to <see cref="F:System.Double.NaN" /><see cref="F:System.Double.NaN" /> Equal to <see cref="F:System.Double.PositiveInfinity" /><see cref="F:System.Double.PositiveInfinity" /></returns>
		// Token: 0x06000984 RID: 2436 RVA: 0x00008B68 File Offset: 0x00006D68
		[Token(Token = "0x6000984")]
		[Address(RVA = "0x831730", Offset = "0x830B30", VA = "0x10831730")]
		public static double Log(double d)
		{
			return 0.0;
		}

		/// <summary>Returns <see langword="e" /> raised to the specified power.</summary>
		/// <param name="d">A number specifying a power.</param>
		/// <returns>The number <see langword="e" /> raised to the power <paramref name="d" />. If <paramref name="d" /> equals <see cref="F:System.Double.NaN" /> or <see cref="F:System.Double.PositiveInfinity" />, that value is returned. If <paramref name="d" /> equals <see cref="F:System.Double.NegativeInfinity" />, 0 is returned.</returns>
		// Token: 0x06000985 RID: 2437 RVA: 0x00008B80 File Offset: 0x00006D80
		[Token(Token = "0x6000985")]
		[Address(RVA = "0x831580", Offset = "0x830980", VA = "0x10831580")]
		public static double Exp(double d)
		{
			return 0.0;
		}

		/// <summary>Returns a specified number raised to the specified power.</summary>
		/// <param name="x">A double-precision floating-point number to be raised to a power.</param>
		/// <param name="y">A double-precision floating-point number that specifies a power.</param>
		/// <returns>The number <paramref name="x" /> raised to the power <paramref name="y" />.</returns>
		// Token: 0x06000986 RID: 2438 RVA: 0x00008B98 File Offset: 0x00006D98
		[Token(Token = "0x6000986")]
		[Address(RVA = "0x831B30", Offset = "0x830F30", VA = "0x10831B30")]
		public static double Pow(double x, double y)
		{
			return 0.0;
		}

		/// <summary>Returns the absolute value of a 32-bit signed integer.</summary>
		/// <param name="value">A number that is greater than <see cref="F:System.Int32.MinValue" />, but less than or equal to <see cref="F:System.Int32.MaxValue" />.</param>
		/// <returns>A 32-bit signed integer, x, such that 0 ≤ x ≤<see cref="F:System.Int32.MaxValue" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> equals <see cref="F:System.Int32.MinValue" />.</exception>
		// Token: 0x06000987 RID: 2439 RVA: 0x00008BB0 File Offset: 0x00006DB0
		[Token(Token = "0x6000987")]
		[Address(RVA = "0x831420", Offset = "0x830820", VA = "0x10831420")]
		public static int Abs(int value)
		{
			return 0;
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x00008BC8 File Offset: 0x00006DC8
		[Token(Token = "0x6000988")]
		[Address(RVA = "0x8312D0", Offset = "0x8306D0", VA = "0x108312D0")]
		private static int AbsHelper(int value)
		{
			return 0;
		}

		/// <summary>Returns the absolute value of a 64-bit signed integer.</summary>
		/// <param name="value">A number that is greater than <see cref="F:System.Int64.MinValue" />, but less than or equal to <see cref="F:System.Int64.MaxValue" />.</param>
		/// <returns>A 64-bit signed integer, x, such that 0 ≤ x ≤<see cref="F:System.Int64.MaxValue" />.</returns>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="value" /> equals <see cref="F:System.Int64.MinValue" />.</exception>
		// Token: 0x06000989 RID: 2441 RVA: 0x00008BE0 File Offset: 0x00006DE0
		[Token(Token = "0x6000989")]
		[Address(RVA = "0x831340", Offset = "0x830740", VA = "0x10831340")]
		public static long Abs(long value)
		{
			return 0L;
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x00008BF8 File Offset: 0x00006DF8
		[Token(Token = "0x600098A")]
		[Address(RVA = "0x831250", Offset = "0x830650", VA = "0x10831250")]
		private static long AbsHelper(long value)
		{
			return 0L;
		}

		/// <summary>Returns the absolute value of a single-precision floating-point number.</summary>
		/// <param name="value">A number that is greater than or equal to <see cref="F:System.Single.MinValue" />, but less than or equal to <see cref="F:System.Single.MaxValue" />.</param>
		/// <returns>A single-precision floating-point number, x, such that 0 ≤ x ≤<see cref="F:System.Single.MaxValue" />.</returns>
		// Token: 0x0600098B RID: 2443 RVA: 0x00008C10 File Offset: 0x00006E10
		[Token(Token = "0x600098B")]
		[Address(RVA = "0x8314D0", Offset = "0x8308D0", VA = "0x108314D0")]
		public static float Abs(float value)
		{
			return 0f;
		}

		/// <summary>Returns the absolute value of a double-precision floating-point number.</summary>
		/// <param name="value">A number that is greater than or equal to <see cref="F:System.Double.MinValue" />, but less than or equal to <see cref="F:System.Double.MaxValue" />.</param>
		/// <returns>A double-precision floating-point number, x, such that 0 ≤ x ≤<see cref="F:System.Double.MaxValue" />.</returns>
		// Token: 0x0600098C RID: 2444 RVA: 0x00008C28 File Offset: 0x00006E28
		[Token(Token = "0x600098C")]
		[Address(RVA = "0x831400", Offset = "0x830800", VA = "0x10831400")]
		public static double Abs(double value)
		{
			return 0.0;
		}

		/// <summary>Returns the larger of two 8-bit signed integers.</summary>
		/// <param name="val1">The first of two 8-bit signed integers to compare.</param>
		/// <param name="val2">The second of two 8-bit signed integers to compare.</param>
		/// <returns>Parameter <paramref name="val1" /> or <paramref name="val2" />, whichever is larger.</returns>
		// Token: 0x0600098D RID: 2445 RVA: 0x00008C40 File Offset: 0x00006E40
		[Token(Token = "0x600098D")]
		[Address(RVA = "0x831810", Offset = "0x830C10", VA = "0x10831810")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x478E0", Offset = "0x46CE0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x478E0", Offset = "0x46CE0")]
		public static sbyte Max(sbyte val1, sbyte val2)
		{
			return 0;
		}

		/// <summary>Returns the larger of two 8-bit unsigned integers.</summary>
		/// <param name="val1">The first of two 8-bit unsigned integers to compare.</param>
		/// <param name="val2">The second of two 8-bit unsigned integers to compare.</param>
		/// <returns>Parameter <paramref name="val1" /> or <paramref name="val2" />, whichever is larger.</returns>
		// Token: 0x0600098E RID: 2446 RVA: 0x00008C58 File Offset: 0x00006E58
		[Token(Token = "0x600098E")]
		[Address(RVA = "0x831770", Offset = "0x830B70", VA = "0x10831770")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static byte Max(byte val1, byte val2)
		{
			return 0;
		}

		/// <summary>Returns the larger of two 16-bit signed integers.</summary>
		/// <param name="val1">The first of two 16-bit signed integers to compare.</param>
		/// <param name="val2">The second of two 16-bit signed integers to compare.</param>
		/// <returns>Parameter <paramref name="val1" /> or <paramref name="val2" />, whichever is larger.</returns>
		// Token: 0x0600098F RID: 2447 RVA: 0x00008C70 File Offset: 0x00006E70
		[Token(Token = "0x600098F")]
		[Address(RVA = "0x831920", Offset = "0x830D20", VA = "0x10831920")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static short Max(short val1, short val2)
		{
			return 0;
		}

		/// <summary>Returns the larger of two 16-bit unsigned integers.</summary>
		/// <param name="val1">The first of two 16-bit unsigned integers to compare.</param>
		/// <param name="val2">The second of two 16-bit unsigned integers to compare.</param>
		/// <returns>Parameter <paramref name="val1" /> or <paramref name="val2" />, whichever is larger.</returns>
		// Token: 0x06000990 RID: 2448 RVA: 0x00008C88 File Offset: 0x00006E88
		[Token(Token = "0x6000990")]
		[Address(RVA = "0x8317A0", Offset = "0x830BA0", VA = "0x108317A0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x47AC0", Offset = "0x46EC0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x47AC0", Offset = "0x46EC0")]
		public static ushort Max(ushort val1, ushort val2)
		{
			return 0;
		}

		/// <summary>Returns the larger of two 32-bit signed integers.</summary>
		/// <param name="val1">The first of two 32-bit signed integers to compare.</param>
		/// <param name="val2">The second of two 32-bit signed integers to compare.</param>
		/// <returns>Parameter <paramref name="val1" /> or <paramref name="val2" />, whichever is larger.</returns>
		// Token: 0x06000991 RID: 2449 RVA: 0x00008CA0 File Offset: 0x00006EA0
		[Token(Token = "0x6000991")]
		[Address(RVA = "0x8318A0", Offset = "0x830CA0", VA = "0x108318A0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static int Max(int val1, int val2)
		{
			return 0;
		}

		/// <summary>Returns the larger of two 32-bit unsigned integers.</summary>
		/// <param name="val1">The first of two 32-bit unsigned integers to compare.</param>
		/// <param name="val2">The second of two 32-bit unsigned integers to compare.</param>
		/// <returns>Parameter <paramref name="val1" /> or <paramref name="val2" />, whichever is larger.</returns>
		// Token: 0x06000992 RID: 2450 RVA: 0x00008CB8 File Offset: 0x00006EB8
		[Token(Token = "0x6000992")]
		[Address(RVA = "0x831790", Offset = "0x830B90", VA = "0x10831790")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x478E0", Offset = "0x46CE0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x478E0", Offset = "0x46CE0")]
		public static uint Max(uint val1, uint val2)
		{
			return 0U;
		}

		/// <summary>Returns the larger of two 64-bit signed integers.</summary>
		/// <param name="val1">The first of two 64-bit signed integers to compare.</param>
		/// <param name="val2">The second of two 64-bit signed integers to compare.</param>
		/// <returns>Parameter <paramref name="val1" /> or <paramref name="val2" />, whichever is larger.</returns>
		// Token: 0x06000993 RID: 2451 RVA: 0x00008CD0 File Offset: 0x00006ED0
		[Token(Token = "0x6000993")]
		[Address(RVA = "0x831750", Offset = "0x830B50", VA = "0x10831750")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static long Max(long val1, long val2)
		{
			return 0L;
		}

		/// <summary>Returns the larger of two 64-bit unsigned integers.</summary>
		/// <param name="val1">The first of two 64-bit unsigned integers to compare.</param>
		/// <param name="val2">The second of two 64-bit unsigned integers to compare.</param>
		/// <returns>Parameter <paramref name="val1" /> or <paramref name="val2" />, whichever is larger.</returns>
		// Token: 0x06000994 RID: 2452 RVA: 0x00008CE8 File Offset: 0x00006EE8
		[Token(Token = "0x6000994")]
		[Address(RVA = "0x8317F0", Offset = "0x830BF0", VA = "0x108317F0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x47AC0", Offset = "0x46EC0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x47AC0", Offset = "0x46EC0")]
		public static ulong Max(ulong val1, ulong val2)
		{
			return 0UL;
		}

		/// <summary>Returns the larger of two single-precision floating-point numbers.</summary>
		/// <param name="val1">The first of two single-precision floating-point numbers to compare.</param>
		/// <param name="val2">The second of two single-precision floating-point numbers to compare.</param>
		/// <returns>Parameter <paramref name="val1" /> or <paramref name="val2" />, whichever is larger. If <paramref name="val1" />, or <paramref name="val2" />, or both <paramref name="val1" /> and <paramref name="val2" /> are equal to <see cref="F:System.Single.NaN" />, <see cref="F:System.Single.NaN" /> is returned.</returns>
		// Token: 0x06000995 RID: 2453 RVA: 0x00008D00 File Offset: 0x00006F00
		[Token(Token = "0x6000995")]
		[Address(RVA = "0x8317C0", Offset = "0x830BC0", VA = "0x108317C0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static float Max(float val1, float val2)
		{
			return 0f;
		}

		/// <summary>Returns the larger of two double-precision floating-point numbers.</summary>
		/// <param name="val1">The first of two double-precision floating-point numbers to compare.</param>
		/// <param name="val2">The second of two double-precision floating-point numbers to compare.</param>
		/// <returns>Parameter <paramref name="val1" /> or <paramref name="val2" />, whichever is larger. If <paramref name="val1" />, <paramref name="val2" />, or both <paramref name="val1" /> and <paramref name="val2" /> are equal to <see cref="F:System.Double.NaN" />, <see cref="F:System.Double.NaN" /> is returned.</returns>
		// Token: 0x06000996 RID: 2454 RVA: 0x00008D18 File Offset: 0x00006F18
		[Token(Token = "0x6000996")]
		[Address(RVA = "0x8318B0", Offset = "0x830CB0", VA = "0x108318B0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static double Max(double val1, double val2)
		{
			return 0.0;
		}

		/// <summary>Returns the larger of two decimal numbers.</summary>
		/// <param name="val1">The first of two decimal numbers to compare.</param>
		/// <param name="val2">The second of two decimal numbers to compare.</param>
		/// <returns>Parameter <paramref name="val1" /> or <paramref name="val2" />, whichever is larger.</returns>
		// Token: 0x06000997 RID: 2455 RVA: 0x00008D30 File Offset: 0x00006F30
		[Token(Token = "0x6000997")]
		[Address(RVA = "0x831830", Offset = "0x830C30", VA = "0x10831830")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static decimal Max(decimal val1, decimal val2)
		{
			return 0m;
		}

		/// <summary>Returns the smaller of two 8-bit signed integers.</summary>
		/// <param name="val1">The first of two 8-bit signed integers to compare.</param>
		/// <param name="val2">The second of two 8-bit signed integers to compare.</param>
		/// <returns>Parameter <paramref name="val1" /> or <paramref name="val2" />, whichever is smaller.</returns>
		// Token: 0x06000998 RID: 2456 RVA: 0x00008D48 File Offset: 0x00006F48
		[Token(Token = "0x6000998")]
		[Address(RVA = "0x831B10", Offset = "0x830F10", VA = "0x10831B10")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x478E0", Offset = "0x46CE0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x478E0", Offset = "0x46CE0")]
		public static sbyte Min(sbyte val1, sbyte val2)
		{
			return 0;
		}

		/// <summary>Returns the smaller of two 8-bit unsigned integers.</summary>
		/// <param name="val1">The first of two 8-bit unsigned integers to compare.</param>
		/// <param name="val2">The second of two 8-bit unsigned integers to compare.</param>
		/// <returns>Parameter <paramref name="val1" /> or <paramref name="val2" />, whichever is smaller.</returns>
		// Token: 0x06000999 RID: 2457 RVA: 0x00008D60 File Offset: 0x00006F60
		[Token(Token = "0x6000999")]
		[Address(RVA = "0x8319F0", Offset = "0x830DF0", VA = "0x108319F0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static byte Min(byte val1, byte val2)
		{
			return 0;
		}

		/// <summary>Returns the smaller of two 16-bit signed integers.</summary>
		/// <param name="val1">The first of two 16-bit signed integers to compare.</param>
		/// <param name="val2">The second of two 16-bit signed integers to compare.</param>
		/// <returns>Parameter <paramref name="val1" /> or <paramref name="val2" />, whichever is smaller.</returns>
		// Token: 0x0600099A RID: 2458 RVA: 0x00008D78 File Offset: 0x00006F78
		[Token(Token = "0x600099A")]
		[Address(RVA = "0x831A10", Offset = "0x830E10", VA = "0x10831A10")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static short Min(short val1, short val2)
		{
			return 0;
		}

		/// <summary>Returns the smaller of two 16-bit unsigned integers.</summary>
		/// <param name="val1">The first of two 16-bit unsigned integers to compare.</param>
		/// <param name="val2">The second of two 16-bit unsigned integers to compare.</param>
		/// <returns>Parameter <paramref name="val1" /> or <paramref name="val2" />, whichever is smaller.</returns>
		// Token: 0x0600099B RID: 2459 RVA: 0x00008D90 File Offset: 0x00006F90
		[Token(Token = "0x600099B")]
		[Address(RVA = "0x8319B0", Offset = "0x830DB0", VA = "0x108319B0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x478E0", Offset = "0x46CE0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x478E0", Offset = "0x46CE0")]
		public static ushort Min(ushort val1, ushort val2)
		{
			return 0;
		}

		/// <summary>Returns the smaller of two 32-bit signed integers.</summary>
		/// <param name="val1">The first of two 32-bit signed integers to compare.</param>
		/// <param name="val2">The second of two 32-bit signed integers to compare.</param>
		/// <returns>Parameter <paramref name="val1" /> or <paramref name="val2" />, whichever is smaller.</returns>
		// Token: 0x0600099C RID: 2460 RVA: 0x00008DA8 File Offset: 0x00006FA8
		[Token(Token = "0x600099C")]
		[Address(RVA = "0x831AD0", Offset = "0x830ED0", VA = "0x10831AD0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static int Min(int val1, int val2)
		{
			return 0;
		}

		/// <summary>Returns the smaller of two 32-bit unsigned integers.</summary>
		/// <param name="val1">The first of two 32-bit unsigned integers to compare.</param>
		/// <param name="val2">The second of two 32-bit unsigned integers to compare.</param>
		/// <returns>Parameter <paramref name="val1" /> or <paramref name="val2" />, whichever is smaller.</returns>
		// Token: 0x0600099D RID: 2461 RVA: 0x00008DC0 File Offset: 0x00006FC0
		[Token(Token = "0x600099D")]
		[Address(RVA = "0x831B00", Offset = "0x830F00", VA = "0x10831B00")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x47AC0", Offset = "0x46EC0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x47AC0", Offset = "0x46EC0")]
		public static uint Min(uint val1, uint val2)
		{
			return 0U;
		}

		/// <summary>Returns the smaller of two 64-bit signed integers.</summary>
		/// <param name="val1">The first of two 64-bit signed integers to compare.</param>
		/// <param name="val2">The second of two 64-bit signed integers to compare.</param>
		/// <returns>Parameter <paramref name="val1" /> or <paramref name="val2" />, whichever is smaller.</returns>
		// Token: 0x0600099E RID: 2462 RVA: 0x00008DD8 File Offset: 0x00006FD8
		[Token(Token = "0x600099E")]
		[Address(RVA = "0x8319D0", Offset = "0x830DD0", VA = "0x108319D0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static long Min(long val1, long val2)
		{
			return 0L;
		}

		/// <summary>Returns the smaller of two 64-bit unsigned integers.</summary>
		/// <param name="val1">The first of two 64-bit unsigned integers to compare.</param>
		/// <param name="val2">The second of two 64-bit unsigned integers to compare.</param>
		/// <returns>Parameter <paramref name="val1" /> or <paramref name="val2" />, whichever is smaller.</returns>
		// Token: 0x0600099F RID: 2463 RVA: 0x00008DF0 File Offset: 0x00006FF0
		[Token(Token = "0x600099F")]
		[Address(RVA = "0x831AE0", Offset = "0x830EE0", VA = "0x10831AE0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x478E0", Offset = "0x46CE0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x478E0", Offset = "0x46CE0")]
		public static ulong Min(ulong val1, ulong val2)
		{
			return 0UL;
		}

		/// <summary>Returns the smaller of two single-precision floating-point numbers.</summary>
		/// <param name="val1">The first of two single-precision floating-point numbers to compare.</param>
		/// <param name="val2">The second of two single-precision floating-point numbers to compare.</param>
		/// <returns>Parameter <paramref name="val1" /> or <paramref name="val2" />, whichever is smaller. If <paramref name="val1" />, <paramref name="val2" />, or both <paramref name="val1" /> and <paramref name="val2" /> are equal to <see cref="F:System.Single.NaN" />, <see cref="F:System.Single.NaN" /> is returned.</returns>
		// Token: 0x060009A0 RID: 2464 RVA: 0x00008E08 File Offset: 0x00007008
		[Token(Token = "0x60009A0")]
		[Address(RVA = "0x831A30", Offset = "0x830E30", VA = "0x10831A30")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static float Min(float val1, float val2)
		{
			return 0f;
		}

		/// <summary>Returns the smaller of two double-precision floating-point numbers.</summary>
		/// <param name="val1">The first of two double-precision floating-point numbers to compare.</param>
		/// <param name="val2">The second of two double-precision floating-point numbers to compare.</param>
		/// <returns>Parameter <paramref name="val1" /> or <paramref name="val2" />, whichever is smaller. If <paramref name="val1" />, <paramref name="val2" />, or both <paramref name="val1" /> and <paramref name="val2" /> are equal to <see cref="F:System.Double.NaN" />, <see cref="F:System.Double.NaN" /> is returned.</returns>
		// Token: 0x060009A1 RID: 2465 RVA: 0x00008E20 File Offset: 0x00007020
		[Token(Token = "0x60009A1")]
		[Address(RVA = "0x831940", Offset = "0x830D40", VA = "0x10831940")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static double Min(double val1, double val2)
		{
			return 0.0;
		}

		/// <summary>Returns the smaller of two decimal numbers.</summary>
		/// <param name="val1">The first of two decimal numbers to compare.</param>
		/// <param name="val2">The second of two decimal numbers to compare.</param>
		/// <returns>Parameter <paramref name="val1" /> or <paramref name="val2" />, whichever is smaller.</returns>
		// Token: 0x060009A2 RID: 2466 RVA: 0x00008E38 File Offset: 0x00007038
		[Token(Token = "0x60009A2")]
		[Address(RVA = "0x831A60", Offset = "0x830E60", VA = "0x10831A60")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static decimal Min(decimal val1, decimal val2)
		{
			return 0m;
		}

		/// <summary>Returns the logarithm of a specified number in a specified base.</summary>
		/// <param name="a">The number whose logarithm is to be found.</param>
		/// <param name="newBase">The base of the logarithm.</param>
		/// <returns>One of the values in the following table. (+Infinity denotes <see cref="F:System.Double.PositiveInfinity" />, -Infinity denotes <see cref="F:System.Double.NegativeInfinity" />, and NaN denotes <see cref="F:System.Double.NaN" />.)  
		///  <paramref name="a" /><paramref name="newBase" /> Return value  
		///
		///  <paramref name="a" />&gt; 0  
		///
		///   (0 &lt;<paramref name="newBase" />&lt; 1) -or-(<paramref name="newBase" />&gt; 1)  
		///
		///   lognewBase(a)  
		///
		///  <paramref name="a" />&lt; 0  
		///
		///   (any value)  
		///
		///   NaN  
		///
		///   (any value)  
		///
		///  <paramref name="newBase" />&lt; 0  
		///
		///   NaN  
		///
		///  <paramref name="a" /> != 1  
		///
		///  <paramref name="newBase" /> = 0  
		///
		///   NaN  
		///
		///  <paramref name="a" /> != 1  
		///
		///  <paramref name="newBase" /> = +Infinity  
		///
		///   NaN  
		///
		///  <paramref name="a" /> = NaN  
		///
		///   (any value)  
		///
		///   NaN  
		///
		///   (any value)  
		///
		///  <paramref name="newBase" /> = NaN  
		///
		///   NaN  
		///
		///   (any value)  
		///
		///  <paramref name="newBase" /> = 1  
		///
		///   NaN  
		///
		///  <paramref name="a" /> = 0  
		///
		///   0 &lt;<paramref name="newBase" />&lt; 1  
		///
		///   +Infinity  
		///
		///  <paramref name="a" /> = 0  
		///
		///  <paramref name="newBase" />&gt; 1  
		///
		///   -Infinity  
		///
		///  <paramref name="a" /> =  +Infinity  
		///
		///   0 &lt;<paramref name="newBase" />&lt; 1  
		///
		///   -Infinity  
		///
		///  <paramref name="a" /> =  +Infinity  
		///
		///  <paramref name="newBase" />&gt; 1  
		///
		///   +Infinity  
		///
		///  <paramref name="a" /> = 1  
		///
		///  <paramref name="newBase" /> = 0  
		///
		///   0  
		///
		///  <paramref name="a" /> = 1  
		///
		///  <paramref name="newBase" /> = +Infinity  
		///
		///   0</returns>
		// Token: 0x060009A3 RID: 2467 RVA: 0x00008E50 File Offset: 0x00007050
		[Token(Token = "0x60009A3")]
		[Address(RVA = "0x8315C0", Offset = "0x8309C0", VA = "0x108315C0")]
		public static double Log(double a, double newBase)
		{
			return 0.0;
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60009A4")]
		[Address(RVA = "0x831D60", Offset = "0x831160", VA = "0x10831D60")]
		static Math()
		{
		}

		// Token: 0x0400044B RID: 1099
		[Token(Token = "0x400044B")]
		private static double doubleRoundLimit;

		// Token: 0x0400044C RID: 1100
		[Token(Token = "0x400044C")]
		private const int maxRoundingDigits = 15;

		// Token: 0x0400044D RID: 1101
		[Token(Token = "0x400044D")]
		private static double[] roundPower10Double;

		/// <summary>Represents the ratio of the circumference of a circle to its diameter, specified by the constant, π.</summary>
		// Token: 0x0400044E RID: 1102
		[Token(Token = "0x400044E")]
		public const double PI = 3.141592653589793;

		/// <summary>Represents the natural logarithmic base, specified by the constant, <see langword="e" />.</summary>
		// Token: 0x0400044F RID: 1103
		[Token(Token = "0x400044F")]
		public const double E = 2.718281828459045;
	}
}
