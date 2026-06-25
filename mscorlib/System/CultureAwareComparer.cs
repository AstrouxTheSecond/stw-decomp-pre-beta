using System;
using System.Globalization;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000134 RID: 308
	[Token(Token = "0x2000134")]
	[Serializable]
	internal sealed class CultureAwareComparer : StringComparer
	{
		// Token: 0x06000BBE RID: 3006 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BBE")]
		[Address(RVA = "0x72D1D0", Offset = "0x72C5D0", VA = "0x1072D1D0")]
		internal CultureAwareComparer(CultureInfo culture, bool ignoreCase)
		{
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x0000A458 File Offset: 0x00008658
		[Token(Token = "0x6000BBF")]
		[Address(RVA = "0x72CFC0", Offset = "0x72C3C0", VA = "0x1072CFC0", Slot = "10")]
		public override int Compare(string x, string y)
		{
			return 0;
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x0000A470 File Offset: 0x00008670
		[Token(Token = "0x6000BC0")]
		[Address(RVA = "0x72D020", Offset = "0x72C420", VA = "0x1072D020", Slot = "11")]
		public override bool Equals(string x, string y)
		{
			return default(bool);
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x0000A488 File Offset: 0x00008688
		[Token(Token = "0x6000BC1")]
		[Address(RVA = "0x72D110", Offset = "0x72C510", VA = "0x1072D110", Slot = "12")]
		public override int GetHashCode(string obj)
		{
			return 0;
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x0000A4A0 File Offset: 0x000086A0
		[Token(Token = "0x6000BC2")]
		[Address(RVA = "0x72D080", Offset = "0x72C480", VA = "0x1072D080", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x0000A4B8 File Offset: 0x000086B8
		[Token(Token = "0x6000BC3")]
		[Address(RVA = "0x72D190", Offset = "0x72C590", VA = "0x1072D190", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x040004B2 RID: 1202
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004B2")]
		private CompareInfo _compareInfo;

		// Token: 0x040004B3 RID: 1203
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40004B3")]
		private bool _ignoreCase;

		// Token: 0x040004B4 RID: 1204
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004B4")]
		[OptionalField]
		private CompareOptions _options;
	}
}
