using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x47950", Offset = "0x46D50")]
	[Attribute(Name = "NativeClassAttribute", RVA = "0x47950", Offset = "0x46D50")]
	public sealed class CanvasGroup : Behaviour, ICanvasRaycastFilter
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000003 RID: 3 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000001")]
		[NativeProperty]
		public float alpha
		{
			[Token(Token = "0x6000002")]
			[Address(RVA = "0x1065AD0", Offset = "0x1064ED0", VA = "0x11065AD0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000003")]
			[Address(RVA = "0x1065B60", Offset = "0x1064F60", VA = "0x11065B60")]
			set
			{
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002068 File Offset: 0x00000268
		[Token(Token = "0x17000002")]
		[NativeProperty]
		public bool interactable
		{
			[Token(Token = "0x6000004")]
			[Address(RVA = "0x1065B30", Offset = "0x1064F30", VA = "0x11065B30")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002080 File Offset: 0x00000280
		[Token(Token = "0x17000003")]
		[NativeProperty]
		public bool blocksRaycasts
		{
			[Token(Token = "0x6000005")]
			[Address(RVA = "0x1065AA0", Offset = "0x1064EA0", VA = "0x11065AA0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002098 File Offset: 0x00000298
		[Token(Token = "0x17000004")]
		[NativeProperty]
		public bool ignoreParentGroups
		{
			[Token(Token = "0x6000006")]
			[Address(RVA = "0x1065B00", Offset = "0x1064F00", VA = "0x11065B00")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000020B0 File Offset: 0x000002B0
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x1065AA0", Offset = "0x1064EA0", VA = "0x11065AA0", Slot = "4")]
		public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
		{
			return default(bool);
		}
	}
}
