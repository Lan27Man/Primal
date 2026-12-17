// Copyright (c) Arash Khatami
// Distributed under the MIT License. See the LICENSE file in the project root for more information.

using System;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using PrimalEditor.Components;
using PrimalEditor.GameProject;
using PrimalEditor.Utilities;

namespace PrimalEditor.Editors
{
    /// <summary>
    /// Interaction logic for TransformView.xaml
    /// </summary>
    public partial class TransformView : UserControl
    {
        #region Fields

        private Action _undoAction;

        private bool _propertyChanged;

        #endregion

        #region Constructor

        public TransformView()
            : base()
        {
            InitializeComponent();
            Loaded += TransformView_OnLoaded;
        }

        #endregion

        #region Event Handlers

        private void TransformView_OnLoaded(object sender, RoutedEventArgs e)
        {
            Loaded -= TransformView_OnLoaded;
            (DataContext as MSTransform).PropertyChanged += (s, e) =>
            {
                _propertyChanged = true;
            };
        }

        private void PositionVectorBox_OnPreviewLeftMouseButtonDown(object sender, MouseButtonEventArgs e)
        {
            _propertyChanged = false;
            _undoAction = GetPositionAction();
        }

        private void PositionVectorBox_OnPreviewLeftMouseButtonUp(object sender, MouseButtonEventArgs e)
        {
            RecordActions(GetPositionAction(), "Position Changed");
        }

        private void RotationVectorBox_OnPreviewLeftMouseButtonDown(object sender, MouseButtonEventArgs e)
        {
            _propertyChanged = false;
            _undoAction = GetRotationAction();
        }

        private void RotationVectorBox_OnPreviewLeftMouseButtonUp(object sender, MouseButtonEventArgs e)
        {
            RecordActions(GetRotationAction(), "Rotation Changed");
        }

        private void ScaleVectorBox_OnPreviewLeftMouseButtonDown(object sender, MouseButtonEventArgs e)
        {
            _propertyChanged = false;
            _undoAction = GetScaleAction();
        }

        private void ScaleVectorBox_OnPreviewLeftMouseButtonUp(object sender, MouseButtonEventArgs e)
        {
            RecordActions(GetScaleAction(), "Scale Changed");
        }

        private void PositionVectorBox_OnLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (_propertyChanged && _undoAction != null)
            {
                PositionVectorBox_OnPreviewLeftMouseButtonUp(sender, null);
            }
        }

        private void RotationVectorBox_OnLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (_propertyChanged && _undoAction != null)
            {
                RotationVectorBox_OnPreviewLeftMouseButtonUp(sender, null);
            }
        }

        private void ScaleVectorBox_OnLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (_propertyChanged && _undoAction != null)
            {
                ScaleVectorBox_OnPreviewLeftMouseButtonUp(sender, null);
            }
        }

        #endregion

        #region Methods

        private void RecordActions(Action redoAction, string name)
        {
            if (_propertyChanged)
            {
                Debug.Assert(_undoAction != null);

                _propertyChanged = false;

                Project.UndoRedo.Add(new UndoRedoAction(_undoAction, redoAction, name));
            }
        }

        #endregion

        #region Functions

        private Action GetAction(Func<Transform, (Transform transform, Vector3)> selector, Action<(Transform transform, Vector3)> forEachAction)
        {
            if (!(DataContext is MSTransform vm))
            {
                _undoAction = null;
                _propertyChanged = false;
                return null;
            }

            var selection = vm.SelectedComponents.Select(x => selector.Invoke(x)).ToList();

            return new Action(() =>
            {
                selection.ForEach(x => forEachAction.Invoke(x));

                (GameEntityView.Instance.DataContext as MSEntity)?.GetMSComponent<MSTransform>().Refresh();
            });
        }

        private Action GetPositionAction()
        {
            return GetAction((x) => (x, x.Position), (x) => x.transform.Position = x.Item2);
        }

        private Action GetRotationAction()
        {
            return GetAction((x) => (x, x.Rotation), (x) => x.transform.Rotation = x.Item2);
        }

        private Action GetScaleAction()
        {
            return GetAction((x) => (x, x.Scale), (x) => x.transform.Scale = x.Item2);
        }

        #endregion
    }
}
