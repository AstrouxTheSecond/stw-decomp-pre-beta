using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x02000182 RID: 386
	[Token(Token = "0x2000182")]
	internal class CaseInsensitiveAscii : IEqualityComparer, IComparer
	{
		// Token: 0x06000845 RID: 2117 RVA: 0x00004F38 File Offset: 0x00003138
		[Token(Token = "0x6000845")]
		[Address(RVA = "0x843550", Offset = "0x842950", VA = "0x10843550", Slot = "5")]
		public int GetHashCode(object myObject)
		{
			return 0;
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x00004F50 File Offset: 0x00003150
		[Token(Token = "0x6000846")]
		[Address(RVA = "0x843020", Offset = "0x842420", VA = "0x10843020", Slot = "6")]
		public int Compare(object firstObject, object secondObject)
		{
			return 0;
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00004F68 File Offset: 0x00003168
		[Token(Token = "0x6000847")]
		[Address(RVA = "0x843460", Offset = "0x842860", VA = "0x10843460")]
		private int FastGetHashCode(string myString)
		{
			return 0;
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x00004F80 File Offset: 0x00003180
		[Token(Token = "0x6000848")]
		[Address(RVA = "0x843160", Offset = "0x842560", VA = "0x10843160", Slot = "4")]
		public bool Equals(object firstObject, object secondObject)
		{
			return default(bool);
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000849")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public CaseInsensitiveAscii()
		{
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600084A")]
		[Address(RVA = "0x843650", Offset = "0x842A50", VA = "0x10843650")]
		static CaseInsensitiveAscii()
		{
		}

		// Token: 0x040005CA RID: 1482
		[Token(Token = "0x40005CA")]
		internal static readonly CaseInsensitiveAscii StaticInstance;

		// Token: 0x040005CB RID: 1483
		[Token(Token = "0x40005CB")]
		internal static readonly byte[] AsciiToLower;
	}
}
