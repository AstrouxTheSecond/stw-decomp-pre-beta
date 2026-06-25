using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000018 RID: 24
	[Token(Token = "0x2000018")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x50440", Offset = "0x4F840")]
	public class NetworkTransformReliable : NetworkTransformBase
	{
		// Token: 0x060000EA RID: 234 RVA: 0x00002268 File Offset: 0x00000468
		[Token(Token = "0x60000EA")]
		[Address(RVA = "0x304040", Offset = "0x303440", VA = "0x10304040")]
		protected bool QuantizedChanged(Vector3 u, Vector3 v, float precision)
		{
			return default(bool);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00002280 File Offset: 0x00000480
		[Token(Token = "0x60000EB")]
		[Address(RVA = "0x3031A0", Offset = "0x3025A0", VA = "0x103031A0", Slot = "25")]
		protected virtual bool Changed(TransformSnapshot current)
		{
			return default(bool);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00002298 File Offset: 0x00000498
		[Token(Token = "0x60000EC")]
		[Address(RVA = "0x3032D0", Offset = "0x3026D0", VA = "0x103032D0")]
		private static bool NeedsCorrection(SortedList<double, TransformSnapshot> snapshots, double remoteTimestamp, double bufferTime, double toleranceMultiplier)
		{
			return default(bool);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000ED")]
		[Address(RVA = "0x304380", Offset = "0x303780", VA = "0x10304380")]
		private static void RewriteHistory(SortedList<double, TransformSnapshot> snapshots, double remoteTimeStamp, double localTime, double sendInterval, Vector3 position, Quaternion rotation, Vector3 scale)
		{
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EE")]
		[Address(RVA = "0x3033A0", Offset = "0x3027A0", VA = "0x103033A0", Slot = "26")]
		protected virtual void OnClientToServerSync(Vector3? position, Quaternion? rotation, Vector3? scale)
		{
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EF")]
		[Address(RVA = "0x303D70", Offset = "0x303170", VA = "0x10303D70", Slot = "27")]
		protected virtual void OnServerToClientSync(Vector3? position, Quaternion? rotation, Vector3? scale)
		{
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x000022B0 File Offset: 0x000004B0
		[Token(Token = "0x60000F0")]
		[Address(RVA = "0x3044C0", Offset = "0x3038C0", VA = "0x103044C0")]
		private bool SkipQueue()
		{
			return default(bool);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F1")]
		[Address(RVA = "0x3039C0", Offset = "0x302DC0", VA = "0x103039C0", Slot = "4")]
		public override void OnSerialize(NetworkWriter writer, bool initialState)
		{
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F2")]
		[Address(RVA = "0x303630", Offset = "0x302A30", VA = "0x10303630", Slot = "5")]
		public override void OnDeserialize(NetworkReader reader, bool initialState)
		{
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F3")]
		[Address(RVA = "0x304750", Offset = "0x303B50", VA = "0x10304750")]
		private void UpdateServer()
		{
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F4")]
		[Address(RVA = "0x304520", Offset = "0x303920", VA = "0x10304520")]
		private void UpdateClient()
		{
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F5")]
		[Address(RVA = "0x304940", Offset = "0x303D40", VA = "0x10304940")]
		private void Update()
		{
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F6")]
		[Address(RVA = "0x304260", Offset = "0x303660", VA = "0x10304260", Slot = "22")]
		public override void Reset()
		{
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F7")]
		[Address(RVA = "0x304D70", Offset = "0x304170", VA = "0x10304D70")]
		public NetworkTransformReliable()
		{
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F8")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void MirrorProcessed()
		{
		}

		// Token: 0x0400005F RID: 95
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x400005F")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x50500", Offset = "0x4F900")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x50500", Offset = "0x4F900")]
		public bool onlySyncOnChange;

		// Token: 0x04000060 RID: 96
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000060")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x505B0", Offset = "0x4F9B0")]
		public float onlySyncOnChangeCorrectionMultiplier;

		// Token: 0x04000061 RID: 97
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000061")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x50640", Offset = "0x4FA40")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x50640", Offset = "0x4FA40")]
		public float rotationSensitivity;

		// Token: 0x04000062 RID: 98
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000062")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x50820", Offset = "0x4FC20")]
		public bool compressRotation;

		// Token: 0x04000063 RID: 99
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000063")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x50A10", Offset = "0x4FE10")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x50A10", Offset = "0x4FE10")]
		[Attribute(Name = "RangeAttribute", RVA = "0x50A10", Offset = "0x4FE10")]
		public float positionPrecision;

		// Token: 0x04000064 RID: 100
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x4000064")]
		[Attribute(Name = "RangeAttribute", RVA = "0x50AF0", Offset = "0x4FEF0")]
		public float scalePrecision;

		// Token: 0x04000065 RID: 101
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000065")]
		protected Vector3Long lastSerializedPosition;

		// Token: 0x04000066 RID: 102
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x4000066")]
		protected Vector3Long lastDeserializedPosition;

		// Token: 0x04000067 RID: 103
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x4000067")]
		protected Vector3Long lastSerializedScale;

		// Token: 0x04000068 RID: 104
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x4000068")]
		protected Vector3Long lastDeserializedScale;

		// Token: 0x04000069 RID: 105
		[FieldOffset(Offset = "0xE8")]
		[Token(Token = "0x4000069")]
		protected TransformSnapshot last;

		// Token: 0x0400006A RID: 106
		[FieldOffset(Offset = "0x120")]
		[Token(Token = "0x400006A")]
		private int lastClientCount;
	}
}
