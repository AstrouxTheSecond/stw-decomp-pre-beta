using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001BE RID: 446
	[Token(Token = "0x20001BE")]
	internal class Datatype_short : Datatype_int
	{
		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06001142 RID: 4418 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004E0")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x6001142")]
			[Address(RVA = "0x823860", Offset = "0x822C60", VA = "0x10823860", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06001143 RID: 4419 RVA: 0x000084A8 File Offset: 0x000066A8
		[Token(Token = "0x170004E1")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001143")]
			[Address(RVA = "0x823900", Offset = "0x822D00", VA = "0x10823900", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x000084C0 File Offset: 0x000066C0
		[Token(Token = "0x6001144")]
		[Address(RVA = "0x823580", Offset = "0x822980", VA = "0x10823580", Slot = "14")]
		internal override int Compare(object value1, object value2)
		{
			return 0;
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06001145 RID: 4421 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004E2")]
		public override Type ValueType
		{
			[Token(Token = "0x6001145")]
			[Address(RVA = "0x823910", Offset = "0x822D10", VA = "0x10823910", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06001146 RID: 4422 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004E3")]
		internal override Type ListValueType
		{
			[Token(Token = "0x6001146")]
			[Address(RVA = "0x8238B0", Offset = "0x822CB0", VA = "0x108238B0", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001147")]
		[Address(RVA = "0x8235F0", Offset = "0x8229F0", VA = "0x108235F0", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001148")]
		[Address(RVA = "0x823810", Offset = "0x822C10", VA = "0x10823810")]
		public Datatype_short()
		{
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001149")]
		[Address(RVA = "0x823720", Offset = "0x822B20", VA = "0x10823720")]
		static Datatype_short()
		{
		}

		// Token: 0x040008DF RID: 2271
		[Token(Token = "0x40008DF")]
		private static readonly Type atomicValueType;

		// Token: 0x040008E0 RID: 2272
		[Token(Token = "0x40008E0")]
		private static readonly Type listValueType;

		// Token: 0x040008E1 RID: 2273
		[Token(Token = "0x40008E1")]
		private static readonly FacetsChecker numeric10FacetsChecker;
	}
}
