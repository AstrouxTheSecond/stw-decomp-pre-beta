using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001BD RID: 445
	[Token(Token = "0x20001BD")]
	internal class Datatype_int : Datatype_long
	{
		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x0600113A RID: 4410 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004DC")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x600113A")]
			[Address(RVA = "0x822910", Offset = "0x821D10", VA = "0x10822910", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x0600113B RID: 4411 RVA: 0x00008478 File Offset: 0x00006678
		[Token(Token = "0x170004DD")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x600113B")]
			[Address(RVA = "0x8229B0", Offset = "0x821DB0", VA = "0x108229B0", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x00008490 File Offset: 0x00006690
		[Token(Token = "0x600113C")]
		[Address(RVA = "0x8225F0", Offset = "0x8219F0", VA = "0x108225F0", Slot = "14")]
		internal override int Compare(object value1, object value2)
		{
			return 0;
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x0600113D RID: 4413 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004DE")]
		public override Type ValueType
		{
			[Token(Token = "0x600113D")]
			[Address(RVA = "0x8229C0", Offset = "0x821DC0", VA = "0x108229C0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x0600113E RID: 4414 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004DF")]
		internal override Type ListValueType
		{
			[Token(Token = "0x600113E")]
			[Address(RVA = "0x822960", Offset = "0x821D60", VA = "0x10822960", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600113F")]
		[Address(RVA = "0x822660", Offset = "0x821A60", VA = "0x10822660", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001140")]
		[Address(RVA = "0x822880", Offset = "0x821C80", VA = "0x10822880")]
		public Datatype_int()
		{
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001141")]
		[Address(RVA = "0x822790", Offset = "0x821B90", VA = "0x10822790")]
		static Datatype_int()
		{
		}

		// Token: 0x040008DC RID: 2268
		[Token(Token = "0x40008DC")]
		private static readonly Type atomicValueType;

		// Token: 0x040008DD RID: 2269
		[Token(Token = "0x40008DD")]
		private static readonly Type listValueType;

		// Token: 0x040008DE RID: 2270
		[Token(Token = "0x40008DE")]
		private static readonly FacetsChecker numeric10FacetsChecker;
	}
}
