// <copyright file="ContextMenuPopup.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2025.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace Library.Controls
{
    using CommunityToolkit.Maui.Alerts;
    using CommunityToolkit.Maui.Views;

    /// <summary>
    /// The context menu popup
    /// </summary>
    [ContentProperty("Menu")]
    public class ContextMenuPopup
    {
        #region Fields

        /// <summary>
        /// The menu property
        /// </summary>
        public static readonly BindableProperty MenuProperty =
            BindableProperty.CreateAttached("Menu", typeof(ContextMenuItemCollection), typeof(ContextMenuPopup), defaultValue: null /*new ObservableCollection<View>()*/, propertyChanged: MenuPropertyChanged);

        /// <summary>
        /// Defines the contextMenuItemCollection
        /// </summary>
        private static ContextMenuItemCollection contextMenuItemCollection = default;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ContextMenuPopup"/> class.
        /// </summary>
        public ContextMenuPopup()
        {
        }

        #endregion

        #region Methods

        /// <summary>
        /// Get the menu
        /// </summary>
        /// <param name="view">The view</param>
        /// <returns>ContextMenuItemCollection</returns>
        public static ContextMenuItemCollection GetMenu(BindableObject view)
        {
            return (ContextMenuItemCollection)view.GetValue(MenuProperty);
        }

        /// <summary>
        /// Set the menu
        /// </summary>
        /// <param name="view">The view</param>
        /// <param name="value">The value</param>
        public static void SetMenu(BindableObject view, ContextMenuItemCollection value)
        {
            view.SetValue(MenuProperty, value);
        }

        /// <summary>
        /// The AttachedView_BindingContextChanged
        /// </summary>
        /// <param name="sender">The sender<see cref="object?"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        private static void AttachedView_BindingContextChanged(object? sender, EventArgs e)
        {
            View view = sender as View;

            if (view != null && contextMenuItemCollection.BindingContext == null)
            {
                contextMenuItemCollection.BindingContext = view.BindingContext;
            }
        }

        /// <summary>
        /// Menus property changed
        /// </summary>
        /// <param name="bindable">The bindable</param>
        /// <param name="oldValue">The old value</param>
        /// <param name="newValue">The new value</param>
        private static /*async*/ void MenuPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            View attachedView = bindable as View;

            if (attachedView != null)
            {
                ContextMenuItemCollection attachedContextMenuItemCollection = newValue as ContextMenuItemCollection;
                contextMenuItemCollection = attachedContextMenuItemCollection;

                attachedView.BindingContextChanged += AttachedView_BindingContextChanged;

                if (attachedContextMenuItemCollection != null)
                {
                    attachedContextMenuItemCollection.ContextMenuButtonPopup.Anchor = attachedView;
                }

                TapGestureRecognizer tgr = new TapGestureRecognizer();

                tgr.Command = new Command<object?>((o) =>
                {
                    Debug.WriteLine("Command Executed");

                    if (attachedContextMenuItemCollection.Command != null)
                    {
                        if (attachedContextMenuItemCollection.Command.CanExecute(attachedContextMenuItemCollection.CommandParameter))
                        {
                            attachedContextMenuItemCollection.Command.Execute(attachedContextMenuItemCollection.CommandParameter);
                        }
                    }

                    Application.Current.Dispatcher.Dispatch(async () =>
                    {
                        var result = await Application.Current.MainPage.ShowPopupAsync(attachedContextMenuItemCollection.ContextMenuButtonPopup);
                        // var result = await Application.Current.MainPage.ShowPopupAsync(ContextMenuButtonPopup);

                        if (false && Debugger.IsAttached)
                        {
                            Type typeA = result.GetType();
                            Type typeB = contextMenuItemCollection.ContextMenuButtonPopup.Anchor.BindingContext.GetType();
                            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
                            if (typeA == typeB)
                            {
                                // Debug.WriteLine("Result is of the same Type as of the Anchor");
                                await Toast.Make("(ContextMenuButton.MenuPropertyChanged) Result is of the same Type as of the Anchor: " + result.GetType().Name).Show(cts.Token);
                            }
                            else if (result is bool booleanResult/*&& booleanResult == true*/)
                            {
                                await Toast.Make("(ContextMenuButton.MenuPropertyChanged) Result is of Type Boolean: " + booleanResult.ToString()).Show(cts.Token);
                                // Debug.WriteLine("User has closed the Popup from Context Menu");
                            }
                            else if (result is null)
                            {
                                await Toast.Make("(ContextMenuButton.MenuPropertyChanged) Result was null ").Show();
                                // Debug.WriteLine("User has closed the Popup by dismiss outside of the popup");
                            }
                            else
                            {
                                await Toast.Make(string.Format("(ContextMenuButton.MenuPropertyChanged) Result was something else, result Type, Result: {0}, Anchor: {1} ", typeA.ToString(), typeB.ToString())).Show(cts.Token);
                                // await Toast.Make("(ContextMenuButton.MenuPropertyChanged) Result was Something else, result Type " + result.GetType().Name).Show();

                                // Debug.WriteLine("User has closed the Popup from Context Menu, return was: " + result.GetType().ToString());
                            }
                        }
                    });
                });

                attachedView.GestureRecognizers.Add(tgr);
            }

            return;
        }
        #endregion
    }
}
