// <copyright file="LabeledContentView.Display.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{


    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Reflection;

    public static class BindableObjectExtensions
    {
        private const BindingFlags PrivateInstanceBindingFlags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic;

        public static Binding? GetBinding(this BindableObject bindable, BindableProperty property)
        {
            var getContextMethod = typeof(BindableObject).GetMethod("GetContext", PrivateInstanceBindingFlags);
            var bindingContext = getContextMethod?.Invoke(bindable, [property]);
            var bindings = bindingContext?.GetType().GetField("Bindings", PrivateInstanceBindingFlags)?.GetValue(bindingContext);
            try
            {
                var binding = (bindings?.GetType().GetField("_values", PrivateInstanceBindingFlags)?.GetValue(bindings) as BindingBase[])?[0] as Binding;
                return binding;
            }
            catch (Exception)
            {

                throw;
            }

        }
    }

    /// <summary>
    /// Defines the <see cref="LabeledContentView" />.
    /// </summary>
    public partial class LabeledContentView : ContentView
    {
        /// <summary>
        /// The OnBindingContextChanged.
        /// </summary>
        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();

            if (!string.IsNullOrEmpty(this.PropertyName) || !string.IsNullOrEmpty(this.BoundPropertyName) || !string.IsNullOrEmpty(this.BoundProperty))
            {
                this.ApplyDisplayName();
            }
        }

        #region Fields

        /// <summary>
        /// Defines the BoundPropertyNameProperty.
        /// </summary>
        [System.Obsolete("Use PropertyNameProperty instead.")]
        public static readonly BindableProperty BoundPropertyNameProperty =
            BindableProperty.Create(
            nameof(BoundPropertyName),
            typeof(string),
            typeof(LabeledContentView),
            defaultValue: default,
            propertyChanged: OnBoundPropertyNamePropertyChanged);

        /// <summary>
        /// Defines the BoundPropertyProperty.
        /// </summary>
        // [System.Obsolete("Use PropertyNameProperty instead.")]
        public static readonly BindableProperty BoundPropertyProperty =
            BindableProperty.Create(
            nameof(BoundProperty),
            typeof(string),
            typeof(LabeledContentView),
            defaultValue: default,
            propertyChanged: OnBoundPropertyPropertyChanged);

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the BoundProperty.
        /// </summary>
        // [System.Obsolete("Use PropertyName instead.")]
        public string BoundProperty
        {
            get
            {
                return (string)this.GetValue(BoundPropertyProperty);
            }

            set
            {
                this.SetValue(BoundPropertyProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the BoundPropertyName.
        /// </summary>
        [System.Obsolete("Use PropertyName instead.")]
        public string BoundPropertyName
        {
            get
            {
                return (string)this.GetValue(BoundPropertyNameProperty);
            }

            set
            {
                this.SetValue(BoundPropertyNameProperty, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnBoundPropertyNamePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <param name="oldValue">The oldValue<see cref="object"/>.</param>
        /// <param name="newValue">The newValue<see cref="object"/>.</param>
        private static void OnBoundPropertyNamePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            LabeledContentView declaringType = (LabeledContentView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnBoundPropertyNamePropertyChanged((string)oldValue, (string)newValue);
                }
            }
        }

        /// <summary>
        /// The OnBoundPropertyPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <param name="oldValue">The oldValue<see cref="object"/>.</param>
        /// <param name="newValue">The newValue<see cref="object"/>.</param>
        private static void OnBoundPropertyPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            LabeledContentView declaringType = (LabeledContentView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnBoundPropertyPropertyChanged((string)oldValue, (string)newValue);
                }
            }
        }

        /// <summary>
        /// The ApplyDisplayName. Unifies PropertyName, BoundProperty, and BoundPropertyName for automatic Title
        /// resolution.
        /// </summary>
        private Task ApplyDisplayName()
        {
            PropertyInfo? GetNestedProperty(Type type, string path)
            {
                PropertyInfo? prop = null;
                Type currentType = type;
                string[] parts = path.Split('.');
                foreach (string part in parts)
                {
                    prop = currentType.GetProperty(part);
                    if (prop == null)
                    {
                        return null;
                    }
                    currentType = prop.PropertyType;
                }
                return prop;
            }

            string? displayText = default;

            // 1) Explicit Title wins
            if (!string.IsNullOrWhiteSpace(this.Title))
            {
                return Task.CompletedTask;
            }

            // If PropertyName is empty, try to resolve it from BoundProperty or BoundPropertyName
            if (string.IsNullOrEmpty(this.PropertyName))
            {
                if (this.BoundProperty != null && this.BindingContext != null)
                {
                    Type bcType = this.BindingContext.GetType();
                    Binding? b = this.GetBinding(BoundPropertyProperty);
                    if (b != null && !string.IsNullOrEmpty(b.Path))
                    {
                        var prop = GetNestedProperty(bcType, b.Path);
                        if (prop != null)
                        {
                            displayText = null;
                            var display = prop.GetCustomAttribute<DisplayAttribute>();
                            if (display != null)
                            {
                                try
                                {
                                    displayText = display.GetName();
                                    if (string.IsNullOrEmpty(displayText))
                                    {
                                        displayText = display.GetDescription();
                                    }
                                }
                                catch (System.InvalidOperationException ioe)
                                {
                                    displayText = $"{bcType.Name}.{display.Name}{Environment.NewLine}{ioe.Message}";
                                }
                            }

                            if (string.IsNullOrWhiteSpace(displayText))
                            {
                                var dn = prop.GetCustomAttribute<DisplayNameAttribute>();
                                if (dn != null)
                                {
                                    displayText = dn.DisplayName;
                                }
                            }

                            if (string.IsNullOrWhiteSpace(displayText))
                            {
                                displayText = "No Attribute found for: " + b.Path;
                            }

                            if (!string.IsNullOrWhiteSpace(displayText))
                            {
                                this.Title = displayText;
                                LabeledContentView.ApplyDisplayTextToInput(this.Content, displayText);
                            }
                        }

                        this.PropertyName = b.Path;
                        return Task.CompletedTask;
                    }
                }
                else if (!string.IsNullOrEmpty(this.BoundPropertyName) && this.BindingContext != null)
                {
                    Type bcType = this.BindingContext.GetType();
                    var prop = GetNestedProperty(bcType, this.BoundPropertyName);
                    if (prop != null)
                    {
                        displayText = null;
                        var display = prop.GetCustomAttribute<DisplayAttribute>();
                        if (display != null)
                        {
                            try
                            {
                                displayText = display.GetName();
                                if (string.IsNullOrEmpty(displayText))
                                {
                                    displayText = display.GetDescription();
                                }
                            }
                            catch (System.InvalidOperationException ioe)
                            {
                                displayText = $"{bcType.Name}.{display.Name}{Environment.NewLine}{ioe.Message}";
                            }
                        }

                        if (string.IsNullOrWhiteSpace(displayText))
                        {
                            var dn = prop.GetCustomAttribute<DisplayNameAttribute>();
                            if (dn != null)
                            {
                                displayText = dn.DisplayName;
                            }
                        }

                        if (string.IsNullOrWhiteSpace(displayText))
                        {
                            displayText = "No Attribute found for: " + this.BoundPropertyName;
                        }

                        if (!string.IsNullOrWhiteSpace(displayText))
                        {
                            this.Title = displayText;
                            LabeledContentView.ApplyDisplayTextToInput(this.Content, displayText);
                        }
                    }

                    this.PropertyName = this.BoundPropertyName;
                    return Task.CompletedTask;
                }
            }

            if (this.BindingContext != null && !string.IsNullOrEmpty(this.PropertyName))
            {
                Type bcType = this.BindingContext.GetType();
                PropertyInfo? prop = GetNestedProperty(bcType, this.PropertyName);

                if (prop != null)
                {
                    // Always prefer the DisplayAttribute first as it is localizable
                    DisplayAttribute? display = prop.GetCustomAttribute<DisplayAttribute>();
                    if (display != null)
                    {
                        try
                        {
                            displayText = display.GetName();
                            if (string.IsNullOrEmpty(displayText))
                            {
                                displayText = display.GetDescription();
                            }
                        }
                        catch (System.InvalidOperationException ioe)
                        {
                            displayText = $"{bcType.Name}.{display.Name}{Environment.NewLine}{ioe.Message}";
                        }
                    }

                    // fallback to DisplayNameAttribute
                    if (string.IsNullOrWhiteSpace(displayText))
                    {
                        var dn = prop.GetCustomAttribute<DisplayNameAttribute>();
                        if (dn != null)
                        {
                            displayText = dn.DisplayName;
                        }
                    }

                    if (string.IsNullOrWhiteSpace(displayText))
                    {
                        displayText = "No Attribute found for: " + this.PropertyName;
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(displayText))
            {
                this.Title = displayText;
                LabeledContentView.ApplyDisplayTextToInput(this.Content, displayText);
            }

            return Task.CompletedTask;
        }
        /*
        /// <summary>
        /// The ApplyDisplayName2.
        /// </summary>
        private void ApplyDisplayName2()
        {
            string displayText = this.Title;

            // 2) If no explicit Title, use BoundPropertyName -> Display / DisplayName
            if (string.IsNullOrWhiteSpace(displayText))
            {
                if (this.Content != null && this.BindingContext != null && this.BoundProperty != null )
                {
                    //if (this.BindingContext == null || string.IsNullOrEmpty(BoundProperty) || string.IsNullOrEmpty(BoundPropertyName) || this.Content == null || this.Content.BindingContext == null)
                    //{
                    //    return;
                    //}
                    //Debug.WriteLine(this.BindingContext.ToString());
                    //Debug.WriteLine(this.Content.BindingContext.ToString());
                    //var property = BindingContext.GetType().GetProperty(BoundPropertyName);
                    //var property = BindingContext.GetType().GetProperty(BoundProperty);
                    //var property2 = property.GetType().GetProperty(BoundPropertyName);
                    Type t = this.BindingContext.GetType();
                    var path = this.GetBinding(BoundPropertyProperty);
                    //if (t.GetProperty(this.BoundProperty) == null)
                    //{
                    //    // return $"Invalid ItemDisplay Binding {memberPath} to: (" + instance?.GetType().FullName + ")" ?? string.Empty;
                    //}
                    PropertyInfo? property = null;
                    
                    property =
                      string.IsNullOrEmpty(this.BoundProperty)
                      ? t.GetProperty(this.BoundPropertyName)
                      : t.GetProperty(this.BoundProperty)?.GetValue(this.BindingContext).GetType().GetProperty(this.BoundPropertyName);
                    property = t.GetProperty(this.BoundProperty);
                    property = t.GetProperty(path.Path);
                    object popOver = t.GetProperty(this.BoundProperty)?.GetValue(this.BindingContext);

                    if (!string.IsNullOrEmpty(this.BoundProperty) && this.Content.BindingContext != popOver)
                    {
                        // this is just a Text
                        this.Content.BindingContext = t.GetProperty(this.BoundProperty)?.GetValue(this.BindingContext);
                    }

                    //else
                    //{
                    //    var bp = t.GetProperty(this.BoundProperty);
                    //    if(bp != null)
                    //    {
                    //        var bpValue = bp.GetValue(this.BindingContext);
                    //        if(bpValue != null)
                    //        {
                    //            property = bpValue.GetType().GetProperty(this.BoundPropertyName);
                    //        }
                    //    }
                    //}
                    //if (false)
                    //{
                    //    if (!string.IsNullOrEmpty(this.BoundProperty))
                    //    {
                    //        // var xxx = this.BindingContext?.GetType().GetProperty(this.BoundProperty)?.GetValue(this.BindingContext);
                    //        var xxx = t.GetProperty(this.BoundProperty)?.GetValue(this.BindingContext);
                    //        property = xxx?.GetType().GetProperty(BoundPropertyName);
                    //    }
                    //    else
                    //    {
                    //        // var xxx = t.GetProperty(this.BoundProperty)?.GetValue(this.BindingContext);
                    //        property = t.GetProperty(BoundPropertyName);
                    //        // property = xxx?.GetType().GetProperty(BoundPropertyName);

                    //    }
                    //}
                    if (property != null)
                    {

                        string labelText = property?.GetCustomAttribute<DisplayAttribute>()?.GetName()
                                           ?? property?.GetCustomAttribute<DisplayNameAttribute>()?.DisplayName
                                           ?? BoundPropertyName;

                        this.Title = labelText;
                    }
                }
            }
        }
        */

        /// <summary>
        /// The ApplyDisplayTextToInput.
        /// </summary>
        /// <param name="input">The input<see cref="View"/>.</param>
        /// <param name="text">The text<see cref="string"/>.</param>
        private static void ApplyDisplayTextToInput(View? input, string text)
        {
            if (input == null)
            {
                return;
            }

            if (input is Picker picker)
            {
                picker.Title = string.Empty;
            }

            // Try reflection: if the control exposes a string "Placeholder" property set it
            var placeholderProp = input.GetType().GetProperty("Placeholder", BindingFlags.Public | BindingFlags.Instance);
            if (placeholderProp != null && placeholderProp.CanWrite && placeholderProp.PropertyType == typeof(string))
            {
                placeholderProp.SetValue(input, text);
                return;
            }

            // return;
            // // Try common alternative property names: Title, Header
            // var altProp = input.GetType().GetProperty("Title", BindingFlags.Public | BindingFlags.Instance)
            //           ?? input.GetType().GetProperty("Header", BindingFlags.Public | BindingFlags.Instance);

            // if (altProp != null && altProp.CanWrite && altProp.PropertyType == typeof(string))
            // {
            //    altProp.SetValue(input, text);
            //    return;
            // }
        }

        /// <summary>
        /// The OnBoundPropertyNamePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="string"/>.</param>
        /// <param name="newValue">The newValue<see cref="string"/>.</param>
        private void OnBoundPropertyNamePropertyChanged(string oldValue, string newValue)
        {
            if (string.IsNullOrWhiteSpace(newValue) || newValue == oldValue)
            {
                return;
            }

            if (string.IsNullOrEmpty(this.PropertyName))
            {
                this.PropertyName = newValue;
            }

            this.ApplyDisplayName();
        }

        /// <summary>
        /// The OnBoundPropertyPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="string"/>.</param>
        /// <param name="newValue">The newValue<see cref="string"/>.</param>
        private void OnBoundPropertyPropertyChanged(string oldValue, string newValue)
        {
            if (string.IsNullOrWhiteSpace(newValue) || newValue == oldValue)
            {
                return;
            }

            if (string.IsNullOrEmpty(this.PropertyName))
            {
                Binding? b = this.GetBinding(BoundPropertyProperty);
                if (b != null && !string.IsNullOrEmpty(b.Path))
                {
                    // this.PropertyName = b.Path;
                }
            }

            this.ApplyDisplayName();
        }

        /// <summary>
        /// The OnContentPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="View"/>.</param>
        /// <param name="newValue">The newValue<see cref="View"/>.</param>
        private void OnContentPropertyChanged(View? oldValue, View? newValue)
        {
            // First initialized
            this.InitializeComponent(newValue);
        }

        #endregion
    }
}
