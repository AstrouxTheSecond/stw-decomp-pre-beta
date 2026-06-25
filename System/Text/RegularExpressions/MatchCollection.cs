using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	/// <summary>Represents the set of successful matches found by iteratively applying a regular expression pattern to the input string.</summary>
	// Token: 0x020000A7 RID: 167
	[Token(Token = "0x20000A7")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	public class MatchCollection : ICollection, IEnumerable
	{
		// Token: 0x0600038F RID: 911 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600038F")]
		[Address(RVA = "0x936670", Offset = "0x935A70", VA = "0x10936670")]
		internal MatchCollection(Regex regex, string input, int beginning, int length, int startat)
		{
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000390")]
		[Address(RVA = "0x9364E0", Offset = "0x9358E0", VA = "0x109364E0")]
		internal Match GetMatch(int i)
		{
			return null;
		}

		/// <summary>Gets the number of matches.</summary>
		/// <returns>The number of matches.</returns>
		/// <exception cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException">A time-out occurred.</exception>
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000391 RID: 913 RVA: 0x000036D8 File Offset: 0x000018D8
		[Token(Token = "0x17000085")]
		public int Count
		{
			[Token(Token = "0x6000391")]
			[Address(RVA = "0x936770", Offset = "0x935B70", VA = "0x10936770", Slot = "5")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the collection.</summary>
		/// <returns>An object that can be used to synchronize access to the collection. This property always returns the object itself.</returns>
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000392 RID: 914 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000086")]
		public object SyncRoot
		{
			[Token(Token = "0x6000392")]
			[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Copies all the elements of the collection to the given array starting at the given index.</summary>
		/// <param name="array">The array the collection is to be copied into.</param>
		/// <param name="arrayIndex">The position in the array where copying is to begin.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is a multi-dimensional array.</exception>
		/// <exception cref="T:System.IndexOutOfRangeException">
		///   <paramref name="arrayIndex" /> is outside the bounds of <paramref name="array" />.  
		/// -or-  
		/// <paramref name="arrayIndex" /> plus <see cref="P:System.Text.RegularExpressions.MatchCollection.Count" /> is outside the bounds of <paramref name="array" />.</exception>
		/// <exception cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException">A time-out occurred.</exception>
		// Token: 0x06000393 RID: 915 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000393")]
		[Address(RVA = "0x9362C0", Offset = "0x9356C0", VA = "0x109362C0", Slot = "4")]
		public void CopyTo(Array array, int arrayIndex)
		{
		}

		/// <summary>Provides an enumerator that iterates through the collection.</summary>
		/// <returns>An object that contains all <see cref="T:System.Text.RegularExpressions.Match" /> objects within the <see cref="T:System.Text.RegularExpressions.MatchCollection" />.</returns>
		/// <exception cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException">A time-out occurred.</exception>
		// Token: 0x06000394 RID: 916 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000394")]
		[Address(RVA = "0x936490", Offset = "0x935890", VA = "0x10936490", Slot = "7")]
		public IEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000395")]
		[Address(RVA = "0x936640", Offset = "0x935A40", VA = "0x10936640")]
		static MatchCollection()
		{
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000396")]
		[Address(RVA = "0x936740", Offset = "0x935B40", VA = "0x10936740")]
		internal MatchCollection()
		{
		}

		// Token: 0x040002BD RID: 701
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002BD")]
		internal Regex _regex;

		// Token: 0x040002BE RID: 702
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002BE")]
		internal ArrayList _matches;

		// Token: 0x040002BF RID: 703
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002BF")]
		internal bool _done;

		// Token: 0x040002C0 RID: 704
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40002C0")]
		internal string _input;

		// Token: 0x040002C1 RID: 705
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002C1")]
		internal int _beginning;

		// Token: 0x040002C2 RID: 706
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40002C2")]
		internal int _length;

		// Token: 0x040002C3 RID: 707
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002C3")]
		internal int _startat;

		// Token: 0x040002C4 RID: 708
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40002C4")]
		internal int _prevlen;

		// Token: 0x040002C5 RID: 709
		[Token(Token = "0x40002C5")]
		private static int infinite;
	}
}
