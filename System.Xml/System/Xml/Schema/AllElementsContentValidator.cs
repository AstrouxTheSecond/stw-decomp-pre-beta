using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000187 RID: 391
	[Token(Token = "0x2000187")]
	internal sealed class AllElementsContentValidator : ContentValidator
	{
		// Token: 0x06000FFF RID: 4095 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FFF")]
		[Address(RVA = "0x3BA520", Offset = "0x3B9920", VA = "0x103BA520")]
		public AllElementsContentValidator(XmlSchemaContentType contentType, int size, bool isEmptiable)
		{
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x00007968 File Offset: 0x00005B68
		[Token(Token = "0x6001000")]
		[Address(RVA = "0x3B9BF0", Offset = "0x3B8FF0", VA = "0x103B9BF0")]
		public bool AddElement(XmlQualifiedName name, object particle, bool isEmptiable)
		{
			return default(bool);
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06001001 RID: 4097 RVA: 0x00007980 File Offset: 0x00005B80
		[Token(Token = "0x17000440")]
		public override bool IsEmptiable
		{
			[Token(Token = "0x6001001")]
			[Address(RVA = "0x3BA600", Offset = "0x3B9A00", VA = "0x103BA600", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001002")]
		[Address(RVA = "0x3BA340", Offset = "0x3B9740", VA = "0x103BA340", Slot = "5")]
		public override void InitValidation(ValidationState context)
		{
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001003")]
		[Address(RVA = "0x3BA3F0", Offset = "0x3B97F0", VA = "0x103BA3F0", Slot = "6")]
		public override object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode)
		{
			return null;
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x00007998 File Offset: 0x00005B98
		[Token(Token = "0x6001004")]
		[Address(RVA = "0x3B9D10", Offset = "0x3B9110", VA = "0x103B9D10", Slot = "7")]
		public override bool CompleteValidation(ValidationState context)
		{
			return default(bool);
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001005")]
		[Address(RVA = "0x3B9D60", Offset = "0x3B9160", VA = "0x103B9D60", Slot = "8")]
		public override ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly)
		{
			return null;
		}

		// Token: 0x06001006 RID: 4102 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001006")]
		[Address(RVA = "0x3BA050", Offset = "0x3B9450", VA = "0x103BA050", Slot = "9")]
		public override ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet)
		{
			return null;
		}

		// Token: 0x04000831 RID: 2097
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000831")]
		private Hashtable elements;

		// Token: 0x04000832 RID: 2098
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000832")]
		private object[] particles;

		// Token: 0x04000833 RID: 2099
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000833")]
		private BitSet isRequired;

		// Token: 0x04000834 RID: 2100
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000834")]
		private int countRequired;
	}
}
