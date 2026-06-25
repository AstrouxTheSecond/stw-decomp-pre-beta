using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200002D RID: 45
	[Token(Token = "0x200002D")]
	internal sealed class VisualTreeUpdater
	{
		// Token: 0x060000EB RID: 235 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EB")]
		[Address(RVA = "0x105F790", Offset = "0x105EB90", VA = "0x1105F790")]
		public void UpdateVisualTreePhase(VisualTreeUpdatePhase phase)
		{
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EC")]
		[Address(RVA = "0x105F6A0", Offset = "0x105EAA0", VA = "0x1105F6A0")]
		public void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType)
		{
		}

		// Token: 0x040000B5 RID: 181
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000B5")]
		private VisualTreeUpdater.UpdaterArray m_UpdaterArray;

		// Token: 0x0200002E RID: 46
		[Token(Token = "0x200002E")]
		[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
		private class UpdaterArray
		{
			// Token: 0x17000056 RID: 86
			// (get) Token: 0x060000ED RID: 237 RVA: 0x0000218A File Offset: 0x0000038A
			[Token(Token = "0x17000056")]
			public IVisualTreeUpdater Item
			{
				[Token(Token = "0x60000ED")]
				[Address(RVA = "0x1C9F50", Offset = "0x1C9350", VA = "0x101C9F50")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000057 RID: 87
			// (get) Token: 0x060000EE RID: 238 RVA: 0x0000218A File Offset: 0x0000038A
			[Token(Token = "0x17000057")]
			public IVisualTreeUpdater Item
			{
				[Token(Token = "0x60000EE")]
				[Address(RVA = "0x1C9F50", Offset = "0x1C9350", VA = "0x101C9F50")]
				get
				{
					return null;
				}
			}

			// Token: 0x040000B6 RID: 182
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40000B6")]
			private IVisualTreeUpdater[] m_VisualTreeUpdaters;
		}
	}
}
