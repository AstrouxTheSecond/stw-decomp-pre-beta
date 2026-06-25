using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Globalization
{
	// Token: 0x020002E7 RID: 743
	[Token(Token = "0x20002E7")]
	internal static class EncodingTable
	{
		// Token: 0x06001A9E RID: 6814 RVA: 0x00011E20 File Offset: 0x00010020
		[Token(Token = "0x6001A9E")]
		[Address(RVA = "0xA76C50", Offset = "0xA76050", VA = "0x10A76C50")]
		private static int GetNumEncodingItems()
		{
			return 0;
		}

		// Token: 0x06001A9F RID: 6815 RVA: 0x00011E38 File Offset: 0x00010038
		[Token(Token = "0x6001A9F")]
		[Address(RVA = "0xA76940", Offset = "0xA75D40", VA = "0x10A76940")]
		private static InternalEncodingDataItem ENC(string name, ushort cp)
		{
			return default(InternalEncodingDataItem);
		}

		// Token: 0x06001AA0 RID: 6816 RVA: 0x00011E50 File Offset: 0x00010050
		[Token(Token = "0x6001AA0")]
		[Address(RVA = "0xA76CB0", Offset = "0xA760B0", VA = "0x10A76CB0")]
		private static InternalCodePageDataItem MapCodePageDataItem(ushort cp, ushort fcp, string names, uint flags)
		{
			return default(InternalCodePageDataItem);
		}

		// Token: 0x06001AA1 RID: 6817 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001AA1")]
		[Address(RVA = "0xA76CE0", Offset = "0xA760E0", VA = "0x10A76CE0")]
		static EncodingTable()
		{
		}

		// Token: 0x06001AA2 RID: 6818 RVA: 0x00011E68 File Offset: 0x00010068
		[Token(Token = "0x6001AA2")]
		[Address(RVA = "0xA7D4C0", Offset = "0xA7C8C0", VA = "0x10A7D4C0")]
		private static int internalGetCodePageFromName(string name)
		{
			return 0;
		}

		// Token: 0x06001AA3 RID: 6819 RVA: 0x00011E80 File Offset: 0x00010080
		[Token(Token = "0x6001AA3")]
		[Address(RVA = "0xA76B10", Offset = "0xA75F10", VA = "0x10A76B10")]
		internal static int GetCodePageFromName(string name)
		{
			return 0;
		}

		// Token: 0x06001AA4 RID: 6820 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AA4")]
		[Address(RVA = "0xA76960", Offset = "0xA75D60", VA = "0x10A76960")]
		internal static CodePageDataItem GetCodePageDataItem(int codepage)
		{
			return null;
		}

		// Token: 0x04000ED4 RID: 3796
		[Token(Token = "0x4000ED4")]
		internal static InternalEncodingDataItem[] encodingDataPtr;

		// Token: 0x04000ED5 RID: 3797
		[Token(Token = "0x4000ED5")]
		internal static InternalCodePageDataItem[] codePageDataPtr;

		// Token: 0x04000ED6 RID: 3798
		[Token(Token = "0x4000ED6")]
		private static int lastEncodingItem;

		// Token: 0x04000ED7 RID: 3799
		[Token(Token = "0x4000ED7")]
		private static Hashtable hashByName;

		// Token: 0x04000ED8 RID: 3800
		[Token(Token = "0x4000ED8")]
		private static Hashtable hashByCodePage;
	}
}
