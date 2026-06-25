using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001BC RID: 444
	[Token(Token = "0x20001BC")]
	internal class Datatype_long : Datatype_integer
	{
		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06001131 RID: 4401 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004D7")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x6001131")]
			[Address(RVA = "0x822E30", Offset = "0x822230", VA = "0x10822E30", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06001132 RID: 4402 RVA: 0x00008430 File Offset: 0x00006630
		[Token(Token = "0x170004D8")]
		internal override bool HasValueFacets
		{
			[Token(Token = "0x6001132")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "11")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06001133 RID: 4403 RVA: 0x00008448 File Offset: 0x00006648
		[Token(Token = "0x170004D9")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001133")]
			[Address(RVA = "0x822ED0", Offset = "0x8222D0", VA = "0x10822ED0", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x00008460 File Offset: 0x00006660
		[Token(Token = "0x6001134")]
		[Address(RVA = "0x822B90", Offset = "0x821F90", VA = "0x10822B90", Slot = "14")]
		internal override int Compare(object value1, object value2)
		{
			return 0;
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06001135 RID: 4405 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004DA")]
		public override Type ValueType
		{
			[Token(Token = "0x6001135")]
			[Address(RVA = "0x822EE0", Offset = "0x8222E0", VA = "0x10822EE0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06001136 RID: 4406 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004DB")]
		internal override Type ListValueType
		{
			[Token(Token = "0x6001136")]
			[Address(RVA = "0x822E80", Offset = "0x822280", VA = "0x10822E80", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001137")]
		[Address(RVA = "0x822C00", Offset = "0x822000", VA = "0x10822C00", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001138")]
		[Address(RVA = "0x822B30", Offset = "0x821F30", VA = "0x10822B30")]
		public Datatype_long()
		{
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001139")]
		[Address(RVA = "0x822D40", Offset = "0x822140", VA = "0x10822D40")]
		static Datatype_long()
		{
		}

		// Token: 0x040008D9 RID: 2265
		[Token(Token = "0x40008D9")]
		private static readonly Type atomicValueType;

		// Token: 0x040008DA RID: 2266
		[Token(Token = "0x40008DA")]
		private static readonly Type listValueType;

		// Token: 0x040008DB RID: 2267
		[Token(Token = "0x40008DB")]
		private static readonly FacetsChecker numeric10FacetsChecker;
	}
}
