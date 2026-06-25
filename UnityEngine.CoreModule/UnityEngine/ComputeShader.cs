using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000DC RID: 220
	[Token(Token = "0x20000DC")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1B350", Offset = "0x1A750")]
	public sealed class ComputeShader : Object
	{
		// Token: 0x060005D7 RID: 1495 RVA: 0x000054F0 File Offset: 0x000036F0
		[Token(Token = "0x60005D7")]
		[Address(RVA = "0xA900D0", Offset = "0xA8F4D0", VA = "0x10A900D0")]
		[RequiredByNativeCode]
		[NativeMethod]
		public int FindKernel(string name)
		{
			return 0;
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005D8")]
		[Address(RVA = "0xA90240", Offset = "0xA8F640", VA = "0x10A90240")]
		[FreeFunction]
		public void SetVector(int nameID, Vector4 val)
		{
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005D9")]
		[Address(RVA = "0xA901D0", Offset = "0xA8F5D0", VA = "0x10A901D0")]
		[NativeMethod]
		public void SetTexture(int kernelIndex, int nameID, [NotNull] Texture texture, int mipLevel)
		{
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005DA")]
		[Address(RVA = "0xA90100", Offset = "0xA8F500", VA = "0x10A90100")]
		[FreeFunction]
		public void SetBuffer(int kernelIndex, int nameID, [NotNull] ComputeBuffer buffer)
		{
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005DB")]
		[Address(RVA = "0xA90090", Offset = "0xA8F490", VA = "0x10A90090")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x1B4C0", Offset = "0x1A8C0")]
		public void Dispatch(int kernelIndex, int threadGroupsX, int threadGroupsY, int threadGroupsZ)
		{
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005DC")]
		[Address(RVA = "0xA90270", Offset = "0xA8F670", VA = "0x10A90270")]
		public void SetVector(string name, Vector4 val)
		{
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005DD")]
		[Address(RVA = "0xA90180", Offset = "0xA8F580", VA = "0x10A90180")]
		public void SetTexture(int kernelIndex, string name, Texture texture)
		{
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005DE")]
		[Address(RVA = "0xA90140", Offset = "0xA8F540", VA = "0x10A90140")]
		public void SetBuffer(int kernelIndex, string name, ComputeBuffer buffer)
		{
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005DF")]
		[Address(RVA = "0xA90210", Offset = "0xA8F610", VA = "0x10A90210")]
		private void SetVector_Injected(int nameID, ref Vector4 val)
		{
		}
	}
}
