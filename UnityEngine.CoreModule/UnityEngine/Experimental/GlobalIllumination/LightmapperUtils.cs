using System;
using Cpp2IlInjected;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000215 RID: 533
	[Token(Token = "0x2000215")]
	public static class LightmapperUtils
	{
		// Token: 0x0600091E RID: 2334 RVA: 0x00006930 File Offset: 0x00004B30
		[Token(Token = "0x600091E")]
		[Address(RVA = "0xA94EA0", Offset = "0xA942A0", VA = "0x10A94EA0")]
		public static LinearColor ExtractIndirect(Light l)
		{
			return default(LinearColor);
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x00006948 File Offset: 0x00004B48
		[Token(Token = "0x600091F")]
		[Address(RVA = "0xA94F80", Offset = "0xA94380", VA = "0x10A94F80")]
		public static float ExtractInnerCone(Light l)
		{
			return 0f;
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000920")]
		[Address(RVA = "0xA95050", Offset = "0xA94450", VA = "0x10A95050")]
		public static void Extract(Light l, ref DirectionalLight dir)
		{
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000921")]
		[Address(RVA = "0xA95190", Offset = "0xA94590", VA = "0x10A95190")]
		public static void Extract(Light l, ref PointLight point)
		{
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000922")]
		[Address(RVA = "0xA95300", Offset = "0xA94700", VA = "0x10A95300")]
		public static void Extract(Light l, ref SpotLight spot)
		{
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000923")]
		[Address(RVA = "0xA95740", Offset = "0xA94B40", VA = "0x10A95740")]
		public static void Extract(Light l, ref RectangleLight rect)
		{
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000924")]
		[Address(RVA = "0xA95590", Offset = "0xA94990", VA = "0x10A95590")]
		public static void Extract(Light l, ref DiscLight disc)
		{
		}
	}
}
