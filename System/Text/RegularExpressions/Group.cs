using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	/// <summary>Represents the results from a single capturing group.</summary>
	// Token: 0x020000A1 RID: 161
	[Token(Token = "0x20000A1")]
	[Serializable]
	public class Group : Capture
	{
		// Token: 0x06000342 RID: 834 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000342")]
		[Address(RVA = "0x9361E0", Offset = "0x9355E0", VA = "0x109361E0")]
		internal Group(string text, int[] caps, int capcount, string name)
		{
		}

		/// <summary>Gets a value indicating whether the match is successful.</summary>
		/// <returns>
		///   <see langword="true" /> if the match is successful; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000343 RID: 835 RVA: 0x00003498 File Offset: 0x00001698
		[Token(Token = "0x1700007C")]
		public bool Success
		{
			[Token(Token = "0x6000343")]
			[Address(RVA = "0x3585C0", Offset = "0x3579C0", VA = "0x103585C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000344")]
		[Address(RVA = "0x936100", Offset = "0x935500", VA = "0x10936100")]
		static Group()
		{
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000345")]
		[Address(RVA = "0x9361B0", Offset = "0x9355B0", VA = "0x109361B0")]
		internal Group()
		{
		}

		// Token: 0x0400029E RID: 670
		[Token(Token = "0x400029E")]
		internal static Group _emptygroup;

		// Token: 0x0400029F RID: 671
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400029F")]
		internal int[] _caps;

		// Token: 0x040002A0 RID: 672
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002A0")]
		internal int _capcount;

		// Token: 0x040002A1 RID: 673
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40002A1")]
		[OptionalField]
		internal string _name;
	}
}
