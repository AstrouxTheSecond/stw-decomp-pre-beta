using System;
using Cpp2IlInjected;

namespace UnityEngine.UI
{
	// Token: 0x0200006E RID: 110
	[Token(Token = "0x2000037")]
	[Serializable]
	public struct SpriteState : IEquatable<SpriteState>
	{
		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600046B RID: 1131 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700011B")]
		public Sprite highlightedSprite
		{
			[Token(Token = "0x6000409")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return null;
			}
			[Token(Token = "0x600040A")]
			[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
			set
			{
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600046D RID: 1133 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700011C")]
		public Sprite pressedSprite
		{
			[Token(Token = "0x600040B")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600040C")]
			[Address(RVA = "0x31E5F0", Offset = "0x31D9F0", VA = "0x1031E5F0")]
			set
			{
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600046F RID: 1135 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700011D")]
		public Sprite selectedSprite
		{
			[Token(Token = "0x600040D")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600040E")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700011E")]
		public Sprite disabledSprite
		{
			[Token(Token = "0x600040F")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000410")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00003BB8 File Offset: 0x00001DB8
		[Token(Token = "0x6000411")]
		[Address(RVA = "0x1028320", Offset = "0x1027720", VA = "0x11028320", Slot = "4")]
		public bool Equals(SpriteState other)
		{
			return default(bool);
		}

		// Token: 0x04000229 RID: 553
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000160")]
		[SerializeField]
		private Sprite m_HighlightedSprite;

		// Token: 0x0400022A RID: 554
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000161")]
		[SerializeField]
		private Sprite m_PressedSprite;

		// Token: 0x0400022B RID: 555
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000162")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x2D070", Offset = "0x2C470")]
		private Sprite m_SelectedSprite;

		// Token: 0x0400022C RID: 556
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000163")]
		[SerializeField]
		private Sprite m_DisabledSprite;
	}
}
