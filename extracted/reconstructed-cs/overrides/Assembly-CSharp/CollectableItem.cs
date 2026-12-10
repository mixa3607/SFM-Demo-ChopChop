using DG.Tweening;
using UnityEngine;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class CollectableItem : MonoBehaviour
{
	[SerializeField]
	private ItemSO _currentItem;

	[SerializeField]
	private GameObject _itemGO;

	private void Start()
	{
		AnimateItem();
	}

	public ItemSO GetItem()
	{
		return _currentItem;
	}

	public void SetItem(ItemSO item)
	{
		_currentItem = item;
	}

	public void AnimateItem()
	{
		if (_itemGO == null)
		{
			return;
		}
		_itemGO.transform.DORotate(Vector3.one * 180f, 5f).SetLoops(-1, LoopType.Incremental);
	}
}
