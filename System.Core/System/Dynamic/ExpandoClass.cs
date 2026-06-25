using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Dynamic
{
	// Token: 0x02000256 RID: 598
	[Token(Token = "0x2000256")]
	internal class ExpandoClass
	{
		// Token: 0x06000B58 RID: 2904 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B58")]
		[Address(RVA = "0x4585B0", Offset = "0x4579B0", VA = "0x104585B0")]
		internal ExpandoClass()
		{
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B59")]
		[Address(RVA = "0x458580", Offset = "0x457980", VA = "0x10458580")]
		internal ExpandoClass(string[] keys, int hashCode)
		{
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B5A")]
		[Address(RVA = "0x457EA0", Offset = "0x4572A0", VA = "0x10457EA0")]
		internal ExpandoClass FindNewClass(string newKey)
		{
			return null;
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B5B")]
		[Address(RVA = "0x458210", Offset = "0x457610", VA = "0x10458210")]
		private List<WeakReference> GetTransitionList(int hashCode)
		{
			return null;
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x000060F0 File Offset: 0x000042F0
		[Token(Token = "0x6000B5C")]
		[Address(RVA = "0x4584D0", Offset = "0x4578D0", VA = "0x104584D0")]
		internal int GetValueIndex(string name, bool caseInsensitive, ExpandoObject obj)
		{
			return 0;
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x00006108 File Offset: 0x00004308
		[Token(Token = "0x6000B5D")]
		[Address(RVA = "0x458450", Offset = "0x457850", VA = "0x10458450")]
		internal int GetValueIndexCaseSensitive(string name)
		{
			return 0;
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x00006120 File Offset: 0x00004320
		[Token(Token = "0x6000B5E")]
		[Address(RVA = "0x4582D0", Offset = "0x4576D0", VA = "0x104582D0")]
		private int GetValueIndexCaseInsensitive(string name, ExpandoObject obj)
		{
			return 0;
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000B5F RID: 2911 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700025A")]
		internal string[] Keys
		{
			[Token(Token = "0x6000B5F")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000B60")]
		[Address(RVA = "0x458500", Offset = "0x457900", VA = "0x10458500")]
		static ExpandoClass()
		{
		}

		// Token: 0x0400040E RID: 1038
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400040E")]
		private readonly string[] _keys;

		// Token: 0x0400040F RID: 1039
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400040F")]
		private readonly int _hashCode;

		// Token: 0x04000410 RID: 1040
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000410")]
		private Dictionary<int, List<WeakReference>> _transitions;

		// Token: 0x04000411 RID: 1041
		[Token(Token = "0x4000411")]
		internal static readonly ExpandoClass Empty;
	}
}
