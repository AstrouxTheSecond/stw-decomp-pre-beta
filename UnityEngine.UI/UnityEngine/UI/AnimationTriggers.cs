using System;
using Cpp2IlInjected;

namespace UnityEngine.UI
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[Serializable]
	public class AnimationTriggers
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000002 RID: 2 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000001")]
		public string normalTrigger
		{
			[Token(Token = "0x6000001")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000002")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000002")]
		public string highlightedTrigger
		{
			[Token(Token = "0x6000003")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000004")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000006 RID: 6 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000003")]
		public string pressedTrigger
		{
			[Token(Token = "0x6000005")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000006")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			set
			{
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000008 RID: 8 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000004")]
		public string selectedTrigger
		{
			[Token(Token = "0x6000007")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000008")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
			set
			{
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600000A RID: 10 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000005")]
		public string disabledTrigger
		{
			[Token(Token = "0x6000009")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
			[Token(Token = "0x600000A")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
			set
			{
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x48ADE0", Offset = "0x48A1E0", VA = "0x1048ADE0")]
		public AnimationTriggers()
		{
		}

		// Token: 0x04000001 RID: 1
		[Token(Token = "0x4000001")]
		private const string kDefaultNormalAnimName = "Normal";

		// Token: 0x04000002 RID: 2
		[Token(Token = "0x4000002")]
		private const string kDefaultHighlightedAnimName = "Highlighted";

		// Token: 0x04000003 RID: 3
		[Token(Token = "0x4000003")]
		private const string kDefaultPressedAnimName = "Pressed";

		// Token: 0x04000004 RID: 4
		[Token(Token = "0x4000004")]
		private const string kDefaultSelectedAnimName = "Selected";

		// Token: 0x04000005 RID: 5
		[Token(Token = "0x4000005")]
		private const string kDefaultDisabledAnimName = "Disabled";

		// Token: 0x04000006 RID: 6
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000006")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x21E90", Offset = "0x21290")]
		private string m_NormalTrigger;

		// Token: 0x04000007 RID: 7
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000007")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x22060", Offset = "0x21460")]
		private string m_HighlightedTrigger;

		// Token: 0x04000008 RID: 8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000008")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x221A0", Offset = "0x215A0")]
		private string m_PressedTrigger;

		// Token: 0x04000009 RID: 9
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000009")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x222F0", Offset = "0x216F0")]
		private string m_SelectedTrigger;

		// Token: 0x0400000A RID: 10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400000A")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x223C0", Offset = "0x217C0")]
		private string m_DisabledTrigger;
	}
}
