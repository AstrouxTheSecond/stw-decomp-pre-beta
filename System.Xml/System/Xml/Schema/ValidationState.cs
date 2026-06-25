using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001FC RID: 508
	[Token(Token = "0x20001FC")]
	internal sealed class ValidationState
	{
		// Token: 0x06001400 RID: 5120 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001400")]
		[Address(RVA = "0x3A7710", Offset = "0x3A6B10", VA = "0x103A7710")]
		public ValidationState()
		{
		}

		// Token: 0x04000AF3 RID: 2803
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AF3")]
		public bool IsNill;

		// Token: 0x04000AF4 RID: 2804
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x4000AF4")]
		public bool IsDefault;

		// Token: 0x04000AF5 RID: 2805
		[FieldOffset(Offset = "0xA")]
		[Token(Token = "0x4000AF5")]
		public bool NeedValidateChildren;

		// Token: 0x04000AF6 RID: 2806
		[FieldOffset(Offset = "0xB")]
		[Token(Token = "0x4000AF6")]
		public bool CheckRequiredAttribute;

		// Token: 0x04000AF7 RID: 2807
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000AF7")]
		public bool ValidationSkipped;

		// Token: 0x04000AF8 RID: 2808
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000AF8")]
		public XmlSchemaContentProcessing ProcessContents;

		// Token: 0x04000AF9 RID: 2809
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000AF9")]
		public XmlSchemaValidity Validity;

		// Token: 0x04000AFA RID: 2810
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000AFA")]
		public SchemaElementDecl ElementDecl;

		// Token: 0x04000AFB RID: 2811
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000AFB")]
		public SchemaElementDecl ElementDeclBeforeXsi;

		// Token: 0x04000AFC RID: 2812
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000AFC")]
		public string LocalName;

		// Token: 0x04000AFD RID: 2813
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000AFD")]
		public string Namespace;

		// Token: 0x04000AFE RID: 2814
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000AFE")]
		public ConstraintStruct[] Constr;

		// Token: 0x04000AFF RID: 2815
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000AFF")]
		public StateUnion CurrentState;

		// Token: 0x04000B00 RID: 2816
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000B00")]
		public bool HasMatched;

		// Token: 0x04000B01 RID: 2817
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000B01")]
		public BitSet[] CurPos;

		// Token: 0x04000B02 RID: 2818
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000B02")]
		public BitSet AllElementsSet;

		// Token: 0x04000B03 RID: 2819
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000B03")]
		public List<RangePositionInfo> RunningPositions;

		// Token: 0x04000B04 RID: 2820
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000B04")]
		public bool TooComplex;
	}
}
