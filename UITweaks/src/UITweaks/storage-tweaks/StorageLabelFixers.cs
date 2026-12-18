using System.Collections;
using System.Text.RegularExpressions;

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UITweaks.StorageTweaks
{
	using Common;

	internal static partial class StorageLabelFixers
	{
		public static bool tweakEnabled => Settings.StorageEnabled.Value && Settings.MultilineLabels.Value;

		abstract class Fixer : MonoBehaviour
		{
			static readonly Regex spaceRemover = new("\\s+", RegexOptions.Compiled);

			protected TMP_Text text;
			protected RectTransform textTransform;
			protected uGUI_InputField inputField;

			protected IStorageLabelInfo labelInfo;

			void valueListener(string str)
			{
				if (str != null)
				{
					str = str.Replace("\n", "");
					str = spaceRemover.Replace(str, " "); // consecutive spaces are buggy, replacing them with one space

					if (inputField.text != str)
					{
						inputField.text = str;
						return;
					}
				}

				fixLabel();
				ensureMaxLineCount(labelInfo.maxLineCount);
			}

			protected abstract void fixLabel();

			protected virtual void ensureMaxLineCount(int maxLineCount)
			{
				string str = inputField.text;

				while (text.getLineCount() > maxLineCount && str.Length > 0)
					text.forceRedraw(str = str.removeFromEnd(1));

				if (inputField.text.Length != str.Length)
					inputField.text = str; // will call 'valueListener'
			}

			void Awake()
			{
				if (!tweakEnabled)
					Destroy(this);
			}

			protected virtual void Start()
			{
				var signInput = GetComponent<IStorageLabel>()?.label?.signInput;
				inputField = signInput?.inputField;
				labelInfo = GetComponent<IStorageLabelInfo>();

				if (inputField == null || labelInfo == null)
				{
					Destroy(this);
					return;
				}

				text = inputField.textComponent;
				if (text == null)
				{
					Destroy(this);
					return;
				}

				textTransform = text.transform as RectTransform;

				inputField.characterLimit = labelInfo.maxCharCount;

				var fitter = text.GetComponent<ContentSizeFitter>();
				if (fitter != null)
					fitter.enabled = false;

				if (textTransform != null)
					RectTransformExtensions.SetSize(textTransform, labelInfo.size.x, labelInfo.size.y);

				text.alignment = TextAlignmentOptions.Center;
				inputField.lineType = TMP_InputField.LineType.MultiLineSubmit;
				inputField.onValueChanged.AddListener(valueListener);
				UWE.CoroutineHost.StartCoroutine(_updateLabel());

				IEnumerator _updateLabel()
				{
					// skip two frames to wait for initialization
					yield return null;
					yield return null;

					if (this != null && inputField != null)
						valueListener(null);
				}
			}

			void OnDestroy()
			{
				inputField?.onValueChanged.RemoveListener(valueListener);
			}
		}

		[StorageHandler(TechType.SmallLocker)]
		class SmallLockerLabelFixer : Fixer
		{
			protected override void fixLabel()
			{
				text.forceRedraw(inputField.text);
				text.lineSpacing = text.getLineCount() > 3 ? -43f : 0f;
			}
		}

		[StorageHandler(TechType.SmallStorage)]
		class SmallStorageLabelFixer : Fixer
		{
			static readonly Vector3 defaultScale = new(1.0f, 1.7f, 1.0f);
			static readonly Vector3 tightScale = new(1.0f, 1.2f, 1.0f);

			protected override void fixLabel()
			{
				if (textTransform == null)
					return;

				RectTransformExtensions.SetSize(textTransform, labelInfo.size.x, textTransform.rect.height);
				textTransform.localScale = defaultScale;
				text.forceRedraw(inputField.text);

				if (text.getLineCount() > 2)
					textTransform.localScale = tightScale;
			}

			protected override void ensureMaxLineCount(int maxLineCount)
			{
				const int maxSteps = 10;
				const float scaleStep = 0.05f;

				// first, we'll try to make symbols narrower
				for (int i = 0; text.getLineCount() > maxLineCount && i < maxSteps; i++)
				{
					textTransform.localScale = textTransform.localScale.setX(textTransform.localScale.x - scaleStep);
					RectTransformExtensions.SetSize(textTransform, labelInfo.size.x / textTransform.localScale.x, textTransform.rect.height);
					text.forceRedraw(inputField.text);
				}

				// remove extra symbols if we still have too much lines
				if (text.getLineCount() > maxLineCount)
					base.ensureMaxLineCount(maxLineCount);
			}

			protected override void Start()
			{
				base.Start();

				if (inputField == null)
					return;

				text.lineSpacing = -35f;

				storageModel = gameObject.getChild("../3rd_person_model");
				fixLabelPos();
			}

			Animator animator;
			GameObject storageModel;

			void fixLabelPos()
			{
				if (textTransform != null && storageModel != null)
					textTransform.localPosition = storageModel.activeSelf ? Vector3.zero : new Vector3(25f, -35f);
			}

			void OnEnable()
			{
				fixLabelPos();
			}

			void OnDisable()
			{
				if (!tweakEnabled)
					return;

				// 'OnDisable' can be called before 'Start' and nothing will be initialized
				if (text == null)
					UWE.CoroutineHost.StartCoroutine(_startAndFix());
				else
					fixLabelPos();

				if (storageModel != null)
				{
					animator ??= gameObject.getChild("../3rd_person_model/floating_storage_cube_tp")?.GetComponent<Animator>();
					animator?.Rebind();
				}

				IEnumerator _startAndFix()
				{
					// just in case, to be sure that other components are initialized
					yield return null;

					if (this != null)
					{
						Start();
						fixLabelPos();
					}
				}
			}
		}
	}
}
