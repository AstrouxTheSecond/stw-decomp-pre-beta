using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200004A RID: 74
	[Token(Token = "0x200004A")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal class EventCallbackList
	{
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00002A18 File Offset: 0x00000C18
		// (set) Token: 0x06000171 RID: 369 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000078")]
		public int trickleDownCallbackCount
		{
			[Token(Token = "0x6000170")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000171")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00002A30 File Offset: 0x00000C30
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000079")]
		public int bubbleUpCallbackCount
		{
			[Token(Token = "0x6000172")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000173")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000174")]
		[Address(RVA = "0x3698E0", Offset = "0x368CE0", VA = "0x103698E0")]
		public EventCallbackList()
		{
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000175")]
		[Address(RVA = "0x369940", Offset = "0x368D40", VA = "0x10369940")]
		public EventCallbackList(EventCallbackList source)
		{
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000176")]
		[Address(RVA = "0x369720", Offset = "0x368B20", VA = "0x10369720")]
		public void AddRange(EventCallbackList list)
		{
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000177 RID: 375 RVA: 0x00002A48 File Offset: 0x00000C48
		[Token(Token = "0x1700007A")]
		public int Count
		{
			[Token(Token = "0x6000177")]
			[Address(RVA = "0x3699C0", Offset = "0x368DC0", VA = "0x103699C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000178 RID: 376 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x1700007B")]
		public EventCallbackFunctorBase Item
		{
			[Token(Token = "0x6000178")]
			[Address(RVA = "0x369A00", Offset = "0x368E00", VA = "0x10369A00")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000179")]
		[Address(RVA = "0x369880", Offset = "0x368C80", VA = "0x10369880")]
		public void Clear()
		{
		}

		// Token: 0x040000E8 RID: 232
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000E8")]
		private List<EventCallbackFunctorBase> m_List;

		// Token: 0x040000E9 RID: 233
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000E9")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private int <trickleDownCallbackCount>k__BackingField;

		// Token: 0x040000EA RID: 234
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000EA")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private int <bubbleUpCallbackCount>k__BackingField;
	}
}
