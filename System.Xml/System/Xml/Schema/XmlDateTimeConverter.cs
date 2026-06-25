using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200026D RID: 621
	[Token(Token = "0x200026D")]
	internal class XmlDateTimeConverter : XmlBaseConverter
	{
		// Token: 0x060018AE RID: 6318 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60018AE")]
		[Address(RVA = "0x762B70", Offset = "0x761F70", VA = "0x10762B70")]
		protected XmlDateTimeConverter(XmlSchemaType schemaType)
		{
		}

		// Token: 0x060018AF RID: 6319 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018AF")]
		[Address(RVA = "0x761780", Offset = "0x760B80", VA = "0x10761780")]
		public static XmlValueConverter Create(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x060018B0 RID: 6320 RVA: 0x0000A650 File Offset: 0x00008850
		[Token(Token = "0x60018B0")]
		[Address(RVA = "0x7624B0", Offset = "0x7618B0", VA = "0x107624B0", Slot = "37")]
		public override DateTime ToDateTime(DateTimeOffset value)
		{
			return default(DateTime);
		}

		// Token: 0x060018B1 RID: 6321 RVA: 0x0000A668 File Offset: 0x00008868
		[Token(Token = "0x60018B1")]
		[Address(RVA = "0x7621B0", Offset = "0x7615B0", VA = "0x107621B0", Slot = "38")]
		public override DateTime ToDateTime(string value)
		{
			return default(DateTime);
		}

		// Token: 0x060018B2 RID: 6322 RVA: 0x0000A680 File Offset: 0x00008880
		[Token(Token = "0x60018B2")]
		[Address(RVA = "0x761EA0", Offset = "0x7612A0", VA = "0x10761EA0", Slot = "39")]
		public override DateTime ToDateTime(object value)
		{
			return default(DateTime);
		}

		// Token: 0x060018B3 RID: 6323 RVA: 0x0000A698 File Offset: 0x00008898
		[Token(Token = "0x60018B3")]
		[Address(RVA = "0x761800", Offset = "0x760C00", VA = "0x10761800", Slot = "40")]
		public override DateTimeOffset ToDateTimeOffset(DateTime value)
		{
			return default(DateTimeOffset);
		}

		// Token: 0x060018B4 RID: 6324 RVA: 0x0000A6B0 File Offset: 0x000088B0
		[Token(Token = "0x60018B4")]
		[Address(RVA = "0x761B90", Offset = "0x760F90", VA = "0x10761B90", Slot = "41")]
		public override DateTimeOffset ToDateTimeOffset(string value)
		{
			return default(DateTimeOffset);
		}

		// Token: 0x060018B5 RID: 6325 RVA: 0x0000A6C8 File Offset: 0x000088C8
		[Token(Token = "0x60018B5")]
		[Address(RVA = "0x761830", Offset = "0x760C30", VA = "0x10761830", Slot = "42")]
		public override DateTimeOffset ToDateTimeOffset(object value)
		{
			return default(DateTimeOffset);
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018B6")]
		[Address(RVA = "0x762800", Offset = "0x761C00", VA = "0x10762800", Slot = "49")]
		public override string ToString(DateTime value)
		{
			return null;
		}

		// Token: 0x060018B7 RID: 6327 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018B7")]
		[Address(RVA = "0x7629B0", Offset = "0x761DB0", VA = "0x107629B0", Slot = "50")]
		public override string ToString(DateTimeOffset value)
		{
			return null;
		}

		// Token: 0x060018B8 RID: 6328 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018B8")]
		[Address(RVA = "0x762510", Offset = "0x761910", VA = "0x10762510", Slot = "52")]
		public override string ToString(object value, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x060018B9 RID: 6329 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018B9")]
		[Address(RVA = "0x760720", Offset = "0x75FB20", VA = "0x10760720", Slot = "58")]
		public override object ChangeType(DateTime value, Type destinationType)
		{
			return null;
		}

		// Token: 0x060018BA RID: 6330 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018BA")]
		[Address(RVA = "0x760AA0", Offset = "0x75FEA0", VA = "0x10760AA0", Slot = "59")]
		public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x060018BB RID: 6331 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018BB")]
		[Address(RVA = "0x760EC0", Offset = "0x7602C0", VA = "0x10760EC0", Slot = "61")]
		public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}
	}
}
