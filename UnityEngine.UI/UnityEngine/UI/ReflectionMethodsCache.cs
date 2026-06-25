using System;
using Cpp2IlInjected;

namespace UnityEngine.UI
{
	// Token: 0x02000079 RID: 121
	[Token(Token = "0x200003E")]
	internal class ReflectionMethodsCache
	{
		// Token: 0x060004DC RID: 1244 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000475")]
		[Address(RVA = "0x8E4250", Offset = "0x8E3650", VA = "0x108E4250")]
		public ReflectionMethodsCache()
		{
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700013D")]
		public static ReflectionMethodsCache Singleton
		{
			[Token(Token = "0x6000476")]
			[Address(RVA = "0x8E4E50", Offset = "0x8E4250", VA = "0x108E4E50")]
			get
			{
				return null;
			}
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000477")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		static ReflectionMethodsCache()
		{
		}

		// Token: 0x04000251 RID: 593
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000178")]
		public ReflectionMethodsCache.Raycast3DCallback raycast3D;

		// Token: 0x04000252 RID: 594
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000179")]
		public ReflectionMethodsCache.RaycastAllCallback raycast3DAll;

		// Token: 0x04000253 RID: 595
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400017A")]
		public ReflectionMethodsCache.GetRaycastNonAllocCallback getRaycastNonAlloc;

		// Token: 0x04000254 RID: 596
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400017B")]
		public ReflectionMethodsCache.Raycast2DCallback raycast2D;

		// Token: 0x04000255 RID: 597
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400017C")]
		public ReflectionMethodsCache.GetRayIntersectionAllCallback getRayIntersectionAll;

		// Token: 0x04000256 RID: 598
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400017D")]
		public ReflectionMethodsCache.GetRayIntersectionAllNonAllocCallback getRayIntersectionAllNonAlloc;

		// Token: 0x04000257 RID: 599
		[Token(Token = "0x400017E")]
		private static ReflectionMethodsCache s_ReflectionMethodsCache;

		// Token: 0x0200007A RID: 122
		// (Invoke) Token: 0x060004E0 RID: 1248
		[Token(Token = "0x20000AF")]
		public delegate bool Raycast3DCallback(Ray r, out RaycastHit hit, float f, int i);

		// Token: 0x0200007B RID: 123
		// (Invoke) Token: 0x060004E4 RID: 1252
		[Token(Token = "0x20000B0")]
		public delegate RaycastHit[] RaycastAllCallback(Ray r, float f, int i);

		// Token: 0x0200007C RID: 124
		// (Invoke) Token: 0x060004E8 RID: 1256
		[Token(Token = "0x20000B1")]
		public delegate int GetRaycastNonAllocCallback(Ray r, RaycastHit[] results, float f, int i);

		// Token: 0x0200007D RID: 125
		// (Invoke) Token: 0x060004EC RID: 1260
		[Token(Token = "0x20000B2")]
		public delegate RaycastHit2D Raycast2DCallback(Vector2 p1, Vector2 p2, float f, int i);

		// Token: 0x0200007E RID: 126
		// (Invoke) Token: 0x060004F0 RID: 1264
		[Token(Token = "0x20000B3")]
		public delegate RaycastHit2D[] GetRayIntersectionAllCallback(Ray r, float f, int i);

		// Token: 0x0200007F RID: 127
		// (Invoke) Token: 0x060004F4 RID: 1268
		[Token(Token = "0x20000B4")]
		public delegate int GetRayIntersectionAllNonAllocCallback(Ray r, RaycastHit2D[] results, float f, int i);
	}
}
