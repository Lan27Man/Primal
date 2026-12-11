// Copyright (c) Arash Khatami
// Distributed under the MIT License. See the LICENSE file in the project root for more information.

using System.IO;
using System.Windows;

namespace PrimalEditor
{
    /// <summary>
    /// Interaction logic for EnginePathDialog.xaml
    /// </summary>
    public partial class EnginePathDialog : Window
    {
        #region Properties

        public string PrimalPath { get; private set; }

        #endregion

        #region Constructor

        public EnginePathDialog()
            : base()
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
        }

        #endregion

        #region Event Handlers

        private void OKButton_OnClick(object sender, RoutedEventArgs e)
        {
            var path = pathTextBox.Text.Trim();

            messageTextBlock.Text = string.Empty;

            if (string.IsNullOrEmpty(path))
            {
                messageTextBlock.Text = "Invalid path.";
            }
            else if (path.IndexOfAny(Path.GetInvalidPathChars()) != -1)
            {
                messageTextBlock.Text = "Invalid character(s) used in path.";
            }
            else if (!Directory.Exists(Path.Combine(path, @"Engine\EngineAPI\")))
            {
                messageTextBlock.Text = "Unable to find the engine at the specified location.";
            }

            if (string.IsNullOrEmpty(messageTextBlock.Text))
            {
                if (!Path.EndsInDirectorySeparator(path))
                {
                    path += @"\";
                }

                PrimalPath = path;
                DialogResult = true;
                Close();
            }
        }

        #endregion
    }
}
