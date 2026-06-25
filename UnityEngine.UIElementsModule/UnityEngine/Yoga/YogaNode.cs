using System;
using Cpp2IlInjected;

namespace UnityEngine.Yoga
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000006")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal class YogaNode
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000020B4 File Offset: 0x000002B4
		[Token(Token = "0x17000001")]
		public float LayoutX
		{
			[Token(Token = "0x600000F")]
			[Address(RVA = "0x105FCB0", Offset = "0x105F0B0", VA = "0x1105FCB0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000020CC File Offset: 0x000002CC
		[Token(Token = "0x17000002")]
		public float LayoutY
		{
			[Token(Token = "0x6000010")]
			[Address(RVA = "0x105FCF0", Offset = "0x105F0F0", VA = "0x1105FCF0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000020E4 File Offset: 0x000002E4
		[Token(Token = "0x17000003")]
		public float LayoutWidth
		{
			[Token(Token = "0x6000011")]
			[Address(RVA = "0x105FC70", Offset = "0x105F070", VA = "0x1105FC70")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000020FC File Offset: 0x000002FC
		[Token(Token = "0x17000004")]
		public float LayoutHeight
		{
			[Token(Token = "0x6000012")]
			[Address(RVA = "0x105FC30", Offset = "0x105F030", VA = "0x1105FC30")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002114 File Offset: 0x00000314
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x105FBA0", Offset = "0x105EFA0", VA = "0x1105FBA0")]
		public static YogaSize MeasureInternal(YogaNode node, float width, YogaMeasureMode widthMode, float height, YogaMeasureMode heightMode)
		{
			return default(YogaSize);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000212C File Offset: 0x0000032C
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x105FB10", Offset = "0x105EF10", VA = "0x1105FB10")]
		public static float BaselineInternal(YogaNode node, float width, float height)
		{
			return 0f;
		}

		// Token: 0x04000005 RID: 5
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000005")]
		internal IntPtr _ygNode;

		// Token: 0x04000006 RID: 6
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000006")]
		private MeasureFunction _measureFunction;

		// Token: 0x04000007 RID: 7
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000007")]
		private BaselineFunction _baselineFunction;
	}
}
