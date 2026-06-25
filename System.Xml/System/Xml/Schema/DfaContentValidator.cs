using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000183 RID: 387
	[Token(Token = "0x2000183")]
	internal sealed class DfaContentValidator : ContentValidator
	{
		// Token: 0x06000FED RID: 4077 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FED")]
		[Address(RVA = "0x826870", Offset = "0x825C70", VA = "0x10826870")]
		internal DfaContentValidator(int[][] transitionTable, SymbolsDictionary symbols, XmlSchemaContentType contentType, bool isOpen, bool isEmptiable)
		{
		}

		// Token: 0x06000FEE RID: 4078 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FEE")]
		[Address(RVA = "0x8266D0", Offset = "0x825AD0", VA = "0x108266D0", Slot = "5")]
		public override void InitValidation(ValidationState context)
		{
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FEF")]
		[Address(RVA = "0x826740", Offset = "0x825B40", VA = "0x10826740", Slot = "6")]
		public override object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode)
		{
			return null;
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x00007920 File Offset: 0x00005B20
		[Token(Token = "0x6000FF0")]
		[Address(RVA = "0x8263C0", Offset = "0x8257C0", VA = "0x108263C0", Slot = "7")]
		public override bool CompleteValidation(ValidationState context)
		{
			return default(bool);
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FF1")]
		[Address(RVA = "0x8263E0", Offset = "0x8257E0", VA = "0x108263E0", Slot = "8")]
		public override ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly)
		{
			return null;
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FF2")]
		[Address(RVA = "0x826580", Offset = "0x825980", VA = "0x10826580", Slot = "9")]
		public override ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet)
		{
			return null;
		}

		// Token: 0x04000821 RID: 2081
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000821")]
		private int[][] transitionTable;

		// Token: 0x04000822 RID: 2082
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000822")]
		private SymbolsDictionary symbols;
	}
}
