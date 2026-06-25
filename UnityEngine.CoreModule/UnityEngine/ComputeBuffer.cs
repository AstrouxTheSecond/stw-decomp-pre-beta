using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000DB RID: 219
	[Token(Token = "0x20000DB")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1B170", Offset = "0x1A570")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1B170", Offset = "0x1A570")]
	public sealed class ComputeBuffer : IDisposable
	{
		// Token: 0x060005CD RID: 1485 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005CD")]
		[Address(RVA = "0xA8FC30", Offset = "0xA8F030", VA = "0x10A8FC30", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005CE")]
		[Address(RVA = "0xA8FA40", Offset = "0xA8EE40", VA = "0x10A8FA40", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005CF")]
		[Address(RVA = "0xA8FAE0", Offset = "0xA8EEE0", VA = "0x10A8FAE0")]
		private void Dispose(bool disposing)
		{
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x000054D8 File Offset: 0x000036D8
		[Token(Token = "0x60005D0")]
		[Address(RVA = "0xA8FCE0", Offset = "0xA8F0E0", VA = "0x10A8FCE0")]
		[FreeFunction]
		private static IntPtr InitBuffer(int count, int stride, ComputeBufferType type, ComputeBufferMode usage)
		{
			return 0;
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005D1")]
		[Address(RVA = "0xA8FA10", Offset = "0xA8EE10", VA = "0x10A8FA10")]
		[FreeFunction]
		private static void DestroyBuffer(ComputeBuffer buf)
		{
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005D2")]
		[Address(RVA = "0xA8FFD0", Offset = "0xA8F3D0", VA = "0x10A8FFD0")]
		public ComputeBuffer(int count, int stride)
		{
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005D3")]
		[Address(RVA = "0xA8FF00", Offset = "0xA8F300", VA = "0x10A8FF00")]
		internal ComputeBuffer(int count, int stride, ComputeBufferType type, ComputeBufferMode usage, int stackDepth)
		{
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005D4")]
		[Address(RVA = "0xA8FA40", Offset = "0xA8EE40", VA = "0x10A8FA40")]
		public void Release()
		{
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005D5")]
		[Address(RVA = "0xA8FD60", Offset = "0xA8F160", VA = "0x10A8FD60")]
		public void SetData(Array data)
		{
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005D6")]
		[Address(RVA = "0xA8FD20", Offset = "0xA8F120", VA = "0x10A8FD20")]
		[FreeFunction]
		private void InternalSetData(Array data, int managedBufferStartIndex, int computeBufferStartIndex, int count, int elemSize)
		{
		}

		// Token: 0x04000399 RID: 921
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000399")]
		internal IntPtr m_Ptr;
	}
}
