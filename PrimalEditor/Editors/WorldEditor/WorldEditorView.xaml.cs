// Copyright (c) Arash Khatami
// Distributed under the MIT License. See the LICENSE file in the project root for more information.

using System.Windows;
using System.Windows.Controls;

using PrimalEditor.GameDev;

namespace PrimalEditor.Editors
{
    /// <summary>
    /// Interaction logic for WorldEditorView.xaml
    /// </summary>
    public partial class WorldEditorView : UserControl
    {
        #region Constructor

        public WorldEditorView()
            : base()
        {
            InitializeComponent();
            Loaded += WorldEditorView_OnLoaded;
        }

        #endregion

        #region Event Handlers

        private void WorldEditorView_OnLoaded(object sender, RoutedEventArgs e)
        {
            Loaded -= WorldEditorView_OnLoaded;
            Focus();
        }

        private void NewScriptButton_OnClick(object sender, RoutedEventArgs e)
        {
            new NewScriptDialog().ShowDialog();
        }

        #endregion
    }
}
