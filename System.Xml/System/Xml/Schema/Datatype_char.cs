using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001CA RID: 458
	[Token(Token = "0x20001CA")]
	internal class Datatype_char : Datatype_anySimpleType
	{
		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06001187 RID: 4487 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000501")]
		public override Type ValueType
		{
			[Token(Token = "0x6001187")]
			[Address(RVA = "0x81FED0", Offset = "0x81F2D0", VA = "0x1081FED0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06001188 RID: 4488 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000502")]
		internal override Type ListValueType
		{
			[Token(Token = "0x6001188")]
			[Address(RVA = "0x81FE80", Offset = "0x81F280", VA = "0x1081FE80", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06001189 RID: 4489 RVA: 0x00008640 File Offset: 0x00006840
		[Token(Token = "0x17000503")]
		internal override RestrictionFlags ValidRestrictionFlags
		{
			[Token(Token = "0x6001189")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "27")]
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x0600118A RID: 4490 RVA: 0x00008658 File Offset: 0x00006858
		[Token(Token = "0x600118A")]
		[Address(RVA = "0x81FAF0", Offset = "0x81EEF0", VA = "0x1081FAF0", Slot = "14")]
		internal override int Compare(object value1, object value2)
		{
			return 0;
		}

		// Token: 0x0600118B RID: 4491 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600118B")]
		[Address(RVA = "0x81FB60", Offset = "0x81EF60", VA = "0x1081FB60", Slot = "6")]
		public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr)
		{
			return null;
		}

		// Token: 0x0600118C RID: 4492 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600118C")]
		[Address(RVA = "0x81FCE0", Offset = "0x81F0E0", VA = "0x1081FCE0", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x0600118D RID: 4493 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600118D")]
		[Address(RVA = "0x81FDF0", Offset = "0x81F1F0", VA = "0x1081FDF0")]
		public Datatype_char()
		{
		}

		// Token: 0x0600118E RID: 4494 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600118E")]
		[Address(RVA = "0x81FD70", Offset = "0x81F170", VA = "0x1081FD70")]
		static Datatype_char()
		{
		}

		// Token: 0x040008F5 RID: 2293
		[Token(Token = "0x40008F5")]
		private static readonly Type atomicValueType;

		// Token: 0x040008F6 RID: 2294
		[Token(Token = "0x40008F6")]
		private static readonly Type listValueType;
	}
}
