using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000181 RID: 385
	[Token(Token = "0x2000181")]
	internal class ContentValidator
	{
		// Token: 0x06000FC4 RID: 4036 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FC4")]
		[Address(RVA = "0x815B40", Offset = "0x814F40", VA = "0x10815B40")]
		public ContentValidator(XmlSchemaContentType contentType)
		{
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FC5")]
		[Address(RVA = "0x815B60", Offset = "0x814F60", VA = "0x10815B60")]
		protected ContentValidator(XmlSchemaContentType contentType, bool isOpen, bool isEmptiable)
		{
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x00007878 File Offset: 0x00005A78
		[Token(Token = "0x1700043C")]
		public XmlSchemaContentType ContentType
		{
			[Token(Token = "0x6000FC6")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return XmlSchemaContentType.TextOnly;
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x00007890 File Offset: 0x00005A90
		[Token(Token = "0x1700043D")]
		public bool PreserveWhitespace
		{
			[Token(Token = "0x6000FC7")]
			[Address(RVA = "0x815BB0", Offset = "0x814FB0", VA = "0x10815BB0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000FC8 RID: 4040 RVA: 0x000078A8 File Offset: 0x00005AA8
		[Token(Token = "0x1700043E")]
		public virtual bool IsEmptiable
		{
			[Token(Token = "0x6000FC8")]
			[Address(RVA = "0x640380", Offset = "0x63F780", VA = "0x10640380", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000FC9 RID: 4041 RVA: 0x000078C0 File Offset: 0x00005AC0
		// (set) Token: 0x06000FCA RID: 4042 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700043F")]
		public bool IsOpen
		{
			[Token(Token = "0x6000FC9")]
			[Address(RVA = "0x815B90", Offset = "0x814F90", VA = "0x10815B90")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000FCA")]
			[Address(RVA = "0x31F9B0", Offset = "0x31EDB0", VA = "0x1031F9B0")]
			set
			{
			}
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FCB")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		public virtual void InitValidation(ValidationState context)
		{
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FCC")]
		[Address(RVA = "0x815A30", Offset = "0x814E30", VA = "0x10815A30", Slot = "6")]
		public virtual object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode)
		{
			return null;
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x000078D8 File Offset: 0x00005AD8
		[Token(Token = "0x6000FCD")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "7")]
		public virtual bool CompleteValidation(ValidationState context)
		{
			return default(bool);
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FCE")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "8")]
		public virtual ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly)
		{
			return null;
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FCF")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "9")]
		public virtual ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet)
		{
			return null;
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FD0")]
		[Address(RVA = "0x8159D0", Offset = "0x814DD0", VA = "0x108159D0")]
		public static void AddParticleToExpected(XmlSchemaParticle p, XmlSchemaSet schemaSet, ArrayList particles)
		{
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FD1")]
		[Address(RVA = "0x8157D0", Offset = "0x814BD0", VA = "0x108157D0")]
		public static void AddParticleToExpected(XmlSchemaParticle p, XmlSchemaSet schemaSet, ArrayList particles, bool global)
		{
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000FD2")]
		[Address(RVA = "0x815A60", Offset = "0x814E60", VA = "0x10815A60")]
		static ContentValidator()
		{
		}

		// Token: 0x04000813 RID: 2067
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000813")]
		private XmlSchemaContentType contentType;

		// Token: 0x04000814 RID: 2068
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000814")]
		private bool isOpen;

		// Token: 0x04000815 RID: 2069
		[FieldOffset(Offset = "0xD")]
		[Token(Token = "0x4000815")]
		private bool isEmptiable;

		// Token: 0x04000816 RID: 2070
		[Token(Token = "0x4000816")]
		public static readonly ContentValidator Empty;

		// Token: 0x04000817 RID: 2071
		[Token(Token = "0x4000817")]
		public static readonly ContentValidator TextOnly;

		// Token: 0x04000818 RID: 2072
		[Token(Token = "0x4000818")]
		public static readonly ContentValidator Mixed;

		// Token: 0x04000819 RID: 2073
		[Token(Token = "0x4000819")]
		public static readonly ContentValidator Any;
	}
}
