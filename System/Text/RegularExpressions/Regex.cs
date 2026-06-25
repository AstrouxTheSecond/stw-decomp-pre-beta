using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	/// <summary>Represents an immutable regular expression.</summary>
	// Token: 0x02000093 RID: 147
	[Token(Token = "0x2000093")]
	[Serializable]
	public class Regex : ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Text.RegularExpressions.Regex" /> class.</summary>
		// Token: 0x060002C3 RID: 707 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002C3")]
		[Address(RVA = "0x94B680", Offset = "0x94AA80", VA = "0x1094B680")]
		protected Regex()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.RegularExpressions.Regex" /> class for the specified regular expression.</summary>
		/// <param name="pattern">The regular expression pattern to match.</param>
		/// <exception cref="T:System.ArgumentException">A regular expression parsing error occurred.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="pattern" /> is <see langword="null" />.</exception>
		// Token: 0x060002C4 RID: 708 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002C4")]
		[Address(RVA = "0x94AF80", Offset = "0x94A380", VA = "0x1094AF80")]
		public Regex(string pattern)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.RegularExpressions.Regex" /> class for the specified regular expression, with options that modify the pattern.</summary>
		/// <param name="pattern">The regular expression pattern to match.</param>
		/// <param name="options">A bitwise combination of the enumeration values that modify the regular expression.</param>
		/// <exception cref="T:System.ArgumentException">A regular expression parsing error occurred.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="pattern" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="options" /> contains an invalid flag.</exception>
		// Token: 0x060002C5 RID: 709 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002C5")]
		[Address(RVA = "0x94B480", Offset = "0x94A880", VA = "0x1094B480")]
		public Regex(string pattern, RegexOptions options)
		{
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002C6")]
		[Address(RVA = "0x94AFF0", Offset = "0x94A3F0", VA = "0x1094AFF0")]
		private Regex(string pattern, RegexOptions options, TimeSpan matchTimeout, bool useCache)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.RegularExpressions.Regex" /> class by using serialized data.</summary>
		/// <param name="info">The object that contains a serialized pattern and <see cref="T:System.Text.RegularExpressions.RegexOptions" /> information.</param>
		/// <param name="context">The destination for this serialization. (This parameter is not used; specify <see langword="null" />.)</param>
		/// <exception cref="T:System.ArgumentException">A regular expression parsing error occurred.</exception>
		/// <exception cref="T:System.ArgumentNullException">The pattern that <paramref name="info" /> contains is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="info" /> contains an invalid <see cref="T:System.Text.RegularExpressions.RegexOptions" /> flag.</exception>
		// Token: 0x060002C7 RID: 711 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002C7")]
		[Address(RVA = "0x94B4F0", Offset = "0x94A8F0", VA = "0x1094B4F0")]
		protected Regex(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the data necessary to deserialize the current <see cref="T:System.Text.RegularExpressions.Regex" /> object.</summary>
		/// <param name="si">The object to populate with serialization information.</param>
		/// <param name="context">The place to store and retrieve serialized data. This parameter is reserved for future use.</param>
		// Token: 0x060002C8 RID: 712 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002C8")]
		[Address(RVA = "0x94AC50", Offset = "0x94A050", VA = "0x1094AC50", Slot = "4")]
		void ISerializable.GetObjectData(SerializationInfo si, StreamingContext context)
		{
		}

		/// <summary>Checks whether a time-out interval is within an acceptable range.</summary>
		/// <param name="matchTimeout">The time-out interval to check.</param>
		// Token: 0x060002C9 RID: 713 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002C9")]
		[Address(RVA = "0x94AD20", Offset = "0x94A120", VA = "0x1094AD20")]
		protected internal static void ValidateMatchTimeout(TimeSpan matchTimeout)
		{
		}

		// Token: 0x060002CA RID: 714 RVA: 0x000030C0 File Offset: 0x000012C0
		[Token(Token = "0x60002CA")]
		[Address(RVA = "0x9497F0", Offset = "0x948BF0", VA = "0x109497F0")]
		private static TimeSpan InitDefaultMatchTimeout()
		{
			return default(TimeSpan);
		}

		/// <summary>Gets the options that were passed into the <see cref="T:System.Text.RegularExpressions.Regex" /> constructor.</summary>
		/// <returns>One or more members of the <see cref="T:System.Text.RegularExpressions.RegexOptions" /> enumeration that represent options that were passed to the <see cref="T:System.Text.RegularExpressions.Regex" /> constructor</returns>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060002CB RID: 715 RVA: 0x000030D8 File Offset: 0x000012D8
		[Token(Token = "0x17000071")]
		public RegexOptions Options
		{
			[Token(Token = "0x60002CB")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return RegexOptions.None;
			}
		}

		/// <summary>Gets the time-out interval of the current instance.</summary>
		/// <returns>The maximum time interval that can elapse in a pattern-matching operation before a <see cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException" /> is thrown, or <see cref="F:System.Text.RegularExpressions.Regex.InfiniteMatchTimeout" /> if time-outs are disabled.</returns>
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060002CC RID: 716 RVA: 0x000030F0 File Offset: 0x000012F0
		[Token(Token = "0x17000072")]
		public TimeSpan MatchTimeout
		{
			[Token(Token = "0x60002CC")]
			[Address(RVA = "0x546610", Offset = "0x545A10", VA = "0x10546610")]
			get
			{
				return default(TimeSpan);
			}
		}

		/// <summary>Gets a value that indicates whether the regular expression searches from right to left.</summary>
		/// <returns>
		///   <see langword="true" /> if the regular expression searches from right to left; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060002CD RID: 717 RVA: 0x00003108 File Offset: 0x00001308
		[Token(Token = "0x17000073")]
		public bool RightToLeft
		{
			[Token(Token = "0x60002CD")]
			[Address(RVA = "0x94AD10", Offset = "0x94A110", VA = "0x1094AD10")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Returns the regular expression pattern that was passed into the <see langword="Regex" /> constructor.</summary>
		/// <returns>The <paramref name="pattern" /> parameter that was passed into the <see langword="Regex" /> constructor.</returns>
		// Token: 0x060002CE RID: 718 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002CE")]
		[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Gets the group name that corresponds to the specified group number.</summary>
		/// <param name="i">The group number to convert to the corresponding group name.</param>
		/// <returns>A string that contains the group name associated with the specified group number. If there is no group name that corresponds to <paramref name="i" />, the method returns <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x060002CF RID: 719 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002CF")]
		[Address(RVA = "0x9496D0", Offset = "0x948AD0", VA = "0x109496D0")]
		public string GroupNameFromNumber(int i)
		{
			return null;
		}

		/// <summary>Indicates whether the specified regular expression finds a match in the specified input string.</summary>
		/// <param name="input">The string to search for a match.</param>
		/// <param name="pattern">The regular expression pattern to match.</param>
		/// <returns>
		///   <see langword="true" /> if the regular expression finds a match; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">A regular expression parsing error occurred.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> or <paramref name="pattern" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException">A time-out occurred. For more information about time-outs, see the Remarks section.</exception>
		// Token: 0x060002D0 RID: 720 RVA: 0x00003120 File Offset: 0x00001320
		[Token(Token = "0x60002D0")]
		[Address(RVA = "0x949B70", Offset = "0x948F70", VA = "0x10949B70")]
		public static bool IsMatch(string input, string pattern)
		{
			return default(bool);
		}

		/// <summary>Indicates whether the specified regular expression finds a match in the specified input string, using the specified matching options and time-out interval.</summary>
		/// <param name="input">The string to search for a match.</param>
		/// <param name="pattern">The regular expression pattern to match.</param>
		/// <param name="options">A bitwise combination of the enumeration values that provide options for matching.</param>
		/// <param name="matchTimeout">A time-out interval, or <see cref="F:System.Text.RegularExpressions.Regex.InfiniteMatchTimeout" /> to indicate that the method should not time out.</param>
		/// <returns>
		///   <see langword="true" /> if the regular expression finds a match; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">A regular expression parsing error occurred.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> or <paramref name="pattern" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="options" /> is not a valid <see cref="T:System.Text.RegularExpressions.RegexOptions" /> value.  
		/// -or-  
		/// <paramref name="matchTimeout" /> is negative, zero, or greater than approximately 24 days.</exception>
		/// <exception cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException">A time-out occurred.</exception>
		// Token: 0x060002D1 RID: 721 RVA: 0x00003138 File Offset: 0x00001338
		[Token(Token = "0x60002D1")]
		[Address(RVA = "0x949D60", Offset = "0x949160", VA = "0x10949D60")]
		public static bool IsMatch(string input, string pattern, RegexOptions options, TimeSpan matchTimeout)
		{
			return default(bool);
		}

		/// <summary>Indicates whether the regular expression specified in the <see cref="T:System.Text.RegularExpressions.Regex" /> constructor finds a match in a specified input string.</summary>
		/// <param name="input">The string to search for a match.</param>
		/// <returns>
		///   <see langword="true" /> if the regular expression finds a match; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException">A time-out occurred. For more information about time-outs, see the Remarks section.</exception>
		// Token: 0x060002D2 RID: 722 RVA: 0x00003150 File Offset: 0x00001350
		[Token(Token = "0x60002D2")]
		[Address(RVA = "0x949CB0", Offset = "0x9490B0", VA = "0x10949CB0")]
		public bool IsMatch(string input)
		{
			return default(bool);
		}

		/// <summary>Indicates whether the regular expression specified in the <see cref="T:System.Text.RegularExpressions.Regex" /> constructor finds a match in the specified input string, beginning at the specified starting position in the string.</summary>
		/// <param name="input">The string to search for a match.</param>
		/// <param name="startat">The character position at which to start the search.</param>
		/// <returns>
		///   <see langword="true" /> if the regular expression finds a match; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startat" /> is less than zero or greater than the length of <paramref name="input" />.</exception>
		/// <exception cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException">A time-out occurred. For more information about time-outs, see the Remarks section.</exception>
		// Token: 0x060002D3 RID: 723 RVA: 0x00003168 File Offset: 0x00001368
		[Token(Token = "0x60002D3")]
		[Address(RVA = "0x949AF0", Offset = "0x948EF0", VA = "0x10949AF0")]
		public bool IsMatch(string input, int startat)
		{
			return default(bool);
		}

		/// <summary>Searches the input string for the first occurrence of a regular expression, beginning at the specified starting position in the string.</summary>
		/// <param name="input">The string to search for a match.</param>
		/// <param name="startat">The zero-based character position at which to start the search.</param>
		/// <returns>An object that contains information about the match.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startat" /> is less than zero or greater than the length of <paramref name="input" />.</exception>
		/// <exception cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException">A time-out occurred. For more information about time-outs, see the Remarks section.</exception>
		// Token: 0x060002D4 RID: 724 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D4")]
		[Address(RVA = "0x94A070", Offset = "0x949470", VA = "0x1094A070")]
		public Match Match(string input, int startat)
		{
			return null;
		}

		/// <summary>Searches the specified input string for all occurrences of a regular expression, beginning at the specified starting position in the string.</summary>
		/// <param name="input">The string to search for a match.</param>
		/// <param name="startat">The character position in the input string at which to start the search.</param>
		/// <returns>A collection of the <see cref="T:System.Text.RegularExpressions.Match" /> objects found by the search. If no matches are found, the method returns an empty collection object.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startat" /> is less than zero or greater than the length of <paramref name="input" />.</exception>
		// Token: 0x060002D5 RID: 725 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D5")]
		[Address(RVA = "0x94A0F0", Offset = "0x9494F0", VA = "0x1094A0F0")]
		public MatchCollection Matches(string input, int startat)
		{
			return null;
		}

		/// <summary>In a specified input string, replaces all strings that match a specified regular expression with a specified replacement string.</summary>
		/// <param name="input">The string to search for a match.</param>
		/// <param name="pattern">The regular expression pattern to match.</param>
		/// <param name="replacement">The replacement string.</param>
		/// <returns>A new string that is identical to the input string, except that the replacement string takes the place of each matched string. If <paramref name="pattern" /> is not matched in the current instance, the method returns the current instance unchanged.</returns>
		/// <exception cref="T:System.ArgumentException">A regular expression parsing error occurred.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" />, <paramref name="pattern" />, or <paramref name="replacement" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException">A time-out occurred. For more information about time-outs, see the Remarks section.</exception>
		// Token: 0x060002D6 RID: 726 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D6")]
		[Address(RVA = "0x94A300", Offset = "0x949700", VA = "0x1094A300")]
		public static string Replace(string input, string pattern, string replacement)
		{
			return null;
		}

		/// <summary>In a specified input string, replaces all strings that match a specified regular expression with a specified replacement string. Specified options modify the matching operation.</summary>
		/// <param name="input">The string to search for a match.</param>
		/// <param name="pattern">The regular expression pattern to match.</param>
		/// <param name="replacement">The replacement string.</param>
		/// <param name="options">A bitwise combination of the enumeration values that provide options for matching.</param>
		/// <returns>A new string that is identical to the input string, except that the replacement string takes the place of each matched string. If <paramref name="pattern" /> is not matched in the current instance, the method returns the current instance unchanged.</returns>
		/// <exception cref="T:System.ArgumentException">A regular expression parsing error occurred.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" />, <paramref name="pattern" />, or <paramref name="replacement" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="options" /> is not a valid bitwise combination of <see cref="T:System.Text.RegularExpressions.RegexOptions" /> values.</exception>
		/// <exception cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException">A time-out occurred. For more information about time-outs, see the Remarks section.</exception>
		// Token: 0x060002D7 RID: 727 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D7")]
		[Address(RVA = "0x94A210", Offset = "0x949610", VA = "0x1094A210")]
		public static string Replace(string input, string pattern, string replacement, RegexOptions options)
		{
			return null;
		}

		/// <summary>In a specified input string, replaces all strings that match a specified regular expression with a specified replacement string. Additional parameters specify options that modify the matching operation and a time-out interval if no match is found.</summary>
		/// <param name="input">The string to search for a match.</param>
		/// <param name="pattern">The regular expression pattern to match.</param>
		/// <param name="replacement">The replacement string.</param>
		/// <param name="options">A bitwise combination of the enumeration values that provide options for matching.</param>
		/// <param name="matchTimeout">A time-out interval, or <see cref="F:System.Text.RegularExpressions.Regex.InfiniteMatchTimeout" /> to indicate that the method should not time out.</param>
		/// <returns>A new string that is identical to the input string, except that the replacement string takes the place of each matched string. If <paramref name="pattern" /> is not matched in the current instance, the method returns the current instance unchanged.</returns>
		/// <exception cref="T:System.ArgumentException">A regular expression parsing error occurred.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" />, <paramref name="pattern" />, or <paramref name="replacement" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="options" /> is not a valid bitwise combination of <see cref="T:System.Text.RegularExpressions.RegexOptions" /> values.  
		/// -or-  
		/// <paramref name="matchTimeout" /> is negative, zero, or greater than approximately 24 days.</exception>
		/// <exception cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException">A time-out occurred. For more information about time-outs, see the Remarks section.</exception>
		// Token: 0x060002D8 RID: 728 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D8")]
		[Address(RVA = "0x94A370", Offset = "0x949770", VA = "0x1094A370")]
		public static string Replace(string input, string pattern, string replacement, RegexOptions options, TimeSpan matchTimeout)
		{
			return null;
		}

		/// <summary>In a specified input string, replaces all strings that match a regular expression pattern with a specified replacement string.</summary>
		/// <param name="input">The string to search for a match.</param>
		/// <param name="replacement">The replacement string.</param>
		/// <returns>A new string that is identical to the input string, except that the replacement string takes the place of each matched string. If the regular expression pattern is not matched in the current instance, the method returns the current instance unchanged.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> or <paramref name="replacement" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException">A time-out occurred. For more information about time-outs, see the Remarks section.</exception>
		// Token: 0x060002D9 RID: 729 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D9")]
		[Address(RVA = "0x94A280", Offset = "0x949680", VA = "0x1094A280")]
		public string Replace(string input, string replacement)
		{
			return null;
		}

		/// <summary>In a specified input substring, replaces a specified maximum number of strings that match a regular expression pattern with a specified replacement string.</summary>
		/// <param name="input">The string to search for a match.</param>
		/// <param name="replacement">The replacement string.</param>
		/// <param name="count">Maximum number of times the replacement can occur.</param>
		/// <param name="startat">The character position in the input string where the search begins.</param>
		/// <returns>A new string that is identical to the input string, except that the replacement string takes the place of each matched string. If the regular expression pattern is not matched in the current instance, the method returns the current instance unchanged.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> or <paramref name="replacement" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startat" /> is less than zero or greater than the length of <paramref name="input" />.</exception>
		/// <exception cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException">A time-out occurred. For more information about time-outs, see the Remarks section.</exception>
		// Token: 0x060002DA RID: 730 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DA")]
		[Address(RVA = "0x94A440", Offset = "0x949840", VA = "0x1094A440")]
		public string Replace(string input, string replacement, int count, int startat)
		{
			return null;
		}

		/// <summary>Splits an input string into an array of substrings at the positions defined by a regular expression pattern.</summary>
		/// <param name="input">The string to split.</param>
		/// <param name="pattern">The regular expression pattern to match.</param>
		/// <returns>An array of strings.</returns>
		/// <exception cref="T:System.ArgumentException">A regular expression parsing error occurred.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> or <paramref name="pattern" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException">A time-out occurred. For more information about time-outs, see the Remarks section.</exception>
		// Token: 0x060002DB RID: 731 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DB")]
		[Address(RVA = "0x94AA30", Offset = "0x949E30", VA = "0x1094AA30")]
		public static string[] Split(string input, string pattern)
		{
			return null;
		}

		/// <summary>Splits an input string into an array of substrings at the positions defined by a specified regular expression pattern. Additional parameters specify options that modify the matching operation and a time-out interval if no match is found.</summary>
		/// <param name="input">The string to split.</param>
		/// <param name="pattern">The regular expression pattern to match.</param>
		/// <param name="options">A bitwise combination of the enumeration values that provide options for matching.</param>
		/// <param name="matchTimeout">A time-out interval, or <see cref="F:System.Text.RegularExpressions.Regex.InfiniteMatchTimeout" /> to indicate that the method should not time out.</param>
		/// <returns>A string array.</returns>
		/// <exception cref="T:System.ArgumentException">A regular expression parsing error occurred.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> or <paramref name="pattern" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="options" /> is not a valid bitwise combination of <see cref="T:System.Text.RegularExpressions.RegexOptions" /> values.  
		/// -or-  
		/// <paramref name="matchTimeout" /> is negative, zero, or greater than approximately 24 days.</exception>
		/// <exception cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException">A time-out occurred. For more information about time-outs, see the Remarks section.</exception>
		// Token: 0x060002DC RID: 732 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DC")]
		[Address(RVA = "0x94AB60", Offset = "0x949F60", VA = "0x1094AB60")]
		public static string[] Split(string input, string pattern, RegexOptions options, TimeSpan matchTimeout)
		{
			return null;
		}

		/// <summary>Splits an input string into an array of substrings at the positions defined by a regular expression pattern specified in the <see cref="T:System.Text.RegularExpressions.Regex" /> constructor.</summary>
		/// <param name="input">The string to split.</param>
		/// <returns>An array of strings.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException">A time-out occurred. For more information about time-outs, see the Remarks section.</exception>
		// Token: 0x060002DD RID: 733 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DD")]
		[Address(RVA = "0x94A920", Offset = "0x949D20", VA = "0x1094A920")]
		public string[] Split(string input)
		{
			return null;
		}

		/// <summary>Splits an input string a specified maximum number of times into an array of substrings, at the positions defined by a regular expression specified in the <see cref="T:System.Text.RegularExpressions.Regex" /> constructor. The search for the regular expression pattern starts at a specified character position in the input string.</summary>
		/// <param name="input">The string to be split.</param>
		/// <param name="count">The maximum number of times the split can occur.</param>
		/// <param name="startat">The character position in the input string where the search will begin.</param>
		/// <returns>An array of strings.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startat" /> is less than zero or greater than the length of <paramref name="input" />.</exception>
		/// <exception cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException">A time-out occurred. For more information about time-outs, see the Remarks section.</exception>
		// Token: 0x060002DE RID: 734 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DE")]
		[Address(RVA = "0x94A9C0", Offset = "0x949DC0", VA = "0x1094A9C0")]
		public string[] Split(string input, int count, int startat)
		{
			return null;
		}

		/// <summary>Used by a <see cref="T:System.Text.RegularExpressions.Regex" /> object generated by the <see cref="Overload:System.Text.RegularExpressions.Regex.CompileToAssembly" /> method.</summary>
		/// <exception cref="T:System.NotSupportedException">References have already been initialized.</exception>
		// Token: 0x060002DF RID: 735 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002DF")]
		[Address(RVA = "0x949A50", Offset = "0x948E50", VA = "0x10949A50")]
		protected void InitializeReferences()
		{
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E0")]
		[Address(RVA = "0x94A5A0", Offset = "0x9499A0", VA = "0x1094A5A0")]
		internal Match Run(bool quick, int prevlen, string input, int beginning, int length, int startat)
		{
			return null;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E1")]
		[Address(RVA = "0x949E50", Offset = "0x949250", VA = "0x10949E50")]
		private static CachedCodeEntry LookupCachedAndUpdate(string key)
		{
			return null;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E2")]
		[Address(RVA = "0x949370", Offset = "0x948770", VA = "0x10949370")]
		private CachedCodeEntry CacheCode(string key)
		{
			return null;
		}

		/// <summary>Used by a <see cref="T:System.Text.RegularExpressions.Regex" /> object generated by the <see cref="Overload:System.Text.RegularExpressions.Regex.CompileToAssembly" /> method.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="P:System.Text.RegularExpressions.Regex.Options" /> property contains the <see cref="F:System.Text.RegularExpressions.RegexOptions.RightToLeft" /> option; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002E3 RID: 739 RVA: 0x00003180 File Offset: 0x00001380
		[Token(Token = "0x60002E3")]
		[Address(RVA = "0x94AD10", Offset = "0x94A110", VA = "0x1094AD10")]
		protected bool UseOptionR()
		{
			return default(bool);
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00003198 File Offset: 0x00001398
		[Token(Token = "0x60002E4")]
		[Address(RVA = "0x94ACF0", Offset = "0x94A0F0", VA = "0x1094ACF0")]
		internal bool UseOptionInvariant()
		{
			return default(bool);
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60002E5")]
		[Address(RVA = "0x94AE80", Offset = "0x94A280", VA = "0x1094AE80")]
		static Regex()
		{
		}

		/// <summary>Used by a <see cref="T:System.Text.RegularExpressions.Regex" /> object generated by the <see cref="Overload:System.Text.RegularExpressions.Regex.CompileToAssembly" /> method.</summary>
		// Token: 0x04000243 RID: 579
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000243")]
		protected internal string pattern;

		/// <summary>Used by a <see cref="T:System.Text.RegularExpressions.Regex" /> object generated by the <see cref="Overload:System.Text.RegularExpressions.Regex.CompileToAssembly" /> method.</summary>
		// Token: 0x04000244 RID: 580
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000244")]
		protected internal RegexRunnerFactory factory;

		/// <summary>Used by a <see cref="T:System.Text.RegularExpressions.Regex" /> object generated by the <see cref="Overload:System.Text.RegularExpressions.Regex.CompileToAssembly" /> method.</summary>
		// Token: 0x04000245 RID: 581
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000245")]
		protected internal RegexOptions roptions;

		// Token: 0x04000246 RID: 582
		[Token(Token = "0x4000246")]
		[NonSerialized]
		private static readonly TimeSpan MaximumMatchTimeout;

		/// <summary>Specifies that a pattern-matching operation should not time out.</summary>
		// Token: 0x04000247 RID: 583
		[Token(Token = "0x4000247")]
		[NonSerialized]
		public static readonly TimeSpan InfiniteMatchTimeout;

		/// <summary>The maximum amount of time that can elapse in a pattern-matching operation before the operation times out.</summary>
		// Token: 0x04000248 RID: 584
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000248")]
		[OptionalField]
		protected internal TimeSpan internalMatchTimeout;

		// Token: 0x04000249 RID: 585
		[Token(Token = "0x4000249")]
		[NonSerialized]
		internal static readonly TimeSpan FallbackDefaultMatchTimeout;

		// Token: 0x0400024A RID: 586
		[Token(Token = "0x400024A")]
		[NonSerialized]
		internal static readonly TimeSpan DefaultMatchTimeout;

		/// <summary>Used by a <see cref="T:System.Text.RegularExpressions.Regex" /> object generated by the <see cref="Overload:System.Text.RegularExpressions.Regex.CompileToAssembly" /> method.</summary>
		// Token: 0x0400024B RID: 587
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400024B")]
		protected internal Hashtable caps;

		/// <summary>Used by a <see cref="T:System.Text.RegularExpressions.Regex" /> object generated by the <see cref="Overload:System.Text.RegularExpressions.Regex.CompileToAssembly" /> method.</summary>
		// Token: 0x0400024C RID: 588
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400024C")]
		protected internal Hashtable capnames;

		/// <summary>Used by a <see cref="T:System.Text.RegularExpressions.Regex" /> object generated by the <see cref="Overload:System.Text.RegularExpressions.Regex.CompileToAssembly" /> method.</summary>
		// Token: 0x0400024D RID: 589
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400024D")]
		protected internal string[] capslist;

		/// <summary>Used by a <see cref="T:System.Text.RegularExpressions.Regex" /> object generated by the <see cref="Overload:System.Text.RegularExpressions.Regex.CompileToAssembly" /> method.</summary>
		// Token: 0x0400024E RID: 590
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400024E")]
		protected internal int capsize;

		// Token: 0x0400024F RID: 591
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400024F")]
		internal ExclusiveReference runnerref;

		// Token: 0x04000250 RID: 592
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000250")]
		internal SharedReference replref;

		// Token: 0x04000251 RID: 593
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000251")]
		internal RegexCode code;

		// Token: 0x04000252 RID: 594
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000252")]
		internal bool refsInitialized;

		// Token: 0x04000253 RID: 595
		[Token(Token = "0x4000253")]
		internal static LinkedList<CachedCodeEntry> livecode;

		// Token: 0x04000254 RID: 596
		[Token(Token = "0x4000254")]
		internal static int cacheSize;
	}
}
