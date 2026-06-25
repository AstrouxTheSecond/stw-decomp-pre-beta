using System;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	/// <summary>Represents the results from a single successful subexpression capture.</summary>
	// Token: 0x02000098 RID: 152
	[Token(Token = "0x2000098")]
	[Serializable]
	public class Capture
	{
		// Token: 0x060002F2 RID: 754 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002F2")]
		[Address(RVA = "0x2A1560", Offset = "0x2A0960", VA = "0x102A1560")]
		internal Capture(string text, int i, int l)
		{
		}

		/// <summary>The position in the original string where the first character of the captured substring is found.</summary>
		/// <returns>The zero-based starting position in the original string where the captured substring is found.</returns>
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x000031F8 File Offset: 0x000013F8
		[Token(Token = "0x17000074")]
		public int Index
		{
			[Token(Token = "0x60002F3")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the length of the captured substring.</summary>
		/// <returns>The length of the captured substring.</returns>
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x00003210 File Offset: 0x00001410
		[Token(Token = "0x17000075")]
		public int Length
		{
			[Token(Token = "0x60002F4")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the captured substring from the input string.</summary>
		/// <returns>The substring that is captured by the match.</returns>
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000076")]
		public string Value
		{
			[Token(Token = "0x60002F5")]
			[Address(RVA = "0x935850", Offset = "0x934C50", VA = "0x10935850")]
			get
			{
				return null;
			}
		}

		/// <summary>Retrieves the captured substring from the input string by calling the <see cref="P:System.Text.RegularExpressions.Capture.Value" /> property.</summary>
		/// <returns>The substring that was captured by the match.</returns>
		// Token: 0x060002F6 RID: 758 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002F6")]
		[Address(RVA = "0x935850", Offset = "0x934C50", VA = "0x10935850", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002F7")]
		[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
		internal string GetOriginalString()
		{
			return null;
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002F8")]
		[Address(RVA = "0x9357E0", Offset = "0x934BE0", VA = "0x109357E0")]
		internal string GetLeftSubstring()
		{
			return null;
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002F9")]
		[Address(RVA = "0x935810", Offset = "0x934C10", VA = "0x10935810")]
		internal string GetRightSubstring()
		{
			return null;
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002FA")]
		[Address(RVA = "0x935880", Offset = "0x934C80", VA = "0x10935880")]
		internal Capture()
		{
		}

		// Token: 0x0400026C RID: 620
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400026C")]
		internal string _text;

		// Token: 0x0400026D RID: 621
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400026D")]
		internal int _index;

		// Token: 0x0400026E RID: 622
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400026E")]
		internal int _length;
	}
}
