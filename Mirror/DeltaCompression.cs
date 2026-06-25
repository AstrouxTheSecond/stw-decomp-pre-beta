using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000079 RID: 121
	[Token(Token = "0x200005A")]
	public static class DeltaCompression
	{
		// Token: 0x060003AB RID: 939 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000364")]
		[Address(RVA = "0x62DA20", Offset = "0x62CE20", VA = "0x1062DA20")]
		public static void Compress(NetworkWriter writer, long last, long current)
		{
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00003600 File Offset: 0x00001800
		[Token(Token = "0x6000365")]
		[Address(RVA = "0x62DA60", Offset = "0x62CE60", VA = "0x1062DA60")]
		public static long Decompress(NetworkReader reader, long last)
		{
			return 0L;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000366")]
		[Address(RVA = "0x2EE270", Offset = "0x2ED670", VA = "0x102EE270")]
		public static void Compress(NetworkWriter writer, Vector3Long last, Vector3Long current)
		{
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00003618 File Offset: 0x00001818
		[Token(Token = "0x6000367")]
		[Address(RVA = "0x2EE300", Offset = "0x2ED700", VA = "0x102EE300")]
		public static Vector3Long Decompress(NetworkReader reader, Vector3Long last)
		{
			return default(Vector3Long);
		}
	}
}
