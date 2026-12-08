// Copyright (c) Arash Khatami
// Distributed under the MIT License. See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using PrimalEditor.Common;

namespace PrimalEditor.Components
{
    public abstract class MSComponent<T> : ViewModelBase, IMSComponent where T : Component
    {
        #region Fields

        private bool _enableUpdates = true;

        #endregion

        #region Properties

        public List<T> SelectedComponents { get; }

        #endregion

        #region Constructor

        protected MSComponent(MSEntity msEntity)
            : base()
        {
            Debug.Assert(msEntity?.SelectedEntities.Any() == true);
            SelectedComponents = msEntity.SelectedEntities.Select(entity => entity.GetComponent<T>()).ToList();

            PropertyChanged += (s, e) =>
            {
                if (_enableUpdates)
                {
                    UpdateComponents(e.PropertyName);
                }
            };
        }

        #endregion

        #region Methods

        public void Refresh()
        {
            _enableUpdates = false;
            UpdateMSComponent();
            _enableUpdates = true;
        }

        #endregion

        #region Abstract Functions

        protected abstract bool UpdateComponents(string propertyName);

        protected abstract bool UpdateMSComponent();

        #endregion
    }
}
