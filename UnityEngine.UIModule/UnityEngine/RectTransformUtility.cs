using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x48230", Offset = "0x47630")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x48230", Offset = "0x47630")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x48230", Offset = "0x47630")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x48230", Offset = "0x47630")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x48230", Offset = "0x47630")]
	public sealed class RectTransformUtility
	{
		// Token: 0x0600002A RID: 42 RVA: 0x0000215C File Offset: 0x0000035C
		[Token(Token = "0x600002A")]
		[Address(RVA = "0x10670E0", Offset = "0x10664E0", VA = "0x110670E0")]
		public static Vector2 PixelAdjustPoint(Vector2 point, Transform elementTransform, Canvas canvas)
		{
			return default(Vector2);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002174 File Offset: 0x00000374
		[Token(Token = "0x600002B")]
		[Address(RVA = "0x10671A0", Offset = "0x10665A0", VA = "0x110671A0")]
		public static Rect PixelAdjustRect(RectTransform rectTransform, Canvas canvas)
		{
			return default(Rect);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000218C File Offset: 0x0000038C
		[Token(Token = "0x600002C")]
		[Address(RVA = "0x1067260", Offset = "0x1066660", VA = "0x11067260")]
		private static bool PointInRectangle(Vector2 screenPoint, RectTransform rect, Camera cam, Vector4 offset)
		{
			return default(bool);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000021A4 File Offset: 0x000003A4
		[Token(Token = "0x600002D")]
		[Address(RVA = "0x10673A0", Offset = "0x10667A0", VA = "0x110673A0")]
		public static bool RectangleContainsScreenPoint(RectTransform rect, Vector2 screenPoint, Camera cam)
		{
			return default(bool);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000021BC File Offset: 0x000003BC
		[Token(Token = "0x600002E")]
		[Address(RVA = "0x10672D0", Offset = "0x10666D0", VA = "0x110672D0")]
		public static bool RectangleContainsScreenPoint(RectTransform rect, Vector2 screenPoint, Camera cam, Vector4 offset)
		{
			return default(bool);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000021D4 File Offset: 0x000003D4
		[Token(Token = "0x600002F")]
		[Address(RVA = "0x10677E0", Offset = "0x1066BE0", VA = "0x110677E0")]
		public static bool ScreenPointToWorldPointInRectangle(RectTransform rect, Vector2 screenPoint, Camera cam, out Vector3 worldPoint)
		{
			return default(bool);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000021EC File Offset: 0x000003EC
		[Token(Token = "0x6000030")]
		[Address(RVA = "0x10674E0", Offset = "0x10668E0", VA = "0x110674E0")]
		public static bool ScreenPointToLocalPointInRectangle(RectTransform rect, Vector2 screenPoint, Camera cam, out Vector2 localPoint)
		{
			return default(bool);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002204 File Offset: 0x00000404
		[Token(Token = "0x6000031")]
		[Address(RVA = "0x1067630", Offset = "0x1066A30", VA = "0x11067630")]
		public static Ray ScreenPointToRay(Camera cam, Vector2 screenPos)
		{
			return default(Ray);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000221C File Offset: 0x0000041C
		[Token(Token = "0x6000032")]
		[Address(RVA = "0x1067B60", Offset = "0x1066F60", VA = "0x11067B60")]
		public static Vector2 WorldToScreenPoint(Camera cam, Vector3 worldPoint)
		{
			return default(Vector2);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000033")]
		[Address(RVA = "0x1066DD0", Offset = "0x10661D0", VA = "0x11066DD0")]
		public static void FlipLayoutOnAxis(RectTransform rect, int axis, bool keepPositioning, bool recursive)
		{
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000034")]
		[Address(RVA = "0x1066AE0", Offset = "0x1065EE0", VA = "0x11066AE0")]
		public static void FlipLayoutAxes(RectTransform rect, bool keepPositioning, bool recursive)
		{
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002234 File Offset: 0x00000434
		[Token(Token = "0x6000035")]
		[Address(RVA = "0x1067060", Offset = "0x1066460", VA = "0x11067060")]
		private static Vector2 GetTransposed(Vector2 input)
		{
			return default(Vector2);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002066 File Offset: 0x00000266
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000036")]
		[Address(RVA = "0x1067C70", Offset = "0x1067070", VA = "0x11067C70")]
		static RectTransformUtility()
		{
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000037")]
		[Address(RVA = "0x10670A0", Offset = "0x10664A0", VA = "0x110670A0")]
		private static void PixelAdjustPoint_Injected(ref Vector2 point, Transform elementTransform, Canvas canvas, out Vector2 ret)
		{
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000038")]
		[Address(RVA = "0x1067170", Offset = "0x1066570", VA = "0x11067170")]
		private static void PixelAdjustRect_Injected(RectTransform rectTransform, Canvas canvas, out Rect ret)
		{
		}

		// Token: 0x06000039 RID: 57 RVA: 0x0000224C File Offset: 0x0000044C
		[Token(Token = "0x6000039")]
		[Address(RVA = "0x1067220", Offset = "0x1066620", VA = "0x11067220")]
		private static bool PointInRectangle_Injected(ref Vector2 screenPoint, RectTransform rect, Camera cam, ref Vector4 offset)
		{
			return default(bool);
		}

		// Token: 0x04000002 RID: 2
		[Token(Token = "0x4000002")]
		private static readonly Vector3[] s_Corners;
	}
}
