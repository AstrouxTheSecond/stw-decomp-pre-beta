using System;
using Cpp2IlInjected;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements
{
	// Token: 0x02000085 RID: 133
	[Token(Token = "0x2000085")]
	internal struct ComputedStyle
	{
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000288 RID: 648 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x170000C0")]
		private VisualElementStylesData stylesData
		{
			[Token(Token = "0x6000288")]
			[Address(RVA = "0x366DE0", Offset = "0x3661E0", VA = "0x10366DE0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000289 RID: 649 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x170000C1")]
		private InheritedStylesData inheritedStylesData
		{
			[Token(Token = "0x6000289")]
			[Address(RVA = "0x366D20", Offset = "0x366120", VA = "0x10366D20")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600028A RID: 650 RVA: 0x00002E50 File Offset: 0x00001050
		[Token(Token = "0x170000C2")]
		public StyleEnum<Overflow> overflow
		{
			[Token(Token = "0x600028A")]
			[Address(RVA = "0x366D40", Offset = "0x366140", VA = "0x10366D40")]
			get
			{
				return default(StyleEnum<Overflow>);
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600028B RID: 651 RVA: 0x00002E68 File Offset: 0x00001068
		[Token(Token = "0x170000C3")]
		public StyleEnum<DisplayStyle> display
		{
			[Token(Token = "0x600028B")]
			[Address(RVA = "0x366C80", Offset = "0x366080", VA = "0x10366C80")]
			get
			{
				return default(StyleEnum<DisplayStyle>);
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600028C RID: 652 RVA: 0x00002E80 File Offset: 0x00001080
		[Token(Token = "0x170000C4")]
		public StyleEnum<Visibility> visibility
		{
			[Token(Token = "0x600028C")]
			[Address(RVA = "0x366E00", Offset = "0x366200", VA = "0x10366E00")]
			get
			{
				return default(StyleEnum<Visibility>);
			}
		}

		// Token: 0x04000136 RID: 310
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000136")]
		private VisualElement m_Element;
	}
}
