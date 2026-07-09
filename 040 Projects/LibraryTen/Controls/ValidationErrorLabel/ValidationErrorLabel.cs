// <copyright file="ValidationErrorLabel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using Microsoft.Maui.Controls;
    using Microsoft.Maui.Graphics;

    /// <summary>
    /// Displays validation error messages for a specific property of an INotifyDataErrorInfo object.
    /// </summary>
    public class ValidationErrorLabel : Label
    {
        #region Fields

        private INotifyDataErrorInfo? currentNotifyObject;
        private Brush? originalBackgroundBackup;
        private bool isBackgroundModified;
        private WeakReference<BindableObject>? parentRef;
        private bool isBindingContextInherited;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationErrorLabel"/> class.
        /// </summary>
        public ValidationErrorLabel()
        {
            this.TextColor = Colors.Red;
            this.FontSize = 12.0;
            this.IsVisible = false;
            this.Margin = new Thickness(0, 4, 0, 0);

            this.PropertyChanged += this.OnSelfPropertyChanged;
        }

        #endregion

        #region Bindable Properties

        /// <summary>
        /// Identifies the PropertyName bindable property.
        /// </summary>
        public static readonly BindableProperty PropertyNameProperty =
            BindableProperty.Create(
                nameof(PropertyName),
                typeof(string),
                typeof(ValidationErrorLabel),
                default(string),
                propertyChanged: OnPropertyNameChanged);

        /// <summary>
        /// Identifies the RelatedView bindable property.
        /// </summary>
        public static readonly BindableProperty RelatedViewProperty =
            BindableProperty.Create(
                nameof(RelatedView),
                typeof(VisualElement),
                typeof(ValidationErrorLabel),
                default(VisualElement),
                propertyChanged: OnRelatedViewChanged);

        /// <summary>
        /// Identifies the ErrorColor bindable property.
        /// </summary>
        public static readonly BindableProperty ErrorColorProperty =
            BindableProperty.Create(
                nameof(ErrorColor),
                typeof(Brush),
                typeof(ValidationErrorLabel),
                default(Brush),
                propertyChanged: OnErrorColorChanged);



        /// <summary>
        /// Gets or sets the PropertyName to validate.
        /// </summary>
        public string PropertyName
        {
            get => (string)this.GetValue(PropertyNameProperty);
            set => this.SetValue(PropertyNameProperty, value);
        }

        /// <summary>
        /// Gets or sets the RelatedView to highlight background.
        /// </summary>
        public VisualElement RelatedView
        {
            get => (VisualElement)this.GetValue(RelatedViewProperty);
            set => this.SetValue(RelatedViewProperty, value);
        }

        /// <summary>
        /// Gets or sets the ErrorColor brush used for background highlighting.
        /// </summary>
        public Brush ErrorColor
        {
            get => (Brush)this.GetValue(ErrorColorProperty);
            set => this.SetValue(ErrorColorProperty, value);
        }



        #endregion

        #region Methods

        /// <summary>
        /// Called when a property on this control changes, used to detect BindingContext updates.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The property event args.</param>
        private void OnSelfPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(this.BindingContext))
            {
                // If the context is changed from outside (e.g. by user binding), clear our inheritance flag
                if (this.parentRef != null && this.parentRef.TryGetTarget(out var parentBindable))
                {
                    if (this.BindingContext != parentBindable.BindingContext)
                    {
                        this.isBindingContextInherited = false;
                    }
                }

                this.UpdateSubscription();
            }
        }

        /// <summary>
        /// Invoked when the control's parent is set.
        /// </summary>
        protected override void OnParentSet()
        {
            base.OnParentSet();
            this.ResolveBindingContextFromParent();
        }

        /// <summary>
        /// Automatically resolves the BindingContext from the parent if it is currently null.
        /// </summary>
        private void ResolveBindingContextFromParent()
        {
            if (this.parentRef != null && this.parentRef.TryGetTarget(out var oldParent))
            {
                oldParent.BindingContextChanged -= this.Parent_BindingContextChanged;
                this.parentRef = null;
            }

            if (this.Parent is BindableObject parentBindable)
            {
                this.parentRef = new WeakReference<BindableObject>(parentBindable);
                parentBindable.BindingContextChanged += this.Parent_BindingContextChanged;

                if (this.BindingContext == null)
                {
                    this.BindingContext = parentBindable.BindingContext;
                    this.isBindingContextInherited = true;
                }
            }
        }

        /// <summary>
        /// Event handler for parent's BindingContext changes.
        /// </summary>
        private void Parent_BindingContextChanged(object? sender, EventArgs e)
        {
            if (sender is BindableObject parentBindable && this.isBindingContextInherited)
            {
                this.BindingContext = parentBindable.BindingContext;
            }
        }

        /// <summary>
        /// Updates the subscription to the current BindingContext if it implements INotifyDataErrorInfo.
        /// </summary>
        private void UpdateSubscription()
        {
            if (this.currentNotifyObject != null)
            {
                this.currentNotifyObject.ErrorsChanged -= this.NotifyObject_ErrorsChanged;
                this.currentNotifyObject = null;
            }

            if (this.BindingContext is INotifyDataErrorInfo notifyObject)
            {
                this.currentNotifyObject = notifyObject;
                this.currentNotifyObject.ErrorsChanged += this.NotifyObject_ErrorsChanged;
                this.UpdateErrors();
            }
            else
            {
                this.ClearErrors();
            }
        }

        /// <summary>
        /// Invoked when validation errors change on the observed object.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The validation event args.</param>
        private void NotifyObject_ErrorsChanged(object? sender, DataErrorsChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(e.PropertyName) || e.PropertyName == this.PropertyName)
            {
                // Ensure UI updates occur on the main thread
                this.Dispatcher?.Dispatch(() =>
                {
                    this.UpdateErrors();
                });
            }
        }

        /// <summary>
        /// Updates the errors displayed by the control and handles background highlighting.
        /// </summary>
        private void UpdateErrors()
        {
            if (this.currentNotifyObject == null || string.IsNullOrEmpty(this.PropertyName))
            {
                this.ClearErrors();
                return;
            }

            var errors = this.currentNotifyObject.GetErrors(this.PropertyName);
            if (errors != null)
            {
                var errorList = errors.Cast<object>()
                                      .Select(err => err is ValidationResult vr ? vr.ErrorMessage : err.ToString())
                                      .Where(msg => !string.IsNullOrEmpty(msg))
                                      .ToList();

                if (errorList.Count > 0)
                {
                    this.Text = string.Join(Environment.NewLine, errorList);
                    this.IsVisible = true;
                    this.ApplyHighlight();
                    return;
                }
            }

            this.ClearErrors();
        }

        /// <summary>
        /// Clears all validation errors and restores the backup background color.
        /// </summary>
        private void ClearErrors()
        {
            this.Text = string.Empty;
            this.IsVisible = false;
            this.RemoveHighlight();
        }

        /// <summary>
        /// Applies the background highlighting color to the related view control.
        /// </summary>
        private void ApplyHighlight()
        {
            if (this.RelatedView != null && this.ErrorColor != null)
            {
                if (!this.isBackgroundModified)
                {
                    this.originalBackgroundBackup = this.RelatedView.Background;
                    this.isBackgroundModified = true;
                }

                this.RelatedView.Background = this.ErrorColor;
            }
        }

        /// <summary>
        /// Restores the original background color to the related view control.
        /// </summary>
        private void RemoveHighlight()
        {
            if (this.RelatedView != null && this.isBackgroundModified)
            {
                this.RelatedView.Background = this.originalBackgroundBackup;
                this.originalBackgroundBackup = null;
                this.isBackgroundModified = false;
            }
        }

        /// <summary>
        /// PropertyChanged callback for PropertyName.
        /// </summary>
        private static void OnPropertyNameChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is ValidationErrorLabel label)
            {
                label.UpdateSubscription();
            }
        }

        /// <summary>
        /// PropertyChanged callback for RelatedView.
        /// </summary>
        private static void OnRelatedViewChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is ValidationErrorLabel label)
            {
                if (oldValue is VisualElement oldView && label.isBackgroundModified)
                {
                    oldView.Background = label.originalBackgroundBackup;
                    label.originalBackgroundBackup = null;
                    label.isBackgroundModified = false;
                }

                label.UpdateErrors();
            }
        }

        /// <summary>
        /// PropertyChanged callback for ErrorColor.
        /// </summary>
        private static void OnErrorColorChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is ValidationErrorLabel label)
            {
                label.UpdateErrors();
            }
        }



        #endregion
    }
}
