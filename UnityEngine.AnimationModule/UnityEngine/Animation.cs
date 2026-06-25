using System;
using System.Collections;
using Cpp2IlInjected;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000017 RID: 23
	[Token(Token = "0x2000017")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public sealed class Animation : Behaviour, IEnumerable
	{
		// Token: 0x0600004D RID: 77 RVA: 0x000022C8 File Offset: 0x000004C8
		[Token(Token = "0x600004D")]
		[Address(RVA = "0x1058920", Offset = "0x1057D20", VA = "0x11058920")]
		[ExcludeFromDocs]
		public bool Play()
		{
			return default(bool);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000022E0 File Offset: 0x000004E0
		[Token(Token = "0x600004E")]
		[Address(RVA = "0x1058890", Offset = "0x1057C90", VA = "0x11058890")]
		public bool Play([Attribute(Name = "DefaultValueAttribute", RVA = "0x2EE10", Offset = "0x2E210")] PlayMode mode)
		{
			return default(bool);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000022F8 File Offset: 0x000004F8
		[Token(Token = "0x600004F")]
		[Address(RVA = "0x10588F0", Offset = "0x1057CF0", VA = "0x110588F0")]
		[GeneratedByOldBindingsGenerator]
		public bool Play(string animation, [Attribute(Name = "DefaultValueAttribute", RVA = "0x2EE10", Offset = "0x2E210")] PlayMode mode)
		{
			return default(bool);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002310 File Offset: 0x00000510
		[Token(Token = "0x6000050")]
		[Address(RVA = "0x10588C0", Offset = "0x1057CC0", VA = "0x110588C0")]
		[ExcludeFromDocs]
		public bool Play(string animation)
		{
			return default(bool);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002328 File Offset: 0x00000528
		[Token(Token = "0x6000051")]
		[Address(RVA = "0x1058890", Offset = "0x1057C90", VA = "0x11058890")]
		[GeneratedByOldBindingsGenerator]
		private bool PlayDefaultAnimation(PlayMode mode)
		{
			return default(bool);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000021A2 File Offset: 0x000003A2
		[Token(Token = "0x6000052")]
		[Address(RVA = "0x10587E0", Offset = "0x1057BE0", VA = "0x110587E0", Slot = "4")]
		public IEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000021A2 File Offset: 0x000003A2
		[Token(Token = "0x6000053")]
		[Address(RVA = "0x1058830", Offset = "0x1057C30", VA = "0x11058830")]
		[GeneratedByOldBindingsGenerator]
		internal AnimationState GetStateAtIndex(int index)
		{
			return null;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002340 File Offset: 0x00000540
		[Token(Token = "0x6000054")]
		[Address(RVA = "0x1058860", Offset = "0x1057C60", VA = "0x11058860")]
		[GeneratedByOldBindingsGenerator]
		internal int GetStateCount()
		{
			return 0;
		}

		// Token: 0x02000018 RID: 24
		[Token(Token = "0x2000018")]
		private sealed class Enumerator : IEnumerator
		{
			// Token: 0x06000055 RID: 85 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000055")]
			[Address(RVA = "0x5AC320", Offset = "0x5AB720", VA = "0x105AC320")]
			internal Enumerator(Animation outer)
			{
			}

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x06000056 RID: 86 RVA: 0x000021A2 File Offset: 0x000003A2
			[Token(Token = "0x1700000B")]
			public object Current
			{
				[Token(Token = "0x6000056")]
				[Address(RVA = "0x10594E0", Offset = "0x10588E0", VA = "0x110594E0", Slot = "5")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000057 RID: 87 RVA: 0x00002358 File Offset: 0x00000558
			[Token(Token = "0x6000057")]
			[Address(RVA = "0x1059490", Offset = "0x1058890", VA = "0x11059490", Slot = "4")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x06000058 RID: 88 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000058")]
			[Address(RVA = "0x548150", Offset = "0x547550", VA = "0x10548150", Slot = "6")]
			public void Reset()
			{
			}

			// Token: 0x04000043 RID: 67
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000043")]
			private Animation m_Outer;

			// Token: 0x04000044 RID: 68
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000044")]
			private int m_CurrentIndex;
		}
	}
}
