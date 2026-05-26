// <copyright file="PaymentStateDataTemplateSelector.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

namespace LibraryTen.Samples.DataTemplates
{
    /// <summary>
    /// Defines the <see cref="PaymentStateDataTemplateSelector" />.
    /// </summary>
    public class PaymentStateDataTemplateSelector : DataTemplateSelector
    {
        #region Properties

        /// <summary>
        /// Gets or sets the DefaultTemplate.
        /// </summary>
        public Microsoft.Maui.Controls.DataTemplate DefaultTemplate
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the PaidTemplate.
        /// </summary>
        public Microsoft.Maui.Controls.DataTemplate PaidTemplate
        {
            get; set;
        }

        public Microsoft.Maui.Controls.DataTemplate PendingTemplate
        {
            get; set;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnSelectTemplate.
        /// </summary>
        /// <param name="item">The item<see cref="object"/>.</param>
        /// <param name="container">The container<see cref="BindableObject"/>.</param>
        /// <returns>The <see cref="DataTemplate"/>.</returns>
        protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
        {
            if (item is ControlsSampleViewModel vm)
            {
                if (vm.SelectedPaymentState == PaymentState.Paid)
                {
                    return this.PaidTemplate;
                }
                else if (vm.SelectedPaymentState == PaymentState.Pending)
                {
                    return this.PendingTemplate;
                }
            }

            return this.DefaultTemplate;
        }

        #endregion
    }
}
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
