namespace LibraryTen.Controls
{
    using System;
    using System.Windows.Input;

    /// <summary>
    /// The extended check box.
    /// </summary>

    [Obsolete("The CheckBox Control already contains a Command and CommandParamter Property")]
    public class ExtendedCheckBox : CheckBox
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ExtendedCheckBox"/> class.
        /// </summary>
        public ExtendedCheckBox()
        {
            this.CheckedChanged += this.ExtendedCheckBox_CheckedChanged;
        }

        /// <summary>
        /// Extended check box checked changed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The E.</param>
        private void ExtendedCheckBox_CheckedChanged(object? sender, CheckedChangedEventArgs e)
        {
            if (sender is ExtendedCheckBox checkBox && checkBox.CheckedChangedCommand is Command command)
            {
                if (command.CanExecute(checkBox.CommandParameter))
                {
                    checkBox.CheckedChangedCommand.Execute(checkBox.CommandParameter);
                    return;
                }

                checkBox.CheckedChangedCommand.Execute(e);
            }
        }

        #region CommandParameterProperty

        /// <summary>
        /// Defines the CommandParameterProperty.
        /// </summary>
        public static readonly BindableProperty CommandParameterProperty =
            BindableProperty.Create(
            nameof(CommandParameter),
            typeof(object),
            typeof(ExtendedCheckBox),
            defaultValue: default,
            propertyChanged: OnCommandParameterPropertyChanged);

        /// <summary>
        /// Gets or sets the CommandParameter.
        /// </summary>
        public object? CommandParameter
        {
            get
            {
                return (object?)this.GetValue(CommandParameterProperty);
            }

            set
            {
                this.SetValue(CommandParameterProperty, value);
            }
        }

        /// <summary>
        /// The OnCommandParameterPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnCommandParameterPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ExtendedCheckBox declaringType = (ExtendedCheckBox)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnCommandParameterPropertyChanged((object)oldValue, (object)newValue);
                }
            }
        }

        /// <summary>
        /// The OnCommandParameterPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private void OnCommandParameterPropertyChanged(object oldValue, object newValue)
        {
        }

        #endregion CommandParameter

        #region CheckedChangedCommandProperty

        /// <summary>
        /// Defines the CheckedChangedCommandProperty.
        /// </summary>
        public static readonly BindableProperty CheckedChangedCommandProperty =
            BindableProperty.Create(
            nameof(CheckedChangedCommand),
            typeof(ICommand),
            typeof(ExtendedCheckBox),
            defaultValue: default,
            propertyChanged: OnCheckedChangedCommandPropertyChanged);

        /// <summary>
        /// Gets or sets the CheckedChangedCommand.
        /// </summary>
        public ICommand CheckedChangedCommand
        {
            get
            {
                return (ICommand)this.GetValue(CheckedChangedCommandProperty);
            }

            set
            {
                this.SetValue(CheckedChangedCommandProperty, value);
            }
        }

        /// <summary>
        /// The OnCheckedChangedCommandPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnCheckedChangedCommandPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ExtendedCheckBox declaringType = (ExtendedCheckBox)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnCheckedChangedCommandPropertyChanged((ICommand)oldValue, (ICommand)newValue);
                }
            }
        }

        /// <summary>
        /// The OnCheckedChangedCommandPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Type" /></param>
        /// <param name="newValue">The newValue<see cref="Type" /></param>
        private void OnCheckedChangedCommandPropertyChanged(ICommand oldValue, ICommand newValue)
        {
        }

        #endregion CheckedChangedCommand
    }
}
