using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001C5 RID: 453
	[Token(Token = "0x20001C5")]
	internal class Datatype_positiveInteger : Datatype_nonNegativeInteger
	{
		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06001177 RID: 4471 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004FB")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x6001177")]
			[Address(RVA = "0x823520", Offset = "0x822920", VA = "0x10823520", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06001178 RID: 4472 RVA: 0x000085F8 File Offset: 0x000067F8
		[Token(Token = "0x170004FC")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001178")]
			[Address(RVA = "0x823570", Offset = "0x822970", VA = "0x10823570", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x06001179 RID: 4473 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001179")]
		[Address(RVA = "0x823490", Offset = "0x822890", VA = "0x10823490")]
		public Datatype_positiveInteger()
		{
		}

		// Token: 0x0600117A RID: 4474 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600117A")]
		[Address(RVA = "0x8233E0", Offset = "0x8227E0", VA = "0x108233E0")]
		static Datatype_positiveInteger()
		{
		}

		// Token: 0x040008F2 RID: 2290
		[Token(Token = "0x40008F2")]
		private static readonly FacetsChecker numeric10FacetsChecker;
	}
}
