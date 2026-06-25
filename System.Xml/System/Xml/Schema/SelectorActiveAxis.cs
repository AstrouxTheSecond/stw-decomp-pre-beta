using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200016D RID: 365
	[Token(Token = "0x200016D")]
	internal class SelectorActiveAxis : ActiveAxis
	{
		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06000F5F RID: 3935 RVA: 0x00007548 File Offset: 0x00005748
		[Token(Token = "0x17000419")]
		public int lastDepth
		{
			[Token(Token = "0x6000F5F")]
			[Address(RVA = "0x3A52D0", Offset = "0x3A46D0", VA = "0x103A52D0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F60")]
		[Address(RVA = "0x3A5270", Offset = "0x3A4670", VA = "0x103A5270")]
		public SelectorActiveAxis(Asttree axisTree, ConstraintStruct cs)
		{
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x00007560 File Offset: 0x00005760
		[Token(Token = "0x6000F61")]
		[Address(RVA = "0x3A4E40", Offset = "0x3A4240", VA = "0x103A4E40", Slot = "4")]
		public override bool EndElement(string localname, string URN)
		{
			return default(bool);
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x00007578 File Offset: 0x00005778
		[Token(Token = "0x6000F62")]
		[Address(RVA = "0x3A4F90", Offset = "0x3A4390", VA = "0x103A4F90")]
		public int PushKS(int errline, int errcol)
		{
			return 0;
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F63")]
		[Address(RVA = "0x3A4F00", Offset = "0x3A4300", VA = "0x103A4F00")]
		public KeySequence PopKS()
		{
			return null;
		}

		// Token: 0x040007E8 RID: 2024
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40007E8")]
		private ConstraintStruct cs;

		// Token: 0x040007E9 RID: 2025
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40007E9")]
		private ArrayList KSs;

		// Token: 0x040007EA RID: 2026
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40007EA")]
		private int KSpointer;
	}
}
