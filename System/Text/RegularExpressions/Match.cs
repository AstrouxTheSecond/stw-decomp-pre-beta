using System;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	/// <summary>Represents the results from a single regular expression match.</summary>
	// Token: 0x020000A5 RID: 165
	[Token(Token = "0x20000A5")]
	[Serializable]
	public class Match : Group
	{
		/// <summary>Gets the empty group. All failed matches return this empty match.</summary>
		/// <returns>An empty match.</returns>
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600037D RID: 893 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000082")]
		public static Match Empty
		{
			[Token(Token = "0x600037D")]
			[Address(RVA = "0x937470", Offset = "0x936870", VA = "0x10937470")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600037E")]
		[Address(RVA = "0x937320", Offset = "0x936720", VA = "0x10937320")]
		internal Match(Regex regex, int capcount, string text, int begpos, int len, int startpos)
		{
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600037F")]
		[Address(RVA = "0x937090", Offset = "0x936490", VA = "0x10937090", Slot = "4")]
		internal virtual void Reset(Regex regex, string text, int textbeg, int textend, int textstart)
		{
		}

		/// <summary>Gets a collection of groups matched by the regular expression.</summary>
		/// <returns>The character groups matched by the pattern.</returns>
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000380 RID: 896 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000083")]
		public virtual GroupCollection Groups
		{
			[Token(Token = "0x6000380")]
			[Address(RVA = "0x9374C0", Offset = "0x9368C0", VA = "0x109374C0", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns a new <see cref="T:System.Text.RegularExpressions.Match" /> object with the results for the next match, starting at the position at which the last match ended (at the character after the last matched character).</summary>
		/// <returns>The next regular expression match.</returns>
		/// <exception cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException">A time-out occurred.</exception>
		// Token: 0x06000381 RID: 897 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000381")]
		[Address(RVA = "0x937020", Offset = "0x936420", VA = "0x10937020")]
		public Match NextMatch()
		{
			return null;
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000382")]
		[Address(RVA = "0x936D40", Offset = "0x936140", VA = "0x10936D40", Slot = "6")]
		internal virtual string GroupToStringImpl(int groupnum)
		{
			return null;
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000383")]
		[Address(RVA = "0x936EB0", Offset = "0x9362B0", VA = "0x10936EB0")]
		internal string LastGroupToStringImpl()
		{
			return null;
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000384")]
		[Address(RVA = "0x9369A0", Offset = "0x935DA0", VA = "0x109369A0", Slot = "7")]
		internal virtual void AddMatch(int cap, int start, int len)
		{
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000385")]
		[Address(RVA = "0x936C20", Offset = "0x936020", VA = "0x10936C20", Slot = "8")]
		internal virtual void BalanceMatch(int cap)
		{
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000386")]
		[Address(RVA = "0x937060", Offset = "0x936460", VA = "0x10937060", Slot = "9")]
		internal virtual void RemoveMatch(int cap)
		{
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00003690 File Offset: 0x00001890
		[Token(Token = "0x6000387")]
		[Address(RVA = "0x936E20", Offset = "0x936220", VA = "0x10936E20", Slot = "10")]
		internal virtual bool IsMatched(int cap)
		{
			return default(bool);
		}

		// Token: 0x06000388 RID: 904 RVA: 0x000036A8 File Offset: 0x000018A8
		[Token(Token = "0x6000388")]
		[Address(RVA = "0x936EE0", Offset = "0x9362E0", VA = "0x10936EE0", Slot = "11")]
		internal virtual int MatchIndex(int cap)
		{
			return 0;
		}

		// Token: 0x06000389 RID: 905 RVA: 0x000036C0 File Offset: 0x000018C0
		[Token(Token = "0x6000389")]
		[Address(RVA = "0x936F80", Offset = "0x936380", VA = "0x10936F80", Slot = "12")]
		internal virtual int MatchLength(int cap)
		{
			return 0;
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600038A")]
		[Address(RVA = "0x937110", Offset = "0x936510", VA = "0x10937110", Slot = "13")]
		internal virtual void Tidy(int textpos)
		{
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600038B")]
		[Address(RVA = "0x9372C0", Offset = "0x9366C0", VA = "0x109372C0")]
		static Match()
		{
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600038C")]
		[Address(RVA = "0x937440", Offset = "0x936840", VA = "0x10937440")]
		internal Match()
		{
		}

		// Token: 0x040002B2 RID: 690
		[Token(Token = "0x40002B2")]
		internal static Match _empty;

		// Token: 0x040002B3 RID: 691
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002B3")]
		internal GroupCollection _groupcoll;

		// Token: 0x040002B4 RID: 692
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40002B4")]
		internal Regex _regex;

		// Token: 0x040002B5 RID: 693
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40002B5")]
		internal int _textbeg;

		// Token: 0x040002B6 RID: 694
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40002B6")]
		internal int _textpos;

		// Token: 0x040002B7 RID: 695
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40002B7")]
		internal int _textend;

		// Token: 0x040002B8 RID: 696
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40002B8")]
		internal int _textstart;

		// Token: 0x040002B9 RID: 697
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40002B9")]
		internal int[][] _matches;

		// Token: 0x040002BA RID: 698
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40002BA")]
		internal int[] _matchcount;

		// Token: 0x040002BB RID: 699
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40002BB")]
		internal bool _balancing;
	}
}
