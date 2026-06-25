using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005DE RID: 1502
	[Token(Token = "0x20005DE")]
	internal sealed class NameInfo : ConcurrentSetItem<KeyValuePair<string, EventTags>, NameInfo>
	{
		// Token: 0x06002B8D RID: 11149 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B8D")]
		[Address(RVA = "0x3E6230", Offset = "0x3E5630", VA = "0x103E6230")]
		internal static void ReserveEventIDsBelow(int eventId)
		{
		}

		// Token: 0x06002B8E RID: 11150 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B8E")]
		[Address(RVA = "0x3E6310", Offset = "0x3E5710", VA = "0x103E6310")]
		public NameInfo(string name, EventTags tags, int typeMetadataSize)
		{
		}

		// Token: 0x06002B8F RID: 11151 RVA: 0x00017280 File Offset: 0x00015480
		[Token(Token = "0x6002B8F")]
		[Address(RVA = "0x3E61C0", Offset = "0x3E55C0", VA = "0x103E61C0", Slot = "4")]
		public override int Compare(NameInfo other)
		{
			return 0;
		}

		// Token: 0x06002B90 RID: 11152 RVA: 0x00017298 File Offset: 0x00015498
		[Token(Token = "0x6002B90")]
		[Address(RVA = "0x3E61F0", Offset = "0x3E55F0", VA = "0x103E61F0", Slot = "5")]
		public override int Compare(KeyValuePair<string, EventTags> key)
		{
			return 0;
		}

		// Token: 0x06002B91 RID: 11153 RVA: 0x000172B0 File Offset: 0x000154B0
		[Token(Token = "0x6002B91")]
		[Address(RVA = "0x3E60F0", Offset = "0x3E54F0", VA = "0x103E60F0")]
		private int Compare(string otherName, EventTags otherTags)
		{
			return 0;
		}

		// Token: 0x06002B92 RID: 11154 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002B92")]
		[Address(RVA = "0x3E62E0", Offset = "0x3E56E0", VA = "0x103E62E0")]
		static NameInfo()
		{
		}

		// Token: 0x0400188C RID: 6284
		[Token(Token = "0x400188C")]
		private static int lastIdentity;

		// Token: 0x0400188D RID: 6285
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400188D")]
		internal readonly string name;

		// Token: 0x0400188E RID: 6286
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400188E")]
		internal readonly EventTags tags;

		// Token: 0x0400188F RID: 6287
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400188F")]
		internal readonly int identity;

		// Token: 0x04001890 RID: 6288
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001890")]
		internal readonly byte[] nameMetadata;
	}
}
