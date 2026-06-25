using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001BA RID: 442
	[Token(Token = "0x20001BA")]
	internal class Datatype_nonPositiveInteger : Datatype_integer
	{
		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06001128 RID: 4392 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004D2")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x6001128")]
			[Address(RVA = "0x823370", Offset = "0x822770", VA = "0x10823370", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06001129 RID: 4393 RVA: 0x000083E8 File Offset: 0x000065E8
		[Token(Token = "0x170004D3")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001129")]
			[Address(RVA = "0x8233C0", Offset = "0x8227C0", VA = "0x108233C0", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x0600112A RID: 4394 RVA: 0x00008400 File Offset: 0x00006600
		[Token(Token = "0x170004D4")]
		internal override bool HasValueFacets
		{
			[Token(Token = "0x600112A")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "11")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600112B RID: 4395 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600112B")]
		[Address(RVA = "0x822B30", Offset = "0x821F30", VA = "0x10822B30")]
		public Datatype_nonPositiveInteger()
		{
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600112C")]
		[Address(RVA = "0x8232B0", Offset = "0x8226B0", VA = "0x108232B0")]
		static Datatype_nonPositiveInteger()
		{
		}

		// Token: 0x040008D7 RID: 2263
		[Token(Token = "0x40008D7")]
		private static readonly FacetsChecker numeric10FacetsChecker;
	}
}
