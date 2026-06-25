using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001CC RID: 460
	[Token(Token = "0x20001CC")]
	internal class Datatype_uuid : Datatype_anySimpleType
	{
		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06001192 RID: 4498 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000504")]
		public override Type ValueType
		{
			[Token(Token = "0x6001192")]
			[Address(RVA = "0x825B50", Offset = "0x824F50", VA = "0x10825B50", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06001193 RID: 4499 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000505")]
		internal override Type ListValueType
		{
			[Token(Token = "0x6001193")]
			[Address(RVA = "0x825B00", Offset = "0x824F00", VA = "0x10825B00", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06001194 RID: 4500 RVA: 0x00008670 File Offset: 0x00006870
		[Token(Token = "0x17000506")]
		internal override RestrictionFlags ValidRestrictionFlags
		{
			[Token(Token = "0x6001194")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "27")]
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x06001195 RID: 4501 RVA: 0x00008688 File Offset: 0x00006888
		[Token(Token = "0x6001195")]
		[Address(RVA = "0x825750", Offset = "0x824B50", VA = "0x10825750", Slot = "14")]
		internal override int Compare(object value1, object value2)
		{
			return 0;
		}

		// Token: 0x06001196 RID: 4502 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001196")]
		[Address(RVA = "0x8257D0", Offset = "0x824BD0", VA = "0x108257D0", Slot = "6")]
		public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr)
		{
			return null;
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001197")]
		[Address(RVA = "0x825960", Offset = "0x824D60", VA = "0x10825960", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x06001198 RID: 4504 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001198")]
		[Address(RVA = "0x825A70", Offset = "0x824E70", VA = "0x10825A70")]
		public Datatype_uuid()
		{
		}

		// Token: 0x06001199 RID: 4505 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001199")]
		[Address(RVA = "0x8259F0", Offset = "0x824DF0", VA = "0x108259F0")]
		static Datatype_uuid()
		{
		}

		// Token: 0x040008F7 RID: 2295
		[Token(Token = "0x40008F7")]
		private static readonly Type atomicValueType;

		// Token: 0x040008F8 RID: 2296
		[Token(Token = "0x40008F8")]
		private static readonly Type listValueType;
	}
}
