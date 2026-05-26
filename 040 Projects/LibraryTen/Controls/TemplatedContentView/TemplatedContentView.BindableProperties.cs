// <copyright file="TemplatedContentView.BindableProperties.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System.Threading.Tasks;

    /// <summary>
    /// Defines the <see cref="TemplatedContentView" />.
    /// </summary>
    public partial class TemplatedContentView : ContentView
    {
        #region Fields

        /// <summary>
        /// Defines the DataTemplateProperty.
        /// </summary>
        public static readonly BindableProperty DataTemplateProperty =
            BindableProperty.Create(
            nameof(DataTemplate),
            typeof(DataTemplate),
            typeof(TemplatedContentView),
            // defaultValue: default,
            defaultValueCreator: TemplateDefaultValueCreator,
            propertyChanged: OnDataTemplatePropertyChanged);

        /// <summary>
        /// Defines the DataTemplateSelectorProperty.
        /// </summary>
        public static readonly BindableProperty DataTemplateSelectorProperty =
            BindableProperty.Create(
            nameof(DataTemplateSelector),
            typeof(DataTemplateSelector),
            typeof(TemplatedContentView),
            defaultValue: default,
            propertyChanged: OnDataTemplateSelectorPropertyChanged);

        /// <summary>
        /// Defines the TemplateSelectorProperty.
        /// </summary>
        public static readonly BindableProperty TemplateSelectorProperty =
            BindableProperty.Create(
            nameof(TemplateSelector),
            typeof(DataTemplateSelector),
            typeof(TemplatedContentView),
            defaultValue: default,
            propertyChanged: OnTemplateSelectorPropertyChanged);

        /// <summary>
        /// Defines the TriggerPropertyNameProperty.
        /// </summary>
        public static readonly BindableProperty TriggerPropertyNameProperty =
            BindableProperty.Create(
            nameof(TriggerPropertyName),
            typeof(string),
            typeof(TemplatedContentView),
            defaultValue: default,
            propertyChanged: OnTriggerPropertyNamePropertyChanged);

        /// <summary>
        /// Defines the TriggerValueProperty.
        /// </summary>
        public static readonly BindableProperty TriggerValueProperty =
            BindableProperty.Create(
            nameof(TriggerValue),
            typeof(object),
            typeof(TemplatedContentView),
            defaultValue: default(object),
            defaultBindingMode: BindingMode.TwoWay,
            propertyChanged: OnTriggerValuePropertyChanged);

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the DataTemplate.
        /// </summary>
        public DataTemplate DataTemplate
        {
            get
            {
                return (DataTemplate)this.GetValue(DataTemplateProperty);
            }

            set
            {
                this.SetValue(DataTemplateProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the DataTemplateSelector.
        /// </summary>
        public DataTemplateSelector DataTemplateSelector
        {
            get
            {
                return (DataTemplateSelector)this.GetValue(DataTemplateSelectorProperty);
            }

            set
            {
                this.SetValue(DataTemplateSelectorProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the TemplateSelector.
        /// </summary>
        public DataTemplateSelector TemplateSelector
        {
            get
            {
                return (DataTemplateSelector)this.GetValue(TemplateSelectorProperty);
            }

            set
            {
                this.SetValue(TemplateSelectorProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the TriggerPropertyName.
        /// </summary>
        public string TriggerPropertyName
        {
            get
            {
                return (string)this.GetValue(TriggerPropertyNameProperty);
            }

            set
            {
                this.SetValue(TriggerPropertyNameProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the TriggerValue.
        /// </summary>
        public object TriggerValue
        {
            get => this.GetValue(TriggerValueProperty); set => this.SetValue(TriggerValueProperty, value);
        }

        #endregion

        #region Methods

        /// <summary>
        /// The ViewFor.
        /// </summary>
        /// <param name="o">The o<see cref="object?"/>.</param>
        /// <returns>The <see cref="Task{View?}"/>.</returns>
        protected Task<View?> ViewFor(object? o)
        {
            View? view = null;

            if (this.DataTemplateSelector != null)
            {
                var content = this.DataTemplateSelector.SelectTemplate(o, this).CreateContent();

                if (content is View v)
                {
                    view = v;
                }
                else
                {
                    // ViewCell is obsolete, so just ignore or throw if not a View
                    throw new InvalidOperationException("The DataTemplate must return a View.");
                }
                view.BindingContext = o;
            }
            else if (this.DataTemplate != null)
            {
                var content = this.DataTemplate.CreateContent();
                if (content is View v)
                {
                    view = v;
                }
                else
                {
                    // ViewCell is obsolete, so just ignore or throw if not a View
                    throw new InvalidOperationException("The DataTemplate must return a View.");
                }
                view.BindingContext = o;
            }

            return Task.FromResult(view);
        }

        /// <summary>
        /// The OnDataTemplatePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnDataTemplatePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            TemplatedContentView declaringType = (TemplatedContentView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnDataTemplatePropertyChanged((DataTemplate)oldValue, (DataTemplate)newValue);
                }
            }
        }

        /// <summary>
        /// The OnDataTemplateSelectorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnDataTemplateSelectorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            TemplatedContentView declaringType = (TemplatedContentView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnDataTemplateSelectorPropertyChanged((DataTemplateSelector)oldValue, (DataTemplateSelector)newValue);
                }
            }
        }

        /// <summary>
        /// The OnTemplateSelectorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnTemplateSelectorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            TemplatedContentView declaringType = (TemplatedContentView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnTemplateSelectorPropertyChanged((DataTemplateSelector)oldValue, (DataTemplateSelector)newValue);
                }
            }
        }

        /// <summary>
        /// The OnTriggerPropertyNamePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnTriggerPropertyNamePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            TemplatedContentView declaringType = (TemplatedContentView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnTriggerPropertyNamePropertyChanged((string)oldValue, (string)newValue);
                }
            }
        }

        /// <summary>
        /// The OnTriggerValuePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnTriggerValuePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            TemplatedContentView declaringType = (TemplatedContentView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnTriggerValuePropertyChanged((object)oldValue, (object)newValue);
                }
            }
        }

        /// <summary>
        /// The TemplateDefaultValueCreator.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <returns>The <see cref="DataTemplate"/>.</returns>
        private static DataTemplate? TemplateDefaultValueCreator(BindableObject bindable)
        {
            TemplatedContentView declaringType = (TemplatedContentView)bindable;

            if (declaringType != null)
            {
                DataTemplate dt = new DataTemplate(() =>
                {
                    Label l = new Label { Text = $"[{declaringType.GetType().Name}.ItemTemplate]" };
                    return l;
                });

                return dt;
            }

            return null;
        }

        /// <summary>
        /// The OnDataTemplatePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="DataTemplate" />.</param>
        /// <param name="newValue">The newValue<see cref="DataTemplate" />.</param>
        private void OnDataTemplatePropertyChanged(DataTemplate oldValue, DataTemplate newValue)
        {
        }

        /// <summary>
        /// The OnDataTemplateSelectorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="DataTemplateSelector" />.</param>
        /// <param name="newValue">The newValue<see cref="DataTemplateSelector" />.</param>
        private void OnDataTemplateSelectorPropertyChanged(DataTemplateSelector oldValue, DataTemplateSelector newValue)
        {
        }

        /// <summary>
        /// The OnTemplateSelectorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="DataTemplateSelector" />.</param>
        /// <param name="newValue">The newValue<see cref="DataTemplateSelector" />.</param>
        private void OnTemplateSelectorPropertyChanged(DataTemplateSelector oldValue, DataTemplateSelector newValue)
        {
        }

        /// <summary>
        /// The OnTriggerPropertyNamePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="string" />.</param>
        /// <param name="newValue">The newValue<see cref="string" />.</param>
        private void OnTriggerPropertyNamePropertyChanged(string oldValue, string newValue)
        {
        }

        /// <summary>
        /// The OnTriggerValuePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private async void OnTriggerValuePropertyChanged(object oldValue, object newValue)
        {
            try
            {
                if (this.observableObject != null)
                {
                    this.observableObject.PropertyChanged -= this.ObservableObject_PropertyChanged;
                }

                await this.CreateContent().ConfigureAwait(false);

                if (Debugger.IsAttached && this.TriggerPropertyName != default)
                {
                    throw new ArgumentException();
                }
            }
            catch (ArgumentException)
            {
                Debug.WriteLine($"Either set the TriggerPropertyName or the TriggerValue. Both doesn't work");
            }
        }

        #endregion
    }
}
