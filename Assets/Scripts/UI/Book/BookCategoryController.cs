using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using UnityEditor.Localization.Plugins.XLIFF.V12;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace UI
{
    public class BookCategoryController : MonoBehaviour, IPointerClickHandler
    {
        public static UnityEvent<string> OnSelected = new();
        static List<BookCategoryController> _categories = new();

        public string categoryName;

        [SerializeField]
        bool defaultSelected = false;

        [SerializeField]
        GameObject selectedBg;

        [SerializeField]
        GameObject deselectedBg;

        bool _selected = false;

        void Awake()
        {
            if (string.IsNullOrEmpty(categoryName))
            {
                throw new ArgumentNullException(nameof(categoryName));
            }

            if (_categories.Any(x => x.name == categoryName))
            {
                throw new ArgumentException($"Category with name {categoryName} already exists");
            }

            _categories.Add(this);

            if (defaultSelected)
                Select();
        }

        public void OnPointerClick(PointerEventData _)
        {
            var selected = _categories.First(x => x._selected);
            if (selected != null && selected.categoryName == categoryName)
                return;

            selected.Deselect();
            Select();
        }

        void Select()
        {
            selectedBg.SetActive(true);
            deselectedBg.SetActive(false);
            _selected = true;
            OnSelected?.Invoke(categoryName);
        }

        void Deselect()
        {
            selectedBg.SetActive(false);
            deselectedBg.SetActive(true);
            _selected = false;
        }
    }
}