using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000160 RID: 352
	[Token(Token = "0x2000160")]
	internal class ActiveAxis
	{
		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000EEE RID: 3822 RVA: 0x00007248 File Offset: 0x00005448
		[Token(Token = "0x170003F8")]
		public int CurrentDepth
		{
			[Token(Token = "0x6000EEE")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EEF")]
		[Address(RVA = "0x3B9990", Offset = "0x3B8D90", VA = "0x103B9990")]
		internal void Reactivate()
		{
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EF0")]
		[Address(RVA = "0x3B99B0", Offset = "0x3B8DB0", VA = "0x103B99B0")]
		internal ActiveAxis(Asttree axisTree)
		{
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x00007260 File Offset: 0x00005460
		[Token(Token = "0x6000EF1")]
		[Address(RVA = "0x3B9870", Offset = "0x3B8C70", VA = "0x103B9870")]
		public bool MoveToStartElement(string localname, string URN)
		{
			return default(bool);
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x00007278 File Offset: 0x00005478
		[Token(Token = "0x6000EF2")]
		[Address(RVA = "0x3B9660", Offset = "0x3B8A60", VA = "0x103B9660", Slot = "4")]
		public virtual bool EndElement(string localname, string URN)
		{
			return default(bool);
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x00007290 File Offset: 0x00005490
		[Token(Token = "0x6000EF3")]
		[Address(RVA = "0x3B9760", Offset = "0x3B8B60", VA = "0x103B9760")]
		public bool MoveToAttribute(string localname, string URN)
		{
			return default(bool);
		}

		// Token: 0x040007AC RID: 1964
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40007AC")]
		private int currentDepth;

		// Token: 0x040007AD RID: 1965
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40007AD")]
		private bool isActive;

		// Token: 0x040007AE RID: 1966
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007AE")]
		private Asttree axisTree;

		// Token: 0x040007AF RID: 1967
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40007AF")]
		private ArrayList axisStack;
	}
}
