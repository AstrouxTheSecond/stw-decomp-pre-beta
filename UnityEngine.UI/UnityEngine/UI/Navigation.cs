using System;
using Cpp2IlInjected;

namespace UnityEngine.UI
{
	// Token: 0x02000059 RID: 89
	[Token(Token = "0x200002F")]
	[Serializable]
	public struct Navigation : IEquatable<Navigation>
	{
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000344 RID: 836 RVA: 0x00003480 File Offset: 0x00001680
		// (set) Token: 0x06000345 RID: 837 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000C8")]
		public Navigation.Mode mode
		{
			[Token(Token = "0x60002EC")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return Navigation.Mode.None;
			}
			[Token(Token = "0x60002ED")]
			[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
			set
			{
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000346 RID: 838 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000347 RID: 839 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000C9")]
		public Selectable selectOnUp
		{
			[Token(Token = "0x60002EE")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002EF")]
			[Address(RVA = "0x31E5F0", Offset = "0x31D9F0", VA = "0x1031E5F0")]
			set
			{
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000348 RID: 840 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000349 RID: 841 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000CA")]
		public Selectable selectOnDown
		{
			[Token(Token = "0x60002F0")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002F1")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600034A RID: 842 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600034B RID: 843 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000CB")]
		public Selectable selectOnLeft
		{
			[Token(Token = "0x60002F2")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002F3")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600034C RID: 844 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600034D RID: 845 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000CC")]
		public Selectable selectOnRight
		{
			[Token(Token = "0x60002F4")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002F5")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			set
			{
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600034E RID: 846 RVA: 0x00003498 File Offset: 0x00001698
		[Token(Token = "0x170000CD")]
		public static Navigation defaultNavigation
		{
			[Token(Token = "0x60002F6")]
			[Address(RVA = "0x8E1490", Offset = "0x8E0890", VA = "0x108E1490")]
			get
			{
				return default(Navigation);
			}
		}

		// Token: 0x0600034F RID: 847 RVA: 0x000034B0 File Offset: 0x000016B0
		[Token(Token = "0x60002F7")]
		[Address(RVA = "0x8E1380", Offset = "0x8E0780", VA = "0x108E1380", Slot = "4")]
		public bool Equals(Navigation other)
		{
			return default(bool);
		}

		// Token: 0x04000197 RID: 407
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000FC")]
		[SerializeField]
		private Navigation.Mode m_Mode;

		// Token: 0x04000198 RID: 408
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40000FD")]
		[SerializeField]
		private Selectable m_SelectOnUp;

		// Token: 0x04000199 RID: 409
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000FE")]
		[SerializeField]
		private Selectable m_SelectOnDown;

		// Token: 0x0400019A RID: 410
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000FF")]
		[SerializeField]
		private Selectable m_SelectOnLeft;

		// Token: 0x0400019B RID: 411
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000100")]
		[SerializeField]
		private Selectable m_SelectOnRight;

		// Token: 0x0200005A RID: 90
		[Token(Token = "0x200009E")]
		[Flags]
		public enum Mode
		{
			// Token: 0x0400019D RID: 413
			[Token(Token = "0x40002C1")]
			None = 0,
			// Token: 0x0400019E RID: 414
			[Token(Token = "0x40002C2")]
			Horizontal = 1,
			// Token: 0x0400019F RID: 415
			[Token(Token = "0x40002C3")]
			Vertical = 2,
			// Token: 0x040001A0 RID: 416
			[Token(Token = "0x40002C4")]
			Automatic = 3,
			// Token: 0x040001A1 RID: 417
			[Token(Token = "0x40002C5")]
			Explicit = 4
		}
	}
}
