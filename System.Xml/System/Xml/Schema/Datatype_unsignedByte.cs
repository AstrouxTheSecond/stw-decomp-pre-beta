using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001C4 RID: 452
	[Token(Token = "0x20001C4")]
	internal class Datatype_unsignedByte : Datatype_unsignedShort
	{
		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x0600116F RID: 4463 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004F7")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x600116F")]
			[Address(RVA = "0x824950", Offset = "0x823D50", VA = "0x10824950", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06001170 RID: 4464 RVA: 0x000085C8 File Offset: 0x000067C8
		[Token(Token = "0x170004F8")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001170")]
			[Address(RVA = "0x453170", Offset = "0x452570", VA = "0x10453170", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x06001171 RID: 4465 RVA: 0x000085E0 File Offset: 0x000067E0
		[Token(Token = "0x6001171")]
		[Address(RVA = "0x824660", Offset = "0x823A60", VA = "0x10824660", Slot = "14")]
		internal override int Compare(object value1, object value2)
		{
			return 0;
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06001172 RID: 4466 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004F9")]
		public override Type ValueType
		{
			[Token(Token = "0x6001172")]
			[Address(RVA = "0x8249F0", Offset = "0x823DF0", VA = "0x108249F0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06001173 RID: 4467 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004FA")]
		internal override Type ListValueType
		{
			[Token(Token = "0x6001173")]
			[Address(RVA = "0x8249A0", Offset = "0x823DA0", VA = "0x108249A0", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001174")]
		[Address(RVA = "0x8246D0", Offset = "0x823AD0", VA = "0x108246D0", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001175")]
		[Address(RVA = "0x824900", Offset = "0x823D00", VA = "0x10824900")]
		public Datatype_unsignedByte()
		{
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001176")]
		[Address(RVA = "0x824800", Offset = "0x823C00", VA = "0x10824800")]
		static Datatype_unsignedByte()
		{
		}

		// Token: 0x040008EF RID: 2287
		[Token(Token = "0x40008EF")]
		private static readonly Type atomicValueType;

		// Token: 0x040008F0 RID: 2288
		[Token(Token = "0x40008F0")]
		private static readonly Type listValueType;

		// Token: 0x040008F1 RID: 2289
		[Token(Token = "0x40008F1")]
		private static readonly FacetsChecker numeric10FacetsChecker;
	}
}
