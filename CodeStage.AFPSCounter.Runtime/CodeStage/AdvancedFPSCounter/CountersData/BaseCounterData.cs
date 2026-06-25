using System;
using System.Text;
using CodeStage.AdvancedFPSCounter.Labels;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AdvancedFPSCounter.CountersData
{
	// Token: 0x0200000C RID: 12
	[Token(Token = "0x200000C")]
	[Serializable]
	public abstract class BaseCounterData
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000071 RID: 113 RVA: 0x000022C4 File Offset: 0x000004C4
		// (set) Token: 0x06000072 RID: 114 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000018")]
		public bool Enabled
		{
			[Token(Token = "0x6000071")]
			[Address(RVA = "0x511F80", Offset = "0x511380", VA = "0x10511F80")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000072")]
			[Address(RVA = "0xE8B3C0", Offset = "0xE8A7C0", VA = "0x10E8B3C0")]
			set
			{
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000073 RID: 115 RVA: 0x000022DC File Offset: 0x000004DC
		// (set) Token: 0x06000074 RID: 116 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000019")]
		public LabelAnchor Anchor
		{
			[Token(Token = "0x6000073")]
			[Address(RVA = "0xE8B2D0", Offset = "0xE8A6D0", VA = "0x10E8B2D0")]
			get
			{
				return LabelAnchor.UpperLeft;
			}
			[Token(Token = "0x6000074")]
			[Address(RVA = "0xE8B2E0", Offset = "0xE8A6E0", VA = "0x10E8B2E0")]
			set
			{
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000075 RID: 117 RVA: 0x000022F4 File Offset: 0x000004F4
		// (set) Token: 0x06000076 RID: 118 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700001A")]
		public Color Color
		{
			[Token(Token = "0x6000075")]
			[Address(RVA = "0x1CA170", Offset = "0x1C9570", VA = "0x101CA170")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x6000076")]
			[Address(RVA = "0xE8B350", Offset = "0xE8A750", VA = "0x10E8B350")]
			set
			{
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000077 RID: 119 RVA: 0x0000230C File Offset: 0x0000050C
		// (set) Token: 0x06000078 RID: 120 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700001B")]
		public FontStyle Style
		{
			[Token(Token = "0x6000077")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return FontStyle.Normal;
			}
			[Token(Token = "0x6000078")]
			[Address(RVA = "0xE8B480", Offset = "0xE8A880", VA = "0x10E8B480")]
			set
			{
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000079 RID: 121 RVA: 0x000021B6 File Offset: 0x000003B6
		// (set) Token: 0x0600007A RID: 122 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700001C")]
		public string ExtraText
		{
			[Token(Token = "0x6000079")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
			[Token(Token = "0x600007A")]
			[Address(RVA = "0xE8B430", Offset = "0xE8A830", VA = "0x10E8B430")]
			set
			{
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600007B")]
		[Address(RVA = "0xE8B230", Offset = "0xE8A630", VA = "0x10E8B230")]
		public void Refresh()
		{
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600007C")]
		[Address(RVA = "0xE8B290", Offset = "0xE8A690", VA = "0x10E8B290", Slot = "4")]
		internal virtual void UpdateValue()
		{
		}

		// Token: 0x0600007D RID: 125
		[Token(Token = "0x600007D")]
		[Address(Slot = "5")]
		internal abstract void UpdateValue(bool force);

		// Token: 0x0600007E RID: 126 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600007E")]
		[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
		internal void Init(AFPSCounter reference)
		{
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600007F")]
		[Address(RVA = "0xE8B1F0", Offset = "0xE8A5F0", VA = "0x10E8B1F0")]
		internal void Destroy()
		{
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000080")]
		[Address(RVA = "0xE8AF00", Offset = "0xE8A300", VA = "0x10E8AF00", Slot = "6")]
		internal virtual void Activate()
		{
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000081")]
		[Address(RVA = "0xE8B170", Offset = "0xE8A570", VA = "0x10E8B170", Slot = "7")]
		internal virtual void Deactivate()
		{
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000082")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "8")]
		protected virtual void PerformInitActions()
		{
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000083")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "9")]
		protected virtual void PerformActivationActions()
		{
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000084")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "10")]
		protected virtual void PerformDeActivationActions()
		{
		}

		// Token: 0x06000085 RID: 133
		[Token(Token = "0x6000085")]
		[Address(Slot = "11")]
		protected abstract bool HasData();

		// Token: 0x06000086 RID: 134
		[Token(Token = "0x6000086")]
		[Address(Slot = "12")]
		protected abstract void CacheCurrentColor();

		// Token: 0x06000087 RID: 135 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000087")]
		[Address(RVA = "0xE8B000", Offset = "0xE8A400", VA = "0x10E8B000")]
		protected void ApplyTextStyles()
		{
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000088")]
		[Address(RVA = "0xE8B2B0", Offset = "0xE8A6B0", VA = "0x10E8B2B0")]
		protected BaseCounterData()
		{
		}

		// Token: 0x0400005B RID: 91
		[Token(Token = "0x400005B")]
		protected const string BoldStart = "<b>";

		// Token: 0x0400005C RID: 92
		[Token(Token = "0x400005C")]
		protected const string BoldEnd = "</b>";

		// Token: 0x0400005D RID: 93
		[Token(Token = "0x400005D")]
		protected const string ItalicStart = "<i>";

		// Token: 0x0400005E RID: 94
		[Token(Token = "0x400005E")]
		protected const string ItalicEnd = "</i>";

		// Token: 0x0400005F RID: 95
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400005F")]
		internal StringBuilder text;

		// Token: 0x04000060 RID: 96
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000060")]
		internal bool dirty;

		// Token: 0x04000061 RID: 97
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000061")]
		[NonSerialized]
		protected AFPSCounter main;

		// Token: 0x04000062 RID: 98
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000062")]
		protected string colorCached;

		// Token: 0x04000063 RID: 99
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000063")]
		protected bool inited;

		// Token: 0x04000064 RID: 100
		[FieldOffset(Offset = "0x19")]
		[Token(Token = "0x4000064")]
		[SerializeField]
		protected bool enabled;

		// Token: 0x04000065 RID: 101
		[FieldOffset(Offset = "0x1A")]
		[Token(Token = "0x4000065")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x41B90", Offset = "0x40F90")]
		protected LabelAnchor anchor;

		// Token: 0x04000066 RID: 102
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000066")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x41C90", Offset = "0x41090")]
		protected Color color;

		// Token: 0x04000067 RID: 103
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000067")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x41D70", Offset = "0x41170")]
		protected FontStyle style;

		// Token: 0x04000068 RID: 104
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000068")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x41F50", Offset = "0x41350")]
		protected string extraText;
	}
}
