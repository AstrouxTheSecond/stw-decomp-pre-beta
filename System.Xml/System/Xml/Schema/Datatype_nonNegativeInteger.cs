using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001C0 RID: 448
	[Token(Token = "0x20001C0")]
	internal class Datatype_nonNegativeInteger : Datatype_integer
	{
		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06001152 RID: 4434 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004E8")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x6001152")]
			[Address(RVA = "0x823260", Offset = "0x822660", VA = "0x10823260", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06001153 RID: 4435 RVA: 0x00008508 File Offset: 0x00006708
		[Token(Token = "0x170004E9")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001153")]
			[Address(RVA = "0x451A20", Offset = "0x450E20", VA = "0x10451A20", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06001154 RID: 4436 RVA: 0x00008520 File Offset: 0x00006720
		[Token(Token = "0x170004EA")]
		internal override bool HasValueFacets
		{
			[Token(Token = "0x6001154")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "11")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001155")]
		[Address(RVA = "0x822B30", Offset = "0x821F30", VA = "0x10822B30")]
		public Datatype_nonNegativeInteger()
		{
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001156")]
		[Address(RVA = "0x8231B0", Offset = "0x8225B0", VA = "0x108231B0")]
		static Datatype_nonNegativeInteger()
		{
		}

		// Token: 0x040008E5 RID: 2277
		[Token(Token = "0x40008E5")]
		private static readonly FacetsChecker numeric10FacetsChecker;
	}
}
