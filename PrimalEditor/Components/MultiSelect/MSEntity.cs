// Copyright (c) Arash Khatami
// Distributed under the MIT License. See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;

using PrimalEditor.Common;
using PrimalEditor.Utilities;

namespace PrimalEditor.Components
{
    public abstract class MSEntity : ViewModelBase
    {
        #region Fields

        private bool? _isEnabled;

        private string _name;

        private readonly ObservableCollection<IMSComponent> _components = new ObservableCollection<IMSComponent>();

        // Enables updates to selected entities.
        private bool _enableUpdates = true;

        #endregion

        #region Properties

        public bool? IsEnabled
        {
            get { return _isEnabled; }
            set
            {
                if (_isEnabled != value)
                {
                    _isEnabled = value;
                    OnPropertyChanged(nameof(IsEnabled));
                }
            }
        }

        public string Name
        {
            get { return _name; }
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public ReadOnlyObservableCollection<IMSComponent> Components { get; }

        public List<GameEntity> SelectedEntities { get; }

        #endregion

        #region Constructor

        protected MSEntity(List<GameEntity> entities)
            : base()
        {
            Debug.Assert(entities?.Any() == true);

            Components = new ReadOnlyObservableCollection<IMSComponent>(_components);
            SelectedEntities = entities;

            PropertyChanged += (s, e) =>
            {
                if (_enableUpdates)
                {
                    UpdateGameEntities(e.PropertyName);
                }
            };
        }

        #endregion

        #region Methods

        public void Refresh()
        {
            _enableUpdates = false;
            UpdateMSGameEntity();
            MakeComponentList();
            _enableUpdates = true;
        }

        private void MakeComponentList()
        {
            _components.Clear();

            var firstEntity = SelectedEntities.FirstOrDefault();

            if (firstEntity == null)
            {
                return;
            }

            foreach (var component in firstEntity.Components)
            {
                var type = component.GetType();

                if (!SelectedEntities.Skip(1).Any(entity => entity.GetComponent(type) == null))
                {
                    Debug.Assert(Components.FirstOrDefault(x => x.GetType() == type) == null);

                    _components.Add(component.GetMultiSelectionComponent(this));
                }
            }
        }

        #endregion

        #region Functions

        protected virtual bool UpdateGameEntities(string propertyName)
        {
            switch (propertyName)
            {
                case nameof(IsEnabled):
                    SelectedEntities.ForEach(x => x.IsEnabled = IsEnabled.Value);
                    return true;
                case nameof(Name):
                    SelectedEntities.ForEach(x => x.Name = Name);
                    return true;
            }

            return false;
        }

        protected virtual bool UpdateMSGameEntity()
        {
            IsEnabled = GetMixedValue(SelectedEntities, new Func<GameEntity, bool>(x => x.IsEnabled));
            Name = GetMixedValue(SelectedEntities, new Func<GameEntity, string>(x => x.Name));

            return true;
        }

        public static float? GetMixedValue<T>(List<T> objects, Func<T, float> getProperty)
        {
            var value = getProperty.Invoke(objects.First());

            return objects.Skip(1).Any(x => !getProperty.Invoke(x).IsTheSameAs(value)) ? null : value;
        }

        public static bool? GetMixedValue<T>(List<T> objects, Func<T, bool> getProperty)
        {
            var value = getProperty.Invoke(objects.First());

            return objects.Skip(1).Any(x => value != getProperty.Invoke(x)) ? null : value;
        }

        public static string GetMixedValue<T>(List<T> objects, Func<T, string> getProperty)
        {
            var value = getProperty.Invoke(objects.First());

            return objects.Skip(1).Any(x => value != getProperty.Invoke(x)) ? null : value;
        }

        public T GetMSComponent<T>() where T : IMSComponent
        {
            return (T)Components.FirstOrDefault(x => x.GetType() == typeof(T));
        }

        #endregion
    }
}
