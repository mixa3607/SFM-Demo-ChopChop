using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Builds and updates the row of pagination dot images shown next to a setting option, driven by UISettingItemFiller.FillSettingField.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class UIPaginationFiller : MonoBehaviour
{
	[SerializeField]
	private Image _imagePaginationPrefab;

	[SerializeField]
	private Transform _parentPagination;

	[SerializeField]
	private Sprite _emptyPagination;

	[SerializeField]
	private Sprite _filledPagination;

	private HorizontalLayoutGroup horizontalLayout;

	/// <summary>Pool of reused dot images; only the first paginationCount entries are kept active.</summary>
	private List<Image> _instantiatedImages;

	/// <summary>Horizontal spacing between dots when the pagination count is below 10.</summary>
	[SerializeField]
	private int maxSpacing = 10;

	/// <summary>Horizontal spacing between dots when the pagination count reaches 20 or more.</summary>
	[SerializeField]
	private int minSpacing = 1;

	private void Awake()
	{
	}

	/// <summary>Ensures enough dot images exist, activates exactly paginationCount of them, highlights selectedPaginationIndex, and tiers spacing by total count.</summary>
	public void SetPagination(int paginationCount, int selectedPaginationIndex)
	{
		if (_instantiatedImages == null)
		{
			_instantiatedImages = new List<Image>();
		}
		int count = _instantiatedImages.Count;
		if (paginationCount > count)
		{
			count = paginationCount;
		}
		if (count > 0)
		{
			for (int i = 0; i < count; i++)
			{
				if (i >= _instantiatedImages.Count)
				{
					_instantiatedImages.Add(UnityEngine.Object.Instantiate(_imagePaginationPrefab, _parentPagination));
				}
				_instantiatedImages[i].gameObject.SetActive(i < paginationCount);
			}
			if (_instantiatedImages.Count <= selectedPaginationIndex)
			{
				Debug.LogError("Error in pagination number");
			}
			else
			{
				for (int j = 0; j < _instantiatedImages.Count; j++)
				{
					_instantiatedImages[j].sprite = ((j == selectedPaginationIndex) ? _filledPagination : _emptyPagination);
				}
			}
		}
		horizontalLayout = GetComponent<HorizontalLayoutGroup>();
		if (paginationCount >= 10)
		{
			if (paginationCount >= 20)
			{
				horizontalLayout.spacing = minSpacing;
			}
			else
			{
				horizontalLayout.spacing = (maxSpacing - minSpacing) / 2;
			}
		}
		else
		{
			horizontalLayout.spacing = maxSpacing;
		}
	}

	/// <summary>Re-highlights the selected dot without creating or activating any images.</summary>
	public void SetCurrentPagination(int selectedPaginationIndex)
	{
		if (_instantiatedImages.Count <= selectedPaginationIndex)
		{
			Debug.LogError("Error in pagination number");
			return;
		}
		for (int i = 0; i < _instantiatedImages.Count; i++)
		{
			_instantiatedImages[i].sprite = ((i == selectedPaginationIndex) ? _filledPagination : _emptyPagination);
		}
	}
}
