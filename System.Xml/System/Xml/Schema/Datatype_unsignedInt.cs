using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001C2 RID: 450
	[Token(Token = "0x20001C2")]
	internal class Datatype_unsignedInt : Datatype_unsignedLong
	{
		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x0600115F RID: 4447 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004EF")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x600115F")]
			[Address(RVA = "0x824D30", Offset = "0x824130", VA = "0x10824D30", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06001160 RID: 4448 RVA: 0x00008568 File Offset: 0x00006768
		[Token(Token = "0x170004F0")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001160")]
			[Address(RVA = "0x824DD0", Offset = "0x8241D0", VA = "0x10824DD0", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x00008580 File Offset: 0x00006780
		[Token(Token = "0x6001161")]
		[Address(RVA = "0x824A40", Offset = "0x823E40", VA = "0x10824A40", Slot = "14")]
		internal override int Compare(object value1, object value2)
		{
			return 0;
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06001162 RID: 4450 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004F1")]
		public override Type ValueType
		{
			[Token(Token = "0x6001162")]
			[Address(RVA = "0x824DE0", Offset = "0x8241E0", VA = "0x10824DE0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06001163 RID: 4451 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004F2")]
		internal override Type ListValueType
		{
			[Token(Token = "0x6001163")]
			[Address(RVA = "0x824D80", Offset = "0x824180", VA = "0x10824D80", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001164")]
		[Address(RVA = "0x824AB0", Offset = "0x823EB0", VA = "0x10824AB0", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001165")]
		[Address(RVA = "0x824CE0", Offset = "0x8240E0", VA = "0x10824CE0")]
		public Datatype_unsignedInt()
		{
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001166")]
		[Address(RVA = "0x824BE0", Offset = "0x823FE0", VA = "0x10824BE0")]
		static Datatype_unsignedInt()
		{
		}

		// Token: 0x040008E9 RID: 2281
		[Token(Token = "0x40008E9")]
		private static readonly Type atomicValueType;

		// Token: 0x040008EA RID: 2282
		[Token(Token = "0x40008EA")]
		private static readonly Type listValueType;

		// Token: 0x040008EB RID: 2283
		[Token(Token = "0x40008EB")]
		private static readonly FacetsChecker numeric10FacetsChecker;
	}
}
