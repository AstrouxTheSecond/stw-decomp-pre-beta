using System;
using System.Text;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents the version number of an assembly, operating system, or the common language runtime. This class cannot be inherited.</summary>
	// Token: 0x02000152 RID: 338
	[Token(Token = "0x2000152")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public sealed class Version : ICloneable, IComparable, IComparable<Version>, IEquatable<Version>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Version" /> class with the specified major, minor, build, and revision numbers.</summary>
		/// <param name="major">The major version number.</param>
		/// <param name="minor">The minor version number.</param>
		/// <param name="build">The build number.</param>
		/// <param name="revision">The revision number.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="major" />, <paramref name="minor" />, <paramref name="build" />, or <paramref name="revision" /> is less than zero.</exception>
		// Token: 0x06000D81 RID: 3457 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D81")]
		[Address(RVA = "0xFFB5C0", Offset = "0xFFA9C0", VA = "0x10FFB5C0")]
		public Version(int major, int minor, int build, int revision)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Version" /> class using the specified major, minor, and build values.</summary>
		/// <param name="major">The major version number.</param>
		/// <param name="minor">The minor version number.</param>
		/// <param name="build">The build number.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="major" />, <paramref name="minor" />, or <paramref name="build" /> is less than zero.</exception>
		// Token: 0x06000D82 RID: 3458 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D82")]
		[Address(RVA = "0xFFB2C0", Offset = "0xFFA6C0", VA = "0x10FFB2C0")]
		public Version(int major, int minor, int build)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Version" /> class using the specified major and minor values.</summary>
		/// <param name="major">The major version number.</param>
		/// <param name="minor">The minor version number.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="major" /> or <paramref name="minor" /> is less than zero.</exception>
		// Token: 0x06000D83 RID: 3459 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D83")]
		[Address(RVA = "0xFFB500", Offset = "0xFFA900", VA = "0x10FFB500")]
		public Version(int major, int minor)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Version" /> class using the specified string.</summary>
		/// <param name="version">A string containing the major, minor, build, and revision numbers, where each number is delimited with a period character ('.').</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="version" /> has fewer than two components or more than four components.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="version" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">A major, minor, build, or revision component is less than zero.</exception>
		/// <exception cref="T:System.FormatException">At least one component of <paramref name="version" /> does not parse to an integer.</exception>
		/// <exception cref="T:System.OverflowException">At least one component of <paramref name="version" /> represents a number greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x06000D84 RID: 3460 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D84")]
		[Address(RVA = "0xFFB3B0", Offset = "0xFFA7B0", VA = "0x10FFB3B0")]
		public Version(string version)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Version" /> class.</summary>
		// Token: 0x06000D85 RID: 3461 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D85")]
		[Address(RVA = "0xFFB280", Offset = "0xFFA680", VA = "0x10FFB280")]
		public Version()
		{
		}

		/// <summary>Gets the value of the major component of the version number for the current <see cref="T:System.Version" /> object.</summary>
		/// <returns>The major version number.</returns>
		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000D86 RID: 3462 RVA: 0x0000BAA8 File Offset: 0x00009CA8
		[Token(Token = "0x1700013C")]
		public int Major
		{
			[Token(Token = "0x6000D86")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the value of the minor component of the version number for the current <see cref="T:System.Version" /> object.</summary>
		/// <returns>The minor version number.</returns>
		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000D87 RID: 3463 RVA: 0x0000BAC0 File Offset: 0x00009CC0
		[Token(Token = "0x1700013D")]
		public int Minor
		{
			[Token(Token = "0x6000D87")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the value of the build component of the version number for the current <see cref="T:System.Version" /> object.</summary>
		/// <returns>The build number, or -1 if the build number is undefined.</returns>
		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000D88 RID: 3464 RVA: 0x0000BAD8 File Offset: 0x00009CD8
		[Token(Token = "0x1700013E")]
		public int Build
		{
			[Token(Token = "0x6000D88")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the value of the revision component of the version number for the current <see cref="T:System.Version" /> object.</summary>
		/// <returns>The revision number, or -1 if the revision number is undefined.</returns>
		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000D89 RID: 3465 RVA: 0x0000BAF0 File Offset: 0x00009CF0
		[Token(Token = "0x1700013F")]
		public int Revision
		{
			[Token(Token = "0x6000D89")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return 0;
			}
		}

		/// <summary>Returns a new <see cref="T:System.Version" /> object whose value is the same as the current <see cref="T:System.Version" /> object.</summary>
		/// <returns>A new <see cref="T:System.Object" /> whose values are a copy of the current <see cref="T:System.Version" /> object.</returns>
		// Token: 0x06000D8A RID: 3466 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D8A")]
		[Address(RVA = "0xFFA290", Offset = "0xFF9690", VA = "0x10FFA290", Slot = "4")]
		public object Clone()
		{
			return null;
		}

		/// <summary>Compares the current <see cref="T:System.Version" /> object to a specified object and returns an indication of their relative values.</summary>
		/// <param name="version">An object to compare, or <see langword="null" />.</param>
		/// <returns>A signed integer that indicates the relative values of the two objects, as shown in the following table.  
		///   Return value  
		///
		///   Meaning  
		///
		///   Less than zero  
		///
		///   The current <see cref="T:System.Version" /> object is a version before <paramref name="version" />.  
		///
		///   Zero  
		///
		///   The current <see cref="T:System.Version" /> object is the same version as <paramref name="version" />.  
		///
		///   Greater than zero  
		///
		///   The current <see cref="T:System.Version" /> object is a version subsequent to <paramref name="version" />.  
		///
		///  -or-  
		///
		///  <paramref name="version" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="version" /> is not of type <see cref="T:System.Version" />.</exception>
		// Token: 0x06000D8B RID: 3467 RVA: 0x0000BB08 File Offset: 0x00009D08
		[Token(Token = "0x6000D8B")]
		[Address(RVA = "0xFFA310", Offset = "0xFF9710", VA = "0x10FFA310", Slot = "5")]
		public int CompareTo(object version)
		{
			return 0;
		}

		/// <summary>Compares the current <see cref="T:System.Version" /> object to a specified <see cref="T:System.Version" /> object and returns an indication of their relative values.</summary>
		/// <param name="value">A <see cref="T:System.Version" /> object to compare to the current <see cref="T:System.Version" /> object, or <see langword="null" />.</param>
		/// <returns>A signed integer that indicates the relative values of the two objects, as shown in the following table.  
		///   Return value  
		///
		///   Meaning  
		///
		///   Less than zero  
		///
		///   The current <see cref="T:System.Version" /> object is a version before <paramref name="value" />.  
		///
		///   Zero  
		///
		///   The current <see cref="T:System.Version" /> object is the same version as <paramref name="value" />.  
		///
		///   Greater than zero  
		///
		///   The current <see cref="T:System.Version" /> object is a version subsequent to <paramref name="value" />.  
		///
		///  -or-  
		///
		///  <paramref name="value" /> is <see langword="null" />.</returns>
		// Token: 0x06000D8C RID: 3468 RVA: 0x0000BB20 File Offset: 0x00009D20
		[Token(Token = "0x6000D8C")]
		[Address(RVA = "0xFFA440", Offset = "0xFF9840", VA = "0x10FFA440", Slot = "6")]
		public int CompareTo(Version value)
		{
			return 0;
		}

		/// <summary>Returns a value indicating whether the current <see cref="T:System.Version" /> object is equal to a specified object.</summary>
		/// <param name="obj">An object to compare with the current <see cref="T:System.Version" /> object, or <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if the current <see cref="T:System.Version" /> object and <paramref name="obj" /> are both <see cref="T:System.Version" /> objects, and every component of the current <see cref="T:System.Version" /> object matches the corresponding component of <paramref name="obj" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000D8D RID: 3469 RVA: 0x0000BB38 File Offset: 0x00009D38
		[Token(Token = "0x6000D8D")]
		[Address(RVA = "0xFFA5B0", Offset = "0xFF99B0", VA = "0x10FFA5B0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns a value indicating whether the current <see cref="T:System.Version" /> object and a specified <see cref="T:System.Version" /> object represent the same value.</summary>
		/// <param name="obj">A <see cref="T:System.Version" /> object to compare to the current <see cref="T:System.Version" /> object, or <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if every component of the current <see cref="T:System.Version" /> object matches the corresponding component of the <paramref name="obj" /> parameter; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000D8E RID: 3470 RVA: 0x0000BB50 File Offset: 0x00009D50
		[Token(Token = "0x6000D8E")]
		[Address(RVA = "0xFFA520", Offset = "0xFF9920", VA = "0x10FFA520", Slot = "7")]
		public bool Equals(Version obj)
		{
			return default(bool);
		}

		/// <summary>Returns a hash code for the current <see cref="T:System.Version" /> object.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000D8F RID: 3471 RVA: 0x0000BB68 File Offset: 0x00009D68
		[Token(Token = "0x6000D8F")]
		[Address(RVA = "0xFFA690", Offset = "0xFF9A90", VA = "0x10FFA690", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Converts the value of the current <see cref="T:System.Version" /> object to its equivalent <see cref="T:System.String" /> representation.</summary>
		/// <returns>The <see cref="T:System.String" /> representation of the values of the major, minor, build, and revision components of the current <see cref="T:System.Version" /> object, as depicted in the following format. Each component is separated by a period character ('.'). Square brackets ('[' and ']') indicate a component that will not appear in the return value if the component is not defined:  
		///  major.minor[.build[.revision]]  
		///  For example, if you create a <see cref="T:System.Version" /> object using the constructor Version(1,1), the returned string is "1.1". If you create a <see cref="T:System.Version" /> object using the constructor Version(1,3,4,2), the returned string is "1.3.4.2".</returns>
		// Token: 0x06000D90 RID: 3472 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D90")]
		[Address(RVA = "0xFFAAE0", Offset = "0xFF9EE0", VA = "0x10FFAAE0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Converts the value of the current <see cref="T:System.Version" /> object to its equivalent <see cref="T:System.String" /> representation. A specified count indicates the number of components to return.</summary>
		/// <param name="fieldCount">The number of components to return. The <paramref name="fieldCount" /> ranges from 0 to 4.</param>
		/// <returns>The <see cref="T:System.String" /> representation of the values of the major, minor, build, and revision components of the current <see cref="T:System.Version" /> object, each separated by a period character ('.'). The <paramref name="fieldCount" /> parameter determines how many components are returned.  
		///   fieldCount  
		///
		///   Return Value  
		///
		///   0  
		///
		///   An empty string ("").  
		///
		///   1  
		///
		///   major  
		///
		///   2  
		///
		///   major.minor  
		///
		///   3  
		///
		///   major.minor.build  
		///
		///   4  
		///
		///   major.minor.build.revision  
		///
		///
		///
		///  For example, if you create <see cref="T:System.Version" /> object using the constructor Version(1,3,5), ToString(2) returns "1.3" and ToString(4) throws an exception.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="fieldCount" /> is less than 0, or more than 4.  
		/// -or-  
		/// <paramref name="fieldCount" /> is more than the number of components defined in the current <see cref="T:System.Version" /> object.</exception>
		// Token: 0x06000D91 RID: 3473 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D91")]
		[Address(RVA = "0xFFA790", Offset = "0xFF9B90", VA = "0x10FFA790")]
		public string ToString(int fieldCount)
		{
			return null;
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D92")]
		[Address(RVA = "0xFFA230", Offset = "0xFF9630", VA = "0x10FFA230")]
		private static void AppendPositiveNumber(int num, StringBuilder sb)
		{
		}

		/// <summary>Converts the string representation of a version number to an equivalent <see cref="T:System.Version" /> object.</summary>
		/// <param name="input">A string that contains a version number to convert.</param>
		/// <returns>An object that is equivalent to the version number specified in the <paramref name="input" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="input" /> has fewer than two or more than four version components.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">At least one component in <paramref name="input" /> is less than zero.</exception>
		/// <exception cref="T:System.FormatException">At least one component in <paramref name="input" /> is not an integer.</exception>
		/// <exception cref="T:System.OverflowException">At least one component in <paramref name="input" /> represents a number that is greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x06000D93 RID: 3475 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D93")]
		[Address(RVA = "0xFFA6C0", Offset = "0xFF9AC0", VA = "0x10FFA6C0")]
		public static Version Parse(string input)
		{
			return null;
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x0000BB80 File Offset: 0x00009D80
		[Token(Token = "0x6000D94")]
		[Address(RVA = "0xFFAC70", Offset = "0xFFA070", VA = "0x10FFAC70")]
		private static bool TryParseVersion(string version, ref Version.VersionResult result)
		{
			return default(bool);
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x0000BB98 File Offset: 0x00009D98
		[Token(Token = "0x6000D95")]
		[Address(RVA = "0xFFABA0", Offset = "0xFF9FA0", VA = "0x10FFABA0")]
		private static bool TryParseComponent(string component, string componentName, ref Version.VersionResult result, out int parsedComponent)
		{
			return default(bool);
		}

		/// <summary>Determines whether two specified <see cref="T:System.Version" /> objects are equal.</summary>
		/// <param name="v1">The first <see cref="T:System.Version" /> object.</param>
		/// <param name="v2">The second <see cref="T:System.Version" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="v1" /> equals <paramref name="v2" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000D96 RID: 3478 RVA: 0x0000BBB0 File Offset: 0x00009DB0
		[Token(Token = "0x6000D96")]
		[Address(RVA = "0xFFB6E0", Offset = "0xFFAAE0", VA = "0x10FFB6E0")]
		public static bool operator ==(Version v1, Version v2)
		{
			return default(bool);
		}

		/// <summary>Determines whether two specified <see cref="T:System.Version" /> objects are not equal.</summary>
		/// <param name="v1">The first <see cref="T:System.Version" /> object.</param>
		/// <param name="v2">The second <see cref="T:System.Version" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="v1" /> does not equal <paramref name="v2" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000D97 RID: 3479 RVA: 0x0000BBC8 File Offset: 0x00009DC8
		[Token(Token = "0x6000D97")]
		[Address(RVA = "0xFFB780", Offset = "0xFFAB80", VA = "0x10FFB780")]
		public static bool operator !=(Version v1, Version v2)
		{
			return default(bool);
		}

		/// <summary>Determines whether the first specified <see cref="T:System.Version" /> object is less than the second specified <see cref="T:System.Version" /> object.</summary>
		/// <param name="v1">The first <see cref="T:System.Version" /> object.</param>
		/// <param name="v2">The second <see cref="T:System.Version" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="v1" /> is less than <paramref name="v2" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="v1" /> is <see langword="null" />.</exception>
		// Token: 0x06000D98 RID: 3480 RVA: 0x0000BBE0 File Offset: 0x00009DE0
		[Token(Token = "0x6000D98")]
		[Address(RVA = "0xFFB860", Offset = "0xFFAC60", VA = "0x10FFB860")]
		public static bool operator <(Version v1, Version v2)
		{
			return default(bool);
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000D99")]
		[Address(RVA = "0xFFB210", Offset = "0xFFA610", VA = "0x10FFB210")]
		static Version()
		{
		}

		// Token: 0x04000562 RID: 1378
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000562")]
		private int _Major;

		// Token: 0x04000563 RID: 1379
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000563")]
		private int _Minor;

		// Token: 0x04000564 RID: 1380
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000564")]
		private int _Build;

		// Token: 0x04000565 RID: 1381
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000565")]
		private int _Revision;

		// Token: 0x04000566 RID: 1382
		[Token(Token = "0x4000566")]
		private static readonly char[] SeparatorsArray;

		// Token: 0x04000567 RID: 1383
		[Token(Token = "0x4000567")]
		private const int ZERO_CHAR_VALUE = 48;

		// Token: 0x02000153 RID: 339
		[Token(Token = "0x2000153")]
		internal enum ParseFailureKind
		{
			// Token: 0x04000569 RID: 1385
			[Token(Token = "0x4000569")]
			ArgumentNullException,
			// Token: 0x0400056A RID: 1386
			[Token(Token = "0x400056A")]
			ArgumentException,
			// Token: 0x0400056B RID: 1387
			[Token(Token = "0x400056B")]
			ArgumentOutOfRangeException,
			// Token: 0x0400056C RID: 1388
			[Token(Token = "0x400056C")]
			FormatException
		}

		// Token: 0x02000154 RID: 340
		[Token(Token = "0x2000154")]
		internal struct VersionResult
		{
			// Token: 0x06000D9A RID: 3482 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000D9A")]
			[Address(RVA = "0xFFA140", Offset = "0xFF9540", VA = "0x10FFA140")]
			internal void Init(string argumentName, bool canThrow)
			{
			}

			// Token: 0x06000D9B RID: 3483 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000D9B")]
			[Address(RVA = "0xFFA1B0", Offset = "0xFF95B0", VA = "0x10FFA1B0")]
			internal void SetFailure(Version.ParseFailureKind failure)
			{
			}

			// Token: 0x06000D9C RID: 3484 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000D9C")]
			[Address(RVA = "0xFFA160", Offset = "0xFF9560", VA = "0x10FFA160")]
			internal void SetFailure(Version.ParseFailureKind failure, string argument)
			{
			}

			// Token: 0x06000D9D RID: 3485 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6000D9D")]
			[Address(RVA = "0xFF9F50", Offset = "0xFF9350", VA = "0x10FF9F50")]
			internal Exception GetVersionParseException()
			{
				return null;
			}

			// Token: 0x0400056D RID: 1389
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400056D")]
			internal Version m_parsedVersion;

			// Token: 0x0400056E RID: 1390
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400056E")]
			internal Version.ParseFailureKind m_failure;

			// Token: 0x0400056F RID: 1391
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400056F")]
			internal string m_exceptionArgument;

			// Token: 0x04000570 RID: 1392
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000570")]
			internal string m_argumentName;

			// Token: 0x04000571 RID: 1393
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000571")]
			internal bool m_canThrow;
		}
	}
}
