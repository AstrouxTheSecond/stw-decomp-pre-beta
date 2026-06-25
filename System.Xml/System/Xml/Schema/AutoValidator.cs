using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000164 RID: 356
	[Token(Token = "0x2000164")]
	internal class AutoValidator : BaseValidator
	{
		// Token: 0x06000F06 RID: 3846 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F06")]
		[Address(RVA = "0x3BB2E0", Offset = "0x3BA6E0", VA = "0x103BB2E0")]
		public AutoValidator(XmlValidatingReaderImpl reader, XmlSchemaCollection schemaCollection, IValidationEventHandling eventHandling)
		{
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000F07 RID: 3847 RVA: 0x00007350 File Offset: 0x00005550
		[Token(Token = "0x17000400")]
		public override bool PreserveWhitespace
		{
			[Token(Token = "0x6000F07")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F08")]
		[Address(RVA = "0x3BB220", Offset = "0x3BA620", VA = "0x103BB220", Slot = "5")]
		public override void Validate()
		{
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F09")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "6")]
		public override void CompleteValidation()
		{
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F0A")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "7")]
		public override object FindId(string name)
		{
			return null;
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x00007368 File Offset: 0x00005568
		[Token(Token = "0x6000F0B")]
		[Address(RVA = "0x3BAEC0", Offset = "0x3BA2C0", VA = "0x103BAEC0")]
		private ValidationType DetectValidationType()
		{
			return ValidationType.None;
		}
	}
}
