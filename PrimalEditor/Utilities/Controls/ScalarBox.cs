// Copyright (c) Arash Khatami
// Distributed under the MIT License. See the LICENSE file in the project root for more information.

using System.Windows;

namespace PrimalEditor.Utilities.Controls
{
    public class ScalarBox : NumberBox
    {
        #region Constructor

        static ScalarBox()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ScalarBox),
                new FrameworkPropertyMetadata(typeof(ScalarBox)));
        }

        #endregion
    }
}
