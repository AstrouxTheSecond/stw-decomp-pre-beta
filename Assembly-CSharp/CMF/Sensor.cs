using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using Mirror;
using UnityEngine;

namespace CMF
{
	// Token: 0x02000129 RID: 297
	[Token(Token = "0x2000129")]
	[Serializable]
	public class Sensor
	{
		// Token: 0x060033C2 RID: 13250 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033C2")]
		[Address(RVA = "0x8E96D0", Offset = "0x8E8AD0", VA = "0x108E96D0")]
		public float PFFOENCFFOC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033C3 RID: 13251 RVA: 0x0012AFCC File Offset: 0x001291CC
		[Token(Token = "0x60033C3")]
		[Address(RVA = "0xDE2ED0", Offset = "0xDE22D0", VA = "0x10DE2ED0")]
		private void CPOPDGGCIJC(Vector3 JNELLLELAJP, Vector3 COFBNPOMNCF)
		{
			do
			{
				Vector3 zero = Vector3.zero;
				Vector3 vector;
				float z = vector.z;
				this.arrayNormals.Clear();
				this.arrayPoints.Clear();
				Vector3[] array = this.raycastArrayStartPositions;
				int num = 0;
				int num2 = 0;
				if (num2 < array.Length)
				{
					if (num >= array.Length)
					{
						goto IL_220;
					}
					Transform transform = this.tr;
					array.z = array;
					Vector3 vector2;
					float z2 = vector2.z;
					float num3 = this.castLength;
					IntPtr intPtr = (IntPtr)0;
					bool flag;
					if (flag)
					{
						if (this.isInDebugMode)
						{
							Color red = Color.red;
							float fixedDeltaTime = Time.fixedDeltaTime;
							Vector3 vector3;
							vector3.z = flag;
							Vector3 vector4;
							vector4.y = flag;
							vector4.z = flag;
							Color color;
							color.r = flag;
							color.b = flag;
							color.a = flag;
							Debug.DrawRay(vector3, vector4, color, flag);
						}
						List<Collider> list = this.hitColliders;
						List<Transform> list2 = this.hitTransforms;
						List<Vector3> list3 = this.arrayNormals;
						Transform transform2;
						float frameBlending = transform2.settings.frameBlending;
						List<Vector3> list4 = this.arrayPoints;
					}
					num++;
					Vector3[] array2 = this.raycastArrayStartPositions;
				}
				int size = this.arrayPoints._size;
				bool flag2 = size > 0;
				this.hasDetectedHit = flag2;
				if (size <= 0)
				{
					return;
				}
				Vector3 zero2 = Vector3.zero;
				int num4 = 0;
				float z3 = zero2.z;
				List<Vector3> list5 = this.arrayNormals;
				int num5 = 0;
				ThrowHelper.ThrowArgumentOutOfRangeException();
				int num6 = num4;
				num6++;
				num5 += 12;
				List<Vector3> list6 = this.arrayNormals;
				while (list6 != 0)
				{
				}
				Vector3 zero3 = Vector3.zero;
				int num7 = 0;
				float z4 = zero3.z;
				List<Vector3> list7 = this.arrayPoints;
				int num8 = 0;
				ThrowHelper.ThrowArgumentOutOfRangeException();
				int num9 = num7;
				num9++;
				num8 += 12;
			}
			while (this.arrayPoints != 0);
			Vector3 vector5;
			float z5 = vector5.z;
			float z6;
			this.hitNormal.z = z6;
			this.hitPosition.z = z5;
			Vector3 vector6;
			float z7 = vector6.z;
			Vector3 vector7;
			vector7.x = z7;
			vector7.z = z6;
			Vector3 vector8;
			float z8 = vector8.z;
			return;
			IL_220:
			throw new IndexOutOfRangeException();
		}

		// Token: 0x060033C4 RID: 13252 RVA: 0x0012B200 File Offset: 0x00129400
		[Token(Token = "0x60033C4")]
		[Address(RVA = "0xDE80F0", Offset = "0xDE74F0", VA = "0x10DE80F0")]
		public void OIDIPIPAFCJ()
		{
			this.hasDetectedHit = false;
			float z = Vector3.zero.z;
			this.hitPosition.z = z;
			Vector3 vector;
			float z2 = vector.z;
			Vector3 vector2;
			float z3 = vector2.z;
			this.hitNormal.z = z3;
			List<Collider> list = this.hitColliders;
			this.hitDistance = 201f;
			list.Clear();
			this.hitTransforms.Clear();
			Transform transform = this.tr;
			Vector3 vector3;
			float z4 = vector3.z;
			float z5 = this.origin.z;
			int[] array = this.ignoreListLayers;
			Vector3 vector4;
			float z6 = vector4.z;
			int length = this.ignoreList.Length;
			Collider[] array3;
			if (array.Length != length)
			{
				int[] array2 = new int[length];
				this.ignoreListLayers = array2;
				array3 = this.ignoreList;
			}
			Collider[] array6;
			if (array3.Length > 0)
			{
				int[] array4 = this.ignoreListLayers;
				if (array3.Length <= 0)
				{
					goto IL_230;
				}
				int layer = array3[0].gameObject.layer;
				if (array4.Length <= 0)
				{
					goto IL_230;
				}
				array4[0] = layer;
				Collider[] array5 = this.ignoreList;
				if (array5.Length <= 0)
				{
					goto IL_230;
				}
				array5[0].gameObject.layer = 0;
				array6 = this.ignoreList;
			}
			Sensor.MPNHLJMANLG mpnhljmanlg = this.castType;
			float num;
			if (array6 != 0)
			{
				Collider[] array8;
				if (array6 != 0)
				{
					if (array6 != 0)
					{
						this.hasDetectedHit = false;
					}
					Collider[] array7 = this.ignoreList;
					if (array7.Length <= 0)
					{
						return;
					}
					if (array7.Length <= 0)
					{
						goto IL_230;
					}
					GameObject gameObject = array7[0].gameObject;
					if (this.ignoreListLayers.Length <= 0)
					{
						goto IL_230;
					}
					gameObject.layer = 0;
					array8 = this.ignoreList;
					while (array8 != 0)
					{
					}
				}
				array8.m_CachedPtr = (IntPtr)z4;
				array8.m_CachedPtr = (IntPtr)num;
			}
			float num2 = this.castLength;
			IntPtr intPtr = (IntPtr)0;
			Vector3 vector5;
			vector5.x = (float)intPtr;
			vector5.y = num;
			vector5.z = (float)intPtr;
			bool flag;
			this.hasDetectedHit = flag;
			while (!flag)
			{
			}
			this.hitPosition.z = flag;
			List<Collider> list2 = this.hitColliders;
			this.hitNormal.z = flag;
			List<Transform> list3 = this.hitTransforms;
			return;
			IL_230:
			throw new IndexOutOfRangeException();
		}

		// Token: 0x060033C5 RID: 13253 RVA: 0x0012B444 File Offset: 0x00129644
		[Token(Token = "0x60033C5")]
		[Address(RVA = "0xDE4FB0", Offset = "0xDE43B0", VA = "0x10DE4FB0")]
		public static Vector3[] GKKACEIPBMI(int PCNLNKLNFNH, int KDMICODALLG, bool ILLKCDFCJBA, float AMIPPIDFMHK)
		{
			List<Vector3> list = new List();
			Vector3 zero = Vector3.zero;
			if (PCNLNKLNFNH > 1)
			{
				int num = 0;
				num++;
			}
			return list.ToArray();
		}

		// Token: 0x060033C6 RID: 13254 RVA: 0x0012B478 File Offset: 0x00129678
		[Token(Token = "0x60033C6")]
		[Address(RVA = "0x1F1EE0", Offset = "0x1F12E0", VA = "0x101F1EE0")]
		public bool PKJNGIIMNHD()
		{
			return this.hasDetectedHit;
		}

		// Token: 0x060033C7 RID: 13255 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033C7")]
		[Address(RVA = "0xDE4F20", Offset = "0xDE4320", VA = "0x10DE4F20")]
		public Collider GEFMMLHKICG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033C8 RID: 13256 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033C8")]
		[Address(RVA = "0xDE5310", Offset = "0xDE4710", VA = "0x10DE5310")]
		public Transform HCCNBDLMGGK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033C9 RID: 13257 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033C9")]
		[Address(RVA = "0xDE27E0", Offset = "0xDE1BE0", VA = "0x10DE27E0")]
		public Vector3 CLDICFFOPJC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033CA RID: 13258 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033CA")]
		[Address(RVA = "0xDE5650", Offset = "0xDE4A50", VA = "0x10DE5650")]
		public Collider IEJHGDBAHAC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033CB RID: 13259 RVA: 0x0012B48C File Offset: 0x0012968C
		[Token(Token = "0x60033CB")]
		[Address(RVA = "0xDE3650", Offset = "0xDE2A50", VA = "0x10DE3650")]
		private void DOKHDNFOHLJ(Vector3 JNELLLELAJP, Vector3 COFBNPOMNCF)
		{
			float num = this.castLength;
			IntPtr intPtr = (IntPtr)0;
			Vector3 vector;
			vector.x = (float)intPtr;
			vector.z = (float)intPtr;
			bool flag;
			this.hasDetectedHit = flag;
			if (flag)
			{
				this.hitPosition.z = flag;
				List<Collider> list = this.hitColliders;
				this.hitNormal.z = flag;
				List<Transform> list2 = this.hitTransforms;
			}
		}

		// Token: 0x060033CC RID: 13260 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033CC")]
		[Address(RVA = "0xDE3790", Offset = "0xDE2B90", VA = "0x10DE3790")]
		private void DPIHBHOJLPK(Vector3 JNELLLELAJP, Vector3 COFBNPOMNCF)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033CD RID: 13261 RVA: 0x0012B4F4 File Offset: 0x001296F4
		[Token(Token = "0x60033CD")]
		[Address(RVA = "0xDE7F60", Offset = "0xDE7360", VA = "0x10DE7F60")]
		private Vector3 NMNHPLMKJPF()
		{
			ushort id = MessagePacking.GetId();
			float z = Vector3.one.z;
			throw new NullReferenceException();
		}

		// Token: 0x060033CE RID: 13262 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033CE")]
		[Address(RVA = "0xDE4850", Offset = "0xDE3C50", VA = "0x10DE4850")]
		private void FNBAIKHAFPI(Vector3 JNELLLELAJP, Vector3 COFBNPOMNCF)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033CF RID: 13263 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033CF")]
		[Address(RVA = "0xDE2610", Offset = "0xDE1A10", VA = "0x10DE2610")]
		public Vector3 ADMILPFFGNJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033D0 RID: 13264 RVA: 0x0012B518 File Offset: 0x00129718
		[Token(Token = "0x60033D0")]
		[Address(RVA = "0xDE56A0", Offset = "0xDE4AA0", VA = "0x10DE56A0")]
		public void IHEOFGJKPJL()
		{
			this.AGDJJJEFJFO();
			Transform transform = this.tr;
			Vector3 vector;
			float z = vector.z;
			float z2 = this.origin.z;
			int[] array = this.ignoreListLayers;
			Vector3 vector2;
			float z3 = vector2.z;
			Collider[] array2 = this.ignoreList;
			int length = array2.Length;
			if (array.Length != length)
			{
				int[] array3 = new int[length];
				this.ignoreListLayers = array3;
			}
			int num = 0;
			int num2 = 0;
			Collider[] array6;
			if (num2 < array2.Length)
			{
				int[] array4 = this.ignoreListLayers;
				if (num >= array2.Length)
				{
					goto IL_179;
				}
				Collider collider;
				int layer = collider.gameObject.layer;
				if (num >= array4.Length)
				{
					goto IL_179;
				}
				uint num3;
				num3.m_value = (uint)layer;
				Collider[] array5 = this.ignoreList;
				if (num >= array5.Length)
				{
					goto IL_179;
				}
				Collider collider2;
				collider2.gameObject.layer = 0;
				num++;
				array6 = this.ignoreList;
				uint num4;
				num4 += (uint)4;
				while (array6 != 0)
				{
				}
			}
			Sensor.MPNHLJMANLG mpnhljmanlg = this.castType;
			if (array6 != 0)
			{
				if (array6 != 0)
				{
					if (array6 != 0)
					{
						this.hasDetectedHit = false;
					}
				}
			}
			Collider[] array7 = this.ignoreList;
			int num5 = 0;
			int num6 = 0;
			if (num6 < array7.Length)
			{
				if (num5 >= array7.Length)
				{
					goto IL_179;
				}
				Collider collider3;
				GameObject gameObject = collider3.gameObject;
				int[] array8 = this.ignoreListLayers;
				if (num5 >= array8.Length)
				{
					goto IL_179;
				}
				gameObject.layer = 0;
				Collider[] array9 = this.ignoreList;
				num5++;
			}
			return;
			IL_179:
			throw new IndexOutOfRangeException();
		}

		// Token: 0x060033D1 RID: 13265 RVA: 0x0012B6AC File Offset: 0x001298AC
		[Token(Token = "0x60033D1")]
		[Address(RVA = "0xDE7880", Offset = "0xDE6C80", VA = "0x10DE7880")]
		private void MMEENABKHJM()
		{
			this.hasDetectedHit = false;
			float z = Vector3.zero.z;
			this.hitPosition.z = z;
			Vector3 vector;
			float z2 = vector.z;
			Vector3 vector2;
			float z3 = vector2.z;
			this.hitNormal.z = z3;
			List<Collider> list = this.hitColliders;
			this.hitDistance = 201f;
			list.Clear();
			this.hitTransforms.Clear();
		}

		// Token: 0x060033D2 RID: 13266 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033D2")]
		[Address(RVA = "0xDE2610", Offset = "0xDE1A10", VA = "0x10DE2610")]
		public Vector3 NCAEMILJEPJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033D3 RID: 13267 RVA: 0x0012B720 File Offset: 0x00129920
		[Token(Token = "0x60033D3")]
		[Address(RVA = "0xDE26F0", Offset = "0xDE1AF0", VA = "0x10DE26F0")]
		private void AGDJJJEFJFO()
		{
			this.hasDetectedHit = false;
			float z = Vector3.zero.z;
			this.hitPosition.z = z;
			Vector3 vector;
			float z2 = vector.z;
			Vector3 vector2;
			float z3 = vector2.z;
			this.hitNormal.z = z3;
			List<Collider> list = this.hitColliders;
			this.hitDistance = 0f;
			list.Clear();
			this.hitTransforms.Clear();
		}

		// Token: 0x060033D4 RID: 13268 RVA: 0x0012B794 File Offset: 0x00129994
		[Token(Token = "0x60033D4")]
		[Address(RVA = "0x1F1EE0", Offset = "0x1F12E0", VA = "0x101F1EE0")]
		public bool PNDCACMOILO()
		{
			return this.hasDetectedHit;
		}

		// Token: 0x060033D5 RID: 13269 RVA: 0x0012B7A8 File Offset: 0x001299A8
		[Token(Token = "0x60033D5")]
		[Address(RVA = "0xDE6150", Offset = "0xDE5550", VA = "0x10DE6150")]
		public void KLJOIKOBJFP()
		{
			if (this.hasDetectedHit && this.isInDebugMode)
			{
				Color red = Color.red;
				float deltaTime = Time.deltaTime;
				float z = this.hitPosition.z;
				float z2 = Vector3.up.z;
				Vector3 vector;
				float z3 = vector.z;
				Vector3 vector2;
				vector2.x = z3;
				vector2.z = z2;
				float z4 = this.hitPosition.z;
				Vector3 vector3;
				float z5 = vector3.z;
				float z6 = Vector3.up.z;
				Vector3 vector4;
				float z7 = vector4.z;
				Vector3 vector5;
				vector5.x = z7;
				vector5.z = z6;
				Vector3 vector6;
				float z8 = vector6.z;
				Color green = Color.green;
				float deltaTime2 = Time.deltaTime;
				green.r = this;
				green.b = z8;
				green.b = z5;
				float z9 = this.hitPosition.z;
				float z10 = Vector3.right.z;
				Vector3 vector7;
				float z11 = vector7.z;
				Vector3 vector8;
				vector8.x = z11;
				vector8.z = z10;
				float z12 = this.hitPosition.z;
				Vector3 vector9;
				float z13 = vector9.z;
				float z14 = Vector3.right.z;
				Vector3 vector10;
				float z15 = vector10.z;
				Vector3 vector11;
				vector11.x = z15;
				vector11.z = z14;
				Vector3 vector12;
				float z16 = vector12.z;
				Color green2 = Color.green;
				float deltaTime3 = Time.deltaTime;
				green2.r = this;
				green2.b = z16;
				green2.b = z13;
				float z17 = this.hitPosition.z;
				float z18 = Vector3.forward.z;
				Vector3 vector13;
				float z19 = vector13.z;
				Vector3 vector14;
				vector14.x = z19;
				vector14.z = z18;
				Vector3 vector15;
				float z20 = vector15.z;
				float z21 = this.hitPosition.z;
				float z22 = Vector3.forward.z;
				Vector3 vector16;
				float z23 = vector16.z;
				Vector3 vector17;
				vector17.x = z23;
				vector17.z = z22;
				Vector3 vector18;
				float z24 = vector18.z;
				Color green3 = Color.green;
				float deltaTime4 = Time.deltaTime;
				green3.r = this;
				green3.b = z24;
				green3.b = z20;
			}
		}

		// Token: 0x060033D6 RID: 13270 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033D6")]
		[Address(RVA = "0x8E96D0", Offset = "0x8E8AD0", VA = "0x108E96D0")]
		public float AKNCKDHDLCL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033D7 RID: 13271 RVA: 0x0012B9BC File Offset: 0x00129BBC
		[Token(Token = "0x60033D7")]
		[Address(RVA = "0xDE6C70", Offset = "0xDE6070", VA = "0x10DE6C70")]
		public void MGOHGKHDJLK()
		{
			if (this.hasDetectedHit && this.isInDebugMode)
			{
				Color red = Color.red;
				float deltaTime = Time.deltaTime;
				float z = this.hitPosition.z;
				float z2 = Vector3.up.z;
				Vector3 vector;
				float z3 = vector.z;
				Vector3 vector2;
				vector2.x = z3;
				vector2.z = z2;
				float z4 = this.hitPosition.z;
				Vector3 vector3;
				float z5 = vector3.z;
				float z6 = Vector3.up.z;
				Vector3 vector4;
				float z7 = vector4.z;
				Vector3 vector5;
				vector5.x = z7;
				vector5.z = z6;
				Vector3 vector6;
				float z8 = vector6.z;
				Color green = Color.green;
				float deltaTime2 = Time.deltaTime;
				green.r = this;
				green.b = z8;
				green.b = z5;
				float z9 = this.hitPosition.z;
				float z10 = Vector3.right.z;
				Vector3 vector7;
				float z11 = vector7.z;
				Vector3 vector8;
				vector8.x = z11;
				vector8.z = z10;
				float z12 = this.hitPosition.z;
				Vector3 vector9;
				float z13 = vector9.z;
				float z14 = Vector3.right.z;
				Vector3 vector10;
				float z15 = vector10.z;
				Vector3 vector11;
				vector11.x = z15;
				vector11.z = z14;
				Vector3 vector12;
				float z16 = vector12.z;
				Color green2 = Color.green;
				float deltaTime3 = Time.deltaTime;
				green2.r = this;
				green2.b = z16;
				green2.b = z13;
				float z17 = this.hitPosition.z;
				float z18 = Vector3.forward.z;
				Vector3 vector13;
				float z19 = vector13.z;
				Vector3 vector14;
				vector14.x = z19;
				vector14.z = z18;
				Vector3 vector15;
				float z20 = vector15.z;
				float z21 = this.hitPosition.z;
				float z22 = Vector3.forward.z;
				Vector3 vector16;
				float z23 = vector16.z;
				Vector3 vector17;
				vector17.x = z23;
				vector17.z = z22;
				Vector3 vector18;
				float z24 = vector18.z;
				Color green3 = Color.green;
				float deltaTime4 = Time.deltaTime;
				green3.r = this;
				green3.b = z24;
				green3.b = z20;
			}
		}

		// Token: 0x060033D8 RID: 13272 RVA: 0x0012BBD0 File Offset: 0x00129DD0
		[Token(Token = "0x60033D8")]
		[Address(RVA = "0xDE89B0", Offset = "0xDE7DB0", VA = "0x10DE89B0")]
		public void PKOLPBDAHLI()
		{
			this.AGDJJJEFJFO();
			Transform transform = this.tr;
			Vector3 vector;
			float z = vector.z;
			float z2 = this.origin.z;
			int[] array = this.ignoreListLayers;
			Vector3 vector2;
			float z3 = vector2.z;
			Collider[] array2 = this.ignoreList;
			int length = array2.Length;
			if (array.Length != length)
			{
				int[] array3 = new int[length];
				this.ignoreListLayers = array3;
			}
			int num = 0;
			int num2 = 0;
			Collider[] array6;
			if (num2 < array2.Length)
			{
				int[] array4 = this.ignoreListLayers;
				if (num >= array2.Length)
				{
					goto IL_179;
				}
				Collider collider;
				int layer = collider.gameObject.layer;
				if (num >= array4.Length)
				{
					goto IL_179;
				}
				uint num3;
				num3.m_value = (uint)layer;
				Collider[] array5 = this.ignoreList;
				if (num >= array5.Length)
				{
					goto IL_179;
				}
				Collider collider2;
				collider2.gameObject.layer = 0;
				num++;
				array6 = this.ignoreList;
				uint num4;
				num4 += (uint)4;
				while (array6 != 0)
				{
				}
			}
			Sensor.MPNHLJMANLG mpnhljmanlg = this.castType;
			if (array6 != 0)
			{
				if (array6 != 0)
				{
					if (array6 != 0)
					{
						this.hasDetectedHit = false;
					}
				}
			}
			Collider[] array7 = this.ignoreList;
			int num5 = 0;
			int num6 = 0;
			if (num6 < array7.Length)
			{
				if (num5 >= array7.Length)
				{
					goto IL_179;
				}
				Collider collider3;
				GameObject gameObject = collider3.gameObject;
				int[] array8 = this.ignoreListLayers;
				if (num5 >= array8.Length)
				{
					goto IL_179;
				}
				gameObject.layer = 0;
				Collider[] array9 = this.ignoreList;
				num5++;
			}
			return;
			IL_179:
			throw new IndexOutOfRangeException();
		}

		// Token: 0x060033D9 RID: 13273 RVA: 0x0012BD64 File Offset: 0x00129F64
		[Token(Token = "0x60033D9")]
		[Address(RVA = "0xDE2680", Offset = "0xDE1A80", VA = "0x10DE2680")]
		public void AGDCIHIFFOD(Sensor.LKCMEFLCBAD COFBNPOMNCF)
		{
			Transform transform = this.tr;
			bool flag;
			if (!flag)
			{
				this.castDirection = COFBNPOMNCF;
			}
		}

		// Token: 0x060033DA RID: 13274 RVA: 0x0012BD84 File Offset: 0x00129F84
		[Token(Token = "0x60033DA")]
		[Address(RVA = "0xDE2800", Offset = "0xDE1C00", VA = "0x10DE2800")]
		public void NJCLOFPGCPI()
		{
			bool flag = this.offsetArrayRows;
			float num = this.sphereCastRadius;
			Vector3[] array;
			this.raycastArrayStartPositions = array;
		}

		// Token: 0x060033DB RID: 13275 RVA: 0x0012BDA8 File Offset: 0x00129FA8
		[Token(Token = "0x60033DB")]
		[Address(RVA = "0xDE2800", Offset = "0xDE1C00", VA = "0x10DE2800")]
		public void BACCHNLDMEN()
		{
			bool flag = this.offsetArrayRows;
			float num = this.sphereCastRadius;
			Vector3[] array;
			this.raycastArrayStartPositions = array;
		}

		// Token: 0x060033DC RID: 13276 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033DC")]
		[Address(RVA = "0xDE7F10", Offset = "0xDE7310", VA = "0x10DE7F10")]
		public Transform NHGFAIJAJDA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033DD RID: 13277 RVA: 0x0012BDCC File Offset: 0x00129FCC
		[Token(Token = "0x60033DD")]
		[Address(RVA = "0xDE51D0", Offset = "0xDE45D0", VA = "0x10DE51D0")]
		private void GLFLHNKNMGA(Vector3 JNELLLELAJP, Vector3 COFBNPOMNCF)
		{
			float num = this.castLength;
			IntPtr intPtr = (IntPtr)0;
			Vector3 vector;
			vector.x = (float)intPtr;
			vector.z = (float)intPtr;
			bool flag;
			this.hasDetectedHit = flag;
			if (flag)
			{
				this.hitPosition.z = flag;
				List<Collider> list = this.hitColliders;
				this.hitNormal.z = flag;
				List<Transform> list2 = this.hitTransforms;
			}
		}

		// Token: 0x060033DE RID: 13278 RVA: 0x0012BE34 File Offset: 0x0012A034
		[Token(Token = "0x60033DE")]
		[Address(RVA = "0xDE8C80", Offset = "0xDE8080", VA = "0x10DE8C80")]
		public Sensor(Transform MGILKIAHPDO, Collider JLMFCEPCOJM)
		{
			float z = Vector3.zero.z;
			this.origin.z = z;
			List<Collider> list = new List();
			this.hitColliders = list;
			List<Transform> list2 = new List();
			this.hitTransforms = list2;
			IntPtr intPtr = (IntPtr)255;
			this.layermask = intPtr;
			this.arrayRayCount = (int)((ulong)9L);
			this.ArrayRows = (int)((ulong)3L);
			List<Vector3> list3 = new List();
			this.arrayNormals = list3;
			List<Vector3> list4 = new List();
			this.arrayPoints = list4;
			this.tr = MGILKIAHPDO;
			bool flag;
			if (!flag)
			{
				Collider[] array = new Collider[1];
				this.ignoreList = array;
				if (JLMFCEPCOJM != 0)
				{
				}
				array[0] = JLMFCEPCOJM;
				int num = LayerMask.NameToLayer("Ignore Raycast");
				this.ignoreRaycastLayer = num;
				Collider[] array2 = this.ignoreList;
				int[] array3 = new int[0];
				this.ignoreListLayers = array3;
			}
		}

		// Token: 0x060033DF RID: 13279 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033DF")]
		[Address(RVA = "0xDE27E0", Offset = "0xDE1BE0", VA = "0x10DE27E0")]
		public Vector3 HNIKONLDKLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033E0 RID: 13280 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033E0")]
		[Address(RVA = "0xDE5A50", Offset = "0xDE4E50", VA = "0x10DE5A50")]
		private void IOMNPADAFON(Vector3 JNELLLELAJP, Vector3 COFBNPOMNCF)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033E1 RID: 13281 RVA: 0x0012BF34 File Offset: 0x0012A134
		[Token(Token = "0x60033E1")]
		[Address(RVA = "0xDE4F70", Offset = "0xDE4370", VA = "0x10DE4F70")]
		public void GFBECGNLPCL()
		{
			bool flag = this.offsetArrayRows;
			float num = this.sphereCastRadius;
			Vector3[] array;
			this.raycastArrayStartPositions = array;
		}

		// Token: 0x060033E2 RID: 13282 RVA: 0x0012BF58 File Offset: 0x0012A158
		[Token(Token = "0x60033E2")]
		[Address(RVA = "0xDE7D80", Offset = "0xDE7180", VA = "0x10DE7D80")]
		private Vector3 NGCNEDNBAHP()
		{
			ushort id = MessagePacking.GetId();
			float z = Vector3.one.z;
			throw new NullReferenceException();
		}

		// Token: 0x060033E3 RID: 13283 RVA: 0x0012BF7C File Offset: 0x0012A17C
		[Token(Token = "0x60033E3")]
		[Address(RVA = "0xDE5360", Offset = "0xDE4760", VA = "0x10DE5360")]
		private Vector3 HGFKKGABFOA()
		{
			ushort id = MessagePacking.GetId();
			float z = Vector3.one.z;
			throw new NullReferenceException();
		}

		// Token: 0x060033E4 RID: 13284 RVA: 0x0012BFA0 File Offset: 0x0012A1A0
		[Token(Token = "0x60033E4")]
		[Address(RVA = "0xDE5F50", Offset = "0xDE5350", VA = "0x10DE5F50")]
		private void JFIKHDIHBKC(Vector3 JNELLLELAJP, Vector3 COFBNPOMNCF)
		{
			float num = this.castLength;
			IntPtr intPtr = (IntPtr)0;
			Vector3 vector;
			vector.x = (float)intPtr;
			vector.z = (float)intPtr;
			bool flag;
			this.hasDetectedHit = flag;
			if (flag)
			{
				this.hitPosition.z = flag;
				List<Collider> list = this.hitColliders;
				this.hitNormal.z = flag;
				List<Transform> list2 = this.hitTransforms;
			}
		}

		// Token: 0x060033E5 RID: 13285 RVA: 0x0012C008 File Offset: 0x0012A208
		[Token(Token = "0x60033E5")]
		[Address(RVA = "0xDE40C0", Offset = "0xDE34C0", VA = "0x10DE40C0")]
		public static Vector3[] FHIAKGDOFMG(int PCNLNKLNFNH, int KDMICODALLG, bool ILLKCDFCJBA, float AMIPPIDFMHK)
		{
			List<Vector3> list = new List();
			Vector3 zero = Vector3.zero;
			int num = 0;
			if (PCNLNKLNFNH > 0)
			{
				int num2 = 0;
				if (KDMICODALLG > 0)
				{
					if (num == 1)
					{
					}
					num2++;
				}
			}
			return list.ToArray();
		}

		// Token: 0x060033E6 RID: 13286 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033E6")]
		[Address(RVA = "0xDE7970", Offset = "0xDE6D70", VA = "0x10DE7970")]
		private void NBMEJNAIPNG(Vector3 JNELLLELAJP, Vector3 COFBNPOMNCF)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033E7 RID: 13287 RVA: 0x0012C048 File Offset: 0x0012A248
		[Token(Token = "0x60033E7")]
		[Address(RVA = "0xDE6670", Offset = "0xDE5A70", VA = "0x10DE6670")]
		public void KPAIKPLILBP()
		{
			this.hasDetectedHit = true;
			float z = Vector3.zero.z;
			this.hitPosition.z = z;
			Vector3 vector;
			float z2 = vector.z;
			Vector3 vector2;
			float z3 = vector2.z;
			this.hitNormal.z = z3;
			List<Collider> list = this.hitColliders;
			this.hitDistance = 852f;
			list.Clear();
			this.hitTransforms.Clear();
			Transform transform = this.tr;
			Vector3 vector3;
			float z4 = vector3.z;
			float z5 = this.origin.z;
			int[] array = this.ignoreListLayers;
			Vector3 vector4;
			float z6 = vector4.z;
			int length = this.ignoreList.Length;
			Collider[] array3;
			if (array.Length != length)
			{
				int[] array2 = new int[length];
				this.ignoreListLayers = array2;
				array3 = this.ignoreList;
			}
			int num = 0;
			int num2 = 0;
			Collider[] array7;
			if (num2 < array3.Length)
			{
				int[] array4 = this.ignoreListLayers;
				if (num >= array3.Length)
				{
					goto IL_23E;
				}
				GameObject gameObject;
				int layer = gameObject.layer;
				int[] array5 = array4;
				if (num >= array5.Length)
				{
					goto IL_23E;
				}
				array5.m_value = layer;
				Collider[] array6 = this.ignoreList;
				if (num >= array6.Length)
				{
					goto IL_23E;
				}
				array6.gameObject.layer = 0;
				array7 = this.ignoreList;
				num++;
			}
			Sensor.MPNHLJMANLG mpnhljmanlg = this.castType;
			float num3;
			if (array7 != 0)
			{
				Collider[] array9;
				if (array7 != 0)
				{
					if (array7 != 0)
					{
						this.hasDetectedHit = true;
					}
					Collider[] array8 = this.ignoreList;
					if (array8.Length <= 1)
					{
						return;
					}
					if (array8.Length <= 1)
					{
						goto IL_23E;
					}
					GameObject gameObject2 = array8[1].gameObject;
					if (this.ignoreListLayers.Length <= 1)
					{
						goto IL_23E;
					}
					gameObject2.layer = 0;
					array9 = this.ignoreList;
					while (array9 != 0)
					{
					}
				}
				float cachedPtr;
				array9.m_CachedPtr = (IntPtr)cachedPtr;
				num3 = z6;
				array9.m_CachedPtr = (IntPtr)num3;
			}
			float num4 = this.castLength;
			IntPtr intPtr = (IntPtr)0;
			Vector3 vector5;
			vector5.x = (float)intPtr;
			vector5.y = num3;
			vector5.z = (float)intPtr;
			bool flag;
			this.hasDetectedHit = flag;
			while (!flag)
			{
			}
			this.hitPosition.z = flag;
			List<Collider> list2 = this.hitColliders;
			this.hitNormal.z = flag;
			List<Transform> list3 = this.hitTransforms;
			return;
			IL_23E:
			throw new IndexOutOfRangeException();
		}

		// Token: 0x060033E8 RID: 13288 RVA: 0x0012C298 File Offset: 0x0012A498
		[Token(Token = "0x60033E8")]
		[Address(RVA = "0xDE6B30", Offset = "0xDE5F30", VA = "0x10DE6B30")]
		public void LLMNLEFPKHO(Vector3 JNELLLELAJP)
		{
			Transform transform = this.tr;
			bool flag;
			if (!flag)
			{
				Transform transform2 = this.tr;
				Vector3 vector;
				float z = vector.z;
				this.origin.z = z;
			}
		}

		// Token: 0x060033E9 RID: 13289 RVA: 0x0012C2D4 File Offset: 0x0012A4D4
		[Token(Token = "0x60033E9")]
		[Address(RVA = "0xDE54F0", Offset = "0xDE48F0", VA = "0x10DE54F0")]
		private void HMEPBOHBOKG()
		{
			this.hasDetectedHit = true;
			float z = Vector3.zero.z;
			this.hitPosition.z = z;
			Vector3 vector;
			float z2 = vector.z;
			Vector3 vector2;
			float z3 = vector2.z;
			this.hitNormal.z = z3;
			List<Collider> list = this.hitColliders;
			this.hitDistance = 1111f;
			list.Clear();
			this.hitTransforms.Clear();
		}

		// Token: 0x060033EA RID: 13290 RVA: 0x0012C348 File Offset: 0x0012A548
		[Token(Token = "0x60033EA")]
		[Address(RVA = "0xDE2E30", Offset = "0xDE2230", VA = "0x10DE2E30")]
		public void CNFFGFIHBAJ(Vector3 JNELLLELAJP)
		{
			Transform transform = this.tr;
			bool flag;
			if (!flag)
			{
				Transform transform2 = this.tr;
				Vector3 vector;
				float z = vector.z;
				this.origin.z = z;
			}
		}

		// Token: 0x060033EB RID: 13291 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033EB")]
		[Address(RVA = "0xDE3600", Offset = "0xDE2A00", VA = "0x10DE3600")]
		public Transform DKHBOOCFJBA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033EC RID: 13292 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033EC")]
		[Address(RVA = "0xDE2A20", Offset = "0xDE1E20", VA = "0x10DE2A20")]
		private void CLCJACBJOKI(Vector3 JNELLLELAJP, Vector3 COFBNPOMNCF)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033ED RID: 13293 RVA: 0x0012C384 File Offset: 0x0012A584
		[Token(Token = "0x60033ED")]
		[Address(RVA = "0xDE6090", Offset = "0xDE5490", VA = "0x10DE6090")]
		public static Vector3[] JNFGEEFFPEO(int PCNLNKLNFNH, int KDMICODALLG, bool ILLKCDFCJBA, float AMIPPIDFMHK)
		{
			List<Vector3> list = new List();
			Vector3 zero = Vector3.zero;
			return list.ToArray();
		}

		// Token: 0x060033EE RID: 13294 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033EE")]
		[Address(RVA = "0xDE2630", Offset = "0xDE1A30", VA = "0x10DE2630")]
		public Transform AFDIDDCDILI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x0012C3AC File Offset: 0x0012A5AC
		[Token(Token = "0x60033EF")]
		[Address(RVA = "0xDE3BA0", Offset = "0xDE2FA0", VA = "0x10DE3BA0")]
		public void EGPFDNECIJC()
		{
			if (this.hasDetectedHit && this.isInDebugMode)
			{
				Color red = Color.red;
				float deltaTime = Time.deltaTime;
				float z = this.hitPosition.z;
				float z2 = Vector3.up.z;
				Vector3 vector;
				float z3 = vector.z;
				Vector3 vector2;
				vector2.x = z3;
				vector2.z = z2;
				float z4 = this.hitPosition.z;
				Vector3 vector3;
				float z5 = vector3.z;
				float z6 = Vector3.up.z;
				Vector3 vector4;
				float z7 = vector4.z;
				Vector3 vector5;
				vector5.x = z7;
				vector5.z = z6;
				Vector3 vector6;
				float z8 = vector6.z;
				Color green = Color.green;
				float deltaTime2 = Time.deltaTime;
				green.r = this;
				green.b = z8;
				green.b = z5;
				float z9 = this.hitPosition.z;
				float z10 = Vector3.right.z;
				Vector3 vector7;
				float z11 = vector7.z;
				Vector3 vector8;
				vector8.x = z11;
				vector8.z = z10;
				float z12 = this.hitPosition.z;
				Vector3 vector9;
				float z13 = vector9.z;
				float z14 = Vector3.right.z;
				Vector3 vector10;
				float z15 = vector10.z;
				Vector3 vector11;
				vector11.x = z15;
				vector11.z = z14;
				Vector3 vector12;
				float z16 = vector12.z;
				Color green2 = Color.green;
				float deltaTime3 = Time.deltaTime;
				green2.r = this;
				green2.b = z16;
				green2.b = z13;
				float z17 = this.hitPosition.z;
				float z18 = Vector3.forward.z;
				Vector3 vector13;
				float z19 = vector13.z;
				Vector3 vector14;
				vector14.x = z19;
				vector14.z = z18;
				Vector3 vector15;
				float z20 = vector15.z;
				float z21 = this.hitPosition.z;
				float z22 = Vector3.forward.z;
				Vector3 vector16;
				float z23 = vector16.z;
				Vector3 vector17;
				vector17.x = z23;
				vector17.z = z22;
				Vector3 vector18;
				float z24 = vector18.z;
				Color green3 = Color.green;
				float deltaTime4 = Time.deltaTime;
				green3.r = this;
				green3.b = z24;
				green3.b = z20;
			}
		}

		// Token: 0x060033F0 RID: 13296 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033F0")]
		[Address(RVA = "0xDE27E0", Offset = "0xDE1BE0", VA = "0x10DE27E0")]
		public Vector3 AHNADBJHNHK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033F1 RID: 13297 RVA: 0x0012C5C0 File Offset: 0x0012A7C0
		[Token(Token = "0x60033F1")]
		[Address(RVA = "0x1F1EE0", Offset = "0x1F12E0", VA = "0x101F1EE0")]
		public bool MGCCKMKCLGE()
		{
			return this.hasDetectedHit;
		}

		// Token: 0x060033F2 RID: 13298 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033F2")]
		[Address(RVA = "0xDE2610", Offset = "0xDE1A10", VA = "0x10DE2610")]
		public Vector3 BLJGBJOCKMC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033F3 RID: 13299 RVA: 0x0012C5D4 File Offset: 0x0012A7D4
		[Token(Token = "0x60033F3")]
		[Address(RVA = "0xDE5970", Offset = "0xDE4D70", VA = "0x10DE5970")]
		public void IIAPPMKCHLA(Vector3 JNELLLELAJP)
		{
			Transform transform = this.tr;
			bool flag;
			if (!flag)
			{
				Transform transform2 = this.tr;
				Vector3 vector;
				float z = vector.z;
				this.origin.z = z;
			}
		}

		// Token: 0x060033F4 RID: 13300 RVA: 0x0012C610 File Offset: 0x0012A810
		[Token(Token = "0x60033F4")]
		[Address(RVA = "0xDE28E0", Offset = "0xDE1CE0", VA = "0x10DE28E0")]
		private void CDDHEGDOENH(Vector3 JNELLLELAJP, Vector3 COFBNPOMNCF)
		{
			float num = this.castLength;
			IntPtr intPtr = (IntPtr)0;
			Vector3 vector;
			vector.x = (float)intPtr;
			vector.z = (float)intPtr;
			bool flag;
			this.hasDetectedHit = flag;
			if (flag)
			{
				this.hitPosition.z = flag;
				List<Collider> list = this.hitColliders;
				this.hitNormal.z = flag;
				List<Transform> list2 = this.hitTransforms;
			}
		}

		// Token: 0x060033F5 RID: 13301 RVA: 0x0012C678 File Offset: 0x0012A878
		[Token(Token = "0x60033F5")]
		[Address(RVA = "0xDE6BD0", Offset = "0xDE5FD0", VA = "0x10DE6BD0")]
		public void MGCKHBLHGBI(Vector3 JNELLLELAJP)
		{
			Transform transform = this.tr;
			bool flag;
			if (!flag)
			{
				Transform transform2 = this.tr;
				Vector3 vector;
				float z = vector.z;
				this.origin.z = z;
			}
		}

		// Token: 0x060033F6 RID: 13302 RVA: 0x0012C6B4 File Offset: 0x0012A8B4
		[Token(Token = "0x60033F6")]
		[Address(RVA = "0xDE5A10", Offset = "0xDE4E10", VA = "0x10DE5A10")]
		public void IMGNPFNIODK()
		{
			bool flag = this.offsetArrayRows;
			float num = this.sphereCastRadius;
			Vector3[] array;
			this.raycastArrayStartPositions = array;
		}

		// Token: 0x060033F7 RID: 13303 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033F7")]
		[Address(RVA = "0x8E96D0", Offset = "0x8E8AD0", VA = "0x108E96D0")]
		public float GAOCCELBBLJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033F8 RID: 13304 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033F8")]
		[Address(RVA = "0x8E96D0", Offset = "0x8E8AD0", VA = "0x108E96D0")]
		public float AMMENEDLMGF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033F9 RID: 13305 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033F9")]
		[Address(RVA = "0xDE7190", Offset = "0xDE6590", VA = "0x10DE7190")]
		private void MKLDCLBNCEE(Vector3 JNELLLELAJP, Vector3 COFBNPOMNCF)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033FA RID: 13306 RVA: 0x0012C6D8 File Offset: 0x0012A8D8
		[Token(Token = "0x60033FA")]
		[Address(RVA = "0xDE55E0", Offset = "0xDE49E0", VA = "0x10DE55E0")]
		public void HOAIMONLIDD(Sensor.LKCMEFLCBAD COFBNPOMNCF)
		{
			Transform transform = this.tr;
			bool flag;
			if (!flag)
			{
				this.castDirection = COFBNPOMNCF;
			}
		}

		// Token: 0x060033FB RID: 13307 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033FB")]
		[Address(RVA = "0xDE2610", Offset = "0xDE1A10", VA = "0x10DE2610")]
		public Vector3 NDKNMOJENFK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033FC RID: 13308 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60033FC")]
		[Address(RVA = "0xDE2610", Offset = "0xDE1A10", VA = "0x10DE2610")]
		public Vector3 KOPPNOIOMFF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060033FD RID: 13309 RVA: 0x0012C6F8 File Offset: 0x0012A8F8
		[Token(Token = "0x60033FD")]
		[Address(RVA = "0xDE2840", Offset = "0xDE1C40", VA = "0x10DE2840")]
		public void BHIBJOJFKIN(Vector3 JNELLLELAJP)
		{
			Transform transform = this.tr;
			bool flag;
			if (!flag)
			{
				Transform transform2 = this.tr;
				Vector3 vector;
				float z = vector.z;
				this.origin.z = z;
			}
		}

		// Token: 0x060033FE RID: 13310 RVA: 0x0012C734 File Offset: 0x0012A934
		[Token(Token = "0x60033FE")]
		[Address(RVA = "0xDE4330", Offset = "0xDE3730", VA = "0x10DE4330")]
		public void FLPLKKNJBIF()
		{
			if (this.hasDetectedHit && this.isInDebugMode)
			{
				Color red = Color.red;
				float deltaTime = Time.deltaTime;
				float z = this.hitPosition.z;
				float z2 = Vector3.up.z;
				Vector3 vector;
				float z3 = vector.z;
				Vector3 vector2;
				vector2.x = z3;
				vector2.z = z2;
				float z4 = this.hitPosition.z;
				Vector3 vector3;
				float z5 = vector3.z;
				float z6 = Vector3.up.z;
				Vector3 vector4;
				float z7 = vector4.z;
				Vector3 vector5;
				vector5.x = z7;
				vector5.z = z6;
				Vector3 vector6;
				float z8 = vector6.z;
				Color green = Color.green;
				float deltaTime2 = Time.deltaTime;
				green.r = this;
				green.b = z8;
				green.b = z5;
				float z9 = this.hitPosition.z;
				float z10 = Vector3.right.z;
				Vector3 vector7;
				float z11 = vector7.z;
				Vector3 vector8;
				vector8.x = z11;
				vector8.z = z10;
				float z12 = this.hitPosition.z;
				Vector3 vector9;
				float z13 = vector9.z;
				float z14 = Vector3.right.z;
				Vector3 vector10;
				float z15 = vector10.z;
				Vector3 vector11;
				vector11.x = z15;
				vector11.z = z14;
				Vector3 vector12;
				float z16 = vector12.z;
				Color green2 = Color.green;
				float deltaTime3 = Time.deltaTime;
				green2.r = this;
				green2.b = z16;
				green2.b = z13;
				float z17 = this.hitPosition.z;
				float z18 = Vector3.forward.z;
				Vector3 vector13;
				float z19 = vector13.z;
				Vector3 vector14;
				vector14.x = z19;
				vector14.z = z18;
				Vector3 vector15;
				float z20 = vector15.z;
				float z21 = this.hitPosition.z;
				float z22 = Vector3.forward.z;
				Vector3 vector16;
				float z23 = vector16.z;
				Vector3 vector17;
				vector17.x = z23;
				vector17.z = z22;
				Vector3 vector18;
				float z24 = vector18.z;
				Color green3 = Color.green;
				float deltaTime4 = Time.deltaTime;
				green3.r = this;
				green3.b = z24;
				green3.b = z20;
			}
		}

		// Token: 0x060033FF RID: 13311 RVA: 0x0012C948 File Offset: 0x0012AB48
		[Token(Token = "0x60033FF")]
		[Address(RVA = "0xDE8790", Offset = "0xDE7B90", VA = "0x10DE8790")]
		public static Vector3[] OLHCPHMFEJC(int PCNLNKLNFNH, int KDMICODALLG, bool ILLKCDFCJBA, float AMIPPIDFMHK)
		{
			List<Vector3> list = new List();
			Vector3 zero = Vector3.zero;
			if (PCNLNKLNFNH > 1)
			{
				int num = 0;
				num++;
			}
			return list.ToArray();
		}

		// Token: 0x06003400 RID: 13312 RVA: 0x0012C97C File Offset: 0x0012AB7C
		[Token(Token = "0x6003400")]
		[Address(RVA = "0xDE8600", Offset = "0xDE7A00", VA = "0x10DE8600")]
		private Vector3 OKIAECIHMBC()
		{
			ushort id = MessagePacking.GetId();
			float z = Vector3.one.z;
			throw new NullReferenceException();
		}

		// Token: 0x06003401 RID: 13313 RVA: 0x0012C9A0 File Offset: 0x0012ABA0
		[Token(Token = "0x6003401")]
		[Address(RVA = "0x1F1EE0", Offset = "0x1F12E0", VA = "0x101F1EE0")]
		public bool JNAHKGDIAOH()
		{
			return this.hasDetectedHit;
		}

		// Token: 0x06003402 RID: 13314 RVA: 0x0012C9B4 File Offset: 0x0012ABB4
		[Token(Token = "0x6003402")]
		[Address(RVA = "0xDE5E60", Offset = "0xDE5260", VA = "0x10DE5E60")]
		private void JFGPFDHKLOH()
		{
			this.hasDetectedHit = true;
			float z = Vector3.zero.z;
			this.hitPosition.z = z;
			Vector3 vector;
			float z2 = vector.z;
			Vector3 vector2;
			float z3 = vector2.z;
			this.hitNormal.z = z3;
			List<Collider> list = this.hitColliders;
			this.hitDistance = 852f;
			list.Clear();
			this.hitTransforms.Clear();
		}

		// Token: 0x06003403 RID: 13315 RVA: 0x0012CA28 File Offset: 0x0012AC28
		[Token(Token = "0x6003403")]
		[Address(RVA = "0xDE8590", Offset = "0xDE7990", VA = "0x10DE8590")]
		public void OIPACNGHMCP(Sensor.LKCMEFLCBAD COFBNPOMNCF)
		{
			Transform transform = this.tr;
			bool flag;
			if (!flag)
			{
				this.castDirection = COFBNPOMNCF;
			}
		}

		// Token: 0x04000886 RID: 2182
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000886")]
		public float castLength = 1f;

		// Token: 0x04000887 RID: 2183
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000887")]
		public float sphereCastRadius = 0.2f;

		// Token: 0x04000888 RID: 2184
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000888")]
		private Vector3 origin;

		// Token: 0x04000889 RID: 2185
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000889")]
		private Sensor.LKCMEFLCBAD castDirection;

		// Token: 0x0400088A RID: 2186
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400088A")]
		private bool hasDetectedHit;

		// Token: 0x0400088B RID: 2187
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400088B")]
		private Vector3 hitPosition;

		// Token: 0x0400088C RID: 2188
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400088C")]
		private Vector3 hitNormal;

		// Token: 0x0400088D RID: 2189
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400088D")]
		private float hitDistance;

		// Token: 0x0400088E RID: 2190
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400088E")]
		private List<Collider> hitColliders;

		// Token: 0x0400088F RID: 2191
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400088F")]
		private List<Transform> hitTransforms;

		// Token: 0x04000890 RID: 2192
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000890")]
		private Vector3 backupNormal;

		// Token: 0x04000891 RID: 2193
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000891")]
		private Transform tr;

		// Token: 0x04000892 RID: 2194
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000892")]
		private Collider col;

		// Token: 0x04000893 RID: 2195
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000893")]
		public Sensor.MPNHLJMANLG castType;

		// Token: 0x04000894 RID: 2196
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000894")]
		public LayerMask layermask;

		// Token: 0x04000895 RID: 2197
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000895")]
		private int ignoreRaycastLayer;

		// Token: 0x04000896 RID: 2198
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000896")]
		public bool calculateRealSurfaceNormal;

		// Token: 0x04000897 RID: 2199
		[FieldOffset(Offset = "0x69")]
		[Token(Token = "0x4000897")]
		public bool calculateRealDistance;

		// Token: 0x04000898 RID: 2200
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000898")]
		public int arrayRayCount;

		// Token: 0x04000899 RID: 2201
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000899")]
		public int ArrayRows;

		// Token: 0x0400089A RID: 2202
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x400089A")]
		public bool offsetArrayRows;

		// Token: 0x0400089B RID: 2203
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x400089B")]
		private Vector3[] raycastArrayStartPositions;

		// Token: 0x0400089C RID: 2204
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x400089C")]
		private Collider[] ignoreList;

		// Token: 0x0400089D RID: 2205
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x400089D")]
		private int[] ignoreListLayers;

		// Token: 0x0400089E RID: 2206
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x400089E")]
		public bool isInDebugMode;

		// Token: 0x0400089F RID: 2207
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x400089F")]
		private List<Vector3> arrayNormals;

		// Token: 0x040008A0 RID: 2208
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x40008A0")]
		private List<Vector3> arrayPoints;

		// Token: 0x0200012A RID: 298
		[Token(Token = "0x200012A")]
		public enum LKCMEFLCBAD
		{
			// Token: 0x040008A2 RID: 2210
			[Token(Token = "0x40008A2")]
			Forward,
			// Token: 0x040008A3 RID: 2211
			[Token(Token = "0x40008A3")]
			Right,
			// Token: 0x040008A4 RID: 2212
			[Token(Token = "0x40008A4")]
			Up,
			// Token: 0x040008A5 RID: 2213
			[Token(Token = "0x40008A5")]
			Backward,
			// Token: 0x040008A6 RID: 2214
			[Token(Token = "0x40008A6")]
			Left,
			// Token: 0x040008A7 RID: 2215
			[Token(Token = "0x40008A7")]
			Down
		}

		// Token: 0x0200012B RID: 299
		[Token(Token = "0x200012B")]
		[SerializeField]
		public enum MPNHLJMANLG
		{
			// Token: 0x040008A9 RID: 2217
			[Token(Token = "0x40008A9")]
			Raycast,
			// Token: 0x040008AA RID: 2218
			[Token(Token = "0x40008AA")]
			RaycastArray,
			// Token: 0x040008AB RID: 2219
			[Token(Token = "0x40008AB")]
			Spherecast
		}
	}
}
