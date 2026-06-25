using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001BB RID: 443
	[Token(Token = "0x20001BB")]
	internal class Datatype_negativeInteger : Datatype_nonPositiveInteger
	{
		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x0600112D RID: 4397 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004D5")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x600112D")]
			[Address(RVA = "0x823150", Offset = "0x822550", VA = "0x10823150", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x0600112E RID: 4398 RVA: 0x00008418 File Offset: 0x00006618
		[Token(Token = "0x170004D6")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x600112E")]
			[Address(RVA = "0x8231A0", Offset = "0x8225A0", VA = "0x108231A0", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x0600112F RID: 4399 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600112F")]
		[Address(RVA = "0x8230C0", Offset = "0x8224C0", VA = "0x108230C0")]
		public Datatype_negativeInteger()
		{
		}

		// Token: 0x06001130 RID: 4400 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001130")]
		[Address(RVA = "0x823000", Offset = "0x822400", VA = "0x10823000")]
		static Datatype_negativeInteger()
		{
		}

		// Token: 0x040008D8 RID: 2264
		[Token(Token = "0x40008D8")]
		private static readonly FacetsChecker numeric10FacetsChecker;
	}
}
