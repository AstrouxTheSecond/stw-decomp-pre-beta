using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000184 RID: 388
	[Token(Token = "0x2000184")]
	internal sealed class NfaContentValidator : ContentValidator
	{
		// Token: 0x06000FF3 RID: 4083 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FF3")]
		[Address(RVA = "0x1CC080", Offset = "0x1CB480", VA = "0x101CC080")]
		internal NfaContentValidator(BitSet firstpos, BitSet[] followpos, SymbolsDictionary symbols, Positions positions, int endMarkerPos, XmlSchemaContentType contentType, bool isOpen, bool isEmptiable)
		{
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FF4")]
		[Address(RVA = "0x1CBDE0", Offset = "0x1CB1E0", VA = "0x101CBDE0", Slot = "5")]
		public override void InitValidation(ValidationState context)
		{
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FF5")]
		[Address(RVA = "0x1CBEF0", Offset = "0x1CB2F0", VA = "0x101CBEF0", Slot = "6")]
		public override object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode)
		{
			return null;
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x00007938 File Offset: 0x00005B38
		[Token(Token = "0x6000FF6")]
		[Address(RVA = "0x1CBAB0", Offset = "0x1CAEB0", VA = "0x101CBAB0", Slot = "7")]
		public override bool CompleteValidation(ValidationState context)
		{
			return default(bool);
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FF7")]
		[Address(RVA = "0x1CBB00", Offset = "0x1CAF00", VA = "0x101CBB00", Slot = "8")]
		public override ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly)
		{
			return null;
		}

		// Token: 0x06000FF8 RID: 4088 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FF8")]
		[Address(RVA = "0x1CBC90", Offset = "0x1CB090", VA = "0x101CBC90", Slot = "9")]
		public override ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet)
		{
			return null;
		}

		// Token: 0x04000823 RID: 2083
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000823")]
		private BitSet firstpos;

		// Token: 0x04000824 RID: 2084
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000824")]
		private BitSet[] followpos;

		// Token: 0x04000825 RID: 2085
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000825")]
		private SymbolsDictionary symbols;

		// Token: 0x04000826 RID: 2086
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000826")]
		private Positions positions;

		// Token: 0x04000827 RID: 2087
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000827")]
		private int endMarkerPos;
	}
}
