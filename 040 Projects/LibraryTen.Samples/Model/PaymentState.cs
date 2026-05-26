namespace LibraryTen.Samples.Model
{
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// The payments states.
    /// It is mandatory, that if translation shoud work, either the enum value itself or the description
    /// are the key in the resource file.
    /// </summary>
    public enum PaymentState
    {
        /// <summary>
        /// Defines the Paid.
        /// </summary>
        [Display(Order = 3, Name = "Paid", Description = "PaidDescription", ResourceType = typeof(Resources.Strings.AppResources))]
        Paid,

        /// <summary>
        /// Defines the Open.
        /// </summary>
        [Display(Order = 1, Name = "Open", Description = "OpenDescription", ResourceType = typeof(Resources.Strings.AppResources))]
        Open,

        [Display(Order = 2, Name = "Pending", Description = "PendingDescription", ResourceType = typeof(Resources.Strings.AppResources))]
        Pending,

    }
}
