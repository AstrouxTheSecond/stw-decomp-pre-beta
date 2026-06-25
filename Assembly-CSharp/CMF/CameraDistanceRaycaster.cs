using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CMF
{
	// Token: 0x0200011F RID: 287
	[Token(Token = "0x200011F")]
	public class CameraDistanceRaycaster : MonoBehaviour
	{
		// Token: 0x06003282 RID: 12930 RVA: 0x001220B8 File Offset: 0x001202B8
		[Token(Token = "0x6003282")]
		[Address(RVA = "0xCFCCB0", Offset = "0xCFC0B0", VA = "0x10CFCCB0")]
		private float DILKEPEKNHM()
		{
			Vector3 position = this.cameraTargetTransform.position;
			Vector3 position2 = this.MELMJJADPFG.position;
			Vector3 vector;
			float z = vector.z;
			Transform melmjjadpfg = this.MELMJJADPFG;
			float result;
			if (this.castType != CameraDistanceRaycaster.AAINBEMOLBA.Raycast)
			{
				Vector3 position3 = melmjjadpfg.position;
				int num = 0;
				float z2 = position3.z;
				IntPtr intPtr = (IntPtr)0;
				int value = num;
				intPtr.m_value = value;
				bool flag;
				if (!flag)
				{
					return result;
				}
			}
			Vector3 position4 = melmjjadpfg.position;
			int num2 = 0;
			float z3 = position4.z;
			float num3 = this.minimumDistanceFromObstacles;
			IntPtr intPtr2 = (IntPtr)0;
			int value2 = num2;
			intPtr2.m_value = value2;
			bool flag2;
			if (flag2)
			{
				throw new NullReferenceException();
			}
			return result;
		}

		// Token: 0x06003283 RID: 12931 RVA: 0x0012216C File Offset: 0x0012036C
		[Token(Token = "0x6003283")]
		[Address(RVA = "0xCFDE10", Offset = "0xCFD210", VA = "0x10CFDE10")]
		private void IIPBFABCJLJ()
		{
			Transform transform = base.transform;
			this.MELMJJADPFG = transform;
			Collider[] array = this.ignoreList;
			int[] pfneddnllfo = new int[0];
			this.PFNEDDNLLFO = pfneddnllfo;
			int holapnafink = LayerMask.NameToLayer("_Wavetint");
			this.HOLAPNAFINK = holapnafink;
			IntPtr intPtr = (IntPtr)((int)((IntPtr)0));
			Transform transform2 = this.cameraTransform;
			this.layerMask = intPtr;
			bool flag;
			if (flag)
			{
				Debug.LogWarning("TOP HAT", this);
			}
			Transform transform3 = this.cameraTargetTransform;
			bool flag2;
			if (flag2)
			{
				Debug.LogWarning("_AO_Target_TexelSize", this);
			}
			Transform transform4 = this.cameraTransform;
			bool flag3;
			if (!flag3)
			{
				Transform transform5 = this.cameraTargetTransform;
				bool flag4;
				if (!flag4)
				{
					Vector3 position = this.cameraTargetTransform.position;
					Vector3 position2 = this.MELMJJADPFG.position;
					Vector3 vector;
					float z = vector.z;
					return;
				}
			}
			base.enabled = true;
		}

		// Token: 0x06003284 RID: 12932 RVA: 0x00122240 File Offset: 0x00120440
		[Token(Token = "0x6003284")]
		[Address(RVA = "0xCFE090", Offset = "0xCFD490", VA = "0x10CFE090")]
		private void IMAKKFPCJGP()
		{
			do
			{
				int[] pfneddnllfo = this.PFNEDDNLLFO;
				Collider[] array = this.ignoreList;
				int length = array.Length;
				if (pfneddnllfo.Length != length)
				{
					int[] pfneddnllfo2 = new int[length];
					this.PFNEDDNLLFO = pfneddnllfo2;
				}
				int num = 0;
				int num2 = 0;
				if (num2 < array.Length)
				{
					int[] pfneddnllfo3 = this.PFNEDDNLLFO;
					if (num >= array.Length)
					{
						goto IL_1D0;
					}
					Collider collider;
					int layer = collider.gameObject.layer;
					int[] array2;
					if (num >= array2.Length)
					{
						goto IL_1D0;
					}
					Collider[] array3 = this.ignoreList;
					if (num >= array3.Length)
					{
						goto IL_1D0;
					}
					Collider collider2;
					collider2.gameObject.layer = 0;
					Collider[] array4 = this.ignoreList;
					num++;
				}
				float num3 = this.LFBNCBOFKPJ();
				Collider[] array5 = this.ignoreList;
				if (array5.Length <= 1)
				{
					break;
				}
				if (array5.Length <= 1)
				{
					goto IL_1D0;
				}
				GameObject gameObject = array5[1].gameObject;
				if (this.PFNEDDNLLFO.Length <= 1)
				{
					goto IL_1D0;
				}
				gameObject.layer = 0;
			}
			while (this.ignoreList != 0);
			float fjoenenppol = this.FJOENENPPOL;
			float deltaTime = Time.deltaTime;
			float num4 = this.smoothingFactor;
			float num5 = Mathf.Lerp(0f, 0f, 0f);
			Transform melmjjadpfg = this.MELMJJADPFG;
			Transform transform = this.cameraTransform;
			float z = melmjjadpfg.position.z;
			float z2 = this.cameraTargetTransform.position.z;
			Vector3 position = this.MELMJJADPFG.position;
			Vector3 vector;
			float z3 = vector.z;
			float fjoenenppol2 = this.FJOENENPPOL;
			Vector3 vector2;
			float z4 = vector2.z;
			Vector3 vector3;
			vector3.x = z4;
			vector3.z = z3;
			float z5 = (vector3 * 0f).z;
			Vector3 vector4;
			float z6 = vector4.z;
			Vector3 vector5;
			vector5.y = z5;
			transform.position = vector5;
			return;
			IL_1D0:
			throw new IndexOutOfRangeException();
		}

		// Token: 0x06003285 RID: 12933 RVA: 0x00122424 File Offset: 0x00120624
		[Token(Token = "0x6003285")]
		[Address(RVA = "0xD00F70", Offset = "0xD00370", VA = "0x10D00F70")]
		public CameraDistanceRaycaster()
		{
			IntPtr intPtr = (IntPtr)(-1);
			this.layerMask = intPtr;
			this.minimumDistanceFromObstacles = 0.1f;
			this.smoothingFactor = 25f;
			this.spherecastRadius = 0.2f;
		}

		// Token: 0x06003286 RID: 12934 RVA: 0x00122460 File Offset: 0x00120660
		[Token(Token = "0x6003286")]
		[Address(RVA = "0xCFD340", Offset = "0xCFC740", VA = "0x10CFD340")]
		private float GLBDNIALIEM()
		{
			Vector3 position = this.cameraTargetTransform.position;
			Vector3 position2 = this.MELMJJADPFG.position;
			Vector3 vector;
			float z = vector.z;
			Transform melmjjadpfg = this.MELMJJADPFG;
			float result;
			if (this.castType != CameraDistanceRaycaster.AAINBEMOLBA.Raycast)
			{
				Vector3 position3 = melmjjadpfg.position;
				int num = 0;
				float z2 = position3.z;
				IntPtr intPtr = (IntPtr)0;
				int value = num;
				intPtr.m_value = value;
				bool flag;
				if (!flag)
				{
					return result;
				}
			}
			Vector3 position4 = melmjjadpfg.position;
			int num2 = 0;
			float z3 = position4.z;
			float num3 = this.minimumDistanceFromObstacles;
			IntPtr intPtr2 = (IntPtr)0;
			int value2 = num2;
			intPtr2.m_value = value2;
			bool flag2;
			if (flag2)
			{
				throw new NullReferenceException();
			}
			return result;
		}

		// Token: 0x06003287 RID: 12935 RVA: 0x00122514 File Offset: 0x00120714
		[Token(Token = "0x6003287")]
		[Address(RVA = "0xCFF200", Offset = "0xCFE600", VA = "0x10CFF200")]
		private void LateUpdate()
		{
			int[] pfneddnllfo = this.PFNEDDNLLFO;
			Collider[] array = this.ignoreList;
			int length = array.Length;
			if (pfneddnllfo.Length != length)
			{
				int[] pfneddnllfo2 = new int[length];
				this.PFNEDDNLLFO = pfneddnllfo2;
			}
			int num = 0;
			int num2 = 0;
			if (num2 < array.Length)
			{
				int[] pfneddnllfo3 = this.PFNEDDNLLFO;
				if (num >= array.Length)
				{
					goto IL_1E2;
				}
				Collider collider;
				int layer = collider.gameObject.layer;
				int[] array2;
				if (num >= array2.Length)
				{
					goto IL_1E2;
				}
				Collider[] array3 = this.ignoreList;
				if (num >= array3.Length)
				{
					goto IL_1E2;
				}
				Collider collider2;
				collider2.gameObject.layer = 0;
				Collider[] array4 = this.ignoreList;
				num++;
			}
			float num3 = this.HKGJICHPOGP();
			Collider[] array5 = this.ignoreList;
			int num4 = 0;
			int num5 = 0;
			if (num5 < array5.Length)
			{
				if (num4 >= array5.Length)
				{
					goto IL_1E2;
				}
				Collider collider3;
				GameObject gameObject = collider3.gameObject;
				int[] pfneddnllfo4 = this.PFNEDDNLLFO;
				if (num4 >= pfneddnllfo4.Length)
				{
					goto IL_1E2;
				}
				gameObject.layer = 0;
				Collider[] array6 = this.ignoreList;
				num4++;
				while (array6 != 0)
				{
				}
			}
			float fjoenenppol = this.FJOENENPPOL;
			float deltaTime = Time.deltaTime;
			float num6 = this.smoothingFactor;
			float num7 = Mathf.Lerp(0f, 0f, 0f);
			Transform melmjjadpfg = this.MELMJJADPFG;
			Transform transform = this.cameraTransform;
			float z = melmjjadpfg.position.z;
			float z2 = this.cameraTargetTransform.position.z;
			Vector3 position = this.MELMJJADPFG.position;
			Vector3 vector;
			float z3 = vector.z;
			float fjoenenppol2 = this.FJOENENPPOL;
			Vector3 vector2;
			float z4 = vector2.z;
			Vector3 vector3;
			vector3.x = z4;
			vector3.z = z3;
			float z5 = (vector3 * 0f).z;
			Vector3 vector4;
			float z6 = vector4.z;
			Vector3 vector5;
			vector5.y = z5;
			transform.position = vector5;
			return;
			IL_1E2:
			throw new IndexOutOfRangeException();
		}

		// Token: 0x06003288 RID: 12936 RVA: 0x00122708 File Offset: 0x00120908
		[Token(Token = "0x6003288")]
		[Address(RVA = "0xCFF8B0", Offset = "0xCFECB0", VA = "0x10CFF8B0")]
		private float NMKMDFNKFBL()
		{
			Vector3 position = this.cameraTargetTransform.position;
			Vector3 position2 = this.MELMJJADPFG.position;
			Vector3 vector;
			float z = vector.z;
			Transform melmjjadpfg = this.MELMJJADPFG;
			float result;
			if (this.castType != CameraDistanceRaycaster.AAINBEMOLBA.Raycast)
			{
				Vector3 position3 = melmjjadpfg.position;
				int num = 0;
				float z2 = position3.z;
				IntPtr intPtr = (IntPtr)0;
				int value = num;
				intPtr.m_value = value;
				bool flag;
				if (!flag)
				{
					return result;
				}
			}
			Vector3 position4 = melmjjadpfg.position;
			int num2 = 0;
			float z3 = position4.z;
			float num3 = this.minimumDistanceFromObstacles;
			IntPtr intPtr2 = (IntPtr)0;
			int value2 = num2;
			intPtr2.m_value = value2;
			bool flag2;
			if (flag2)
			{
				throw new NullReferenceException();
			}
			return result;
		}

		// Token: 0x06003289 RID: 12937 RVA: 0x001227BC File Offset: 0x001209BC
		[Token(Token = "0x6003289")]
		[Address(RVA = "0xCFE730", Offset = "0xCFDB30", VA = "0x10CFE730")]
		private void JDHABJCLJNB()
		{
			Transform transform = base.transform;
			this.MELMJJADPFG = transform;
			Collider[] array = this.ignoreList;
			int[] pfneddnllfo = new int[0];
			this.PFNEDDNLLFO = pfneddnllfo;
			int holapnafink = LayerMask.NameToLayer("System.Void SceneMechanics::ToggleSandboxAccessForOthers(System.Boolean)");
			this.HOLAPNAFINK = holapnafink;
			IntPtr intPtr = (IntPtr)((int)((IntPtr)0));
			Transform transform2 = this.cameraTransform;
			this.layerMask = intPtr;
			bool flag;
			if (flag)
			{
				Debug.LogWarning("System.Void Actor::SyncScream()", this);
			}
			Transform transform3 = this.cameraTargetTransform;
			bool flag2;
			if (flag2)
			{
				Debug.LogWarning("_Fresnelexponent", this);
			}
			Transform transform4 = this.cameraTransform;
			bool flag3;
			if (!flag3)
			{
				Transform transform5 = this.cameraTargetTransform;
				bool flag4;
				if (!flag4)
				{
					Vector3 position = this.cameraTargetTransform.position;
					Vector3 position2 = this.MELMJJADPFG.position;
					Vector3 vector;
					float z = vector.z;
					return;
				}
			}
			base.enabled = false;
		}

		// Token: 0x0600328A RID: 12938 RVA: 0x00122890 File Offset: 0x00120A90
		[Token(Token = "0x600328A")]
		[Address(RVA = "0xCFEC90", Offset = "0xCFE090", VA = "0x10CFEC90")]
		private void LJAHGDHCIIC()
		{
			Transform transform = base.transform;
			this.MELMJJADPFG = transform;
			Collider[] array = this.ignoreList;
			int[] pfneddnllfo = new int[0];
			this.PFNEDDNLLFO = pfneddnllfo;
			int holapnafink = LayerMask.NameToLayer("_FoamOpacity");
			this.HOLAPNAFINK = holapnafink;
			IntPtr intPtr = (IntPtr)((int)((IntPtr)0));
			Transform transform2 = this.cameraTransform;
			this.layerMask = intPtr;
			bool flag;
			if (flag)
			{
				Debug.LogWarning("[0-9]", this);
			}
			Transform transform3 = this.cameraTargetTransform;
			bool flag2;
			if (flag2)
			{
				Debug.LogWarning("Player", this);
			}
			Transform transform4 = this.cameraTransform;
			bool flag3;
			if (!flag3)
			{
				Transform transform5 = this.cameraTargetTransform;
				bool flag4;
				if (!flag4)
				{
					Vector3 position = this.cameraTargetTransform.position;
					Vector3 position2 = this.MELMJJADPFG.position;
					Vector3 vector;
					float z = vector.z;
					return;
				}
			}
			base.enabled = true;
		}

		// Token: 0x0600328B RID: 12939 RVA: 0x00122964 File Offset: 0x00120B64
		[Token(Token = "0x600328B")]
		[Address(RVA = "0xCFBAD0", Offset = "0xCFAED0", VA = "0x10CFBAD0")]
		private void AIIFJNDNFKP()
		{
			int[] pfneddnllfo = this.PFNEDDNLLFO;
			Collider[] array = this.ignoreList;
			int length = array.Length;
			if (pfneddnllfo.Length != length)
			{
				int[] pfneddnllfo2 = new int[length];
				this.PFNEDDNLLFO = pfneddnllfo2;
			}
			if (array.Length > 0)
			{
				int[] pfneddnllfo3 = this.PFNEDDNLLFO;
				if (array.Length <= 0)
				{
					goto IL_1E3;
				}
				int layer = array[0].gameObject.layer;
				if (pfneddnllfo3.Length <= 0)
				{
					goto IL_1E3;
				}
				pfneddnllfo3[0] = layer;
				Collider[] array2 = this.ignoreList;
				if (array2.Length <= 0)
				{
					goto IL_1E3;
				}
				array2[0].gameObject.layer = 0;
				Collider[] array3 = this.ignoreList;
			}
			float num = this.CJFPJNBKICP();
			Collider[] array4 = this.ignoreList;
			int num2 = 0;
			int num3 = 0;
			if (num3 < array4.Length)
			{
				if (num2 >= array4.Length)
				{
					goto IL_1E3;
				}
				Collider collider;
				GameObject gameObject = collider.gameObject;
				int[] pfneddnllfo4 = this.PFNEDDNLLFO;
				if (num2 >= pfneddnllfo4.Length)
				{
					goto IL_1E3;
				}
				gameObject.layer = 0;
				Collider[] array5 = this.ignoreList;
				num2++;
				while (array5 != 0)
				{
				}
			}
			float fjoenenppol = this.FJOENENPPOL;
			float deltaTime = Time.deltaTime;
			float num4 = this.smoothingFactor;
			float num5 = Mathf.Lerp(0f, 0f, 0f);
			Transform melmjjadpfg = this.MELMJJADPFG;
			Transform transform = this.cameraTransform;
			float z = melmjjadpfg.position.z;
			float z2 = this.cameraTargetTransform.position.z;
			Vector3 position = this.MELMJJADPFG.position;
			Vector3 vector;
			float z3 = vector.z;
			float fjoenenppol2 = this.FJOENENPPOL;
			Vector3 vector2;
			float z4 = vector2.z;
			Vector3 vector3;
			vector3.x = z4;
			vector3.z = z3;
			float z5 = (vector3 * 0f).z;
			Vector3 vector4;
			float z6 = vector4.z;
			Vector3 vector5;
			vector5.y = z5;
			transform.position = vector5;
			return;
			IL_1E3:
			throw new IndexOutOfRangeException();
		}

		// Token: 0x0600328C RID: 12940 RVA: 0x00122B5C File Offset: 0x00120D5C
		[Token(Token = "0x600328C")]
		[Address(RVA = "0xCFD620", Offset = "0xCFCA20", VA = "0x10CFD620")]
		private void GMACNHKKAIN()
		{
			Transform transform = base.transform;
			this.MELMJJADPFG = transform;
			Collider[] array = this.ignoreList;
			int[] pfneddnllfo = new int[0];
			this.PFNEDDNLLFO = pfneddnllfo;
			int holapnafink = LayerMask.NameToLayer("_DepthTexture");
			this.HOLAPNAFINK = holapnafink;
			IntPtr intPtr = (IntPtr)((int)((IntPtr)0));
			Transform transform2 = this.cameraTransform;
			this.layerMask = intPtr;
			bool flag;
			if (flag)
			{
				Debug.LogWarning("_ScreenResolution", this);
			}
			Transform transform3 = this.cameraTargetTransform;
			bool flag2;
			if (flag2)
			{
				Debug.LogWarning("Action", this);
			}
			Transform transform4 = this.cameraTransform;
			bool flag3;
			if (!flag3)
			{
				Transform transform5 = this.cameraTargetTransform;
				bool flag4;
				if (!flag4)
				{
					Vector3 position = this.cameraTargetTransform.position;
					Vector3 position2 = this.MELMJJADPFG.position;
					Vector3 vector;
					float z = vector.z;
					return;
				}
			}
			base.enabled = true;
		}

		// Token: 0x0600328D RID: 12941 RVA: 0x00122C30 File Offset: 0x00120E30
		[Token(Token = "0x600328D")]
		[Address(RVA = "0xCFDB30", Offset = "0xCFCF30", VA = "0x10CFDB30")]
		private float HKGJICHPOGP()
		{
			for (;;)
			{
				Vector3 position = this.cameraTargetTransform.position;
				Vector3 position2 = this.MELMJJADPFG.position;
				Vector3 vector;
				float z = vector.z;
				Transform melmjjadpfg = this.MELMJJADPFG;
				if (this.castType != CameraDistanceRaycaster.AAINBEMOLBA.Raycast)
				{
					Vector3 position3 = melmjjadpfg.position;
					int num = 0;
					float z2 = position3.z;
					IntPtr intPtr = (IntPtr)0;
					int value = num;
					intPtr.m_value = value;
					bool flag;
					if (!flag)
					{
						break;
					}
				}
				Vector3 position4 = melmjjadpfg.position;
				int num2 = 0;
				float z3 = position4.z;
				float num3 = this.minimumDistanceFromObstacles;
				IntPtr intPtr2 = (IntPtr)0;
				int value2 = num2;
				intPtr2.m_value = value2;
				bool flag2;
				if (!flag2)
				{
					break;
				}
				float num4;
				if (0 <= (int)num4)
				{
					goto Block_1;
				}
			}
			float result;
			return result;
			Block_1:
			throw new NullReferenceException();
		}

		// Token: 0x0600328E RID: 12942 RVA: 0x00122CEC File Offset: 0x00120EEC
		[Token(Token = "0x600328E")]
		[Address(RVA = "0xCFC750", Offset = "0xCFBB50", VA = "0x10CFC750")]
		private float CJFPJNBKICP()
		{
			Vector3 position = this.cameraTargetTransform.position;
			Vector3 position2 = this.MELMJJADPFG.position;
			Vector3 vector;
			float z = vector.z;
			Transform melmjjadpfg = this.MELMJJADPFG;
			float result;
			if (this.castType != CameraDistanceRaycaster.AAINBEMOLBA.Raycast)
			{
				Vector3 position3 = melmjjadpfg.position;
				int num = 0;
				float z2 = position3.z;
				IntPtr intPtr = (IntPtr)0;
				int value = num;
				intPtr.m_value = value;
				bool flag;
				if (!flag)
				{
					return result;
				}
			}
			Vector3 position4 = melmjjadpfg.position;
			int num2 = 0;
			float z3 = position4.z;
			float num3 = this.minimumDistanceFromObstacles;
			IntPtr intPtr2 = (IntPtr)0;
			int value2 = num2;
			intPtr2.m_value = value2;
			bool flag2;
			if (flag2)
			{
				throw new NullReferenceException();
			}
			return result;
		}

		// Token: 0x0600328F RID: 12943 RVA: 0x00122DA0 File Offset: 0x00120FA0
		[Token(Token = "0x600328F")]
		[Address(RVA = "0xCFF5D0", Offset = "0xCFE9D0", VA = "0x10CFF5D0")]
		private float MGMFAEAMEEA()
		{
			Vector3 position = this.cameraTargetTransform.position;
			Vector3 position2 = this.MELMJJADPFG.position;
			Vector3 vector;
			float z = vector.z;
			Transform melmjjadpfg = this.MELMJJADPFG;
			float result;
			if (this.castType != CameraDistanceRaycaster.AAINBEMOLBA.Raycast)
			{
				Vector3 position3 = melmjjadpfg.position;
				int num = 0;
				float z2 = position3.z;
				IntPtr intPtr = (IntPtr)0;
				int value = num;
				intPtr.m_value = value;
				bool flag;
				if (!flag)
				{
					return result;
				}
			}
			Vector3 position4 = melmjjadpfg.position;
			int num2 = 0;
			float z3 = position4.z;
			float num3 = this.minimumDistanceFromObstacles;
			IntPtr intPtr2 = (IntPtr)0;
			int value2 = num2;
			intPtr2.m_value = value2;
			bool flag2;
			if (flag2)
			{
				throw new NullReferenceException();
			}
			return result;
		}

		// Token: 0x06003290 RID: 12944 RVA: 0x00122E54 File Offset: 0x00121054
		[Token(Token = "0x6003290")]
		[Address(RVA = "0xCFFF40", Offset = "0xCFF340", VA = "0x10CFFF40")]
		private void OKKGLKGJBGN()
		{
			int[] pfneddnllfo = this.PFNEDDNLLFO;
			Collider[] array = this.ignoreList;
			int length = array.Length;
			if (pfneddnllfo.Length != length)
			{
				int[] pfneddnllfo2 = new int[length];
				this.PFNEDDNLLFO = pfneddnllfo2;
			}
			if (array.Length > 1)
			{
				int[] pfneddnllfo3 = this.PFNEDDNLLFO;
				if (array.Length <= 1)
				{
					goto IL_1E3;
				}
				int layer = array[1].gameObject.layer;
				if (pfneddnllfo3.Length <= 1)
				{
					goto IL_1E3;
				}
				pfneddnllfo3[1] = layer;
				Collider[] array2 = this.ignoreList;
				if (array2.Length <= 1)
				{
					goto IL_1E3;
				}
				array2[1].gameObject.layer = 0;
				Collider[] array3 = this.ignoreList;
			}
			float num = this.DILKEPEKNHM();
			Collider[] array4 = this.ignoreList;
			int num2 = 0;
			int num3 = 0;
			if (num3 < array4.Length)
			{
				if (num2 >= array4.Length)
				{
					goto IL_1E3;
				}
				Collider collider;
				GameObject gameObject = collider.gameObject;
				int[] pfneddnllfo4 = this.PFNEDDNLLFO;
				if (num2 >= pfneddnllfo4.Length)
				{
					goto IL_1E3;
				}
				gameObject.layer = 0;
				Collider[] array5 = this.ignoreList;
				num2++;
				while (array5 != 0)
				{
				}
			}
			float fjoenenppol = this.FJOENENPPOL;
			float deltaTime = Time.deltaTime;
			float num4 = this.smoothingFactor;
			float num5 = Mathf.Lerp(0f, 0f, 0f);
			Transform melmjjadpfg = this.MELMJJADPFG;
			Transform transform = this.cameraTransform;
			float z = melmjjadpfg.position.z;
			float z2 = this.cameraTargetTransform.position.z;
			Vector3 position = this.MELMJJADPFG.position;
			Vector3 vector;
			float z3 = vector.z;
			float fjoenenppol2 = this.FJOENENPPOL;
			Vector3 vector2;
			float z4 = vector2.z;
			Vector3 vector3;
			vector3.x = z4;
			vector3.z = z3;
			float z5 = (vector3 * 0f).z;
			Vector3 vector4;
			float z6 = vector4.z;
			Vector3 vector5;
			vector5.y = z5;
			transform.position = vector5;
			return;
			IL_1E3:
			throw new IndexOutOfRangeException();
		}

		// Token: 0x06003291 RID: 12945 RVA: 0x0012304C File Offset: 0x0012124C
		[Token(Token = "0x6003291")]
		[Address(RVA = "0xCFEF20", Offset = "0xCFE320", VA = "0x10CFEF20")]
		private float LMCNJNOGADO()
		{
			Vector3 position = this.cameraTargetTransform.position;
			Vector3 position2 = this.MELMJJADPFG.position;
			Vector3 vector;
			float z = vector.z;
			Transform melmjjadpfg = this.MELMJJADPFG;
			float result;
			if (this.castType != CameraDistanceRaycaster.AAINBEMOLBA.Raycast)
			{
				Vector3 position3 = melmjjadpfg.position;
				int num = 0;
				float z2 = position3.z;
				IntPtr intPtr = (IntPtr)0;
				int value = num;
				intPtr.m_value = value;
				bool flag;
				if (!flag)
				{
					return result;
				}
			}
			Vector3 position4 = melmjjadpfg.position;
			int num2 = 0;
			float z3 = position4.z;
			float num3 = this.minimumDistanceFromObstacles;
			IntPtr intPtr2 = (IntPtr)0;
			int value2 = num2;
			intPtr2.m_value = value2;
			bool flag2;
			if (flag2)
			{
				throw new NullReferenceException();
			}
			return result;
		}

		// Token: 0x06003292 RID: 12946 RVA: 0x00123100 File Offset: 0x00121300
		[Token(Token = "0x6003292")]
		[Address(RVA = "0xCFBE80", Offset = "0xCFB280", VA = "0x10CFBE80")]
		private void ALLNCALKCLL()
		{
			Transform transform = base.transform;
			this.MELMJJADPFG = transform;
			Collider[] array = this.ignoreList;
			int[] pfneddnllfo = new int[0];
			this.PFNEDDNLLFO = pfneddnllfo;
			int holapnafink = LayerMask.NameToLayer("[ACTORS]");
			this.HOLAPNAFINK = holapnafink;
			IntPtr intPtr = (IntPtr)((int)((IntPtr)0));
			Transform transform2 = this.cameraTransform;
			this.layerMask = intPtr;
			bool flag;
			if (flag)
			{
				Debug.LogWarning("FastTravel", this);
			}
			Transform transform3 = this.cameraTargetTransform;
			bool flag2;
			if (flag2)
			{
				Debug.LogWarning("_BloomWeights", this);
			}
			Transform transform4 = this.cameraTransform;
			bool flag3;
			if (!flag3)
			{
				Transform transform5 = this.cameraTargetTransform;
				bool flag4;
				if (!flag4)
				{
					Vector3 position = this.cameraTargetTransform.position;
					Vector3 position2 = this.MELMJJADPFG.position;
					Vector3 vector;
					float z = vector.z;
					return;
				}
			}
			base.enabled = true;
		}

		// Token: 0x06003293 RID: 12947 RVA: 0x001231D4 File Offset: 0x001213D4
		[Token(Token = "0x6003293")]
		[Address(RVA = "0xCFE450", Offset = "0xCFD850", VA = "0x10CFE450")]
		private float INLPPMGPDNL()
		{
			Vector3 position = this.cameraTargetTransform.position;
			Vector3 position2 = this.MELMJJADPFG.position;
			Vector3 vector;
			float z = vector.z;
			Transform melmjjadpfg = this.MELMJJADPFG;
			float result;
			if (this.castType != CameraDistanceRaycaster.AAINBEMOLBA.Raycast)
			{
				Vector3 position3 = melmjjadpfg.position;
				int num = 0;
				float z2 = position3.z;
				IntPtr intPtr = (IntPtr)0;
				int value = num;
				intPtr.m_value = value;
				bool flag;
				if (!flag)
				{
					return result;
				}
			}
			Vector3 position4 = melmjjadpfg.position;
			int num2 = 0;
			float z3 = position4.z;
			float num3 = this.minimumDistanceFromObstacles;
			IntPtr intPtr2 = (IntPtr)0;
			int value2 = num2;
			intPtr2.m_value = value2;
			bool flag2;
			if (flag2)
			{
				throw new NullReferenceException();
			}
			return result;
		}

		// Token: 0x06003294 RID: 12948 RVA: 0x00123288 File Offset: 0x00121488
		[Token(Token = "0x6003294")]
		[Address(RVA = "0xD00810", Offset = "0xCFFC10", VA = "0x10D00810")]
		private void PJJBGGOAFLI()
		{
			int[] pfneddnllfo = this.PFNEDDNLLFO;
			Collider[] array = this.ignoreList;
			int length = array.Length;
			if (pfneddnllfo.Length != length)
			{
				int[] pfneddnllfo2 = new int[length];
				this.PFNEDDNLLFO = pfneddnllfo2;
			}
			if (array.Length > 1)
			{
				int[] pfneddnllfo3 = this.PFNEDDNLLFO;
				if (array.Length <= 1)
				{
					goto IL_1E3;
				}
				int layer = array[1].gameObject.layer;
				if (pfneddnllfo3.Length <= 1)
				{
					goto IL_1E3;
				}
				pfneddnllfo3[1] = layer;
				Collider[] array2 = this.ignoreList;
				if (array2.Length <= 1)
				{
					goto IL_1E3;
				}
				array2[1].gameObject.layer = 0;
				Collider[] array3 = this.ignoreList;
			}
			float num = this.INLPPMGPDNL();
			Collider[] array4 = this.ignoreList;
			int num2 = 0;
			int num3 = 0;
			if (num3 < array4.Length)
			{
				if (num2 >= array4.Length)
				{
					goto IL_1E3;
				}
				Collider collider;
				GameObject gameObject = collider.gameObject;
				int[] pfneddnllfo4 = this.PFNEDDNLLFO;
				if (num2 >= pfneddnllfo4.Length)
				{
					goto IL_1E3;
				}
				gameObject.layer = 0;
				Collider[] array5 = this.ignoreList;
				num2++;
				while (array5 != 0)
				{
				}
			}
			float fjoenenppol = this.FJOENENPPOL;
			float deltaTime = Time.deltaTime;
			float num4 = this.smoothingFactor;
			float num5 = Mathf.Lerp(0f, 0f, 0f);
			Transform melmjjadpfg = this.MELMJJADPFG;
			Transform transform = this.cameraTransform;
			float z = melmjjadpfg.position.z;
			float z2 = this.cameraTargetTransform.position.z;
			Vector3 position = this.MELMJJADPFG.position;
			Vector3 vector;
			float z3 = vector.z;
			float fjoenenppol2 = this.FJOENENPPOL;
			Vector3 vector2;
			float z4 = vector2.z;
			Vector3 vector3;
			vector3.x = z4;
			vector3.z = z3;
			float z5 = (vector3 * 0f).z;
			Vector3 vector4;
			float z6 = vector4.z;
			Vector3 vector5;
			vector5.y = z5;
			transform.position = vector5;
			return;
			IL_1E3:
			throw new IndexOutOfRangeException();
		}

		// Token: 0x06003295 RID: 12949 RVA: 0x00123480 File Offset: 0x00121680
		[Token(Token = "0x6003295")]
		[Address(RVA = "0xD00BC0", Offset = "0xCFFFC0", VA = "0x10D00BC0")]
		private void PPLLLFDNPEP()
		{
			int[] pfneddnllfo = this.PFNEDDNLLFO;
			Collider[] array = this.ignoreList;
			int length = array.Length;
			if (pfneddnllfo.Length != length)
			{
				int[] pfneddnllfo2 = new int[length];
				this.PFNEDDNLLFO = pfneddnllfo2;
			}
			if (array.Length > 1)
			{
				int[] pfneddnllfo3 = this.PFNEDDNLLFO;
				if (array.Length <= 1)
				{
					goto IL_1E3;
				}
				int layer = array[1].gameObject.layer;
				if (pfneddnllfo3.Length <= 1)
				{
					goto IL_1E3;
				}
				pfneddnllfo3[1] = layer;
				Collider[] array2 = this.ignoreList;
				if (array2.Length <= 1)
				{
					goto IL_1E3;
				}
				array2[1].gameObject.layer = 0;
				Collider[] array3 = this.ignoreList;
			}
			float num = this.CJFPJNBKICP();
			Collider[] array4 = this.ignoreList;
			int num2 = 0;
			int num3 = 0;
			if (num3 < array4.Length)
			{
				if (num2 >= array4.Length)
				{
					goto IL_1E3;
				}
				Collider collider;
				GameObject gameObject = collider.gameObject;
				int[] pfneddnllfo4 = this.PFNEDDNLLFO;
				if (num2 >= pfneddnllfo4.Length)
				{
					goto IL_1E3;
				}
				gameObject.layer = 0;
				Collider[] array5 = this.ignoreList;
				num2++;
				while (array5 != 0)
				{
				}
			}
			float fjoenenppol = this.FJOENENPPOL;
			float deltaTime = Time.deltaTime;
			float num4 = this.smoothingFactor;
			float num5 = Mathf.Lerp(0f, 0f, 0f);
			Transform melmjjadpfg = this.MELMJJADPFG;
			Transform transform = this.cameraTransform;
			float z = melmjjadpfg.position.z;
			float z2 = this.cameraTargetTransform.position.z;
			Vector3 position = this.MELMJJADPFG.position;
			Vector3 vector;
			float z3 = vector.z;
			float fjoenenppol2 = this.FJOENENPPOL;
			Vector3 vector2;
			float z4 = vector2.z;
			Vector3 vector3;
			vector3.x = z4;
			vector3.z = z3;
			float z5 = (vector3 * 0f).z;
			Vector3 vector4;
			float z6 = vector4.z;
			Vector3 vector5;
			vector5.y = z5;
			transform.position = vector5;
			return;
			IL_1E3:
			throw new IndexOutOfRangeException();
		}

		// Token: 0x06003296 RID: 12950 RVA: 0x00123678 File Offset: 0x00121878
		[Token(Token = "0x6003296")]
		[Address(RVA = "0xCFD8B0", Offset = "0xCFCCB0", VA = "0x10CFD8B0")]
		private void GMMHNKIEMDM()
		{
			Transform transform = base.transform;
			this.MELMJJADPFG = transform;
			Collider[] array = this.ignoreList;
			int[] pfneddnllfo = new int[0];
			this.PFNEDDNLLFO = pfneddnllfo;
			int holapnafink = LayerMask.NameToLayer("FurColorB");
			this.HOLAPNAFINK = holapnafink;
			IntPtr intPtr = (IntPtr)((int)((IntPtr)0));
			Transform transform2 = this.cameraTransform;
			this.layerMask = intPtr;
			bool flag;
			if (flag)
			{
				Debug.LogWarning("Canvas/TriggerZoneText", this);
			}
			Transform transform3 = this.cameraTargetTransform;
			bool flag2;
			if (flag2)
			{
				Debug.LogWarning("Collect", this);
			}
			Transform transform4 = this.cameraTransform;
			bool flag3;
			if (!flag3)
			{
				Transform transform5 = this.cameraTargetTransform;
				bool flag4;
				if (!flag4)
				{
					Vector3 position = this.cameraTargetTransform.position;
					Vector3 position2 = this.MELMJJADPFG.position;
					Vector3 vector;
					float z = vector.z;
					return;
				}
			}
			base.enabled = false;
		}

		// Token: 0x06003297 RID: 12951 RVA: 0x0012374C File Offset: 0x0012194C
		[Token(Token = "0x6003297")]
		[Address(RVA = "0xCFCF90", Offset = "0xCFC390", VA = "0x10CFCF90")]
		private void EDFLLHPOBLI()
		{
			do
			{
				int[] pfneddnllfo = this.PFNEDDNLLFO;
				Collider[] array = this.ignoreList;
				int length = array.Length;
				if (pfneddnllfo.Length != length)
				{
					int[] pfneddnllfo2 = new int[length];
					this.PFNEDDNLLFO = pfneddnllfo2;
				}
				if (array.Length > 0)
				{
					int[] pfneddnllfo3 = this.PFNEDDNLLFO;
					if (array.Length <= 0)
					{
						goto IL_1D1;
					}
					int layer = array[0].gameObject.layer;
					if (pfneddnllfo3.Length <= 0)
					{
						goto IL_1D1;
					}
					pfneddnllfo3[0] = layer;
					Collider[] array2 = this.ignoreList;
					if (array2.Length <= 0)
					{
						goto IL_1D1;
					}
					array2[0].gameObject.layer = 0;
					Collider[] array3 = this.ignoreList;
				}
				float num = this.LMCNJNOGADO();
				Collider[] array4 = this.ignoreList;
				if (array4.Length <= 0)
				{
					break;
				}
				if (array4.Length <= 0)
				{
					goto IL_1D1;
				}
				GameObject gameObject = array4[0].gameObject;
				if (this.PFNEDDNLLFO.Length <= 0)
				{
					goto IL_1D1;
				}
				gameObject.layer = 0;
			}
			while (this.ignoreList != 0);
			float fjoenenppol = this.FJOENENPPOL;
			float deltaTime = Time.deltaTime;
			float num2 = this.smoothingFactor;
			float num3 = Mathf.Lerp(0f, 0f, 0f);
			Transform melmjjadpfg = this.MELMJJADPFG;
			Transform transform = this.cameraTransform;
			float z = melmjjadpfg.position.z;
			float z2 = this.cameraTargetTransform.position.z;
			Vector3 position = this.MELMJJADPFG.position;
			Vector3 vector;
			float z3 = vector.z;
			float fjoenenppol2 = this.FJOENENPPOL;
			Vector3 vector2;
			float z4 = vector2.z;
			Vector3 vector3;
			vector3.x = z4;
			vector3.z = z3;
			float z5 = (vector3 * 0f).z;
			Vector3 vector4;
			float z6 = vector4.z;
			Vector3 vector5;
			vector5.y = z5;
			transform.position = vector5;
			return;
			IL_1D1:
			throw new IndexOutOfRangeException();
		}

		// Token: 0x06003298 RID: 12952 RVA: 0x00123930 File Offset: 0x00121B30
		[Token(Token = "0x6003298")]
		[Address(RVA = "0xD00580", Offset = "0xCFF980", VA = "0x10D00580")]
		private void PCLCHKEEDKN()
		{
			Transform transform = base.transform;
			this.MELMJJADPFG = transform;
			Collider[] array = this.ignoreList;
			int[] pfneddnllfo = new int[0];
			this.PFNEDDNLLFO = pfneddnllfo;
			int holapnafink = LayerMask.NameToLayer("System.Void SceneMechanics::ToggleSandboxAccessForOthers(System.Boolean)");
			this.HOLAPNAFINK = holapnafink;
			IntPtr intPtr = (IntPtr)((int)((IntPtr)0));
			Transform transform2 = this.cameraTransform;
			this.layerMask = intPtr;
			bool flag;
			if (flag)
			{
				Debug.LogWarning("Flashlight", this);
			}
			Transform transform3 = this.cameraTargetTransform;
			bool flag2;
			if (flag2)
			{
				Debug.LogWarning("CameraFilterPack/Drawing_EnhancedComics", this);
			}
			Transform transform4 = this.cameraTransform;
			bool flag3;
			if (!flag3)
			{
				Transform transform5 = this.cameraTargetTransform;
				bool flag4;
				if (!flag4)
				{
					Vector3 position = this.cameraTargetTransform.position;
					Vector3 position2 = this.MELMJJADPFG.position;
					Vector3 vector;
					float z = vector.z;
					return;
				}
			}
			base.enabled = true;
		}

		// Token: 0x06003299 RID: 12953 RVA: 0x00123A04 File Offset: 0x00121C04
		[Token(Token = "0x6003299")]
		[Address(RVA = "0xCFC100", Offset = "0xCFB500", VA = "0x10CFC100")]
		private void AOKPMCGNOAJ()
		{
			do
			{
				int[] pfneddnllfo = this.PFNEDDNLLFO;
				Collider[] array = this.ignoreList;
				int length = array.Length;
				if (pfneddnllfo.Length != length)
				{
					int[] pfneddnllfo2 = new int[length];
					this.PFNEDDNLLFO = pfneddnllfo2;
				}
				uint num;
				if (num < (uint)array.Length)
				{
					int[] pfneddnllfo3 = this.PFNEDDNLLFO;
					if (num >= (uint)array.Length)
					{
						goto IL_1C7;
					}
					Collider collider;
					int layer = collider.gameObject.layer;
					int[] array2;
					if (num >= (uint)array2.Length)
					{
						goto IL_1C7;
					}
					Collider[] array3 = this.ignoreList;
					if (num >= (uint)array3.Length)
					{
						goto IL_1C7;
					}
					Collider collider2;
					collider2.gameObject.layer = 0;
					Collider[] array4 = this.ignoreList;
					num += (uint)1;
				}
				float num2 = this.CJFPJNBKICP();
				Collider[] array5 = this.ignoreList;
				if (array5.Length <= 0)
				{
					break;
				}
				if (array5.Length <= 0)
				{
					goto IL_1C7;
				}
				GameObject gameObject = array5[0].gameObject;
				if (this.PFNEDDNLLFO.Length <= 0)
				{
					goto IL_1C7;
				}
				gameObject.layer = 0;
			}
			while (this.ignoreList != 0);
			float fjoenenppol = this.FJOENENPPOL;
			float deltaTime = Time.deltaTime;
			float num3 = this.smoothingFactor;
			float num4 = Mathf.Lerp(0f, 0f, 0f);
			Transform melmjjadpfg = this.MELMJJADPFG;
			Transform transform = this.cameraTransform;
			float z = melmjjadpfg.position.z;
			float z2 = this.cameraTargetTransform.position.z;
			Vector3 position = this.MELMJJADPFG.position;
			Vector3 vector;
			float z3 = vector.z;
			float fjoenenppol2 = this.FJOENENPPOL;
			Vector3 vector2;
			float z4 = vector2.z;
			Vector3 vector3;
			vector3.x = z4;
			vector3.z = z3;
			float z5 = (vector3 * 0f).z;
			Vector3 vector4;
			float z6 = vector4.z;
			Vector3 vector5;
			vector5.y = z5;
			transform.position = vector5;
			return;
			IL_1C7:
			throw new IndexOutOfRangeException();
		}

		// Token: 0x0600329A RID: 12954 RVA: 0x00123BE0 File Offset: 0x00121DE0
		[Token(Token = "0x600329A")]
		[Address(RVA = "0xCFC4C0", Offset = "0xCFB8C0", VA = "0x10CFC4C0")]
		private void Awake()
		{
			Transform transform = base.transform;
			this.MELMJJADPFG = transform;
			Collider[] array = this.ignoreList;
			int[] pfneddnllfo = new int[0];
			this.PFNEDDNLLFO = pfneddnllfo;
			int holapnafink = LayerMask.NameToLayer("Ignore Raycast");
			this.HOLAPNAFINK = holapnafink;
			IntPtr intPtr = (IntPtr)((int)((IntPtr)0));
			Transform transform2 = this.cameraTransform;
			this.layerMask = intPtr;
			bool flag;
			if (flag)
			{
				Debug.LogWarning("No camera transform has been assigned.", this);
			}
			Transform transform3 = this.cameraTargetTransform;
			bool flag2;
			if (flag2)
			{
				Debug.LogWarning("No camera target transform has been assigned.", this);
			}
			Transform transform4 = this.cameraTransform;
			bool flag3;
			if (!flag3)
			{
				Transform transform5 = this.cameraTargetTransform;
				bool flag4;
				if (!flag4)
				{
					Vector3 position = this.cameraTargetTransform.position;
					Vector3 position2 = this.MELMJJADPFG.position;
					Vector3 vector;
					float z = vector.z;
					return;
				}
			}
			base.enabled = false;
		}

		// Token: 0x0600329B RID: 12955 RVA: 0x00123CB4 File Offset: 0x00121EB4
		[Token(Token = "0x600329B")]
		[Address(RVA = "0xCFCA30", Offset = "0xCFBE30", VA = "0x10CFCA30")]
		private void CPPJMDDKPJH()
		{
			Transform transform = base.transform;
			this.MELMJJADPFG = transform;
			Collider[] array = this.ignoreList;
			int[] pfneddnllfo = new int[0];
			this.PFNEDDNLLFO = pfneddnllfo;
			int holapnafink = LayerMask.NameToLayer("AI");
			this.HOLAPNAFINK = holapnafink;
			IntPtr intPtr = (IntPtr)((int)((IntPtr)0));
			Transform transform2 = this.cameraTransform;
			this.layerMask = intPtr;
			bool flag;
			if (flag)
			{
				Debug.LogWarning("Jump", this);
			}
			Transform transform3 = this.cameraTargetTransform;
			bool flag2;
			if (flag2)
			{
				Debug.LogWarning("[;\\\\/:*?\"<>|&']", this);
			}
			Transform transform4 = this.cameraTransform;
			bool flag3;
			if (!flag3)
			{
				Transform transform5 = this.cameraTargetTransform;
				bool flag4;
				if (!flag4)
				{
					Vector3 position = this.cameraTargetTransform.position;
					Vector3 position2 = this.MELMJJADPFG.position;
					Vector3 vector;
					float z = vector.z;
					return;
				}
			}
			base.enabled = true;
		}

		// Token: 0x0600329C RID: 12956 RVA: 0x00123D88 File Offset: 0x00121F88
		[Token(Token = "0x600329C")]
		[Address(RVA = "0xCFFB90", Offset = "0xCFEF90", VA = "0x10CFFB90")]
		private void OKAPDEONHIG()
		{
			do
			{
				int[] pfneddnllfo = this.PFNEDDNLLFO;
				Collider[] array = this.ignoreList;
				int length = array.Length;
				if (pfneddnllfo.Length != length)
				{
					int[] pfneddnllfo2 = new int[length];
					this.PFNEDDNLLFO = pfneddnllfo2;
				}
				if (array.Length > 0)
				{
					int[] pfneddnllfo3 = this.PFNEDDNLLFO;
					if (array.Length <= 0)
					{
						goto IL_1D1;
					}
					int layer = array[0].gameObject.layer;
					if (pfneddnllfo3.Length <= 0)
					{
						goto IL_1D1;
					}
					pfneddnllfo3[0] = layer;
					Collider[] array2 = this.ignoreList;
					if (array2.Length <= 0)
					{
						goto IL_1D1;
					}
					array2[0].gameObject.layer = 0;
					Collider[] array3 = this.ignoreList;
				}
				float num = this.INLPPMGPDNL();
				Collider[] array4 = this.ignoreList;
				if (array4.Length <= 1)
				{
					break;
				}
				if (array4.Length <= 1)
				{
					goto IL_1D1;
				}
				GameObject gameObject = array4[1].gameObject;
				if (this.PFNEDDNLLFO.Length <= 1)
				{
					goto IL_1D1;
				}
				gameObject.layer = 0;
			}
			while (this.ignoreList != 0);
			float fjoenenppol = this.FJOENENPPOL;
			float deltaTime = Time.deltaTime;
			float num2 = this.smoothingFactor;
			float num3 = Mathf.Lerp(0f, 0f, 0f);
			Transform melmjjadpfg = this.MELMJJADPFG;
			Transform transform = this.cameraTransform;
			float z = melmjjadpfg.position.z;
			float z2 = this.cameraTargetTransform.position.z;
			Vector3 position = this.MELMJJADPFG.position;
			Vector3 vector;
			float z3 = vector.z;
			float fjoenenppol2 = this.FJOENENPPOL;
			Vector3 vector2;
			float z4 = vector2.z;
			Vector3 vector3;
			vector3.x = z4;
			vector3.z = z3;
			float z5 = (vector3 * 0f).z;
			Vector3 vector4;
			float z6 = vector4.z;
			Vector3 vector5;
			vector5.y = z5;
			transform.position = vector5;
			return;
			IL_1D1:
			throw new IndexOutOfRangeException();
		}

		// Token: 0x0600329D RID: 12957 RVA: 0x00123F6C File Offset: 0x0012216C
		[Token(Token = "0x600329D")]
		[Address(RVA = "0xD002F0", Offset = "0xCFF6F0", VA = "0x10D002F0")]
		private void PCDGKLFLPNG()
		{
			Transform transform = base.transform;
			this.MELMJJADPFG = transform;
			Collider[] array = this.ignoreList;
			int[] pfneddnllfo = new int[0];
			this.PFNEDDNLLFO = pfneddnllfo;
			int holapnafink = LayerMask.NameToLayer("Username");
			this.HOLAPNAFINK = holapnafink;
			IntPtr intPtr = (IntPtr)((int)((IntPtr)0));
			Transform transform2 = this.cameraTransform;
			this.layerMask = intPtr;
			bool flag;
			if (flag)
			{
				Debug.LogWarning("AmplifyOcclusion_Apply_", this);
			}
			Transform transform3 = this.cameraTargetTransform;
			bool flag2;
			if (flag2)
			{
				Debug.LogWarning("PlayerData", this);
			}
			Transform transform4 = this.cameraTransform;
			bool flag3;
			if (!flag3)
			{
				Transform transform5 = this.cameraTargetTransform;
				bool flag4;
				if (!flag4)
				{
					Vector3 position = this.cameraTargetTransform.position;
					Vector3 position2 = this.MELMJJADPFG.position;
					Vector3 vector;
					float z = vector.z;
					return;
				}
			}
			base.enabled = true;
		}

		// Token: 0x0600329E RID: 12958 RVA: 0x00124040 File Offset: 0x00122240
		[Token(Token = "0x600329E")]
		[Address(RVA = "0xCFE9B0", Offset = "0xCFDDB0", VA = "0x10CFE9B0")]
		private float LFBNCBOFKPJ()
		{
			Vector3 position = this.cameraTargetTransform.position;
			Vector3 position2 = this.MELMJJADPFG.position;
			Vector3 vector;
			float z = vector.z;
			Transform melmjjadpfg = this.MELMJJADPFG;
			float result;
			if (this.castType != CameraDistanceRaycaster.AAINBEMOLBA.Raycast)
			{
				Vector3 position3 = melmjjadpfg.position;
				int num = 0;
				float z2 = position3.z;
				IntPtr intPtr = (IntPtr)0;
				int value = num;
				intPtr.m_value = value;
				bool flag;
				if (!flag)
				{
					return result;
				}
			}
			Vector3 position4 = melmjjadpfg.position;
			int num2 = 0;
			float z3 = position4.z;
			float num3 = this.minimumDistanceFromObstacles;
			IntPtr intPtr2 = (IntPtr)0;
			int value2 = num2;
			intPtr2.m_value = value2;
			bool flag2;
			if (flag2)
			{
				throw new NullReferenceException();
			}
			return result;
		}

		// Token: 0x04000832 RID: 2098
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000832")]
		public Transform cameraTransform;

		// Token: 0x04000833 RID: 2099
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000833")]
		public Transform cameraTargetTransform;

		// Token: 0x04000834 RID: 2100
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000834")]
		private Transform MELMJJADPFG;

		// Token: 0x04000835 RID: 2101
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000835")]
		public CameraDistanceRaycaster.AAINBEMOLBA castType;

		// Token: 0x04000836 RID: 2102
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000836")]
		public LayerMask layerMask;

		// Token: 0x04000837 RID: 2103
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000837")]
		private int HOLAPNAFINK;

		// Token: 0x04000838 RID: 2104
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000838")]
		public Collider[] ignoreList;

		// Token: 0x04000839 RID: 2105
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000839")]
		private int[] PFNEDDNLLFO;

		// Token: 0x0400083A RID: 2106
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400083A")]
		private float FJOENENPPOL;

		// Token: 0x0400083B RID: 2107
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400083B")]
		public float minimumDistanceFromObstacles;

		// Token: 0x0400083C RID: 2108
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400083C")]
		public float smoothingFactor;

		// Token: 0x0400083D RID: 2109
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400083D")]
		public float spherecastRadius;

		// Token: 0x02000120 RID: 288
		[Token(Token = "0x2000120")]
		public enum AAINBEMOLBA
		{
			// Token: 0x0400083F RID: 2111
			[Token(Token = "0x400083F")]
			Raycast,
			// Token: 0x04000840 RID: 2112
			[Token(Token = "0x4000840")]
			Spherecast
		}
	}
}
