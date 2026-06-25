using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200015F RID: 351
	[Token(Token = "0x200015F")]
	internal class AxisStack
	{
		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000EE5 RID: 3813 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003F6")]
		internal ForwardAxis Subtree
		{
			[Token(Token = "0x6000EE5")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000EE6 RID: 3814 RVA: 0x000071E8 File Offset: 0x000053E8
		[Token(Token = "0x170003F7")]
		internal int Length
		{
			[Token(Token = "0x6000EE6")]
			[Address(RVA = "0x1D0850", Offset = "0x1CFC50", VA = "0x101D0850")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EE7")]
		[Address(RVA = "0x3BBC50", Offset = "0x3BB050", VA = "0x103BBC50")]
		public AxisStack(ForwardAxis faxis, ActiveAxis parent)
		{
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EE8")]
		[Address(RVA = "0x3BBBD0", Offset = "0x3BAFD0", VA = "0x103BBBD0")]
		internal void Push(int depth)
		{
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EE9")]
		[Address(RVA = "0x3BBB90", Offset = "0x3BAF90", VA = "0x103BBB90")]
		internal void Pop()
		{
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x00007200 File Offset: 0x00005400
		[Token(Token = "0x6000EEA")]
		[Address(RVA = "0x3BB580", Offset = "0x3BA980", VA = "0x103BB580")]
		internal static bool Equal(string thisname, string thisURN, string name, string URN)
		{
			return default(bool);
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EEB")]
		[Address(RVA = "0x3BB930", Offset = "0x3BAD30", VA = "0x103BB930")]
		internal void MoveToParent(string name, string URN, int depth)
		{
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x00007218 File Offset: 0x00005418
		[Token(Token = "0x6000EEC")]
		[Address(RVA = "0x3BB7B0", Offset = "0x3BABB0", VA = "0x103BB7B0")]
		internal bool MoveToChild(string name, string URN, int depth)
		{
			return default(bool);
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x00007230 File Offset: 0x00005430
		[Token(Token = "0x6000EED")]
		[Address(RVA = "0x3BB5E0", Offset = "0x3BA9E0", VA = "0x103BB5E0")]
		internal bool MoveToAttribute(string name, string URN, int depth)
		{
			return default(bool);
		}

		// Token: 0x040007A9 RID: 1961
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40007A9")]
		private ArrayList stack;

		// Token: 0x040007AA RID: 1962
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40007AA")]
		private ForwardAxis subtree;

		// Token: 0x040007AB RID: 1963
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007AB")]
		private ActiveAxis parent;
	}
}
