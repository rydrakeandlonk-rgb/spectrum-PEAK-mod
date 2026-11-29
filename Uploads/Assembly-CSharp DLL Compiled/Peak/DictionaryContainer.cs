using System;
using System.Collections.Generic;
using UnityEngine;

namespace Peak;

[Serializable]
public abstract class DictionaryContainer<TKey, TValue> : ISerializationCallbackReceiver
{
	[SerializeField]
	private List<TKey> _keys = new List<TKey>();

	[SerializeField]
	[HideInInspector]
	private List<TValue> _values = new List<TValue>();

	private Dictionary<TKey, TValue> _dictionary = new Dictionary<TKey, TValue>();

	public Dictionary<TKey, TValue> Dict
	{
		get
		{
			if (_dictionary.Count == 0 && _keys.Count != 0)
			{
				for (int i = 0; i < _keys.Count && i < _values.Count; i++)
				{
					_dictionary[_keys[i]] = _values[i];
				}
			}
			return _dictionary;
		}
	}

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
		_keys.Clear();
		_values.Clear();
		foreach (var (item, item2) in _dictionary)
		{
			_keys.Add(item);
			_values.Add(item2);
		}
	}

	public void Clear()
	{
		_keys.Clear();
		_values.Clear();
		_dictionary.Clear();
	}

	public void OnAfterDeserialize()
	{
	}
}
