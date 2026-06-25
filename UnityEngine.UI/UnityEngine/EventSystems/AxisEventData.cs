using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x02000091 RID: 145
	[Token(Token = "0x200004C")]
	public class AxisEventData : BaseEventData
	{
		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x00004110 File Offset: 0x00002310
		// (set) Token: 0x06000565 RID: 1381 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000152")]
		public Vector2 moveVector
		{
			[Token(Token = "0x60004DD")]
			[Address(RVA = "0x31F690", Offset = "0x31EA90", VA = "0x1031F690")]
			[CompilerGenerated]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x60004DE")]
			[Address(RVA = "0x3691C0", Offset = "0x3685C0", VA = "0x103691C0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x00004128 File Offset: 0x00002328
		// (set) Token: 0x06000567 RID: 1383 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000153")]
		public MoveDirection moveDir
		{
			[Token(Token = "0x60004DF")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			[CompilerGenerated]
			get
			{
				return MoveDirection.Left;
			}
			[Token(Token = "0x60004E0")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004E1")]
		[Address(RVA = "0x48B4F0", Offset = "0x48A8F0", VA = "0x1048B4F0")]
		public AxisEventData(EventSystem eventSystem)
		{
		}

		// Token: 0x04000280 RID: 640
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400019F")]
		[CompilerGenerated]
		private Vector2 <moveVector>k__BackingField;

		// Token: 0x04000281 RID: 641
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001A0")]
		[CompilerGenerated]
		private MoveDirection <moveDir>k__BackingField;
	}
}
