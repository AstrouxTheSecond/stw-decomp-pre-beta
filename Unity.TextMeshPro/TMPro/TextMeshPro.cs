using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x0200009F RID: 159
	[Token(Token = "0x200006F")]
	[DisallowMultipleComponent]
	[ExecuteAlways]
	[RequireComponent(typeof(MeshRenderer))]
	[Attribute(Name = "AddComponentMenu", RVA = "0x17CE0", Offset = "0x170E0")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x17CE0", Offset = "0x170E0")]
	public class TextMeshPro : TMP_Text, ILayoutElement
	{
		// Token: 0x0600058C RID: 1420 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000519")]
		[Address(RVA = "0x31FE60", Offset = "0x31F260", VA = "0x1031FE60", Slot = "4")]
		protected override void Awake()
		{
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600051A")]
		[Address(RVA = "0x32DFA0", Offset = "0x32D3A0", VA = "0x1032DFA0", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600051B")]
		[Address(RVA = "0x32DF00", Offset = "0x32D300", VA = "0x1032DF00", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600051C")]
		[Address(RVA = "0x32DE00", Offset = "0x32D200", VA = "0x1032DE00", Slot = "8")]
		protected override void OnDestroy()
		{
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600051D")]
		[Address(RVA = "0x32D6E0", Offset = "0x32CAE0", VA = "0x1032D6E0", Slot = "89")]
		protected override void LoadFontAsset()
		{
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600051E")]
		[Address(RVA = "0x331FC0", Offset = "0x3313C0", VA = "0x10331FC0")]
		private void UpdateEnvMapMatrix()
		{
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600051F")]
		[Address(RVA = "0x331130", Offset = "0x330530", VA = "0x10331130")]
		private void SetMask(MaskingTypes maskType)
		{
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000520")]
		[Address(RVA = "0x330FD0", Offset = "0x3303D0", VA = "0x10330FD0")]
		private void SetMaskCoordinates(Vector4 coords)
		{
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000521")]
		[Address(RVA = "0x331050", Offset = "0x330450", VA = "0x10331050")]
		private void SetMaskCoordinates(Vector4 coords, float softX, float softY)
		{
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000522")]
		[Address(RVA = "0x320790", Offset = "0x31FB90", VA = "0x10320790")]
		private void EnableMasking()
		{
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000523")]
		[Address(RVA = "0x320670", Offset = "0x31FA70", VA = "0x10320670")]
		private void DisableMasking()
		{
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000524")]
		[Address(RVA = "0x3322E0", Offset = "0x3316E0", VA = "0x103322E0")]
		private void UpdateMask()
		{
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000525")]
		[Address(RVA = "0x32D150", Offset = "0x32C550", VA = "0x1032D150", Slot = "91")]
		protected override Material GetMaterial(Material mat)
		{
			return null;
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000526")]
		[Address(RVA = "0x32D250", Offset = "0x32C650", VA = "0x1032D250", Slot = "95")]
		protected override Material[] GetMaterials(Material[] mats)
		{
			return null;
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000527")]
		[Address(RVA = "0x331AA0", Offset = "0x330EA0", VA = "0x10331AA0", Slot = "90")]
		protected override void SetSharedMaterial(Material mat)
		{
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000528")]
		[Address(RVA = "0x32D390", Offset = "0x32C790", VA = "0x1032D390", Slot = "93")]
		protected override Material[] GetSharedMaterials()
		{
			return null;
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000529")]
		[Address(RVA = "0x331AE0", Offset = "0x330EE0", VA = "0x10331AE0", Slot = "94")]
		protected override void SetSharedMaterials(Material[] materials)
		{
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600052A")]
		[Address(RVA = "0x331760", Offset = "0x330B60", VA = "0x10331760", Slot = "99")]
		protected override void SetOutlineThickness(float thickness)
		{
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600052B")]
		[Address(RVA = "0x330E00", Offset = "0x330200", VA = "0x10330E00", Slot = "97")]
		protected override void SetFaceColor(Color32 color)
		{
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600052C")]
		[Address(RVA = "0x331650", Offset = "0x330A50", VA = "0x10331650", Slot = "98")]
		protected override void SetOutlineColor(Color32 color)
		{
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600052D")]
		[Address(RVA = "0x3204D0", Offset = "0x31F8D0", VA = "0x103204D0")]
		private void CreateMaterialInstance()
		{
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600052E")]
		[Address(RVA = "0x331970", Offset = "0x330D70", VA = "0x10331970", Slot = "100")]
		protected override void SetShaderDepth()
		{
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600052F")]
		[Address(RVA = "0x330AB0", Offset = "0x32FEB0", VA = "0x10330AB0", Slot = "101")]
		protected override void SetCulling()
		{
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000530")]
		[Address(RVA = "0x3318B0", Offset = "0x330CB0", VA = "0x103318B0")]
		private void SetPerspectiveCorrection()
		{
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x00004620 File Offset: 0x00002820
		[Token(Token = "0x6000531")]
		[Address(RVA = "0x32EB50", Offset = "0x32DF50", VA = "0x1032EB50", Slot = "114")]
		internal override int SetArraySizes(TMP_Text.UnicodeChar[] unicodeChars)
		{
			return 0;
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000532")]
		[Address(RVA = "0x320360", Offset = "0x31F760", VA = "0x10320360", Slot = "119")]
		public override void ComputeMarginSize()
		{
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000533")]
		[Address(RVA = "0x32DED0", Offset = "0x32D2D0", VA = "0x1032DED0", Slot = "13")]
		protected override void OnDidApplyAnimationProperties()
		{
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000534")]
		[Address(RVA = "0x32E7B0", Offset = "0x32DBB0", VA = "0x1032E7B0", Slot = "12")]
		protected override void OnTransformParentChanged()
		{
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000535")]
		[Address(RVA = "0x32E530", Offset = "0x32D930", VA = "0x1032E530", Slot = "10")]
		protected override void OnRectTransformDimensionsChange()
		{
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000536")]
		[Address(RVA = "0x32D5C0", Offset = "0x32C9C0", VA = "0x1032D5C0", Slot = "132")]
		internal override void InternalUpdate()
		{
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000537")]
		[Address(RVA = "0x32E150", Offset = "0x32D550", VA = "0x1032E150")]
		private void OnPreRenderObject()
		{
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000538")]
		[Address(RVA = "0x3208E0", Offset = "0x31FCE0", VA = "0x103208E0", Slot = "142")]
		protected virtual void GenerateTextMesh()
		{
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000539")]
		[Address(RVA = "0x32D4B0", Offset = "0x32C8B0", VA = "0x1032D4B0", Slot = "105")]
		protected override Vector3[] GetTextContainerLocalCorners()
		{
			return null;
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600053A")]
		[Address(RVA = "0x331430", Offset = "0x330830", VA = "0x10331430")]
		private void SetMeshFilters(bool state)
		{
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600053B")]
		[Address(RVA = "0x32E8C0", Offset = "0x32DCC0", VA = "0x1032E8C0", Slot = "127")]
		protected override void SetActiveSubMeshes(bool state)
		{
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600053C")]
		[Address(RVA = "0x32E9D0", Offset = "0x32DDD0", VA = "0x1032E9D0")]
		protected void SetActiveSubTextObjectRenderers(bool state)
		{
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600053D")]
		[Address(RVA = "0x320570", Offset = "0x31F970", VA = "0x10320570", Slot = "128")]
		protected override void DestroySubMeshObjects()
		{
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600053E")]
		[Address(RVA = "0x332880", Offset = "0x331C80", VA = "0x10332880")]
		internal void UpdateSubMeshSortingLayerID(int id)
		{
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600053F")]
		[Address(RVA = "0x3329B0", Offset = "0x331DB0", VA = "0x103329B0")]
		internal void UpdateSubMeshSortingOrder(int order)
		{
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x00004638 File Offset: 0x00002838
		[Token(Token = "0x6000540")]
		[Address(RVA = "0x32CCF0", Offset = "0x32C0F0", VA = "0x1032CCF0", Slot = "116")]
		protected override Bounds GetCompoundBounds()
		{
			return default(Bounds);
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000541")]
		[Address(RVA = "0x332650", Offset = "0x331A50", VA = "0x10332650")]
		private void UpdateSDFScale(float scaleDelta)
		{
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x00004650 File Offset: 0x00002850
		// (set) Token: 0x060005B6 RID: 1462 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700013E")]
		public int sortingLayerID
		{
			[Token(Token = "0x6000542")]
			[Address(RVA = "0x333350", Offset = "0x332750", VA = "0x10333350")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000543")]
			[Address(RVA = "0x3336F0", Offset = "0x332AF0", VA = "0x103336F0")]
			set
			{
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x00004668 File Offset: 0x00002868
		// (set) Token: 0x060005B8 RID: 1464 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700013F")]
		public int sortingOrder
		{
			[Token(Token = "0x6000544")]
			[Address(RVA = "0x3333E0", Offset = "0x3327E0", VA = "0x103333E0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000545")]
			[Address(RVA = "0x3338B0", Offset = "0x332CB0", VA = "0x103338B0")]
			set
			{
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00004680 File Offset: 0x00002880
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000140")]
		public override bool autoSizeTextContainer
		{
			[Token(Token = "0x6000546")]
			[Address(RVA = "0x333120", Offset = "0x332520", VA = "0x10333120", Slot = "75")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000547")]
			[Address(RVA = "0x333570", Offset = "0x332970", VA = "0x10333570", Slot = "76")]
			set
			{
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000141")]
		[Obsolete]
		public TextContainer textContainer
		{
			[Token(Token = "0x6000548")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000142")]
		public new Transform transform
		{
			[Token(Token = "0x6000549")]
			[Address(RVA = "0x333470", Offset = "0x332870", VA = "0x10333470")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000143")]
		public Renderer renderer
		{
			[Token(Token = "0x600054A")]
			[Address(RVA = "0x3332D0", Offset = "0x3326D0", VA = "0x103332D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000144")]
		public override Mesh mesh
		{
			[Token(Token = "0x600054B")]
			[Address(RVA = "0x333230", Offset = "0x332630", VA = "0x10333230", Slot = "77")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000145")]
		public MeshFilter meshFilter
		{
			[Token(Token = "0x600054C")]
			[Address(RVA = "0x333140", Offset = "0x332540", VA = "0x10333140")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x00004698 File Offset: 0x00002898
		// (set) Token: 0x060005C1 RID: 1473 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000146")]
		public MaskingTypes maskType
		{
			[Token(Token = "0x600054D")]
			[Address(RVA = "0x333130", Offset = "0x332530", VA = "0x10333130")]
			get
			{
				return MaskingTypes.MaskOff;
			}
			[Token(Token = "0x600054E")]
			[Address(RVA = "0x3336C0", Offset = "0x332AC0", VA = "0x103336C0")]
			set
			{
			}
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600054F")]
		[Address(RVA = "0x3313A0", Offset = "0x3307A0", VA = "0x103313A0")]
		public void SetMask(MaskingTypes type, Vector4 maskCoords)
		{
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000550")]
		[Address(RVA = "0x3312B0", Offset = "0x3306B0", VA = "0x103312B0")]
		public void SetMask(MaskingTypes type, Vector4 maskCoords, float softnessX, float softnessY)
		{
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000551")]
		[Address(RVA = "0x331E50", Offset = "0x331250", VA = "0x10331E50", Slot = "28")]
		public override void SetVerticesDirty()
		{
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000552")]
		[Address(RVA = "0x330F10", Offset = "0x330310", VA = "0x10330F10", Slot = "27")]
		public override void SetLayoutDirty()
		{
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000553")]
		[Address(RVA = "0x1AA6F0", Offset = "0x1A9AF0", VA = "0x101AA6F0", Slot = "29")]
		public override void SetMaterialDirty()
		{
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000554")]
		[Address(RVA = "0x32EB10", Offset = "0x32DF10", VA = "0x1032EB10", Slot = "26")]
		public override void SetAllDirty()
		{
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000555")]
		[Address(RVA = "0x32E7E0", Offset = "0x32DBE0", VA = "0x1032E7E0", Slot = "37")]
		public override void Rebuild(CanvasUpdate update)
		{
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000556")]
		[Address(RVA = "0x3323E0", Offset = "0x3317E0", VA = "0x103323E0", Slot = "40")]
		protected override void UpdateMaterial()
		{
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000557")]
		[Address(RVA = "0x332530", Offset = "0x331930", VA = "0x10332530", Slot = "111")]
		public override void UpdateMeshPadding()
		{
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000558")]
		[Address(RVA = "0x3208B0", Offset = "0x31FCB0", VA = "0x103208B0", Slot = "106")]
		public override void ForceMeshUpdate(bool ignoreActiveState = false, bool forceTextReparsing = false)
		{
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000559")]
		[Address(RVA = "0x32D550", Offset = "0x32C950", VA = "0x1032D550", Slot = "118")]
		public override TMP_TextInfo GetTextInfo(string text)
		{
			return null;
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600055A")]
		[Address(RVA = "0x320250", Offset = "0x31F650", VA = "0x10320250", Slot = "130")]
		public override void ClearMesh(bool updateMesh)
		{
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060005CE RID: 1486 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x060005CF RID: 1487 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000004")]
		public override event Action<TMP_TextInfo> OnPreRenderText
		{
			[Token(Token = "0x600055B")]
			[Address(RVA = "0x3330A0", Offset = "0x3324A0", VA = "0x103330A0", Slot = "78")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x600055C")]
			[Address(RVA = "0x3334F0", Offset = "0x3328F0", VA = "0x103334F0", Slot = "79")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600055D")]
		[Address(RVA = "0x3322C0", Offset = "0x3316C0", VA = "0x103322C0", Slot = "107")]
		public override void UpdateGeometry(Mesh mesh, int index)
		{
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600055E")]
		[Address(RVA = "0x332AE0", Offset = "0x331EE0", VA = "0x10332AE0", Slot = "108")]
		public override void UpdateVertexData(TMP_VertexDataUpdateFlags flags)
		{
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600055F")]
		[Address(RVA = "0x332C50", Offset = "0x332050", VA = "0x10332C50", Slot = "109")]
		public override void UpdateVertexData()
		{
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000560")]
		[Address(RVA = "0x3322A0", Offset = "0x3316A0", VA = "0x103322A0")]
		public void UpdateFontAsset()
		{
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000561")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "133")]
		public void CalculateLayoutInputHorizontal()
		{
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000562")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "134")]
		public void CalculateLayoutInputVertical()
		{
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000563")]
		[Address(RVA = "0x333000", Offset = "0x332400", VA = "0x10333000")]
		public TextMeshPro()
		{
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000564")]
		[Address(RVA = "0x332DA0", Offset = "0x3321A0", VA = "0x10332DA0")]
		static TextMeshPro()
		{
		}

		// Token: 0x0400059B RID: 1435
		[FieldOffset(Offset = "0x520")]
		[Token(Token = "0x4000506")]
		[SerializeField]
		private bool m_hasFontAssetChanged;

		// Token: 0x0400059C RID: 1436
		[FieldOffset(Offset = "0x524")]
		[Token(Token = "0x4000507")]
		private float m_previousLossyScaleY;

		// Token: 0x0400059D RID: 1437
		[FieldOffset(Offset = "0x528")]
		[Token(Token = "0x4000508")]
		[SerializeField]
		private Renderer m_renderer;

		// Token: 0x0400059E RID: 1438
		[FieldOffset(Offset = "0x52C")]
		[Token(Token = "0x4000509")]
		private MeshFilter m_meshFilter;

		// Token: 0x0400059F RID: 1439
		[FieldOffset(Offset = "0x530")]
		[Token(Token = "0x400050A")]
		private CanvasRenderer m_CanvasRenderer;

		// Token: 0x040005A0 RID: 1440
		[FieldOffset(Offset = "0x534")]
		[Token(Token = "0x400050B")]
		private bool m_isFirstAllocation;

		// Token: 0x040005A1 RID: 1441
		[FieldOffset(Offset = "0x538")]
		[Token(Token = "0x400050C")]
		private int m_max_characters;

		// Token: 0x040005A2 RID: 1442
		[FieldOffset(Offset = "0x53C")]
		[Token(Token = "0x400050D")]
		private int m_max_numberOfLines;

		// Token: 0x040005A3 RID: 1443
		[FieldOffset(Offset = "0x540")]
		[Token(Token = "0x400050E")]
		private TMP_SubMesh[] m_subTextObjects;

		// Token: 0x040005A4 RID: 1444
		[FieldOffset(Offset = "0x544")]
		[Token(Token = "0x400050F")]
		[SerializeField]
		private MaskingTypes m_maskType;

		// Token: 0x040005A5 RID: 1445
		[FieldOffset(Offset = "0x548")]
		[Token(Token = "0x4000510")]
		private Matrix4x4 m_EnvMapMatrix;

		// Token: 0x040005A6 RID: 1446
		[FieldOffset(Offset = "0x588")]
		[Token(Token = "0x4000511")]
		private Vector3[] m_RectTransformCorners;

		// Token: 0x040005A7 RID: 1447
		[FieldOffset(Offset = "0x58C")]
		[Token(Token = "0x4000512")]
		[NonSerialized]
		private bool m_isRegisteredForEvents;

		// Token: 0x040005A8 RID: 1448
		[Token(Token = "0x4000513")]
		private static ProfilerMarker k_GenerateTextMarker;

		// Token: 0x040005A9 RID: 1449
		[Token(Token = "0x4000514")]
		private static ProfilerMarker k_SetArraySizesMarker;

		// Token: 0x040005AA RID: 1450
		[Token(Token = "0x4000515")]
		private static ProfilerMarker k_GenerateTextPhaseIMarker;

		// Token: 0x040005AB RID: 1451
		[Token(Token = "0x4000516")]
		private static ProfilerMarker k_ParseMarkupTextMarker;

		// Token: 0x040005AC RID: 1452
		[Token(Token = "0x4000517")]
		private static ProfilerMarker k_CharacterLookupMarker;

		// Token: 0x040005AD RID: 1453
		[Token(Token = "0x4000518")]
		private static ProfilerMarker k_HandleGPOSFeaturesMarker;

		// Token: 0x040005AE RID: 1454
		[Token(Token = "0x4000519")]
		private static ProfilerMarker k_CalculateVerticesPositionMarker;

		// Token: 0x040005AF RID: 1455
		[Token(Token = "0x400051A")]
		private static ProfilerMarker k_ComputeTextMetricsMarker;

		// Token: 0x040005B0 RID: 1456
		[Token(Token = "0x400051B")]
		private static ProfilerMarker k_HandleVisibleCharacterMarker;

		// Token: 0x040005B1 RID: 1457
		[Token(Token = "0x400051C")]
		private static ProfilerMarker k_HandleWhiteSpacesMarker;

		// Token: 0x040005B2 RID: 1458
		[Token(Token = "0x400051D")]
		private static ProfilerMarker k_HandleHorizontalLineBreakingMarker;

		// Token: 0x040005B3 RID: 1459
		[Token(Token = "0x400051E")]
		private static ProfilerMarker k_HandleVerticalLineBreakingMarker;

		// Token: 0x040005B4 RID: 1460
		[Token(Token = "0x400051F")]
		private static ProfilerMarker k_SaveGlyphVertexDataMarker;

		// Token: 0x040005B5 RID: 1461
		[Token(Token = "0x4000520")]
		private static ProfilerMarker k_ComputeCharacterAdvanceMarker;

		// Token: 0x040005B6 RID: 1462
		[Token(Token = "0x4000521")]
		private static ProfilerMarker k_HandleCarriageReturnMarker;

		// Token: 0x040005B7 RID: 1463
		[Token(Token = "0x4000522")]
		private static ProfilerMarker k_HandleLineTerminationMarker;

		// Token: 0x040005B8 RID: 1464
		[Token(Token = "0x4000523")]
		private static ProfilerMarker k_SavePageInfoMarker;

		// Token: 0x040005B9 RID: 1465
		[Token(Token = "0x4000524")]
		private static ProfilerMarker k_SaveProcessingStatesMarker;

		// Token: 0x040005BA RID: 1466
		[Token(Token = "0x4000525")]
		private static ProfilerMarker k_GenerateTextPhaseIIMarker;

		// Token: 0x040005BB RID: 1467
		[Token(Token = "0x4000526")]
		private static ProfilerMarker k_GenerateTextPhaseIIIMarker;

		// Token: 0x040005BC RID: 1468
		[FieldOffset(Offset = "0x590")]
		[Token(Token = "0x4000527")]
		[SerializeField]
		internal int _SortingLayer;

		// Token: 0x040005BD RID: 1469
		[FieldOffset(Offset = "0x594")]
		[Token(Token = "0x4000528")]
		[SerializeField]
		internal int _SortingLayerID;

		// Token: 0x040005BE RID: 1470
		[FieldOffset(Offset = "0x598")]
		[Token(Token = "0x4000529")]
		[SerializeField]
		internal int _SortingOrder;

		// Token: 0x040005BF RID: 1471
		[FieldOffset(Offset = "0x59C")]
		[Token(Token = "0x400052A")]
		[CompilerGenerated]
		private new Action<TMP_TextInfo> OnPreRenderText;

		// Token: 0x040005C0 RID: 1472
		[FieldOffset(Offset = "0x5A0")]
		[Token(Token = "0x400052B")]
		private bool m_currentAutoSizeMode;
	}
}
