using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000186 RID: 390
	[Token(Token = "0x2000186")]
	internal sealed class RangeContentValidator : ContentValidator
	{
		// Token: 0x06000FF9 RID: 4089 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FF9")]
		[Address(RVA = "0x1DCFA0", Offset = "0x1DC3A0", VA = "0x101DCFA0")]
		internal RangeContentValidator(BitSet firstpos, BitSet[] followpos, SymbolsDictionary symbols, Positions positions, int endMarkerPos, XmlSchemaContentType contentType, bool isEmptiable, BitSet positionsWithRangeTerminals, int minmaxNodesCount)
		{
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FFA")]
		[Address(RVA = "0x1DC760", Offset = "0x1DBB60", VA = "0x101DC760", Slot = "5")]
		public override void InitValidation(ValidationState context)
		{
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FFB")]
		[Address(RVA = "0x1DC870", Offset = "0x1DBC70", VA = "0x101DC870", Slot = "6")]
		public override object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode)
		{
			return null;
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x00007950 File Offset: 0x00005B50
		[Token(Token = "0x6000FFC")]
		[Address(RVA = "0x1DC320", Offset = "0x1DB720", VA = "0x101DC320", Slot = "7")]
		public override bool CompleteValidation(ValidationState context)
		{
			return default(bool);
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FFD")]
		[Address(RVA = "0x1DC340", Offset = "0x1DB740", VA = "0x101DC340", Slot = "8")]
		public override ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly)
		{
			return null;
		}

		// Token: 0x06000FFE RID: 4094 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FFE")]
		[Address(RVA = "0x1DC550", Offset = "0x1DB950", VA = "0x101DC550", Slot = "9")]
		public override ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet)
		{
			return null;
		}

		// Token: 0x0400082A RID: 2090
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400082A")]
		private BitSet firstpos;

		// Token: 0x0400082B RID: 2091
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400082B")]
		private BitSet[] followpos;

		// Token: 0x0400082C RID: 2092
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400082C")]
		private BitSet positionsWithRangeTerminals;

		// Token: 0x0400082D RID: 2093
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400082D")]
		private SymbolsDictionary symbols;

		// Token: 0x0400082E RID: 2094
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400082E")]
		private Positions positions;

		// Token: 0x0400082F RID: 2095
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400082F")]
		private int minMaxNodesCount;

		// Token: 0x04000830 RID: 2096
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000830")]
		private int endMarkerPos;
	}
}
